using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;

namespace DualSenseLib
{
    public enum ConnectionKind
    {
        Unknown,
        Usb,
        Bluetooth
    }

    /// <summary>
    /// A single Sony DualSense (VID 054C / PID 0CE6) output endpoint.
    /// Writes raw HID output reports: rumble, adaptive triggers, lightbar, player LEDs.
    /// </summary>
    public sealed class DualSenseDevice : IDisposable
    {
        private const ushort SONY_VID = 0x054C;
        private const ushort DUALSHOCK_EDGE_PID = 0x0DF2;
        private const ushort DUALSENSE_PID = 0x0CE6;

        private IntPtr _handle = IntPtr.Zero;
        private readonly object _lock = new object();
        private byte _sequence;

        public string Path { get; private set; }
        public ConnectionKind Connection { get; private set; }
        public int OutputReportLength { get; private set; }
        public bool IsOpen => _handle != IntPtr.Zero && _handle != new IntPtr(-1);

        public event Action<string> Log;
        private void Say(string msg) => Log?.Invoke(msg);

        // ---------------------------------------------------------------- discovery

        public static IReadOnlyList<string> EnumeratePaths()
        {
            var result = new List<string>();
            Guid hidGuid;
            HidNative.HidD_GetHidGuid(out hidGuid);

            IntPtr set = HidNative.SetupDiGetClassDevs(ref hidGuid, IntPtr.Zero, IntPtr.Zero,
                HidNative.DIGCF_PRESENT | HidNative.DIGCF_DEVICEINTERFACE);
            if (set == IntPtr.Zero || set == new IntPtr(-1))
                return result;

            try
            {
                var data = new HidNative.SP_DEVICE_INTERFACE_DATA();
                data.cbSize = Marshal.SizeOf(typeof(HidNative.SP_DEVICE_INTERFACE_DATA));
                uint index = 0;

                while (HidNative.SetupDiEnumDeviceInterfaces(set, IntPtr.Zero, ref hidGuid, index, ref data))
                {
                    index++;
                    uint required;
                    HidNative.SetupDiGetDeviceInterfaceDetail(set, ref data, IntPtr.Zero, 0, out required, IntPtr.Zero);
                    if (required == 0 || required > 8192)
                        continue;

                    IntPtr detail = Marshal.AllocHGlobal((int)required);
                    try
                    {
                        // cbSize of SP_DEVICE_INTERFACE_DETAIL_DATA_W is 8 on x64, 6 on x86
                        Marshal.WriteInt32(detail, IntPtr.Size == 8 ? 8 : 6);
                        if (HidNative.SetupDiGetDeviceInterfaceDetail(set, ref data, detail, required, out required, IntPtr.Zero))
                        {
                            string path = Marshal.PtrToStringAuto(new IntPtr(detail.ToInt64() + 4));
                            if (!string.IsNullOrEmpty(path) && IsSonyDualSensePath(path))
                                result.Add(path);
                        }
                    }
                    finally
                    {
                        Marshal.FreeHGlobal(detail);
                    }
                }
            }
            finally
            {
                HidNative.SetupDiDestroyDeviceInfoList(set);
            }

            return result;
        }

        private static bool IsSonyDualSensePath(string path)
        {
            string p = path.ToLowerInvariant();
            int vid = p.IndexOf("vid_054c", StringComparison.Ordinal);
            if (vid < 0) return false;
            int pid = p.IndexOf("pid_0ce6", StringComparison.Ordinal);
            int pidEdge = p.IndexOf("pid_0df2", StringComparison.Ordinal);
            return pid >= 0 || pidEdge >= 0;
        }

        /// <summary>Opens the first DualSense that accepts an output endpoint.</summary>
        public static DualSenseDevice OpenFirst()
        {
            foreach (var path in EnumeratePaths())
            {
                var dev = new DualSenseDevice();
                if (dev.TryOpen(path))
                    return dev;
            }
            return null;
        }

        public bool TryOpen(string path)
        {
            lock (_lock)
            {
                Close();
                IntPtr h = HidNative.CreateFile(path,
                    HidNative.GENERIC_READ | HidNative.GENERIC_WRITE,
                    HidNative.FILE_SHARE_READ | HidNative.FILE_SHARE_WRITE,
                    IntPtr.Zero, HidNative.OPEN_EXISTING, 0, IntPtr.Zero);

                if (h == IntPtr.Zero || h == new IntPtr(-1))
                    return false;

                if (!ReadCaps(h, out int outputLength))
                {
                    HidNative.CloseHandle(h);
                    return false;
                }

                // Gamepad collection only; skip touchpad/audio-less duplicates when length is implausible.
                if (outputLength < 48)
                {
                    HidNative.CloseHandle(h);
                    return false;
                }

                _handle = h;
                Path = path;
                OutputReportLength = outputLength;
                Connection = outputLength >= 78 ? ConnectionKind.Bluetooth : ConnectionKind.Usb;
                Say($"DualSense open: {Connection}, output report {outputLength} bytes");
                return true;
            }
        }

        private static bool ReadCaps(IntPtr h, out int outputLength)
        {
            outputLength = 0;
            if (!HidNative.HidD_GetPreparsedData(h, out IntPtr preparsed))
                return false;
            try
            {
                var caps = new HidNative.HIDP_CAPS { Reserved = new ushort[17] };
                if (HidNative.HidP_GetCaps(preparsed, ref caps) < 0)
                    return false;
                outputLength = caps.OutputReportByteLength;
                return outputLength > 0;
            }
            finally
            {
                HidNative.HidD_FreePreparsedData(preparsed);
            }
        }

        // ---------------------------------------------------------------- raw write

        /// <summary>Writes a fully formed report. Returns false if the device is gone.</summary>
        public bool Write(byte[] report)
        {
            lock (_lock)
            {
                if (!IsOpen) return false;
                if (!HidNative.WriteFile(_handle, report, (uint)report.Length, out uint written, IntPtr.Zero))
                {
                    Say($"WriteFile failed, dropping device (err {Marshal.GetLastWin32Error()})");
                    Close();
                    return false;
                }
                return written > 0;
            }
        }

        // ---------------------------------------------------------------- state

        private byte _rumbleLeft, _rumbleRight;
        private bool _lightbarEnabled;
        private byte _lightbarR, _lightbarG, _lightbarB;
        private bool _playerLedsEnabled;
        private byte _playerLeds;

        /// <summary>0..255 classic rumble motors. Left = low frequency (big), right = high frequency (small).</summary>
        public void SetRumble(byte left, byte right)
        {
            _rumbleLeft = left;
            _rumbleRight = right;
            Push();
        }

        /// <summary>Sets rumble and sends once, optionally together with changed trigger effects.</summary>
        public void SetRumble(byte left, byte right, byte[] rightTrigger, byte[] leftTrigger)
        {
            _rumbleLeft = left;
            _rumbleRight = right;
            Push(rightTrigger, leftTrigger);
        }

        public void SetLightbar(byte r, byte g, byte b)
        {
            _lightbarEnabled = true;
            _lightbarR = r; _lightbarG = g; _lightbarB = b;
            Push();
        }

        public void SetPlayerLeds(byte bitmask)
        {
            _playerLedsEnabled = true;
            _playerLeds = bitmask;
            Push();
        }

        // ---------------------------------------------------------------- main push

        /// <summary>
        /// Sends current rumble + lightbar state together with the trigger effects supplied.
        /// Effect arrays must be 11 bytes each (mode + 10 params); null means "leave untouched".
        /// </summary>
        public bool Push(byte[] rightTriggerEffect = null, byte[] leftTriggerEffect = null, bool sendEmptyOnIdle = true)
        {
            if (!IsOpen) return false;

            bool bt = Connection == ConnectionKind.Bluetooth;
            int size = bt ? 78 : Math.Max(48, OutputReportLength);
            var buf = new byte[size];
            int baseIdx;

            if (bt)
            {
                buf[0] = 0x31;             // Bluetooth output report id
                buf[1] = 0x02;             // tag: rumble + trigger effects
                buf[2] = unchecked(++_sequence); // sequence counter, helps the firmware accept repeated frames
                baseIdx = 2;               // payload offset 0 lands at index 2
            }
            else
            {
                buf[0] = 0x02;             // USB output report id
                baseIdx = 1;
            }

            // Payload offsets (see struct dualsense_output_report_common in Linux hid-playstation)
            const int OFF_RUMBLE_RIGHT = 2;
            const int OFF_RUMBLE_LEFT = 3;
            const int OFF_RT_EFFECT = 10;
            const int OFF_LT_EFFECT = 21;
            const int OFF_VALID_FLAG2 = 38;
            const int OFF_LIGHTBAR_SETUP = 41;
            const int OFF_LED_BRIGHTNESS = 42;
            const int OFF_PLAYER_LEDS = 43;
            const int OFF_LIGHTBAR_R = 44;

            // flag0: compat vibration + haptics select; trigger-motor bits only when that effect is supplied,
            // otherwise re-sending would restart (click) or wipe the running trigger effect.
            buf[baseIdx + 0] = (byte)(0x03 | (rightTriggerEffect != null ? 0x04 : 0) | (leftTriggerEffect != null ? 0x08 : 0));
            buf[baseIdx + 1] = 0x00; // valid_flag1

            buf[baseIdx + OFF_RUMBLE_RIGHT] = _rumbleRight;
            buf[baseIdx + OFF_RUMBLE_LEFT] = _rumbleLeft;

            bool anyTrigger = rightTriggerEffect != null || leftTriggerEffect != null;
            if (rightTriggerEffect != null)
                Array.Copy(rightTriggerEffect, 0, buf, baseIdx + OFF_RT_EFFECT, 11);
            if (leftTriggerEffect != null)
                Array.Copy(leftTriggerEffect, 0, buf, baseIdx + OFF_LT_EFFECT, 11);

            if (_lightbarEnabled)
            {
                buf[baseIdx + 1] |= 0x04;      // valid_flag1: lightbar control enable
                buf[baseIdx + OFF_LIGHTBAR_R] = _lightbarR;
                buf[baseIdx + OFF_LIGHTBAR_R + 1] = _lightbarG;
                buf[baseIdx + OFF_LIGHTBAR_R + 2] = _lightbarB;
            }

            if (_playerLedsEnabled)
            {
                buf[baseIdx + 1] |= 0x10;      // valid_flag1: player indicator control
                buf[baseIdx + OFF_PLAYER_LEDS] = _playerLeds;
            }

            // valid_flag2: bit2 = compatible vibration v2 (newer firmware)
            buf[baseIdx + OFF_VALID_FLAG2] |= 0x04;

            if (bt)
                AppendBluetoothCrc(buf);

            return Write(buf);
        }

        /// <summary>Bluetooth reports carry a CRC32 (poly 0xEDB88320) over the first 74 bytes, seeded with 0xA2.</summary>
        private static void AppendBluetoothCrc(byte[] buf)
        {
            const int crcOffset = 74;
            uint crc = 0xFFFFFFFF;
            crc = Update(crc, 0xA2);
            for (int i = 0; i < crcOffset; i++)
                crc = Update(crc, buf[i]);
            crc ^= 0xFFFFFFFF;
            buf[crcOffset] = (byte)(crc & 0xFF);
            buf[crcOffset + 1] = (byte)((crc >> 8) & 0xFF);
            buf[crcOffset + 2] = (byte)((crc >> 16) & 0xFF);
            buf[crcOffset + 3] = (byte)((crc >> 24) & 0xFF);
        }

        private static uint Update(uint crc, byte value)
        {
            crc ^= value;
            for (int k = 0; k < 8; k++)
                crc = (crc & 1) != 0 ? (crc >> 1) ^ 0xEDB88320 : crc >> 1;
            return crc;
        }

        // ---------------------------------------------------------------- lifecycle

        public void Close()
        {
            if (_handle != IntPtr.Zero && _handle != new IntPtr(-1))
            {
                HidNative.CloseHandle(_handle);
                _handle = IntPtr.Zero;
            }
        }

        public void Dispose()
        {
            lock (_lock)
            {
                try
                {
                    _rumbleLeft = _rumbleRight = 0;
                    _lightbarEnabled = false;
                    _playerLedsEnabled = false;
                    if (IsOpen) Push(TriggerEffect.Off(), TriggerEffect.Off());
                }
                catch { /* best effort */ }
                Close();
            }
        }
    }
}

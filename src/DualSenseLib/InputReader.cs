using System;
using System.Threading;

namespace DualSenseLib
{
    /// <summary>Reads analog trigger positions on a second handle (a blocking read on the write handle would stall output).</summary>
    public sealed class InputReader : IDisposable
    {
        private IntPtr _h;
        private Thread _t;
        private volatile bool _run;
        public volatile byte L2, R2;

        public bool Start(string path)
        {
            _h = HidNative.CreateFile(path, HidNative.GENERIC_READ, HidNative.FILE_SHARE_READ | HidNative.FILE_SHARE_WRITE,
                IntPtr.Zero, HidNative.OPEN_EXISTING, 0, IntPtr.Zero);
            if (_h == IntPtr.Zero || _h == new IntPtr(-1)) return false;
            _run = true;
            _t = new Thread(Loop) { IsBackground = true, Name = "DualSenseInput" };
            _t.Start();
            return true;
        }

        private void Loop()
        {
            var buf = new byte[78];
            while (_run)
            {
                if (!HidNative.ReadFile(_h, buf, (uint)buf.Length, out uint n, IntPtr.Zero) || n == 0) { Thread.Sleep(50); continue; }
                int o = buf[0] == 0x31 ? 2 : (buf[0] == 0x01 ? 1 : -1); // BT full report has an extra byte after id
                if (o < 0) continue;
                L2 = buf[o + 4];
                R2 = buf[o + 5];
            }
        }

        public void Dispose()
        {
            _run = false;
            if (_h != IntPtr.Zero && _h != new IntPtr(-1)) { HidNative.CloseHandle(_h); _h = IntPtr.Zero; }
        }
    }
}

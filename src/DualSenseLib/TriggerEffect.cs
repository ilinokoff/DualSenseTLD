using System;

namespace DualSenseLib
{
    /// <summary>
    /// Builders for the 11-byte adaptive-trigger effect blocks (mode + 10 parameter bytes).
    /// Mode values follow the DualSense trigger-effect table used by DSX/Steam: each mode
    /// interprets the parameter bytes differently, so keep the named builders for anything
    /// that ships, and use Raw() only while experimenting against the hardware.
    /// </summary>
    public static class TriggerEffect
    {
        public const byte ModeOff = 0x00;
        public const byte ModeRigid = 0x01;      // constant resistance across [start..end]
        public const byte ModePulseA = 0x02;     // sectioned resistance
        public const byte ModePulseB = 0x05;     // "feedback" zone, force + frequency
        public const byte ModeWeapon = 0x06;     // bow/weapon style snap
        public const byte ModeGalloping = 0x21;  // rhythmic
        public const byte ModeMachine = 0x22;    // rhythmic, tighter
        public const byte ModeSimple = 0x26;     // simple continuous resistance

        public static byte[] Off() => new byte[11];

        /// <summary>Constant resistance from position <paramref name="start"/> (0..9) with <paramref name="force"/> (0..255).</summary>
        public static byte[] Rigid(int start, int force)
        {
            var e = new byte[11];
            e[0] = ModeRigid;
            e[1] = Clamp(start, 0, 9);
            e[2] = Clamp(force, 0, 255);
            return e;
        }

        /// <summary>Resistance only inside the [start..end] travel window (0..9), at the given force.</summary>
        public static byte[] Section(int start, int end, int force)
        {
            var e = new byte[11];
            e[0] = ModePulseA;
            e[1] = Clamp(start, 0, 9);
            e[2] = Clamp(end, 0, 9);
            e[3] = Clamp(force, 0, 255);
            return e;
        }

        /// <summary>Resistance that pushes back with a frequency, good for "the trigger fights you".</summary>
        public static byte[] Feedback(int start, int end, int force, int frequency)
        {
            var e = new byte[11];
            e[0] = ModePulseB;
            e[1] = Clamp(start, 0, 9);
            e[2] = Clamp(end, 0, 9);
            e[3] = Clamp(force, 0, 255);
            e[4] = Clamp(frequency, 0, 255);
            return e;
        }

        /// <summary>Buzzing trigger from zone <paramref name="startZone"/> (0..9), amplitude 1..8, frequency in Hz.</summary>
        public static byte[] Vibration(int startZone, int amplitude, int frequency)
        {
            startZone = Math.Max(0, Math.Min(9, startZone));
            amplitude = Math.Max(1, Math.Min(8, amplitude)) - 1;
            int zones = 0; uint amps = 0;
            for (int z = startZone; z < 10; z++) { zones |= 1 << z; amps |= (uint)amplitude << (3 * z); }
            var e = new byte[11];
            e[0] = 0x26;
            e[1] = (byte)(zones & 0xFF);
            e[2] = (byte)((zones >> 8) & 0xFF);
            e[3] = (byte)(amps & 0xFF);
            e[4] = (byte)((amps >> 8) & 0xFF);
            e[5] = (byte)((amps >> 16) & 0xFF);
            e[6] = (byte)((amps >> 24) & 0xFF);
            e[9] = (byte)Math.Max(1, Math.Min(255, frequency));
            return e;
        }

        /// <summary>Gun-trigger click: zone start (2..7), end (start+1..8), strength 1..8.</summary>
        public static byte[] Weapon(int start, int end, int strength)
        {
            start = Math.Max(2, Math.Min(7, start));
            end = Math.Max(start + 1, Math.Min(8, end));
            strength = Math.Max(1, Math.Min(8, strength));
            int zones = (1 << start) | (1 << end);
            var e = new byte[11];
            e[0] = 0x25;
            e[1] = (byte)(zones & 0xFF);
            e[2] = (byte)((zones >> 8) & 0xFF);
            e[3] = (byte)(strength - 1);
            return e;
        }

        /// <summary>Bow draw: resistance start..end (0..8), strength 1..8, snap force 1..8.</summary>
        public static byte[] Bow(int start, int end, int strength, int snapForce)
        {
            start = Math.Max(0, Math.Min(7, start));
            end = Math.Max(start + 1, Math.Min(8, end));
            strength = Math.Max(1, Math.Min(8, strength));
            snapForce = Math.Max(1, Math.Min(8, snapForce));
            int zones = (1 << start) | (1 << end);
            int force = ((strength - 1) & 7) | (((snapForce - 1) & 7) << 3);
            var e = new byte[11];
            e[0] = 0x22;
            e[1] = (byte)(zones & 0xFF);
            e[2] = (byte)((zones >> 8) & 0xFF);
            e[3] = (byte)(force & 0xFF);
            e[4] = (byte)((force >> 8) & 0xFF);
            return e;
        }

        public static byte[] Galloping(int start, int end, int firstFoot, int secondFoot, int frequency)
        {
            var e = new byte[11];
            e[0] = ModeGalloping;
            e[1] = Clamp(start, 0, 9);
            e[2] = Clamp(end, 0, 9);
            e[3] = Clamp(firstFoot, 0, 6);
            e[4] = Clamp(secondFoot, 0, 7);
            e[5] = Clamp(frequency, 0, 255);
            return e;
        }

        public static byte[] Machine(int start, int end, int amplitudeA, int amplitudeB, int frequency, int period)
        {
            var e = new byte[11];
            e[0] = ModeMachine;
            e[1] = Clamp(start, 0, 9);
            e[2] = Clamp(end, 0, 9);
            e[3] = Clamp(amplitudeA, 0, 255);
            e[4] = Clamp(amplitudeB, 0, 255);
            e[5] = Clamp(frequency, 0, 255);
            e[6] = Clamp(period, 0, 255);
            return e;
        }

        public static byte[] Raw(byte mode, params byte[] parameters)
        {
            var e = new byte[11];
            e[0] = mode;
            int n = Math.Min(parameters?.Length ?? 0, 10);
            for (int i = 0; i < n; i++)
                e[i + 1] = parameters[i];
            return e;
        }

        private static byte Clamp(int v, int lo, int hi)
        {
            if (v < lo) v = lo;
            if (v > hi) v = hi;
            return (byte)v;
        }
    }
}

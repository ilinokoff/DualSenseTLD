using System;
using DualSenseLib;
using Il2Cpp;
using HarmonyLib;
using MelonLoader;

[assembly: MelonInfo(typeof(DualSenseTLD.Core), "DualSenseTLD", "1.1.0", "local")]
[assembly: MelonGame("Hinterland", "TheLongDark")]

namespace DualSenseTLD
{
    public class Core : MelonMod
    {
        internal static Core Instance;
        private DualSenseDevice _dev;
        private float _retry;
        private float _envTimer;

        internal float RumbleL, RumbleR;
        internal float PulseTime;
        internal byte[] RightTrigger = TriggerEffect.Off();
        internal byte[] LeftTrigger = TriggerEffect.Off();
        private float _envRumble, _envTarget;
        private byte[] _lastR, _lastL;
        private byte _lastL8, _lastR8;
        private float _keepAlive;
        private bool _wasAiming;
        private string _lastHeld = "";
        private string _lastEnvLog = "";
        private InputReader _input;
        internal int R2Now => _input != null ? _input.R2 : -1;

        // held-item effects
        private float _itemL, _itemR, _flickerT, _flickL, _flickR;
        private bool _wasBurning, _wasLampOn, _wasFlashOn;
        private string _burnKind = "";
        private readonly Random _rng = new Random();

        public override void OnInitializeMelon()
        {
            Instance = this;
            LoggerInstance.Msg("DualSenseTLD loaded");
            Events.Install(HarmonyInstance, LoggerInstance);
        }

        public override void OnUpdate()
        {
            float dt = UnityEngine.Time.unscaledDeltaTime;
            if (UnityEngine.Input.GetKeyDown(UnityEngine.KeyCode.F8)) Spawn.Give(LoggerInstance);

            if (_dev == null || !_dev.IsOpen)
            {
                _retry -= dt;
                if (_retry > 0) return;
                _retry = 3f;
                _dev = DualSenseDevice.OpenFirst();
                if (_dev == null) return;
                _dev.Log += s => LoggerInstance.Msg(s);
                _input?.Dispose();
                _input = new InputReader();
                if (!_input.Start(_dev.Path)) { LoggerInstance.Msg("Input reader unavailable"); _input = null; }
                _dev.SetLightbar(30, 90, 200);
                Pulse(0.9f, 0.9f, 0.35f);
                _lastR = _lastL = null;
            }

            PollHeldItem();
            // ~1 second fade in/out (e.g. when the wind-shelter icon appears)
            _envRumble = Math.Abs(_envTarget - _envRumble) < 0.005f ? _envTarget : _envRumble + Math.Sign(_envTarget - _envRumble) * Math.Min(Math.Abs(_envTarget - _envRumble), dt * 0.4f);

            _envTimer -= dt;
            if (_envTimer <= 0f) { _envTimer = 0.25f; PollEnvironment(); }

            // Pulses decay on a curve (fast attack, soft tail) with a little randomness, never a flat block.
            if (PulseTime > 0f)
            {
                PulseTime -= dt;
                float k = Math.Max(0f, PulseTime / _pDur);
                float curve = k * k * (0.85f + 0.3f * (float)_rng.NextDouble());
                RumbleL = _pAmpL * curve; RumbleR = _pAmpR * curve;
            }
            else RumbleL = RumbleR = 0f;

            UpdateMovement(dt);
            UpdateHealth(dt);
            UpdateGust(dt);
            UpdateShiver(dt);
            UpdatePredators(dt);
            UpdateLightbar(dt);

            // Weather wanders slowly instead of sitting at a constant level.
            _wander += ((float)_rng.NextDouble() - 0.5f) * dt * 2.2f;
            _wander = Math.Max(-0.35f, Math.Min(0.35f, _wander));
            float env = _envRumble * (1f + _wander) + _gust * 0.22f;

            float lf = Math.Max(Math.Max(Math.Max(RumbleL, env), _itemL), Math.Max(Math.Max(_moveL, _hbL), Math.Max(_shiverL, _predL)));
            float rf = Math.Max(Math.Max(Math.Max(RumbleR, _itemR), _moveR), Math.Max(_shiverR, _predR));
            byte l = Shape(lf);
            byte r = Shape(rf);

            if (BurstTime > 0f) { BurstTime -= dt; if (BurstTime <= 0f) RightTrigger = TriggerEffect.Off(); else RightTrigger = BurstEffect; }

            _keepAlive -= dt;
            bool rChanged = !Same(RightTrigger, _lastR);
            bool lChanged = !Same(LeftTrigger, _lastL);
            bool motorsChanged = l != _lastL8 || r != _lastR8;
            if (!rChanged && !lChanged && !motorsChanged && _keepAlive > 0f) return;

            _keepAlive = 0.5f;
            _lastL8 = l; _lastR8 = r;
            if (rChanged) _lastR = (byte[])RightTrigger.Clone();
            if (lChanged) _lastL = (byte[])LeftTrigger.Clone();
            // Trigger effects are sent ONLY when they changed; resending restarts them (audible clicks).
            _dev.SetRumble(l, r, rChanged ? RightTrigger : null, lChanged ? LeftTrigger : null);
        }

        private void PollHeldItem()
        {
            try
            {
                var pm = GameManager.GetPlayerManagerComponent();
                var held = pm != null ? pm.m_ItemInHands : null;
                var gun = held != null ? held.m_GunItem : null;
                bool hasGun = gun != null;
                bool aiming = hasGun && gun.IsAiming();

                string name = hasGun ? "gun:" + held.name : (held != null && held.m_BowItem != null ? "bow" : "");
                if (name != _lastHeld) { _lastHeld = name; LoggerInstance.Msg("Held: " + (name == "" ? "-" : name)); }

                if (hasGun)
                {
                    if (aiming != _wasAiming) LoggerInstance.Msg("Gun aiming: " + aiming);
                    // L2 = even, constant tension across the whole travel while aiming.
                    LeftTrigger = aiming ? TriggerEffect.Rigid(0, 70) : TriggerEffect.Off();
                    // R2 = light travel, then a firm wall + click at the end of the stroke.
                    // Gentle even wall: keeps a real trigger feel but never blocks a fast second pull.
                    RightTrigger = aiming ? TriggerEffect.Rigid(3, 45) : TriggerEffect.Off();
                }
                else if (_wasAiming)
                {
                    LeftTrigger = TriggerEffect.Off();
                    RightTrigger = TriggerEffect.Off();
                }
                _wasAiming = aiming;

                PollBurningItems(held, hasGun);
            }
            catch { }
        }

        // Where on the R2 stroke (zones 2..8 of 9) the wall starts and the click happens.
        internal const int FireStart = 3, FireEnd = 4;

        /// <summary>Matches, torch, flare, kerosene lamp, flashlight: ignite scratch, burn flicker, put-out thud.</summary>
        private void PollBurningItems(GearItem held, bool hasGun)
        {
            bool burning = false, lampOn = false, flashOn = false;
            string kind = "";
            float baseL = 0f, baseR = 0f;
            if (held != null && !hasGun)
            {
                var m = held.m_MatchesItem; var t = held.m_TorchItem; var f = held.m_FlareItem;
                var lamp = held.m_KeroseneLampItem; var fl = held.m_FlashlightItem;
                if (m != null && m.IsBurning()) { burning = true; kind = "match"; baseR = 0.09f; baseL = 0.02f; }
                else if (t != null && t.IsBurning()) { burning = true; kind = "torch"; baseR = 0.16f; baseL = 0.08f; }
                else if (f != null && f.IsBurning()) { burning = true; kind = "flare"; baseR = 0.42f; baseL = 0.3f; }
                if (lamp != null && lamp.IsOn()) { lampOn = true; }
                if (fl != null && fl.IsOn()) { flashOn = true; }
            }

            if (burning && !_wasBurning) { LoggerInstance.Msg("Ignite: " + kind); Pulse(kind == "flare" ? 0.8f : 0.3f, kind == "match" ? 0.6f : 1f, kind == "flare" ? 0.7f : 0.35f); TriggerBurst(kind == "flare" ? 0.6f : 0.4f); _burnKind = kind; }
            if (!burning && _wasBurning) { LoggerInstance.Msg("Burn ended: " + _burnKind); Pulse(0.3f, 0.1f, 0.1f); }
            if (lampOn != _wasLampOn) { Pulse(0.25f, 0.4f, 0.08f); LoggerInstance.Msg("Lamp " + (lampOn ? "on" : "off")); }
            if (flashOn != _wasFlashOn) { Pulse(0.1f, 0.3f, 0.05f); LoggerInstance.Msg("Flashlight " + (flashOn ? "on" : "off")); }
            _wasBurning = burning; _wasLampOn = lampOn; _wasFlashOn = flashOn;

            // Flame flicker: slowly changing random level, re-rolled ~12 times a second.
            _flickerT -= UnityEngine.Time.unscaledDeltaTime;
            if (_flickerT <= 0f)
            {
                _flickerT = 0.08f;
                float k = 0.35f + (float)_rng.NextDouble() * (_burnKind == "flare" ? 1.5f : 1.0f);
                _flickR = baseR * k;
                _flickL = baseL * (0.6f + (float)_rng.NextDouble() * 0.8f);
            }
            _itemR = burning ? _flickR : (lampOn ? 0.03f : 0f);
            _itemL = burning ? _flickL : 0f;
        }

        private static bool Same(byte[] a, byte[] b)
        {
            if (a == null || b == null) return false;
            for (int i = 0; i < 11; i++) if (a[i] != b[i]) return false;
            return true;
        }

        /// <summary>
        /// Weather rumble: only while actually outdoors in a scene, driven by wind strength,
        /// blizzard, and freezing/exhaustion on top. Menus and interiors give 0.
        /// </summary>
        private void PollEnvironment()
        {
            float e = 0f;
            string what = "";
            try
            {
                var gm = GameManager.GetPlayerManagerComponent();
                var weather = GameManager.GetWeatherComponent();
                bool inGame = gm != null && weather != null && !GameManager.m_IsPaused;
                bool outdoors = inGame && !weather.IsIndoorEnvironment();

                if (outdoors)
                {
                    var wind = GameManager.GetWindComponent();
                    float w = wind != null ? Math.Min(1f, Math.Max(0f, wind.GetNormalizedIntensity())) : 0f;
                    // ignore the gentle ambient breeze, ramp from a real wind up to 0.35 of the motor
                    float windPart = w > 0.25f ? (w - 0.25f) / 0.75f * 0.14f : 0f;
                    float blizzard = weather.IsBlizzard() ? 0.10f : 0f;
                    e = Math.Max(windPart, blizzard);
                    if (windPart > 0f || blizzard > 0f) what = "wind" + (blizzard > 0f ? " blizzard" : "");
                    bool sheltered = false; try { sheltered = wind != null && wind.PlayerShelteredFromWind(); } catch { }
                    _sheltered = sheltered; if (sheltered) { e = 0f; what = what + " sheltered"; }
                    _gustOn = !sheltered && (blizzard > 0f || w > 0.45f);
                }

                if (inGame)
                {
                    var fa = GameManager.GetFatigueComponent();
                    if (fa != null && fa.IsExhausted()) { e = Math.Max(e, 0.12f); what += " exhausted"; }
                }
            }
            catch { e = 0f; }

            _envTarget = e;
            if (what != _lastEnvLog) { _lastEnvLog = what; LoggerInstance.Msg("Env: " + (what == "" ? "-" : what)); }
        }

        private float _wander, _moveL, _moveR, _stepT, _hbL, _hbT, _hbPhase, _lowSeverity;
        private bool _stepLeft, _wasLow;
        private float _gust, _gustTarget, _gustT, _gustRate = 1f;
        private bool _gustOn, _sheltered;
        private float _shiverL, _shiverR, _shiverT, _coldSev;
        private float _predL, _predR, _predT, _predNear, _predScan;
        private byte _lr = 30, _lg = 90, _lb = 200;
        private float _lbT;
        private string _lastCold = "";

        /// <summary>Blizzard gusts: irregular swells that build slowly and drop off, never a steady level.</summary>
        private void UpdateGust(float dt)
        {
            if (!_gustOn) { _gust = Math.Max(0f, _gust - dt * 0.7f); _gustTarget = 0f; _gustT = 1f; return; }
            _gustT -= dt;
            if (_gustT <= 0f)
            {
                if (_gustTarget > 0.05f) { _gustTarget = 0f; _gustT = 1.2f + (float)_rng.NextDouble() * 2.5f; _gustRate = 0.5f + (float)_rng.NextDouble() * 0.5f; }
                else { _gustTarget = 0.35f + (float)_rng.NextDouble() * 0.65f; _gustT = 1.0f + (float)_rng.NextDouble() * 2.0f; _gustRate = 0.6f + (float)_rng.NextDouble() * 1.2f; }
            }
            float step = dt * _gustRate;
            _gust += Math.Max(-step, Math.Min(step, _gustTarget - _gust));
        }

        /// <summary>Cold shivering: irregular fast tremor on the high-frequency motor, stronger and more frequent as it gets colder.</summary>
        private void UpdateShiver(float dt)
        {
            float sev = 0f;
            try
            {
                var fr = GameManager.GetFreezingComponent();
                if (fr != null && !GameManager.m_IsPaused)
                {
                    int lvl = (int)fr.GetFreezingLevel();
                    string nm = fr.GetFreezingLevel().ToString();
                    if (nm != _lastCold) { _lastCold = nm; LoggerInstance.Msg("Cold level: " + nm + " (" + lvl + ")"); }
                    sev = Math.Max(0f, Math.Min(1f, lvl / 4f));
                    if (fr.IsFreezing()) sev = Math.Max(sev, 0.35f);
                }
            }
            catch { }
            _coldSev = sev;
            _shiverL *= (float)Math.Exp(-dt * 14f);
            _shiverR *= (float)Math.Exp(-dt * 14f);
            if (sev <= 0.2f) { _shiverT = 0f; return; }
            _shiverT -= dt;
            if (_shiverT > 0f) return;
            // tremor burst: shorter gaps and bigger amplitude with severity
            _shiverT = (0.25f - 0.15f * sev) * (0.5f + (float)_rng.NextDouble());
            float a = (0.07f + 0.22f * sev) * (0.5f + (float)_rng.NextDouble());
            _shiverR = a; _shiverL = a * 0.35f;
        }

        /// <summary>Nearby predators: a stalking pulse that speeds up and strengthens as they close in.</summary>
        private void UpdatePredators(float dt)
        {
            _predL *= (float)Math.Exp(-dt * 9f);
            _predR *= (float)Math.Exp(-dt * 9f);
            _predScan -= dt;
            if (_predScan <= 0f)
            {
                _predScan = 0.7f;
                float best = 0f;
                try
                {
                    var player = GameManager.GetPlayerTransform();
                    if (player != null && !GameManager.m_IsPaused)
                    {
                        var all = UnityEngine.Object.FindObjectsOfType<BaseAi>();
                        foreach (var ai in all)
                        {
                            if (ai == null) continue;
                            string t = ai.m_AiSubType.ToString().ToLowerInvariant();
                            if (!(t.Contains("wolf") || t.Contains("bear") || t.Contains("cougar"))) continue;
                            if (ai.GetAiMode().ToString().ToLowerInvariant().Contains("dead")) continue;
                            float d = UnityEngine.Vector3.Distance(ai.transform.position, player.position);
                            float s = 1f - Math.Min(1f, d / 45f);
                            if (s > best) best = s;
                        }
                    }
                }
                catch { }
                if (Math.Abs(best - _predNear) > 0.001f && (best > 0f) != (_predNear > 0f)) LoggerInstance.Msg("Predator " + (best > 0f ? "near" : "gone"));
                _predNear = best;
            }
            if (_predNear <= 0f) { _predT = 0f; return; }
            _predT -= dt;
            if (_predT > 0f) return;
            float s2 = _predNear * _predNear;
            _predT = 1.4f - 1.05f * s2 + (float)_rng.NextDouble() * 0.12f;
            _predL = 0.10f + 0.5f * s2;
            _predR = 0.05f + 0.35f * s2;
        }

        /// <summary>Lightbar mood: calm blue by default, icy when cold, warm flicker with a flame, red heartbeat when dying.</summary>
        private void UpdateLightbar(float dt)
        {
            if (_dev == null || !_dev.IsOpen) return;
            _lbT -= dt;
            if (_lbT > 0f) return;
            _lbT = 0.1f;

            float r = 30, g = 90, b = 200;
            float cold = _coldSev;
            if (cold > 0.05f)
            {
                float breathe = 0.85f + 0.15f * (float)Math.Sin(UnityEngine.Time.unscaledTime * 1.3f);
                r = (30 + 140 * cold) * breathe; g = (90 + 140 * cold) * breathe; b = 220 * breathe + 35 * cold;
            }
            if (_itemL + _itemR > 0.01f)
            {
                float fl = 0.7f + 0.3f * (float)_rng.NextDouble();
                r = 255 * fl; g = (95 + 70 * (float)_rng.NextDouble()) * fl; b = 15;
            }
            if (_lowSeverity > 0f)
            {
                float beat = Math.Min(1f, _hbL * 2.2f);
                float baseR = 60 + 80 * _lowSeverity;
                r = baseR + (255 - baseR) * beat; g = 6; b = 6;
            }
            byte nr = (byte)Math.Max(0, Math.Min(255, r)), ng = (byte)Math.Max(0, Math.Min(255, g)), nb = (byte)Math.Max(0, Math.Min(255, b));
            if (Math.Abs(nr - _lr) + Math.Abs(ng - _lg) + Math.Abs(nb - _lb) < 6) return;
            _lr = nr; _lg = ng; _lb = nb;
            _dev.SetLightbar(nr, ng, nb);
        }

        /// <summary>Perceptual curve: soft start, strong top; no linear 0..255 ramp.</summary>
        private static byte Shape(float x)
        {
            x = Math.Max(0f, Math.Min(1f, x));
            return (byte)(Math.Pow(x, 1.45) * 255.0);
        }

        /// <summary>Irregular footfalls while sprinting: alternating motors, random weight and timing.</summary>
        private void UpdateMovement(float dt)
        {
            _moveL *= (float)Math.Exp(-dt * 16f);
            _moveR *= (float)Math.Exp(-dt * 16f);
            bool sprint = false;
            try { var pm = GameManager.GetPlayerManagerComponent(); sprint = pm != null && pm.PlayerIsSprinting(); } catch { }
            if (!sprint) { _stepT = 0f; return; }
            _stepT -= dt;
            if (_stepT > 0f) return;
            _stepT = 0.27f + (float)_rng.NextDouble() * 0.09f;
            float w = 0.10f + (float)_rng.NextDouble() * 0.12f;
            _stepLeft = !_stepLeft;
            if (_stepLeft) { _moveL = w * 1.2f; _moveR = w * 0.25f; } else { _moveR = w * 1.1f; _moveL = w * 0.3f; }
        }

        /// <summary>Low health: heartbeat (thump-thump) that quickens and strengthens; lightbar pulses red.</summary>
        private void UpdateHealth(float dt)
        {
            float cond = 1f;
            try { var c = GameManager.GetConditionComponent(); if (c != null && !GameManager.m_IsPaused) cond = c.GetNormalizedCondition(); } catch { }
            float sev = cond < 0.35f ? Math.Min(1f, (0.35f - cond) / 0.3f) : 0f;
            bool low = sev > 0f;
            _hbL *= (float)Math.Exp(-dt * 11f);
            if (low)
            {
                _hbT -= dt;
                if (_hbT <= 0f)
                {
                    float period = 1.15f - 0.65f * sev;
                    if (_hbPhase == 0f) { _hbL = 0.28f + 0.5f * sev; _hbPhase = 1f; _hbT = 0.17f; }
                    else { _hbL = 0.18f + 0.35f * sev; _hbPhase = 0f; _hbT = period; }
                }
            }
            // lightbar is handled by UpdateLightbar
            _wasLow = low; _lowSeverity = sev;
        }

        private float _pAmpL, _pAmpR, _pDur;
        internal float BurstTime; internal byte[] BurstEffect;

        internal void Pulse(float left, float right, float seconds)
        {
            _pAmpL = left; _pAmpR = right; _pDur = Math.Max(0.02f, seconds); PulseTime = _pDur;
        }

        /// <summary>Fast trigger-motor buzz for a short time (scratching a match, igniting a flare...).</summary>
        internal void TriggerBurst(float seconds)
        {
            BurstEffect = TriggerEffect.Vibration(2, 7, 45); BurstTime = seconds;
        }

        public override void OnApplicationQuit()
        {
            try { _dev?.Dispose(); } catch { }
        }
    }

    [HarmonyPatch(typeof(BowItem), nameof(BowItem.PressFire))]
    internal static class BowDrawStart
    {
        private static void Postfix()
        {
            Core.Instance.RightTrigger = TriggerEffect.Rigid(1, 140);
            Core.Instance.Pulse(0.35f, 0.5f, 0.12f);
        }
    }

    [HarmonyPatch(typeof(BowItem), nameof(BowItem.ReleaseFire))]
    internal static class BowRelease
    {
        private static void Postfix()
        {
            Core.Instance.RightTrigger = TriggerEffect.Off();
            Core.Instance.Pulse(1f, 1f, 0.25f);
        }
    }

    [HarmonyPatch(typeof(BowItem), nameof(BowItem.OnDequip))]
    internal static class BowDequip
    {
        private static void Postfix() { Core.Instance.RightTrigger = TriggerEffect.Off(); }
    }

    [HarmonyPatch(typeof(GunItem), nameof(GunItem.Fired))]
    internal static class GunFired
    {
        private static void Postfix()
        {
            Core.Instance.Pulse(1f, 1f, 0.3f);
            MelonLogger.Msg("Fired at R2=" + Core.Instance.R2Now);
        }
    }
}

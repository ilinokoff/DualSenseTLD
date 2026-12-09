using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using Il2Cpp;
using MelonLoader;

namespace DualSenseTLD
{
    /// <summary>
    /// Generic event discovery: patches every method whose name looks like a gameplay verb on a
    /// list of item classes and turns the call into a haptic cue, so new items don't need per-item code.
    /// </summary>
    internal static class Events
    {
        // (type, method-name regex, left, right, seconds)
        private static readonly (Type t, string rx, float l, float r, float s)[] Rules =
        {
            (typeof(MatchesItem),  "^(Ignite|IgniteDelayed|IgniteAfterDelay)$", 0.15f, 0.8f, 0.6f),
            (typeof(MatchesItem),  "^(PutOut|PutoutMatch)$",                    0.2f, 0.1f, 0.08f),
            (typeof(TorchItem),    "^(Ignite|IgniteDelayed|IgniteAfterDelay|IgniteFromSource)$", 0.2f, 0.7f, 0.45f),
            (typeof(TorchItem),    "^(Extinguish|ExtinguishDelayed)$",          0.3f, 0.2f, 0.12f),
            (typeof(FlareItem),    "^(Ignite|IgniteDelayed|IgniteAfterDelay)$", 0.3f, 0.9f, 0.5f),
            (typeof(FlareItem),    "^(BurnOut|ForceExtinguish)$",               0.3f, 0.2f, 0.12f),
            (typeof(FlashlightItem),"^(TurnOn|TurnOff|Toggle)$",                0.1f, 0.35f, 0.05f),
            (typeof(Il2CppTLD.Gear.KeroseneLampItem), "^(TurnOn|TurnOff|Toggle)$", 0.25f, 0.4f, 0.08f),
            (typeof(GunItem),      "^(PressReloadAmmo|OnReloadComplete)$",      0.4f, 0.5f, 0.08f),
            (typeof(GunItem),      "^PlayDryFireAudio$",                        0.1f, 0.5f, 0.05f),
            (typeof(FallDamage),   "^(ApplyFallDamage|ApplyFallImpact)$", 0.9f, 1f, 0.5f),
            (typeof(BowItem),      "^(NockArrow|OnReloadComplete)$",            0.2f, 0.3f, 0.06f),
            (typeof(Condition),    "^(ShowPainEffect|ApplyLowHealthStagger|BrokenRibStart)$", 0.9f, 0.7f, 0.45f),
            (typeof(PlayerManager),"^(ShowPainEffect|ApplyLowHealthStagger|BrokenRibStart)$", 0.9f, 0.7f, 0.45f),
        };

        public static void Install(HarmonyLib.Harmony h, MelonLogger.Instance log)
        {
            var post = new HarmonyMethod(typeof(Events).GetMethod(nameof(Cue), BindingFlags.Static | BindingFlags.NonPublic));
            int n = 0;
            for (int i = 0; i < Rules.Length; i++)
            {
                var rule = Rules[i];
                var rx = new System.Text.RegularExpressions.Regex(rule.rx);
                foreach (var m in rule.t.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
                                        .Where(m => rx.IsMatch(m.Name)))
                {
                    try { h.Patch(m, postfix: post); Map[m] = i; n++; }
                    catch (Exception e) { log.Msg("patch skip " + rule.t.Name + "." + m.Name + ": " + e.Message); }
                }
            }
            log.Msg("Event cues installed: " + n);
        }

        private static readonly System.Collections.Generic.Dictionary<MethodBase, int> Map = new();

        private static void Cue(MethodBase __originalMethod)
        {
            if (Core.Instance == null || !Map.TryGetValue(__originalMethod, out int i)) return;
            var r = Rules[i];
            Core.Instance.Pulse(r.l, r.r, r.s);
            if (r.t == typeof(MatchesItem) && r.rx.StartsWith("^(Ignite") || r.t == typeof(TorchItem) && r.rx.StartsWith("^(Ignite") || r.t == typeof(FlareItem) && r.rx.StartsWith("^(Ignite"))
                Core.Instance.TriggerBurst(r.s);
        }
    }
}

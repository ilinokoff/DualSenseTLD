using System;
using System.Linq;
using System.Reflection;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace DualSenseTLD
{
    // Test helper: F8 gives guns + ammo for trying the triggers.
    internal static class Spawn
    {
        static readonly string[] Items = {
            "GEAR_Bow", "GEAR_Rifle", "GEAR_Revolver", "GEAR_FlareGun",
            "GEAR_ArrowHardened", "GEAR_Arrow", "GEAR_ArrowFlint",
            "GEAR_RifleAmmoBox", "GEAR_RifleAmmoSingle", "GEAR_RevolverAmmoBox", "GEAR_RevolverAmmoSingle",
            "GEAR_FlareGunAmmoSingle"
        };

        public static void Give(MelonLogger.Instance log)
        {
            var pm = GameManager.GetPlayerManagerComponent();
            if (pm == null) { log.Msg("Spawn: no PlayerManager yet"); return; }
            var methods = typeof(PlayerManager).GetMethods().Where(m => m.Name == "InstantiateItemInPlayerInventory").ToArray();
            foreach (var m in methods)
                log.Msg("Spawn sig: " + string.Join(", ", m.GetParameters().Select(p => p.ParameterType.Name + " " + p.Name)));
            var method = methods.FirstOrDefault(m => m.GetParameters().Length > 0 && m.GetParameters()[0].ParameterType == typeof(string));
            if (method == null) { log.Msg("Spawn: no string overload"); return; }
            foreach (var name in Items)
            {
                try
                {
                    var ps = method.GetParameters();
                    var args = new object[ps.Length];
                    args[0] = name;
                    for (int i = 1; i < ps.Length; i++)
                    {
                        var t = ps[i].ParameterType;
                        args[i] = t == typeof(int) ? (object)(name.Contains("Ammo") || name.Contains("Arrow") ? 5 : 1)
                                : t == typeof(float) ? (object)1f
                                : t.IsValueType ? Activator.CreateInstance(t) : null;
                    }
                    method.Invoke(pm, args);
                    log.Msg("Spawn ok: " + name);
                }
                catch (Exception e) { log.Msg("Spawn fail " + name + ": " + (e.InnerException ?? e).Message); }
            }
        }
    }
}

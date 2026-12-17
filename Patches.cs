using System;
using HarmonyLib;
using UnityEngine;

namespace CustomizeDoorSpeed
{
    public static class Patches
    {
        [HarmonyPatch(typeof(Door), "OnSpawn")]
        public static class Door_OnSpawn_Patch
        {
            public static void Postfix(Door __instance)
            {
                if (__instance == null)
                    return;

                try
                {
                    KPrefabID kpid = __instance.GetComponent<KPrefabID>();
                    if (kpid == null)
                        return;

                    string prefabId = kpid.PrefabTag.Name;
                    if (!ConfigManager.TryGetDoorConfig(prefabId, out var entry))
                        return;

                    // 速度值 >= 0 时做安全下限保护（>= 0.01），避免设为 0 导致门永久卡死；负数表示保持原版
                    if (entry.UnpoweredSpeed >= 0f)
                    {
                        __instance.unpoweredAnimSpeed = Mathf.Max(ConfigManager.MinAnimSpeed, entry.UnpoweredSpeed);
                    }

                    if (entry.PoweredSpeed >= 0f)
                    {
                        __instance.poweredAnimSpeed = Mathf.Max(ConfigManager.MinAnimSpeed, entry.PoweredSpeed);
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[CustomizeDoorSpeed] 修改门速度时发生异常: {ex}");
                }
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using Newtonsoft.Json;
using UnityEngine;

namespace CustomizeDoorSpeed
{
    public class DoorSpeedEntry
    {
        /// <summary>
        /// 门的中英文备注与原版参考值（仅供阅读，不影响游戏逻辑）
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 是否启用该门的自定义速度（false 表示保持原版速度）
        /// </summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// 未通电时的开关动画速度（必须 > 0；设为负数表示保持原版值）
        /// </summary>
        public float UnpoweredSpeed { get; set; } = -1f;

        /// <summary>
        /// 通电时的开关动画速度（无需通电的门设为与 UnpoweredSpeed 一致即可；设为负数表示保持原版值）
        /// </summary>
        public float PoweredSpeed { get; set; } = -1f;
    }

    public class ModConfig
    {
        public string Description { get; set; } =
            "Customize Door Speed 配置：按门的 PrefabID 精确匹配，仅修改下方列出且 Enabled 为 true 的门（不会误伤遗迹门与火箭舱门）。速度值越大开关门越快，最小下限 0.01，设为负数表示保持原版。";

        public Dictionary<string, DoorSpeedEntry> Doors { get; set; } = new Dictionary<string, DoorSpeedEntry>();

        public static ModConfig CreateDefault()
        {
            return new ModConfig
            {
                Doors = new Dictionary<string, DoorSpeedEntry>
                {
                    ["Door"] = new DoorSpeedEntry
                    {
                        Name = "气动门 (Pneumatic Door, 原版未通电/通电: 1.0 / 1.0)",
                        Enabled = true,
                        UnpoweredSpeed = 1.0f,
                        PoweredSpeed = 1.0f
                    },
                    ["ManualPressureDoor"] = new DoorSpeedEntry
                    {
                        Name = "手动气闸 (Manual Airlock, 原版未通电/通电: 1.0 / 1.0)",
                        Enabled = true,
                        UnpoweredSpeed = 1.0f,
                        PoweredSpeed = 1.0f
                    },
                    ["PressureDoor"] = new DoorSpeedEntry
                    {
                        Name = "机械气闸 (Mechanized Airlock, 原版未通电/通电: 0.65 / 5.0)",
                        Enabled = true,
                        UnpoweredSpeed = 0.65f,
                        PoweredSpeed = 5.0f
                    },
                    ["BunkerDoor"] = new DoorSpeedEntry
                    {
                        Name = "地堡门 (Bunker Door, 原版未通电/通电: 0.01 / 0.1)",
                        Enabled = true,
                        UnpoweredSpeed = 0.01f,
                        PoweredSpeed = 0.1f
                    },
                    ["InsulatedDoor"] = new DoorSpeedEntry
                    {
                        Name = "隔热门 (Insulated Door, 原版未通电/通电: 1.0 / 1.0)",
                        Enabled = true,
                        UnpoweredSpeed = 1.0f,
                        PoweredSpeed = 1.0f
                    },
                    ["WoodenDoor"] = new DoorSpeedEntry
                    {
                        Name = "木门/柳条门 (Wood Door, 原版未通电/通电: 1.0 / 1.0)",
                        Enabled = true,
                        UnpoweredSpeed = 1.0f,
                        PoweredSpeed = 1.0f
                    }
                }
            };
        }
    }

    public static class ConfigManager
    {
        public const float MinAnimSpeed = 0.01f;

        public static ModConfig Config { get; private set; } = ModConfig.CreateDefault();

        private static Dictionary<string, DoorSpeedEntry> _lookup =
            new Dictionary<string, DoorSpeedEntry>(StringComparer.OrdinalIgnoreCase);

        public static void LoadConfig()
        {
            try
            {
                string dllPath = Assembly.GetExecutingAssembly().Location;
                string modFolder = Path.GetDirectoryName(dllPath);
                string configPath = Path.Combine(modFolder, "config.json");

                if (File.Exists(configPath))
                {
                    string json = File.ReadAllText(configPath, Encoding.UTF8);
                    ModConfig loaded = JsonConvert.DeserializeObject<ModConfig>(json);

                    if (loaded != null && loaded.Doors != null && loaded.Doors.Count > 0)
                    {
                        Config = loaded;
                        Debug.Log($"[CustomizeDoorSpeed] 成功加载配置文件，共 {Config.Doors.Count} 种门配置。");
                    }
                    else
                    {
                        Debug.LogWarning("[CustomizeDoorSpeed] 配置文件为空或格式无效，使用内置原版默认配置。");
                        Config = ModConfig.CreateDefault();
                    }
                }
                else
                {
                    Config = ModConfig.CreateDefault();
                    SaveDefaultConfig(configPath);
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[CustomizeDoorSpeed] 读取配置文件失败: {ex.Message}，使用内置原版默认配置。");
                Config = ModConfig.CreateDefault();
            }

            RebuildLookup();
        }

        private static void SaveDefaultConfig(string configPath)
        {
            try
            {
                string json = JsonConvert.SerializeObject(Config, Formatting.Indented);
                File.WriteAllText(configPath, json, new UTF8Encoding(false));
                Debug.Log($"[CustomizeDoorSpeed] 已自动生成默认配置文件: {configPath}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[CustomizeDoorSpeed] 生成默认配置文件失败: {ex.Message}");
            }
        }

        private static void RebuildLookup()
        {
            _lookup = new Dictionary<string, DoorSpeedEntry>(StringComparer.OrdinalIgnoreCase);
            if (Config?.Doors == null)
                return;

            foreach (var kv in Config.Doors)
            {
                if (!string.IsNullOrEmpty(kv.Key) && kv.Value != null)
                {
                    _lookup[kv.Key] = kv.Value;
                }
            }
        }

        public static bool TryGetDoorConfig(string prefabId, out DoorSpeedEntry entry)
        {
            entry = null;
            if (string.IsNullOrEmpty(prefabId) || _lookup == null)
                return false;

            if (_lookup.TryGetValue(prefabId, out var found) && found != null && found.Enabled)
            {
                entry = found;
                return true;
            }

            return false;
        }
    }
}

using System.Reflection;
using HarmonyLib;
using KMod;
using UnityEngine;

namespace CustomizeDoorSpeed
{
    public class Loader : UserMod2
    {
        public override void OnLoad(Harmony harmony)
        {
            base.OnLoad(harmony);

            Debug.Log("[CustomizeDoorSpeed] === Mod Loading Started ===");

            ConfigManager.LoadConfig();
            harmony.PatchAll(Assembly.GetExecutingAssembly());

            Debug.Log("[CustomizeDoorSpeed] === Patches Applied Successfully ===");
        }
    }
}

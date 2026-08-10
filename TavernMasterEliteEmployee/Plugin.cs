using System;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace TavernMasterEliteEmployee
{
    [BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        private void Awake()
        {
            EliteStaffPatches.Logger = Logger;
            try
            {
                var harmony = new Harmony(PluginInfo.PLUGIN_GUID);
                harmony.PatchAll();
                Logger.LogInfo($"{PluginInfo.PLUGIN_NAME} v{PluginInfo.PLUGIN_VERSION} loaded. All hired staff will be Elite (gold, max stats, level unchanged).");
                foreach (var method in harmony.GetPatchedMethods())
                {
                    Logger.LogInfo($"Patched method: {method.DeclaringType?.FullName}.{method.Name}");
                }
                if (!harmony.GetPatchedMethods().GetEnumerator().MoveNext())
                {
                    Logger.LogWarning("No methods were patched by PatchAll - falling back to manual patching.");
                    ManualPatch(harmony);
                }
            }
            catch (Exception e)
            {
                Logger.LogError($"PatchAll failed: {e}");
            }
        }

        private void ManualPatch(Harmony harmony)
        {
            PatchMethod(harmony, "GenerateNewWaitress");
            PatchMethod(harmony, "GenerateNewBartender");
            PatchMethod(harmony, "GenerateNewChef");
            PatchMethod(harmony, "GenerateNewScientist");
            PatchMethod(harmony, "GenerateNewBreweryWorker");
        }

        private void PatchMethod(Harmony harmony, string methodName)
        {
            try
            {
                var target = AccessTools.Method(typeof(StaffUtil), methodName);
                if (target == null)
                {
                    Logger.LogError($"Target method not found: StaffUtil.{methodName}");
                    return;
                }
                var postfix = new HarmonyMethod(typeof(EliteStaffPatches), methodName + "_Postfix");
                harmony.Patch(target, postfix: postfix);
                Logger.LogInfo($"Manually patched: StaffUtil.{methodName} -> {postfix.method.Name}");
            }
            catch (Exception e)
            {
                Logger.LogError($"Manual patch failed for StaffUtil.{methodName}: {e}");
            }
        }
    }

    public static class PluginInfo
    {
        public const string PLUGIN_GUID = "elite.employee";
        public const string PLUGIN_NAME = "Elite Employee";
        public const string PLUGIN_VERSION = "1.1.0";
    }
}

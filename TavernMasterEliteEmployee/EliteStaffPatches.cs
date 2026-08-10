using BepInEx.Logging;
using HarmonyLib;

namespace TavernMasterEliteEmployee
{
    public static class EliteStaffPatches
    {
        internal static ManualLogSource Logger;

        public static void GenerateNewWaitress_Postfix(ref TavernData.StaffInfo __result)
        {
            MakeElite(__result, TavernData.TraitEnum.CleaningMood);
        }

        public static void GenerateNewBartender_Postfix(ref TavernData.StaffInfo __result)
        {
            MakeElite(__result, TavernData.TraitEnum.LowerMoodDrop);
        }

        public static void GenerateNewChef_Postfix(ref TavernData.StaffInfo __result)
        {
            MakeElite(__result, TavernData.TraitEnum.NoSpeedLossWhenCarry);
        }

        public static void GenerateNewScientist_Postfix(ref TavernData.StaffInfo __result)
        {
            MakeElite(__result, TavernData.TraitEnum.DoubleExperience);
        }

        public static void GenerateNewBreweryWorker_Postfix(ref TavernData.StaffInfo __result)
        {
            MakeElite(__result, TavernData.TraitEnum.NoSpeedLossWhenCarry);
        }

        private static void MakeElite(TavernData.StaffInfo staff, TavernData.TraitEnum bonusTrait)
        {
            Logger?.LogInfo($"MakeElite called for {staff?.Type} (Level={staff?.Level}, IsGold={staff?.IsGold})");
            if (staff == null)
            {
                return;
            }
            staff.IsGold = true;
            if (staff.Stats != null)
            {
                for (int i = 0; i < staff.Stats.Count; i++)
                {
                    staff.Stats[i].Points = staff.Stats[i].MaxPoints;
                }
            }
            if (bonusTrait != TavernData.TraitEnum.None && staff.Traits != null && !staff.Traits.Contains(bonusTrait))
            {
                staff.Traits.Add(bonusTrait);
            }
        }
    }
}

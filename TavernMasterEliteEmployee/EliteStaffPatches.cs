using BepInEx.Logging;
using HarmonyLib;

namespace TavernMasterEliteEmployee
{
    public static class EliteStaffPatches
    {
        internal static ManualLogSource Logger;

        private const int EliteLevel = 9;
        private const int SalaryPerLevel = 7;

        public static void GenerateNewWaitress_Postfix(ref TavernData.StaffInfo __result)
        {
            MakeElite(__result, TavernData.TraitEnum.CleaningMood, StaffSettings.I.WaitressTemplate.Salary);
        }

        public static void GenerateNewBartender_Postfix(ref TavernData.StaffInfo __result)
        {
            MakeElite(__result, TavernData.TraitEnum.LowerMoodDrop, StaffSettings.I.BartenderTemplate.Salary);
        }

        public static void GenerateNewChef_Postfix(ref TavernData.StaffInfo __result)
        {
            MakeElite(__result, TavernData.TraitEnum.NoSpeedLossWhenCarry, StaffSettings.I.ChefTemplate.Salary);
        }

        public static void GenerateNewScientist_Postfix(ref TavernData.StaffInfo __result)
        {
            MakeElite(__result, TavernData.TraitEnum.DoubleExperience, StaffSettings.I.ScientistTemplate.Salary);
        }

        public static void GenerateNewBreweryWorker_Postfix(ref TavernData.StaffInfo __result)
        {
            MakeElite(__result, TavernData.TraitEnum.NoSpeedLossWhenCarry, StaffSettings.I.ScientistTemplate.Salary);
        }

        private static void MakeElite(TavernData.StaffInfo staff, TavernData.TraitEnum bonusTrait, int baseSalary)
        {
            Logger?.LogInfo($"MakeElite called for {staff?.Type} (Level={staff?.Level}, IsGold={staff?.IsGold})");
            if (staff == null)
            {
                return;
            }
            staff.IsGold = true;
            staff.Level = EliteLevel;
            staff.Xp = 0;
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
            staff.Salary = baseSalary + EliteLevel * SalaryPerLevel;
            staff.SalaryAtStartOfDay = staff.Salary;
        }
    }
}

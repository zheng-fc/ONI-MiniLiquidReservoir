using System.Collections.Generic;
using System.IO;
using HarmonyLib;
using KMod;
using TUNING;

namespace MiniLiquidReservoir
{
    public sealed class Mod : UserMod2
    {
        internal static string ModDir { get; private set; }

        public override void OnLoad(Harmony harmony)
        {
            base.OnLoad(harmony);
            ModDir = !string.IsNullOrEmpty(path)
                ? path
                : Path.GetDirectoryName(typeof(Mod).Assembly.Location);
            STRINGS.RegisterAndLoadTranslations(ModDir);
        }
    }

    [HarmonyPatch(typeof(Localization), nameof(Localization.Initialize))]
    internal static class Patch_Localization_Initialize
    {
        private static void Postfix()
        {
            STRINGS.RegisterAndLoadTranslations(Mod.ModDir);
        }
    }

    /// <summary>
    /// 将小型储液库注册到「基地」建造菜单（紧随原版储液库之后）。
    /// </summary>
    [HarmonyPatch(typeof(GeneratedBuildings), nameof(GeneratedBuildings.LoadGeneratedBuildings))]
    internal static class Patch_GeneratedBuildings_LoadGeneratedBuildings
    {
        private static void Prefix()
        {
            STRINGS.RegisterAndLoadTranslations(Mod.ModDir);

            string subcat = FindSubcategory("Base", LiquidReservoirConfig.ID, "storage");
            ModUtil.AddBuildingToPlanScreen(
                "Base",
                MiniLiquidReservoirConfig.ID,
                subcat,
                LiquidReservoirConfig.ID,
                ModUtil.BuildingOrdering.After);
        }

        private static string FindSubcategory(HashedString category, string referenceBuildingId, string fallback)
        {
            foreach (PlanScreen.PlanInfo info in BUILDINGS.PLANORDER)
            {
                if (info.category == category && info.buildingAndSubcategoryData != null)
                {
                    foreach (KeyValuePair<string, string> entry in info.buildingAndSubcategoryData)
                    {
                        if (entry.Key == referenceBuildingId && !string.IsNullOrEmpty(entry.Value))
                        {
                            return entry.Value;
                        }
                    }
                }
            }
            return fallback;
        }
    }

    /// <summary>
    /// 将小型储液库加入「改良水管」（ImprovedLiquidPiping，与原版储液库同级）科技节点。
    /// </summary>
    [HarmonyPatch(typeof(Db), nameof(Db.Initialize))]
    internal static class Patch_Db_Initialize
    {
        private static void Postfix()
        {
            Tech tech = Db.Get().Techs.TryGet("ImprovedLiquidPiping");
            if (tech != null && tech.unlockedItemIDs != null && !tech.unlockedItemIDs.Contains(MiniLiquidReservoirConfig.ID))
            {
                tech.unlockedItemIDs.Add(MiniLiquidReservoirConfig.ID);
            }
        }
    }
}

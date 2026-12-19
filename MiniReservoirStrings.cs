using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace MiniLiquidReservoir
{
    public static class STRINGS
    {
        public static class BUILDINGS
        {
            public static class PREFABS
            {
                public static class MINILIQUIDRESERVOIR
                {
                    public static LocString NAME = "<link=\"MINILIQUIDRESERVOIR\">Mini Liquid Reservoir</link>";
                    public static LocString DESC = "A compact 1x2 vertical liquid tank, ideal for tight modular rooms, rocket exterior plumbing, or compact thermal exchange loops as a buffer reservoir.";
                    public static LocString EFFECT = "Stores up to 1,250 kg (1/4 of a standard Liquid Reservoir) of piped <link=\"ELEMENTS_LIQUID\">Liquid</link> resources in a 1x2 footprint, equipped with a smart automation threshold output port.";
                }
            }
        }

        private static bool keysRegistered;
        private static string cachedModDir;

        public static void RegisterAndLoadTranslations(string modDir)
        {
            if (!string.IsNullOrEmpty(modDir))
            {
                cachedModDir = modDir;
            }

            if (!keysRegistered)
            {
                Localization.RegisterForTranslation(typeof(STRINGS));
                RewriteStrings(typeof(STRINGS));
                SyncGlobalBuildingStrings();
                keysRegistered = true;
            }

            string effectiveModDir = !string.IsNullOrEmpty(modDir) ? modDir : cachedModDir;
            if (string.IsNullOrEmpty(effectiveModDir))
            {
                return;
            }

            Localization.Locale locale = Localization.GetLocale();
            if (locale == null)
            {
                return;
            }

            string translationsDir = Path.Combine(effectiveModDir, "translations");
            string poPath = null;

            if (!string.IsNullOrEmpty(locale.Code))
            {
                string exactPath = Path.Combine(translationsDir, locale.Code + ".po");
                if (File.Exists(exactPath))
                {
                    poPath = exactPath;
                }
            }

            if (poPath == null &&
                (locale.Lang == Localization.Language.Chinese ||
                 (!string.IsNullOrEmpty(locale.Code) && locale.Code.StartsWith("zh", StringComparison.OrdinalIgnoreCase))))
            {
                string zhPath = Path.Combine(translationsDir, "zh.po");
                if (File.Exists(zhPath))
                {
                    poPath = zhPath;
                }
            }

            if (poPath != null)
            {
                Dictionary<string, string> loadedStrings = Localization.LoadStringsFile(poPath, false);
                if (loadedStrings != null && loadedStrings.Count > 0)
                {
                    Localization.OverloadStrings(loadedStrings);
                    RewriteStrings(typeof(STRINGS));
                    SyncGlobalBuildingStrings();
                    Debug.Log($"[MiniLiquidReservoir] Loaded {loadedStrings.Count} translations from {poPath}");
                    return;
                }
            }

            RewriteStrings(typeof(STRINGS));
            SyncGlobalBuildingStrings();
        }

        private static void RewriteStrings(Type type)
        {
            FieldInfo[] fields = type.GetFields(BindingFlags.Public | BindingFlags.Static);
            for (int i = 0; i < fields.Length; i++)
            {
                FieldInfo field = fields[i];
                if (field.FieldType == typeof(LocString) &&
                    field.GetValue(null) is LocString loc &&
                    loc.key.IsValid())
                {
                    Strings.Add(loc.key.String, loc.text);
                }
            }

            Type[] nestedTypes = type.GetNestedTypes(BindingFlags.Public);
            for (int i = 0; i < nestedTypes.Length; i++)
            {
                RewriteStrings(nestedTypes[i]);
            }
        }

        private static void SyncGlobalBuildingStrings()
        {
            Strings.Add("STRINGS.BUILDINGS.PREFABS.MINILIQUIDRESERVOIR.NAME", BUILDINGS.PREFABS.MINILIQUIDRESERVOIR.NAME.text);
            Strings.Add("STRINGS.BUILDINGS.PREFABS.MINILIQUIDRESERVOIR.DESC", BUILDINGS.PREFABS.MINILIQUIDRESERVOIR.DESC.text);
            Strings.Add("STRINGS.BUILDINGS.PREFABS.MINILIQUIDRESERVOIR.EFFECT", BUILDINGS.PREFABS.MINILIQUIDRESERVOIR.EFFECT.text);
        }
    }
}

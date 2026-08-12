using System;
using System.Globalization;
using System.Reflection;
using System.Resources;

namespace OBSStudioControl.Localization
{
    public static class LocalizationManager
    {
        private static readonly ResourceManager englishResources =
            new ResourceManager(
                "OBSStudioControl.Localization.Resources.Strings_enUS",
                Assembly.GetExecutingAssembly()
            );

        private static readonly ResourceManager portugueseResources =
            new ResourceManager(
                "OBSStudioControl.Localization.Resources.Strings_ptBR",
                Assembly.GetExecutingAssembly()
            );

        private static readonly ResourceManager spanishResources =
            new ResourceManager(
                "OBSStudioControl.Localization.Resources.Strings_esES",
                Assembly.GetExecutingAssembly()
            );


        private static string currentLanguage =
            "en-US";


        public static event EventHandler LanguageChanged;


        public static string CurrentLanguage
        {
            get
            {
                return currentLanguage;
            }
        }


        // =========================================================
        // LANGUAGE
        // =========================================================

        public static void SetLanguage(
            string language)
        {
            currentLanguage =
                ResolveLanguage(
                    language
                );

            LanguageChanged?.Invoke(
                null,
                EventArgs.Empty
            );
        }


        private static string ResolveLanguage(
            string language)
        {
            if (string.IsNullOrWhiteSpace(language) ||
                string.Equals(
                    language,
                    "System",
                    StringComparison.OrdinalIgnoreCase))
            {
                return "en-US";
            }


            if (string.Equals(
                language,
                "pt-BR",
                StringComparison.OrdinalIgnoreCase))
            {
                return "pt-BR";
            }


            if (string.Equals(
                language,
                "es-ES",
                StringComparison.OrdinalIgnoreCase))
            {
                return "es-ES";
            }


            if (string.Equals(
                language,
                "en-US",
                StringComparison.OrdinalIgnoreCase))
            {
                return "en-US";
            }


            return "en-US";
        }

        // =========================================================
        // RESOURCE ACCESS
        // =========================================================

        public static string Get(
            string key)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return "";
            }


            string value =
                null;


            if (currentLanguage == "pt-BR")
            {
                value =
                    portugueseResources.GetString(
                        key
                    );
            }


            if (currentLanguage == "es-ES")
            {
                value =
                    spanishResources.GetString(
                        key
                    );
            }


            // English é sempre o fallback.

            if (string.IsNullOrWhiteSpace(
                value))
            {
                value =
                    englishResources.GetString(
                        key
                    );
            }


            return value ?? key;
        }


        public static string Get(
            string key,
            params object[] args)
        {
            string text =
                Get(key);

            try
            {
                CultureInfo culture;

                if (currentLanguage == "pt-BR")
                {
                    culture =
                        new CultureInfo("pt-BR");
                }
                else if (currentLanguage == "es-ES")
                {
                    culture =
                        new CultureInfo("es-ES");
                }
                else
                {
                    culture =
                        new CultureInfo("en-US");
                }


                return string.Format(
                    culture,
                    text,
                    args
                );
            }
            catch
            {
                return text;
            }
        }
    }
}

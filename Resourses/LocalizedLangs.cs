using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using WPFLocalizeExtension.Engine;

namespace Travel_Company.Dictionaries
{
    class LocalizedLangs
    {

        private LocalizedLangs()
        {

        }

        public static LocalizedLangs Instance { get; } = new LocalizedLangs();

        public void SetCulture(string langCode)
        {
            Properties.Settings.Default.languageCode = langCode;
            Properties.Settings.Default.Save();
            LocalizeDictionary.Instance.Culture = new CultureInfo(langCode);
        }

        public string this[string key]
        {
            get
            {
                return LocalizeDictionary.
                    Instance.GetLocalizedObject("Travel_Company", "Langs", key,
                    LocalizeDictionary.Instance.Culture) as string;
            }
        }

    }
}

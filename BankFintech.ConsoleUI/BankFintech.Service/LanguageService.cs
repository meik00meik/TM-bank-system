using System;
using BankFintech.Data;

namespace BankFintech.Service
{
    public class LanguageService
    {
        private Language _currentLanguage = Language.English;

        public event Action? OnLanguageChanged;

        public Language CurrentLanguage
        {
            get => _currentLanguage;
            private set
            {
                if (_currentLanguage != value)
                {
                    _currentLanguage = value;
                    SaveLanguageToSettings();
                    OnLanguageChanged?.Invoke();
                }
            }
        }

        public LanguageService()
        {
            LoadLanguageFromSettings();
        }
        public void ChangeLanguage(Language newLanguage)
        {
            CurrentLanguage = newLanguage;
        }

        public string GetText(string key, Language? userLanguage = null)
        {
            var lang = userLanguage ?? CurrentLanguage;
            return LanguageResources.Get(key, lang);
        }

        public (Language Language, string DisplayName)[] GetAvailableLanguages() =>
            new[]
            {
                (Language.English,  "English"),
                (Language.Russian,  "Русский"),
                (Language.Georgian, "ქართული")
            };


        private void LoadLanguageFromSettings()
        {
            var settings = JsonDataContext.Instance.Settings;
            if (settings != null)
            {
                _currentLanguage = settings.DefaultLanguage;
            }
        }

        private void SaveLanguageToSettings()
        {
            var settings = JsonDataContext.Instance.Settings;
            if (settings != null)
            {
                settings.DefaultLanguage = _currentLanguage;
                JsonDataContext.Instance.CommitChanges();
            }
        }
    }
}
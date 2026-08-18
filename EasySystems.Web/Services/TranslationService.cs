using System.Globalization;
using System.Text.Json;

namespace EasySystems.Web.Services;

public class TranslationService
{
    private readonly Dictionary<string, Dictionary<string, string>> _translations
        = new();

    private readonly string[] _supportedLanguages =
    {
        "en",
        "sv",
        "ar"
    };

    public TranslationService(
        IWebHostEnvironment environment)
    {
        foreach (var language in _supportedLanguages)
        {
            var filePath =
                Path.Combine(
                    environment.ContentRootPath,
                    "Translations",
                    $"{language}.json");

            if (!File.Exists(filePath))
            {
                _translations[language] =
                    new Dictionary<string, string>();

                continue;
            }

            var json =
                File.ReadAllText(filePath);

            var values =
                JsonSerializer.Deserialize<
                    Dictionary<string, string>>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

            _translations[language] =
                values ??
                new Dictionary<string, string>();
        }
    }


    public string CurrentLanguage
    {
        get
        {
            var language =
                CultureInfo
                    .CurrentUICulture
                    .TwoLetterISOLanguageName
                    .ToLowerInvariant();

            return _supportedLanguages.Contains(language)
                ? language
                : "en";
        }
    }


    public bool IsArabic =>
        CurrentLanguage == "ar";


    public string this[string key] =>
        Get(key);


    public string Get(string key)
    {
        var language =
            CurrentLanguage;

        if (_translations.TryGetValue(
                language,
                out var currentLanguage) &&
            currentLanguage.TryGetValue(
                key,
                out var translatedValue) &&
            !string.IsNullOrWhiteSpace(translatedValue))
        {
            return translatedValue;
        }


        if (_translations.TryGetValue(
                "en",
                out var english) &&
            english.TryGetValue(
                key,
                out var englishValue) &&
            !string.IsNullOrWhiteSpace(englishValue))
        {
            return englishValue;
        }


        return key;
    }
}
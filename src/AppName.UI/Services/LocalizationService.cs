using AppName.Application.Abstractions;
using System.Globalization;

namespace AppName.UI.Services;

public class LocalizationService(ISecureStorageService secureStorage)
{
    private const string LocaleKey = "app_locale";
    public static readonly string[] SupportedCultures = ["en", "ro"];
    public static readonly string DefaultCulture = "en";

    public event Action? CultureChanged;

    public string CurrentCulture => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

    public async Task InitializeAsync()
    {
        var saved = await secureStorage.GetAsync(LocaleKey);
        var culture = SupportedCultures.Contains(saved) ? saved! : DefaultCulture;

        ApplyCulture(culture);
    }

    public async Task SetCultureAsync(string culture)
    {
        if (!SupportedCultures.Contains(culture))
        {
            return;
        }

        await secureStorage.SetAsync(LocaleKey, culture);
        ApplyCulture(culture);
        CultureChanged?.Invoke();
    }

    private static void ApplyCulture(string culture)
    {
        var cultureInfo = new CultureInfo(culture);
        CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
        CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;
    }
}

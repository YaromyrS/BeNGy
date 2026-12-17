using AppKit;
using BeNGy.Models;
using BeNGy.Services.Interfaces;
using Foundation;

namespace BeNGy.Mac.Services;

/// <summary>
/// Light, dark or the system's choice, through the app's appearance. Saved
/// under the same key and values as on Windows.
/// </summary>
internal sealed class MacThemeService : IThemeService
{
    private readonly IPreferencesService _preferences;

    public MacThemeService(IPreferencesService preferences)
    {
        _preferences = preferences;
        CurrentTheme = Enum.TryParse<BeNGyTheme>(
            preferences.Get(PreferenceKeys.Theme, PreferenceKeys.ThemeDefault), ignoreCase: true, out var saved)
            ? saved
            : BeNGyTheme.System;
        Apply();
    }

    public BeNGyTheme CurrentTheme { get; private set; }

    public BeNGyTheme EffectiveTheme => CurrentTheme == BeNGyTheme.System ? GetSystemTheme() : CurrentTheme;

    public event EventHandler<BeNGyTheme>? ThemeChanged;

    public void SetTheme(BeNGyTheme theme)
    {
        CurrentTheme = theme;
        _preferences.Set(PreferenceKeys.Theme, theme.ToString().ToLowerInvariant());
        Apply();
        ThemeChanged?.Invoke(this, theme);
    }

    // The system's choice, whatever the app has forced.
    public BeNGyTheme GetSystemTheme() =>
        NSUserDefaults.StandardUserDefaults.StringForKey("AppleInterfaceStyle") == "Dark"
            ? BeNGyTheme.Dark
            : BeNGyTheme.Light;

    private void Apply() => NSApplication.SharedApplication.Appearance = CurrentTheme switch
    {
        BeNGyTheme.Light => NSAppearance.GetAppearance(NSAppearance.NameAqua),
        BeNGyTheme.Dark => NSAppearance.GetAppearance(NSAppearance.NameDarkAqua),
        _ => null,
    };
}

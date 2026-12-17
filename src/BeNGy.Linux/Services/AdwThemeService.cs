using BeNGy.Models;
using BeNGy.Services.Interfaces;

namespace BeNGy.Linux.Services;

/// <summary>
/// Light, dark or the desktop's choice, through libadwaita's style manager.
/// Saved under the same key and values as on Windows.
/// </summary>
internal sealed class AdwThemeService : IThemeService
{
    private readonly IPreferencesService _preferences;

    public AdwThemeService(IPreferencesService preferences)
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

    public BeNGyTheme GetSystemTheme()
    {
        var manager = Adw.StyleManager.GetDefault();
        // With the desktop's scheme in force, "dark" is the desktop's answer.
        return manager.GetColorScheme() == Adw.ColorScheme.Default && manager.GetDark()
            ? BeNGyTheme.Dark
            : BeNGyTheme.Light;
    }

    private void Apply() => Adw.StyleManager.GetDefault().SetColorScheme(CurrentTheme switch
    {
        BeNGyTheme.Light => Adw.ColorScheme.ForceLight,
        BeNGyTheme.Dark => Adw.ColorScheme.ForceDark,
        _ => Adw.ColorScheme.Default,
    });
}

using BeNGy.Models;
using BeNGy.Services.Interfaces;

namespace BeNGy.Helpers;

/// <summary>
/// Whether a launch starts in the tray or opens the palette.
/// </summary>
public static class LaunchPolicy
{
    /// <param name="autoStart">
    /// Started by Windows at sign-in: the Run key's "--minimized", or the Store
    /// build's StartupTask. Always the tray.
    /// </param>
    /// <returns>True to start hidden in the tray.</returns>
    public static bool StartsHidden(bool autoStart, IPreferencesService preferences)
    {
        if (autoStart)
            return true;

        // The first launch after installing opens the palette even with "Start
        // minimized to tray" on: otherwise the Store's Launch button showed
        // nothing but a tray icon. Recorded on first use, so every later launch
        // follows the setting.
        if (!preferences.Get(PreferenceKeys.FirstLaunchDone, false))
        {
            preferences.Set(PreferenceKeys.FirstLaunchDone, true);
            return false;
        }

        return preferences.Get(PreferenceKeys.StartMinimized, PreferenceKeys.StartMinimizedDefault);
    }
}

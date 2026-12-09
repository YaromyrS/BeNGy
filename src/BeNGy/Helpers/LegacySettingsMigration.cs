namespace BeNGy.Helpers;

/// <summary>
/// Carries the settings of BeNGy 1.1.1 and earlier over to where later versions
/// keep them.
/// </summary>
/// <remarks>
/// The unpackaged app (installer, MSI, zip) keeps MAUI Preferences in
/// %LocalAppData%\{publisher}\{package name}\Settings\preferences.dat, and the
/// MAUI build takes both names from Package.appxmanifest. 1.1.2 gave the
/// manifest the Store's identity, which moved that file from
/// "User Name\20c5be2d-...". Without this copy, updating reset every setting.
/// The old file is copied, not moved, so going back to 1.1.1 keeps its settings.
/// </remarks>
public static class LegacySettingsMigration
{
    /// <summary>Where 1.1.1 and earlier kept the unpackaged app's preferences.</summary>
    public static string LegacyPreferencesPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "User Name", "20c5be2d-60ab-4973-a2d4-2e37a2c9d50c", "Settings", "preferences.dat");

    /// <summary>
    /// Copies <paramref name="legacyPath"/> to <paramref name="currentPath"/>
    /// unless the current file already exists (settings saved by this version
    /// win) or there is nothing to copy.
    /// </summary>
    /// <returns>True when it copied the file.</returns>
    public static bool CopyIfMissing(string legacyPath, string currentPath)
    {
        if (File.Exists(currentPath) || !File.Exists(legacyPath))
            return false;

        Directory.CreateDirectory(Path.GetDirectoryName(currentPath)!);
        File.Copy(legacyPath, currentPath, overwrite: false);
        return true;
    }
}

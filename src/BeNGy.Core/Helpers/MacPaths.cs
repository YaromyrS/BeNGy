namespace BeNGy.Helpers;

public static class MacPaths
{
    /// <summary>~/Library/Application Support/BeNGy/settings.json</summary>
    public static string SettingsFile => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        "Library", "Application Support", "BeNGy", "settings.json");
}

namespace BeNGy.Helpers;

/// <summary>
/// Where BeNGy keeps its files, following the XDG Base Directory spec.
/// </summary>
public static class XdgPaths
{
    /// <summary>$XDG_CONFIG_HOME, or ~/.config when it is unset or not absolute.</summary>
    public static string ConfigHome => ConfigHomeFrom(
        Environment.GetEnvironmentVariable("XDG_CONFIG_HOME"),
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile));

    internal static string ConfigHomeFrom(string? xdgConfigHome, string home) =>
        !string.IsNullOrEmpty(xdgConfigHome) && Path.IsPathRooted(xdgConfigHome)
            ? xdgConfigHome
            : Path.Combine(home, ".config");

    public static string SettingsFile => Path.Combine(ConfigHome, "bengy", "settings.json");

    public static string AutostartDirectory => Path.Combine(ConfigHome, "autostart");
}

using System.Text.Json;
using BeNGy.Helpers;
using BeNGy.Models;

namespace BeNGy.CommandLine;

/// <summary>
/// Reads the settings the <c>bengy</c> command needs from the file of the installed
/// app: JsonPreferencesService's on Linux and macOS, MAUI's preferences.dat on
/// Windows. Never writes. JsonDocument, not JsonPreferencesService, because the
/// command is compiled ahead of time and that one uses reflection.
/// </summary>
public static class SettingsFile
{
    /// <summary>
    /// Where the app of this system keeps its settings. The Microsoft Store version
    /// has them inside its package, out of reach.
    /// </summary>
    public static string DefaultPath =>
        OperatingSystem.IsWindows() ? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "YaromyrS", "YaromyrS.BeNGy", "Settings", "preferences.dat")
        : OperatingSystem.IsMacOS() ? MacPaths.SettingsFile
        : XdgPaths.SettingsFile;

    /// <summary>The defaults stand in for a missing file, a damaged one and any missing value.</summary>
    public static BranchSettings Read(string? path)
    {
        var defaults = BranchSettings.Default;
        if (path is null || !File.Exists(path)) return defaults;

        try
        {
            // The app may have the file open.
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var document = JsonDocument.Parse(stream);
            var values = document.RootElement;

            // MAUI groups the values by preference store; the default one has no name.
            if (values.ValueKind == JsonValueKind.Object && values.TryGetProperty("", out var defaultStore))
                values = defaultStore;
            if (values.ValueKind != JsonValueKind.Object) return defaults;

            string Get(string key, string defaultValue) =>
                values.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String
                    ? value.GetString()!
                    : defaultValue;

            return new BranchSettings(
                Get(PreferenceKeys.DefaultPrefix, defaults.Prefix),
                Get(PreferenceKeys.TitleFormat, defaults.TitleFormat),
                Get(PreferenceKeys.PrefixTicketSeparator, defaults.PrefixTicketSeparator),
                Get(PreferenceKeys.TicketTitleSeparator, defaults.TicketTitleSeparator),
                Get(PreferenceKeys.Language, defaults.Language))
            {
                Prefixes = Get(PreferenceKeys.BranchPrefixes, defaults.Prefixes),
            };
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            return defaults;
        }
    }
}

using System.Runtime.CompilerServices;
using System.Xml.Linq;
using BeNGy.CommandLine;
using BeNGy.Helpers;
using BeNGy.Models;
using BeNGy.Services;

namespace BeNGy.Tests.CommandLine;

public sealed class SettingsFileTests : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"bengy-settings-{Guid.NewGuid():N}.json");

    public void Dispose() => File.Delete(_path);

    [Fact]
    public void ReadsTheLinuxAndMacFile()
    {
        File.WriteAllText(_path, """{ "default_prefix": "task", "title_format": "snake_case", "language": "uk", "start_minimized": true }""");

        Assert.Equal(BranchSettings.Default with { Prefix = "task", TitleFormat = "snake_case", Language = "uk" },
            SettingsFile.Read(_path));
    }

    [Fact]
    public void ReadsThePrefixes()
    {
        File.WriteAllText(_path, """{ "branch_prefixes": "feature,spike" }""");

        Assert.Equal("feature,spike", SettingsFile.Read(_path).Prefixes);
        Assert.Equal("feature,bugfix,hotfix,release,task", BranchSettings.Default.Prefixes);
    }

    [Fact]
    public void ReadsTheWindowsFile()
    {
        // MAUI keeps every value as text, under the name of the preference store.
        File.WriteAllText(_path, """{"":{"default_prefix":"task","prefix_ticket_separator":"_","ticket_title_separator":"/","hotkey_key":"66"}}""");

        Assert.Equal(BranchSettings.Default with { Prefix = "task", PrefixTicketSeparator = "_", TicketTitleSeparator = "/" },
            SettingsFile.Read(_path));
    }

    [Fact]
    public void ReadsWhatTheAppWrites()
    {
        var preferences = new JsonPreferencesService(_path);
        preferences.Set(PreferenceKeys.DefaultPrefix, "hotfix");
        preferences.Set(PreferenceKeys.TitleFormat, "PascalCase");
        preferences.Set(PreferenceKeys.StartMinimized, false);

        Assert.Equal(BranchSettings.Default with { Prefix = "hotfix", TitleFormat = "PascalCase" }, SettingsFile.Read(_path));
    }

    [Theory]
    [InlineData("")]
    [InlineData("{ broken")]
    [InlineData("[]")]
    [InlineData("null")]
    [InlineData("""{ "default_prefix": 5, "title_format": null }""")]
    [InlineData("""{ "": "text" }""")]
    public void DamagedFile_GivesTheDefaults(string content)
    {
        File.WriteAllText(_path, content);

        Assert.Equal(BranchSettings.Default, SettingsFile.Read(_path));
    }

    [Fact]
    public void NoFile_GivesTheDefaults()
    {
        Assert.Equal(BranchSettings.Default, SettingsFile.Read(_path));
        Assert.Equal(BranchSettings.Default, SettingsFile.Read(null));
    }

    [Fact]
    public void DefaultPath_IsWhereTheAppOfThisSystemKeepsIt()
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var expected =
            OperatingSystem.IsWindows() ? WindowsAppSettingsFile()
            : OperatingSystem.IsMacOS() ? Path.Combine(home, "Library", "Application Support", "BeNGy", "settings.json")
            : Path.Combine(XdgPaths.ConfigHome, "bengy", "settings.json");

        Assert.Equal(expected, SettingsFile.DefaultPath);
    }

    /// <summary>MAUI builds the folder names from the manifest, so a change there moves the file.</summary>
    private static string WindowsAppSettingsFile([CallerFilePath] string thisFile = "")
    {
        var manifest = XDocument.Load(Path.Combine(Path.GetDirectoryName(thisFile)!,
            "..", "..", "..", "src", "BeNGy", "Platforms", "Windows", "Package.appxmanifest"));
        var ns = manifest.Root!.Name.Namespace;
        return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            manifest.Root.Element(ns + "Properties")!.Element(ns + "PublisherDisplayName")!.Value,
            manifest.Root.Element(ns + "Identity")!.Attribute("Name")!.Value,
            "Settings", "preferences.dat");
    }

    [Fact]
    public void FileInUseByTheApp_IsStillRead()
    {
        File.WriteAllText(_path, """{ "default_prefix": "task" }""");
        using var app = new FileStream(_path, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite);

        Assert.Equal("task", SettingsFile.Read(_path).Prefix);
    }
}

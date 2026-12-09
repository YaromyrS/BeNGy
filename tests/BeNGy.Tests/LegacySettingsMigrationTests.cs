using BeNGy.Helpers;

namespace BeNGy.Tests;

/// <summary>
/// LegacySettingsMigration: 1.1.1's preferences file follows the user to
/// 1.1.2's location, once, without overwriting newer settings.
/// </summary>
public sealed class LegacySettingsMigrationTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "bengy-migration-" + Guid.NewGuid().ToString("N"));
    private string Legacy => Path.Combine(_root, "User Name", "app", "Settings", "preferences.dat");
    private string Current => Path.Combine(_root, "YaromyrS", "YaromyrS.BeNGy", "Settings", "preferences.dat");

    private const string LegacyJson = """{"":{"default_prefix":"bugfix","start_minimized":"False"}}""";

    public void Dispose()
    {
        if (Directory.Exists(_root))
            Directory.Delete(_root, recursive: true);
    }

    private void Write(string path, string content)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content);
    }

    [Fact]
    public void CopiesTheLegacyFile_WhenThereIsNoCurrentOne()
    {
        Write(Legacy, LegacyJson);

        Assert.True(LegacySettingsMigration.CopyIfMissing(Legacy, Current));
        Assert.Equal(LegacyJson, File.ReadAllText(Current));
        Assert.True(File.Exists(Legacy), "The legacy file stays, for going back to 1.1.1.");
    }

    [Fact]
    public void KeepsTheCurrentFile_WhenBothExist()
    {
        Write(Legacy, LegacyJson);
        Write(Current, "{}");

        Assert.False(LegacySettingsMigration.CopyIfMissing(Legacy, Current));
        Assert.Equal("{}", File.ReadAllText(Current));
    }

    [Fact]
    public void DoesNothing_WithoutALegacyFile()
    {
        Assert.False(LegacySettingsMigration.CopyIfMissing(Legacy, Current));
        Assert.False(File.Exists(Current));
    }
}

using BeNGy.Services;

namespace BeNGy.Tests;

public sealed class JsonPreferencesServiceTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "bengy-prefs-" + Guid.NewGuid().ToString("N"));
    private string FilePath => Path.Combine(_dir, "nested", "settings.json");

    public void Dispose()
    {
        if (Directory.Exists(_dir)) Directory.Delete(_dir, recursive: true);
    }

    [Fact]
    public void Missing_file_gives_the_defaults()
    {
        var prefs = new JsonPreferencesService(FilePath);

        Assert.Equal("feature", prefs.Get("default_prefix", "feature"));
        Assert.True(prefs.Get("start_minimized", true));
        Assert.Equal(500, prefs.Get("auto_close_delay_ms", 500));
        Assert.False(prefs.ContainsKey("default_prefix"));
    }

    [Fact]
    public void Values_survive_a_restart()
    {
        var prefs = new JsonPreferencesService(FilePath);
        prefs.Set("default_prefix", "bugfix");
        prefs.Set("start_minimized", false);
        prefs.Set("auto_close_delay_ms", 1500);

        var reloaded = new JsonPreferencesService(FilePath);

        Assert.Equal("bugfix", reloaded.Get("default_prefix", "feature"));
        Assert.False(reloaded.Get("start_minimized", true));
        Assert.Equal(1500, reloaded.Get("auto_close_delay_ms", 500));
    }

    [Fact]
    public void Remove_and_clear_persist()
    {
        var prefs = new JsonPreferencesService(FilePath);
        prefs.Set("a", "1");
        prefs.Set("b", "2");

        prefs.Remove("a");
        Assert.False(new JsonPreferencesService(FilePath).ContainsKey("a"));
        Assert.True(new JsonPreferencesService(FilePath).ContainsKey("b"));

        prefs.Clear();
        Assert.False(new JsonPreferencesService(FilePath).ContainsKey("b"));
    }

    [Fact]
    public void Damaged_file_starts_from_the_defaults_and_is_replaced_on_the_next_change()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        File.WriteAllText(FilePath, "{ not json");

        var prefs = new JsonPreferencesService(FilePath);
        Assert.Equal("feature", prefs.Get("default_prefix", "feature"));

        prefs.Set("default_prefix", "hotfix");
        Assert.Equal("hotfix", new JsonPreferencesService(FilePath).Get("default_prefix", "feature"));
    }

    [Fact]
    public void A_value_of_another_type_gives_the_default()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        File.WriteAllText(FilePath, """{ "auto_close_delay_ms": "soon" }""");

        Assert.Equal(500, new JsonPreferencesService(FilePath).Get("auto_close_delay_ms", 500));
    }
}

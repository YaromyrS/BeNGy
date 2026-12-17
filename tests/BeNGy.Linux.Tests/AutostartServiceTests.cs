using BeNGy.Linux;
using BeNGy.Linux.Services;

namespace BeNGy.Linux.Tests;

public sealed class AutostartServiceTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "bengy-autostart-" + Guid.NewGuid().ToString("N"));
    private string EntryPath => Path.Combine(_dir, "io.github.yaromyrs.BeNGy.desktop");

    public void Dispose()
    {
        if (Directory.Exists(_dir)) Directory.Delete(_dir, recursive: true);
    }

    [Fact]
    public void Off_until_switched_on()
    {
        Assert.False(new AutostartService(_dir, "/usr/bin/bengy").IsStartWithWindows);
    }

    [Fact]
    public void Switching_on_writes_an_entry_that_starts_in_the_background()
    {
        var service = new AutostartService(_dir, "/usr/bin/bengy");

        service.SetStartWithWindows(true);

        Assert.True(service.IsStartWithWindows);
        var lines = File.ReadAllLines(EntryPath);
        Assert.Equal("[Desktop Entry]", lines[0]);
        Assert.Contains("Type=Application", lines);
        Assert.Contains("Exec=/usr/bin/bengy --background", lines);
        Assert.Contains("NoDisplay=true", lines);
    }

    [Fact]
    public void Switching_off_removes_the_entry()
    {
        var service = new AutostartService(_dir, "/usr/bin/bengy");
        service.SetStartWithWindows(true);

        service.SetStartWithWindows(false);

        Assert.False(service.IsStartWithWindows);
        Assert.False(File.Exists(EntryPath));
    }

    [Fact]
    public void Switching_off_when_already_off_is_fine()
    {
        var service = new AutostartService(_dir, "/usr/bin/bengy");

        service.SetStartWithWindows(false);

        Assert.False(service.IsStartWithWindows);
    }

    [Theory]
    [InlineData("/usr/bin/bengy", "/usr/bin/bengy")]
    [InlineData("/home/me/My Apps/bengy", "\"/home/me/My Apps/bengy\"")]
    [InlineData("/opt/a\"b$c`d\\e", "\"/opt/a\\\"b\\$c\\`d\\\\e\"")]
    [InlineData("", "\"\"")]
    public void Exec_arguments_are_quoted_per_the_desktop_entry_spec(string argument, string expected)
    {
        Assert.Equal(expected, AutostartService.Quote(argument));
    }

    [Fact]
    public void Entry_uses_the_app_id_for_its_icon()
    {
        Assert.Contains($"Icon={BeNGyApplication.Id}", AutostartService.Entry("bengy"));
    }
}

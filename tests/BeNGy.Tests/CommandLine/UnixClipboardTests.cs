using BeNGy.CommandLine;

namespace BeNGy.Tests.CommandLine;

public class UnixClipboardTests
{
    [Fact]
    public void Mac_UsesPbcopy() =>
        Assert.Equal(["pbcopy"], Programs(isMac: true, waylandDisplay: null));

    [Fact]
    public void Wayland_PrefersWlCopy() =>
        Assert.Equal(["wl-copy", "xclip", "xsel"], Programs(isMac: false, waylandDisplay: "wayland-0"));

    [Fact]
    public void X11_DoesNotTryWlCopy() =>
        Assert.Equal(["xclip", "xsel"], Programs(isMac: false, waylandDisplay: ""));

    [Fact]
    public void NoProgram_SaysWhatToInstall()
    {
        var error = new StringWriter();

        Assert.False(new UnixClipboard([("bengy-no-such-program", [])]).TryCopy("feature/x", error));

        Assert.Contains("wl-clipboard", error.ToString());
        Assert.Contains("xclip", error.ToString());
    }

    private static IEnumerable<string> Programs(bool isMac, string? waylandDisplay) =>
        UnixClipboard.ProgramsFor(isMac, waylandDisplay).Select(p => p.Name);
}

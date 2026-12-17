using BeNGy.Linux;

namespace BeNGy.Linux.Tests;

public class XdgPathsTests
{
    [Fact]
    public void Uses_XDG_CONFIG_HOME_when_it_is_absolute()
    {
        Assert.Equal("/custom/config", XdgPaths.ConfigHomeFrom("/custom/config", "/home/me"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("relative/config")] // the spec says to ignore relative paths
    public void Falls_back_to_dot_config_in_home(string? xdgConfigHome)
    {
        Assert.Equal(Path.Combine("/home/me", ".config"), XdgPaths.ConfigHomeFrom(xdgConfigHome, "/home/me"));
    }
}

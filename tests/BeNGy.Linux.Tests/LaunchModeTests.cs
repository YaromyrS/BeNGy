namespace BeNGy.Linux.Tests;

public class LaunchModeTests
{
    [Theory]
    [InlineData]
    [InlineData("--background")]
    [InlineData("--gapplication-service")]
    [InlineData("--background", "--gapplication-replace")]
    [InlineData("bengy:new?ticket=1")]
    public void NoArgumentsOrTheAppsOwn_OpenTheApp(params string[] args) =>
        Assert.False(LaunchMode.IsCommand(args));

    [Theory]
    [InlineData("PROJ-1", "Add login")]
    [InlineData("-b", "Add login")]
    [InlineData("--help")]
    [InlineData("--version")]
    [InlineData("--background", "Add login")]
    [InlineData("")]
    public void AnythingElse_IsTheCommand(params string[] args) =>
        Assert.True(LaunchMode.IsCommand(args));
}

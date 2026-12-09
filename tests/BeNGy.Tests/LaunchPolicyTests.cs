using BeNGy.Helpers;
using BeNGy.Models;
using BeNGy.Services.Interfaces;
using NSubstitute;

namespace BeNGy.Tests;

/// <summary>
/// LaunchPolicy: Start with Windows stays in the tray, the first launch after
/// installing opens the palette, every later launch follows "Start minimized".
/// </summary>
public class LaunchPolicyTests
{
    private readonly IPreferencesService _preferences = Substitute.For<IPreferencesService>();

    private void Given(bool firstLaunchDone, bool startMinimized)
    {
        _preferences.Get(PreferenceKeys.FirstLaunchDone, false).Returns(firstLaunchDone);
        _preferences.Get(PreferenceKeys.StartMinimized, PreferenceKeys.StartMinimizedDefault).Returns(startMinimized);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void AutoStart_AlwaysStartsInTheTray(bool firstLaunchDone, bool startMinimized)
    {
        Given(firstLaunchDone, startMinimized);

        Assert.True(LaunchPolicy.StartsHidden(autoStart: true, _preferences));
    }

    [Fact]
    public void AutoStart_LeavesTheFirstLaunchToTheUser()
    {
        Given(firstLaunchDone: false, startMinimized: true);

        LaunchPolicy.StartsHidden(autoStart: true, _preferences);

        _preferences.DidNotReceive().Set(PreferenceKeys.FirstLaunchDone, Arg.Any<bool>());
    }

    [Fact]
    public void FirstLaunch_OpensThePalette_EvenWithStartMinimizedOn()
    {
        Given(firstLaunchDone: false, startMinimized: true);

        Assert.False(LaunchPolicy.StartsHidden(autoStart: false, _preferences));
        _preferences.Received(1).Set(PreferenceKeys.FirstLaunchDone, true);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void LaterLaunch_FollowsStartMinimized(bool startMinimized)
    {
        Given(firstLaunchDone: true, startMinimized);

        Assert.Equal(startMinimized, LaunchPolicy.StartsHidden(autoStart: false, _preferences));
        _preferences.DidNotReceive().Set(PreferenceKeys.FirstLaunchDone, Arg.Any<bool>());
    }
}

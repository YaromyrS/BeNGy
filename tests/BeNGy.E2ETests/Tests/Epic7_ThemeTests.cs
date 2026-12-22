using BeNGy.E2ETests.Helpers;
using FlaUI.Core.Input;

namespace BeNGy.E2ETests.Tests;

/// <summary>
/// Epic 7: Theme and Visual Polish (FR24, FR25).
/// These tests verify theme picker functionality and that the app does not crash
/// when switching themes. Full visual theme detection is limited in E2E automation.
/// </summary>
[Collection("BeNGy App")]
[Trait("Category", "E2E")]
public class Epic7_ThemeTests
{
    private readonly AppTestFixture _fixture;
    private readonly Application _app;

    public Epic7_ThemeTests(AppTestFixture fixture)
    {
        _fixture = fixture;
        _fixture.ResetForTest();
        _app = _fixture.EnsureRunning();
    }

    /// <summary>
    /// Picks a theme in Settings and checks that the app took it and still works:
    /// the page is redrawn, the picker shows the theme, and half a second later the
    /// process is alive and its UI answers.
    /// </summary>
    private void SelectThemeAndCheck(string theme)
    {
        _fixture.SelectComboItem(_fixture.WaitForElement(_fixture.GetMainWindow(), AutomationIds.ThemePicker), theme);

        // Fixed on purpose: a crash while redrawing would come a moment later.
        Wait.UntilInputIsProcessed(TimeSpan.FromMilliseconds(500));

        Assert.False(_app.HasExited, $"The app should survive switching to the {theme} theme.");
        var window = _fixture.GetMainWindow();
        Assert.False(window.IsOffscreen, $"Window should remain visible after switching to {theme} theme.");
        Assert.Equal(theme, _fixture.WaitForElement(window, AutomationIds.ThemePicker).AsComboBox().SelectedItem?.Text);
    }

    /// <summary>
    /// Runs a theme test on the Settings page and puts the theme back to System.
    /// </summary>
    private void WithThemeRestored(Action test)
    {
        _fixture.OpenSettings();
        try
        {
            test();
        }
        finally
        {
            if (!_app.HasExited)
                _fixture.SelectComboItem(_fixture.WaitForElement(_fixture.GetMainWindow(), AutomationIds.ThemePicker), "System");
        }

        // The rest of the app works in the new colors too.
        _fixture.WaitForElement(_fixture.CloseSettings(), AutomationIds.TicketEntry);
    }

    [Fact]
    public void AppLaunch_HasThemeApplied_WindowHasVisualContent() // FR24
    {
        // Arrange & Act
        _fixture.EnsureRunning();
        var window = _fixture.GetMainWindow();

        // Assert - the window should have content (children) indicating a theme rendered the UI
        Assert.NotNull(window);
        Assert.False(window.IsOffscreen, "Window should be visible on screen.");

        var children = window.FindAllChildren();
        Assert.True(children.Length > 0,
            "Window should have visual content rendered by the applied theme.");
    }

    [Fact]
    public void ThemePicker_ShowsCurrentTheme() // FR24
    {
        var settingsWindow = _fixture.OpenSettings();
        var themePicker = _fixture.WaitForElement(settingsWindow, AutomationIds.ThemePicker);

        Assert.False(string.IsNullOrWhiteSpace(themePicker.AsComboBox().SelectedItem?.Text),
            "Theme picker should display the currently selected theme.");
    }

    [Fact]
    public void ThemeChange_ToLight_AppDoesNotCrash() => // FR24
        WithThemeRestored(() => SelectThemeAndCheck("Light"));

    [Fact]
    public void ThemeChange_ToDark_AppDoesNotCrash() => // FR24
        WithThemeRestored(() => SelectThemeAndCheck("Dark"));

    [Fact]
    public void ThemeChange_ToSystem_AppDoesNotCrash() => // FR25
        WithThemeRestored(() =>
        {
            // From another theme: System is the default, so picking it alone changes nothing.
            SelectThemeAndCheck("Dark");
            SelectThemeAndCheck("System");
        });

    [Fact]
    public void ThemeChange_UIReflectsChange_WindowRemainsUsable() => // FR24, FR25
        WithThemeRestored(() =>
        {
            foreach (var theme in new[] { "Light", "Dark", "System" })
                SelectThemeAndCheck(theme);
        });
}

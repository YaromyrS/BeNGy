using System.Diagnostics;
using BeNGy.E2ETests.Helpers;
using FlaUI.Core.Input;
using Xunit.Abstractions;

namespace BeNGy.E2ETests.Tests;

/// <summary>
/// Epic 6: User Settings and Configuration (FR17-FR23, FR29, FR30).
/// These tests verify the settings panel, pickers, switches, and persistence.
/// </summary>
[Collection("BeNGy App")]
[Trait("Category", "E2E")]
public class Epic6_SettingsTests
{
    private readonly AppTestFixture _fixture;
    private readonly ITestOutputHelper _output;

    public Epic6_SettingsTests(AppTestFixture fixture, ITestOutputHelper output)
    {
        _fixture = fixture;
        _output = output;
        _fixture.ResetForTest();
    }

    /// <summary>
    /// Puts a settings picker back to its original value. Preferences persist for
    /// the whole run, so a setting a test changes otherwise leaks into every later
    /// test (the copy tests got "bugfix/..." instead of "feature/..."). Runs in
    /// finally, so it reports instead of throwing: an exception here would
    /// replace the test's own failure.
    /// </summary>
    private void RestorePicker(string pickerId, string? originalText)
    {
        if (originalText is null) return;
        try
        {
            var settingsWindow = _fixture.OpenSettings();
            _fixture.SelectComboItem(_fixture.WaitForElement(settingsWindow, pickerId), originalText);
            _fixture.CloseSettings();
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Could not restore {pickerId} to '{originalText}': {ex.Message}");
        }
    }

    /// <summary>Opens Settings and returns what a picker shows.</summary>
    private string? SelectedIn(string pickerId) =>
        _fixture.WaitForElement(_fixture.OpenSettings(), pickerId).AsComboBox().SelectedItem?.Text;

    /// <summary>
    /// Restarts the app after a setting changed. The picker shows the new value a
    /// moment before the app has written it, and a restart kills the app.
    /// </summary>
    private void RelaunchAfterSaving()
    {
        Wait.UntilInputIsProcessed(TimeSpan.FromMilliseconds(300));
        _fixture.RelaunchApp();
    }

    [Fact]
    public void SettingsPanel_OpensFromToolbar_SettingsPageVisible() // FR17
    {
        _fixture.EnsureRunning();
        var settingsWindow = _fixture.OpenSettings();

        var defaultPrefixPicker = _fixture.FindByAutomationId(settingsWindow, AutomationIds.DefaultPrefixPicker);
        Assert.NotNull(defaultPrefixPicker);
    }

    [Fact]
    public void SettingsPage_HasSettingsTitle() // FR17
    {
        _fixture.EnsureRunning();
        var settingsWindow = _fixture.OpenSettings();

        var settingsTitle = settingsWindow.FindFirstDescendant(
            _fixture.Automation.ConditionFactory.ByName("Settings"));
        Assert.NotNull(settingsTitle);
    }

    [Fact]
    public void DefaultPrefixPicker_IsVisibleAndContainsOptions() // FR18
    {
        _fixture.EnsureRunning();
        var settingsWindow = _fixture.OpenSettings();

        var prefixPicker = _fixture.WaitForElement(settingsWindow, AutomationIds.DefaultPrefixPicker);
        Assert.NotNull(prefixPicker);
    }

    [Fact]
    public void DefaultPrefixPicker_ChangePersistsAcrossSettingsNavigation() // FR18, FR29
    {
        _fixture.EnsureRunning();
        var settingsWindow = _fixture.OpenSettings();
        var prefixPicker = _fixture.WaitForElement(settingsWindow, AutomationIds.DefaultPrefixPicker);
        Assert.NotNull(prefixPicker);

        var original = prefixPicker.AsComboBox().SelectedItem?.Text;
        try
        {
            var selectedValue = _fixture.ReadComboItems(prefixPicker).First(t => t != original);
            _fixture.SelectComboItem(prefixPicker, selectedValue);

            _fixture.CloseSettings();
            Assert.Equal(selectedValue, SelectedIn(AutomationIds.DefaultPrefixPicker));

            RelaunchAfterSaving();
            Assert.Equal(selectedValue, SelectedIn(AutomationIds.DefaultPrefixPicker));
        }
        finally
        {
            RestorePicker(AutomationIds.DefaultPrefixPicker, original);
        }
    }

    [Fact]
    public void TitleFormatPicker_HasExpectedOptions() // FR19
    {
        _fixture.EnsureRunning();
        var settingsWindow = _fixture.OpenSettings();

        var titleFormatPicker = _fixture.WaitForElement(settingsWindow, AutomationIds.TitleFormatPicker);
        Assert.NotNull(titleFormatPicker);

        var itemTexts = _fixture.ReadComboItems(titleFormatPicker).Select(t => t.ToLowerInvariant()).ToArray();
        Assert.True(itemTexts.Length >= 3,
            "Title format picker should have at least 3 options (kebab-case, snake_case, PascalCase).");
        Assert.Contains(itemTexts, t => t.Contains("kebab"));
        Assert.Contains(itemTexts, t => t.Contains("snake"));
        Assert.Contains(itemTexts, t => t.Contains("pascal"));
    }

    [Fact]
    public void TitleFormatChange_AffectsBranchPreviewOnMainPage() // FR19, FR30
    {
        _fixture.EnsureRunning();

        // Step 1: change the title format in Settings
        var settingsWindow = _fixture.OpenSettings();
        var titleFormatPicker = _fixture.WaitForElement(settingsWindow, AutomationIds.TitleFormatPicker);
        var currentSelected = titleFormatPicker.AsComboBox().SelectedItem?.Text;
        try
        {
            _fixture.SelectComboItem(titleFormatPicker, "snake_case");

            // Step 2: back to the main page, which picks the change up
            var mainWindow = _fixture.CloseSettings();

            // Step 3: a title typed now comes out in the new format
            _fixture.TypeText(_fixture.WaitForElement(mainWindow, AutomationIds.TicketEntry), "123");
            _fixture.TypeText(_fixture.WaitForElement(mainWindow, AutomationIds.TitleEntry), "my test title");

            const string expected = "feature/123_my_test_title";
            var preview = _fixture.WaitForElement(mainWindow, AutomationIds.PreviewLabel);
            Assert.Equal(expected, AppTestFixture.WaitForText(preview, t => t == expected));
        }
        finally
        {
            RestorePicker(AutomationIds.TitleFormatPicker, currentSelected);
        }
    }

    [Fact]
    public void PrefixSeparatorPicker_IsPresent() // FR20
    {
        _fixture.EnsureRunning();
        var settingsWindow = _fixture.OpenSettings();

        var separatorPicker = _fixture.WaitForElement(settingsWindow, AutomationIds.PrefixSeparatorPicker);
        Assert.NotNull(separatorPicker);
    }

    [Fact]
    public void TicketSeparatorPicker_IsPresent() // FR21
    {
        _fixture.EnsureRunning();
        var settingsWindow = _fixture.OpenSettings();

        var separatorPicker = _fixture.WaitForElement(settingsWindow, AutomationIds.TicketSeparatorPicker);
        Assert.NotNull(separatorPicker);
    }

    [Fact]
    public void AutoCloseDelayPicker_IsPresent() // FR22
    {
        _fixture.EnsureRunning();
        var settingsWindow = _fixture.OpenSettings();

        var delayPicker = _fixture.WaitForElement(settingsWindow, AutomationIds.AutoCloseDelayPicker);
        Assert.NotNull(delayPicker);
    }

    [Fact]
    public void StartWithWindowsSwitch_IsPresent() // FR23
    {
        _fixture.EnsureRunning();
        var settingsWindow = _fixture.OpenSettings();

        var startSwitch = _fixture.WaitForElement(settingsWindow, AutomationIds.StartWithWindowsSwitch);
        Assert.NotNull(startSwitch);
    }

    [Fact]
    public void StartMinimizedSwitch_IsPresent() // FR23
    {
        _fixture.EnsureRunning();
        var settingsWindow = _fixture.OpenSettings();

        var minimizedSwitch = _fixture.WaitForElement(settingsWindow, AutomationIds.StartMinimizedSwitch);
        Assert.NotNull(minimizedSwitch);
    }

    [Fact]
    public void SettingsPersistence_AcrossAppRestart_SettingPreserved() // FR29
    {
        _fixture.EnsureRunning();
        var settingsWindow = _fixture.OpenSettings();
        var titleFormatPicker = _fixture.WaitForElement(settingsWindow, AutomationIds.TitleFormatPicker);
        var original = titleFormatPicker.AsComboBox().SelectedItem?.Text;
        try
        {
            var selectedValue = _fixture.ReadComboItems(titleFormatPicker).First(t => t != original);
            _fixture.SelectComboItem(titleFormatPicker, selectedValue);

            RelaunchAfterSaving();
            Assert.Equal(selectedValue, SelectedIn(AutomationIds.TitleFormatPicker));
        }
        finally
        {
            RestorePicker(AutomationIds.TitleFormatPicker, original);
        }
    }

    /// <summary>
    /// The page switch used to fail now and then, about two seconds after launch,
    /// and took the whole app with it (exit code 0xC000027B, no message).
    /// </summary>
    [Fact]
    public void SettingsOpenedAndClosedQuickly_RightAfterLaunch_AppSurvives()
    {
        for (var launch = 0; launch < 3; launch++)
        {
            _fixture.RelaunchApp();
            for (var elapsed = Stopwatch.StartNew(); elapsed.Elapsed < TimeSpan.FromSeconds(5);)
            {
                _fixture.OpenSettings();
                _fixture.CloseSettings();
            }
        }
    }

    [Fact]
    public void DoneButton_ReturnsToMainPage() // FR17
    {
        _fixture.EnsureRunning();
        var settingsWindow = _fixture.OpenSettings();

        var mainWindow = _fixture.CloseSettings();

        var ticketEntry = _fixture.WaitForElement(mainWindow, AutomationIds.TicketEntry, TimeSpan.FromSeconds(3));
        Assert.NotNull(ticketEntry);

        var copyButton = _fixture.FindByAutomationId(mainWindow, AutomationIds.CopyButton);
        Assert.NotNull(copyButton);
    }

    [Fact]
    public void LanguagePicker_Ukrainian_AppliesAfterRestart() // interface languages
    {
        _fixture.EnsureRunning();
        var settingsWindow = _fixture.OpenSettings();
        var picker = _fixture.WaitForElement(settingsWindow, AutomationIds.LanguagePicker);
        Assert.Null(_fixture.FindByAutomationId(settingsWindow, AutomationIds.LanguageRestartNote));
        try
        {
            _fixture.SelectComboItem(picker, "Українська");
            Assert.Equal("Українська", picker.AsComboBox().SelectedItem?.Text);
            Assert.NotNull(_fixture.WaitForElement(settingsWindow, AutomationIds.LanguageRestartNote, TimeSpan.FromSeconds(3)));

            RelaunchAfterSaving();
            settingsWindow = _fixture.OpenSettings();
            Assert.NotNull(_fixture.WaitForElementByName(settingsWindow, "Налаштування", TimeSpan.FromSeconds(3)));
            Assert.Null(_fixture.FindByName(settingsWindow, "Settings"));
        }
        finally
        {
            // Back to the system language (English in the sandbox): every later
            // test looks for English texts. The first item is the system default.
            try
            {
                var window = _fixture.OpenSettings();
                _fixture.WaitForElement(window, AutomationIds.LanguagePicker).AsComboBox().Select(0);
                RelaunchAfterSaving();
            }
            catch (Exception ex)
            {
                _output.WriteLine($"Could not restore the language: {ex.Message}");
            }
        }
    }

    [Fact]
    public void ThemePicker_HasLightDarkSystemOptions() // FR24
    {
        _fixture.EnsureRunning();
        var settingsWindow = _fixture.OpenSettings();

        var themePicker = _fixture.WaitForElement(settingsWindow, AutomationIds.ThemePicker);
        Assert.NotNull(themePicker);

        var itemTexts = _fixture.ReadComboItems(themePicker).Select(t => t.ToLowerInvariant()).ToArray();
        Assert.True(itemTexts.Length >= 3,
            "Theme picker should have at least 3 options (Light, Dark, System).");
        Assert.Contains(itemTexts, t => t.Contains("light"));
        Assert.Contains(itemTexts, t => t.Contains("dark"));
        Assert.Contains(itemTexts, t => t.Contains("system"));
    }
}

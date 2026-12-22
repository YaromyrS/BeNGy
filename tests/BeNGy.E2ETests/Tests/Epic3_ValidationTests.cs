using BeNGy.E2ETests.Helpers;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Input;
using FlaUI.Core.Tools;

namespace BeNGy.E2ETests.Tests;

[Collection("BeNGy App")]
[Trait("Category", "E2E")]
public class Epic3_ValidationTests
{
    private readonly AppTestFixture _fixture;

    public Epic3_ValidationTests(AppTestFixture fixture)
    {
        _fixture = fixture;
        _fixture.ResetForTest();
    }

    private Window GetWindow()
    {
        // Starts from an empty form: the constructor's ResetForTest cleared both
        // fields (validation state depends on BOTH, so a leftover ticket matters).
        _fixture.EnsureRunning();
        return _fixture.GetMainWindow();
    }

    /// <summary>
    /// The branch name and the verdict change together, so once the preview shows
    /// the new name, "no warning" is about this input and not the previous one.
    /// </summary>
    private void WaitForPreview(Window window, string expected) =>
        Assert.Equal(expected, AppTestFixture.WaitForText(
            _fixture.WaitForElement(window, AutomationIds.PreviewLabel), t => t == expected));

    [Fact]
    public void Validation_ValidInput_ShowsNoWarning() // FR12
    {
        // Valid is the default state and gets no verdict UI at all (user
        // decision during the palette redesign) — only problems get pixels.

        // Arrange
        var window = GetWindow();
        var ticketEntry = _fixture.WaitForElement(window, AutomationIds.TicketEntry);
        var titleEntry = _fixture.WaitForElement(window, AutomationIds.TitleEntry);

        // Act — enter valid input
        _fixture.TypeText(ticketEntry, "PROJ-123");
        _fixture.TypeText(titleEntry, "valid-title");
        WaitForPreview(window, "feature/PROJ-123_valid-title");

        // Assert — no warning UI. The InfoBar container itself has no UIA peer
        // (WinUI Border/panels don't), so anchor on the message label inside it.
        var warningMessage = _fixture.FindByAutomationId(window, AutomationIds.ValidationMessageLabel);
        Assert.True(warningMessage is null || warningMessage.IsOffscreen,
            "No warning UI should be shown for valid input.");
    }

    [Fact]
    public void Validation_InvalidCharacter_ShowsWarningInfoBar() // FR12
    {
        // Arrange
        var window = GetWindow();
        var titleEntry = _fixture.WaitForElement(window, AutomationIds.TitleEntry);

        // Act — enter title with invalid character
        _fixture.TypeText(titleEntry, "bad?title");

        // Assert — the warning InfoBar should be visible. Anchor on the message
        // label inside it: the container itself has no UIA peer.
        var warningMessage = _fixture.WaitForVisibleElement(window, AutomationIds.ValidationMessageLabel);
        Assert.NotNull(warningMessage);
        Assert.False(warningMessage.IsOffscreen,
            "Warning InfoBar should be visible for invalid input.");
    }

    [Fact]
    public void Validation_InvalidCharacter_DisplaysSpecificBadCharacters() // FR12, FR13
    {
        // Arrange
        var window = GetWindow();
        var titleEntry = _fixture.WaitForElement(window, AutomationIds.TitleEntry);

        // Act — enter title with a question mark
        _fixture.TypeText(titleEntry, "bad?title");

        // Assert — the warning message names the "?" character
        var messageLabel = _fixture.WaitForVisibleElement(window, AutomationIds.ValidationMessageLabel);
        var labelText = messageLabel.AsLabel().Text;
        Assert.Contains("?", labelText);
    }

    [Fact]
    public void Validation_SpaceInTicket_WarningSpellsOutSpace() // FR12, FR13
    {
        // Arrange
        var window = GetWindow();
        var ticketEntry = _fixture.WaitForElement(window, AutomationIds.TicketEntry);

        // Act — enter ticket with a space
        _fixture.TypeText(ticketEntry, "PROJ 123");

        // Assert — the warning message spells out "space"
        var messageLabel = _fixture.WaitForVisibleElement(window, AutomationIds.ValidationMessageLabel);
        var labelText = messageLabel.AsLabel().Text;
        Assert.Contains("space", labelText, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Validation_MultipleInvalidChars_AllAreListed() // FR12, FR13
    {
        // Arrange
        var window = GetWindow();
        var titleEntry = _fixture.WaitForElement(window, AutomationIds.TitleEntry);

        // Act — enter title with multiple invalid characters
        _fixture.TypeText(titleEntry, "bad?ti~tle");

        // Assert — both invalid chars are named in the warning message
        var messageLabel = _fixture.WaitForVisibleElement(window, AutomationIds.ValidationMessageLabel);
        var labelText = messageLabel.AsLabel().Text;
        Assert.Contains("?", labelText);
        Assert.Contains("~", labelText);
    }

    [Fact]
    public void Validation_FixInvalidInput_ClearsWarning() // FR12
    {
        // Arrange — enter invalid input first
        var window = GetWindow();
        var titleEntry = _fixture.WaitForElement(window, AutomationIds.TitleEntry);

        _fixture.TypeText(titleEntry, "bad?title");

        // Verify warning is showing (via the message label; the container has no UIA peer)
        var warningMessage = _fixture.WaitForVisibleElement(window, AutomationIds.ValidationMessageLabel);
        Assert.False(warningMessage.IsOffscreen);

        // Act — fix the input
        _fixture.TypeText(titleEntry, "good-title");
        WaitForPreview(window, "feature/good-title");
        AppTestFixture.WaitUntil(() =>
            _fixture.FindByAutomationId(window, AutomationIds.ValidationMessageLabel) is null or { IsOffscreen: true });

        // Assert — the warning disappears; valid input shows no verdict UI
        var warningAfter = _fixture.FindByAutomationId(window, AutomationIds.ValidationMessageLabel);
        Assert.True(warningAfter is null || warningAfter.IsOffscreen,
            "Warning should disappear once the input is fixed.");
    }

    [Fact]
    public void Validation_Message_IsHelpfulNoErrorText() // FR13, FR32
    {
        // Arrange
        var window = GetWindow();
        var titleEntry = _fixture.WaitForElement(window, AutomationIds.TitleEntry);

        // Act — enter invalid input
        _fixture.TypeText(titleEntry, "bad?title");

        // Assert — validation message should be present and NOT contain "ERROR"
        var validationMessage = _fixture.WaitForVisibleElement(window, AutomationIds.ValidationMessageLabel);
        var messageText = validationMessage.AsLabel().Text;
        Assert.False(string.IsNullOrWhiteSpace(messageText),
            "Validation message should not be empty.");
        Assert.DoesNotContain("ERROR", messageText, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Validation_Invalid_CopyButtonIsDisabled() // FR12, FR32
    {
        // Arrange
        var window = GetWindow();
        var titleEntry = _fixture.WaitForElement(window, AutomationIds.TitleEntry);

        // Act — enter invalid input
        _fixture.TypeText(titleEntry, "bad?title");
        // The button is disabled on an empty form too: wait for the verdict.
        _fixture.WaitForVisibleElement(window, AutomationIds.ValidationMessageLabel);

        // Assert — copy button should be disabled
        var copyButton = _fixture.WaitForElement(window, AutomationIds.CopyButton);
        Assert.False(copyButton.AsButton().IsEnabled,
            "Copy button should be disabled when validation fails.");
    }

    // Validation_Invalid_ShowsFixValidationHint was removed with the
    // "Fix validation issues above to copy" hint itself (user feedback: the
    // disabled Copy button plus the warning InfoBar already say it). FR32 is
    // covered by Validation_Invalid_CopyButtonIsDisabled and
    // Validation_InvalidCharacter_ShowsWarningInfoBar.
}

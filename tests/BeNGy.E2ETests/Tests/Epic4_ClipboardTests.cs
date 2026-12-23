using BeNGy.E2ETests.Helpers;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Input;
using FlaUI.Core.WindowsAPI;

namespace BeNGy.E2ETests.Tests;

[Collection("BeNGy App")]
[Trait("Category", "E2E")]
public class Epic4_ClipboardTests
{
    private readonly AppTestFixture _fixture;

    public Epic4_ClipboardTests(AppTestFixture fixture)
    {
        _fixture = fixture;
        _fixture.ResetForTest();
    }

    private Window LaunchAndGetWindow()
    {
        _fixture.EnsureRunning();
        return _fixture.GetMainWindow();
    }

    private void FillValidBranchFields(Window window)
    {
        var ticketEntry = _fixture.WaitForElement(window, AutomationIds.TicketEntry);
        var titleEntry = _fixture.WaitForElement(window, AutomationIds.TitleEntry);

        _fixture.TypeText(ticketEntry, "PROJ-123");
        _fixture.TypeText(titleEntry, "add user login");

        // Copy works from the ticket alone: wait until the title is in the name too.
        const string expected = "feature/PROJ-123_add-user-login";
        Assert.Equal(expected, AppTestFixture.WaitForText(
            _fixture.WaitForElement(window, AutomationIds.PreviewLabel), t => t == expected));
    }

    [Fact]
    public void CopyButton_Clicked_CopiesBranchNameToClipboard() // FR14
    {
        // Arrange
        var window = LaunchAndGetWindow();
        FillValidBranchFields(window);

        var copyButton = _fixture.WaitForElement(window, AutomationIds.CopyButton);

        // Act — from an empty clipboard: every test here copies the same name
        ClearClipboard();
        copyButton.AsButton().Invoke();

        // Assert
        var clipboardText = WaitForClipboardText();
        Assert.Contains("feature/PROJ-123", clipboardText);
        Assert.Contains("add-user-login", clipboardText);
        WaitForCopyToFinish();
    }

    [Fact]
    public void CopyButton_Default_IsPresentAndAnnouncesCopy() // FR14
    {
        // The copy action is now a glyph button inside the preview card; its
        // UIA name comes from SemanticProperties ("Copy branch name to
        // clipboard"), not from visible text.
        var window = LaunchAndGetWindow();

        var copyButton = _fixture.WaitForElement(window, AutomationIds.CopyButton);

        Assert.Contains("Copy", copyButton.AsButton().Name, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void EnterKey_InTitleField_TriggersCopy() // FR15
    {
        // Arrange
        var window = LaunchAndGetWindow();
        FillValidBranchFields(window);

        // Focus the title field
        var titleEntry = _fixture.WaitForElement(window, AutomationIds.TitleEntry);
        AppTestFixture.FocusElement(titleEntry);

        // Act — press Enter, from an empty clipboard: every test here copies the same name
        ClearClipboard();
        Keyboard.Type(VirtualKeyShort.ENTER);

        // Assert — clipboard should contain the branch name
        var clipboardText = WaitForClipboardText();
        Assert.Contains("feature/PROJ-123", clipboardText);
        Assert.Contains("add-user-login", clipboardText);
        WaitForCopyToFinish();
    }

    [Fact]
    public void Copy_Successful_WindowAutoCloses() // FR16
    {
        // Arrange
        var window = LaunchAndGetWindow();
        FillValidBranchFields(window);

        var copyButton = _fixture.WaitForElement(window, AutomationIds.CopyButton);

        // Act
        copyButton.AsButton().Invoke();

        // Assert — window should auto-close (hide)
        var windowClosed = _fixture.WaitForWindowClose(TimeSpan.FromSeconds(5));
        Assert.True(windowClosed, "Window should auto-close after successful copy.");
    }

    [Fact]
    public void Copy_Successful_FormIsCleared() // FR16
    {
        // Arrange
        var window = LaunchAndGetWindow();
        FillValidBranchFields(window);

        var copyButton = _fixture.WaitForElement(window, AutomationIds.CopyButton);

        // Act — copy then re-open the window
        copyButton.AsButton().Invoke();
        _fixture.WaitForWindowClose(TimeSpan.FromSeconds(5));

        // Re-show the window the everyday way, via the global hotkey. (This test
        // is about the form being cleared; the tray path has its own tests.)
        _fixture.EnsureWindowVisible();
        var reopenedWindow = _fixture.GetMainWindow(TimeSpan.FromSeconds(5));

        // Assert — ticket and title should be cleared
        var ticketEntry = _fixture.WaitForElement(reopenedWindow, AutomationIds.TicketEntry);
        var titleEntry = _fixture.WaitForElement(reopenedWindow, AutomationIds.TitleEntry);
        var prefixPicker = _fixture.WaitForElement(reopenedWindow, AutomationIds.PrefixPicker);

        Assert.Equal(string.Empty, ticketEntry.AsTextBox().Text);
        Assert.Equal(string.Empty, titleEntry.AsTextBox().Text);

        // Prefix should be preserved (still "feature")
        Assert.Equal("feature", prefixPicker.AsComboBox().SelectedItem?.Text?.ToLowerInvariant());
    }

    [Fact]
    public void CopyButton_BranchNameEmpty_IsDisabled() // FR14
    {
        // Arrange — launch with empty fields
        var window = LaunchAndGetWindow();

        // Act
        var copyButton = _fixture.WaitForElement(window, AutomationIds.CopyButton);

        // Assert — copy should be disabled when there's no branch name content
        Assert.False(copyButton.AsButton().IsEnabled,
            "Copy button should be disabled when branch name is empty.");
    }

    [Fact]
    public void CopyButton_ValidationFails_IsDisabled() // FR14, FR12
    {
        // Arrange
        var window = LaunchAndGetWindow();
        var titleEntry = _fixture.WaitForElement(window, AutomationIds.TitleEntry);

        // Act — enter invalid input
        _fixture.TypeText(titleEntry, "bad?title");
        // The button is disabled on an empty form too: wait for the verdict.
        _fixture.WaitForVisibleElement(window, AutomationIds.ValidationMessageLabel);

        var copyButton = _fixture.WaitForElement(window, AutomationIds.CopyButton);

        // Assert
        Assert.False(copyButton.AsButton().IsEnabled,
            "Copy button should be disabled when validation fails.");
    }

    [Fact]
    public void EscapeKey_Pressed_DismissesWindowWithoutCopying() // FR15
    {
        // Arrange
        var window = LaunchAndGetWindow();
        FillValidBranchFields(window);

        // Clear clipboard first to verify nothing gets copied
        ClearClipboard();

        // Act — press Escape
        Keyboard.Type(VirtualKeyShort.ESCAPE);

        // Assert — window should close
        var windowClosed = _fixture.WaitForWindowClose(TimeSpan.FromSeconds(5));
        Assert.True(windowClosed, "Window should dismiss on Escape key.");
    }

    [Fact]
    public void EscapeKey_Pressed_DoesNotCopyToClipboard() // FR15
    {
        // Arrange
        var window = LaunchAndGetWindow();
        FillValidBranchFields(window);

        // Clear clipboard
        ClearClipboard();
        var clipboardBefore = _fixture.GetClipboardText();

        // Act — press Escape
        Keyboard.Type(VirtualKeyShort.ESCAPE);
        _fixture.WaitForWindowClose(TimeSpan.FromSeconds(5));
        // Fixed on purpose: nothing should happen, and a late copy would show up here.
        Wait.UntilInputIsProcessed(TimeSpan.FromMilliseconds(500));

        // Assert — clipboard should not contain the branch name
        var clipboardAfter = _fixture.GetClipboardText();
        Assert.Equal(clipboardBefore, clipboardAfter);
    }

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool OpenClipboard(IntPtr hWndNewOwner);

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool EmptyClipboard();

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool CloseClipboard();

    [Fact]
    public void WindowKeys_RightAfterLaunch_Work() // FR15
    {
        // They used to start working only after a visit to Settings, which the
        // rest of the suite does before it gets to the other key tests.
        _fixture.RelaunchApp();
        var window = _fixture.GetMainWindow();
        FillValidBranchFields(window);
        ClearClipboard();

        Keyboard.TypeSimultaneously(VirtualKeyShort.CONTROL, VirtualKeyShort.KEY_C);
        Assert.Equal("feature/PROJ-123_add-user-login", WaitForClipboardText());
        Assert.True(_fixture.HasVisibleMainWindow(), "Ctrl+C should leave the palette open.");

        Keyboard.Type(VirtualKeyShort.ESCAPE);
        Assert.True(_fixture.WaitForWindowClose(), "Escape should hide the palette.");
    }

    /// <summary>
    /// The name is in the clipboard before the form is cleared and the window hides.
    /// Without this wait the next test typed into a form that was cleared under it.
    /// </summary>
    private void WaitForCopyToFinish() =>
        Assert.True(_fixture.WaitForWindowClose(TimeSpan.FromSeconds(5)), "Window should auto-close after a copy.");

    private string WaitForClipboardText()
    {
        AppTestFixture.WaitUntil(() => _fixture.GetClipboardText().Length > 0);
        return _fixture.GetClipboardText();
    }

    private static void ClearClipboard()
    {
        var thread = new Thread(() =>
        {
            if (OpenClipboard(IntPtr.Zero))
            {
                EmptyClipboard();
                CloseClipboard();
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
    }
}

using BeNGy.E2ETests.Helpers;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Input;
using FlaUI.Core.Tools;

namespace BeNGy.E2ETests.Tests;

[Collection("BeNGy App")]
[Trait("Category", "E2E")]
public class Epic2_BranchGenerationTests
{
    private readonly AppTestFixture _fixture;

    public Epic2_BranchGenerationTests(AppTestFixture fixture)
    {
        _fixture = fixture;
        _fixture.ResetForTest();
    }

    private Window GetWindow()
    {
        _fixture.EnsureRunning();
        return _fixture.GetMainWindow();
    }

    /// <summary>
    /// Opens the dropdown and picks an item with the mouse. WinUI ignores a click
    /// while the dropdown is still sliding open, although the item already reports
    /// its final place, so a click that did nothing is repeated.
    /// </summary>
    private static void ClickComboItem(ComboBox comboBox, string text)
    {
        for (var attempt = 0; attempt < 3; attempt++)
        {
            comboBox.Expand();
            ComboBoxItem? item = null;
            AppTestFixture.WaitUntil(() =>
                (item = comboBox.Items.FirstOrDefault(i => i.Text.Equals(text, StringComparison.OrdinalIgnoreCase))) is not null);
            Assert.NotNull(item);
            AppTestFixture.WaitForStableBounds(item);
            item.Click();
            if (AppTestFixture.WaitUntil(() => comboBox.SelectedItem?.Text == text, TimeSpan.FromSeconds(1)))
                return;
        }
    }

    [Fact]
    public void PrefixPicker_Loaded_ContainsExpectedPrefixes() // FR7
    {
        // Arrange
        var window = GetWindow();
        var picker = _fixture.WaitForElement(window, AutomationIds.PrefixPicker);

        // Act
        var items = _fixture.ReadComboItems(picker).Select(i => i.ToLowerInvariant()).ToList();

        // Assert
        Assert.Contains("feature", items);
        Assert.Contains("bugfix", items);
        Assert.Contains("hotfix", items);
        Assert.Contains("release", items);
    }

    [Fact]
    public void PrefixPicker_Default_IsFeature() // FR7
    {
        // Arrange — a fresh launch: ResetForTest selects "feature" itself, so
        // only a new instance shows what the app picks on its own.
        _fixture.LaunchApp();
        var window = _fixture.GetMainWindow(TimeSpan.FromSeconds(10));
        var picker = _fixture.WaitForElement(window, AutomationIds.PrefixPicker, TimeSpan.FromSeconds(15));
        var comboBox = picker.AsComboBox();

        // Assert
        Assert.Equal("feature", comboBox.SelectedItem?.Text?.ToLowerInvariant());
    }

    [Fact]
    public void PrefixPicker_SelectDifferentPrefix_SelectionChanges() // FR7
    {
        // Arrange
        var window = GetWindow();
        var picker = _fixture.WaitForElement(window, AutomationIds.PrefixPicker);
        var comboBox = picker.AsComboBox();

        // Act — select "bugfix"
        ClickComboItem(comboBox, "bugfix");

        // Assert
        Assert.Equal("bugfix", comboBox.SelectedItem?.Text?.ToLowerInvariant());
    }

    [Fact]
    public void TicketEntry_TypeText_AcceptsInput() // FR8
    {
        // Arrange
        var window = GetWindow();
        var ticketEntry = _fixture.WaitForElement(window, AutomationIds.TicketEntry);

        // Act
        _fixture.TypeText(ticketEntry, "PROJ-123");

        // Assert
        var textBox = ticketEntry.AsTextBox();
        AppTestFixture.WaitUntil(() => textBox.Text == "PROJ-123");
        Assert.Equal("PROJ-123", textBox.Text);
    }

    [Fact]
    public void TitleEntry_TypeText_AcceptsInput() // FR9
    {
        // Arrange
        var window = GetWindow();
        var titleEntry = _fixture.WaitForElement(window, AutomationIds.TitleEntry);

        // Act
        _fixture.TypeText(titleEntry, "Add user login");

        // Assert
        var textBox = titleEntry.AsTextBox();
        AppTestFixture.WaitUntil(() => textBox.Text == "Add user login");
        Assert.Equal("Add user login", textBox.Text);
    }

    [Fact]
    public void Preview_TicketEntered_UpdatesInRealTime() // FR10
    {
        // Arrange
        var window = GetWindow();
        var ticketEntry = _fixture.WaitForElement(window, AutomationIds.TicketEntry);
        var previewLabel = _fixture.WaitForElement(window, AutomationIds.PreviewLabel);

        // Act
        _fixture.TypeText(ticketEntry, "PROJ-456");

        // Assert — preview should contain the ticket text
        var previewText = AppTestFixture.WaitForText(previewLabel, t => t.Contains("PROJ-456"));
        Assert.Contains("PROJ-456", previewText);
    }

    [Fact]
    public void Preview_TitleEntered_ShowsKebabCasedTitle() // FR10, FR11
    {
        // Arrange
        var window = GetWindow();
        var titleEntry = _fixture.WaitForElement(window, AutomationIds.TitleEntry);
        var previewLabel = _fixture.WaitForElement(window, AutomationIds.PreviewLabel);

        // Act
        _fixture.TypeText(titleEntry, "Add user login");

        // Assert — title should be kebab-cased in preview
        var previewText = AppTestFixture.WaitForText(previewLabel, t => t.Contains("add-user-login"));
        Assert.Contains("add-user-login", previewText);
    }

    [Fact]
    public void Preview_AllFieldsFilled_ShowsFullBranchFormat() // FR10, FR11
    {
        // Arrange
        // ("feature" is already selected: ResetForTest's baseline prefix.)
        var window = GetWindow();
        var ticketEntry = _fixture.WaitForElement(window, AutomationIds.TicketEntry);
        var titleEntry = _fixture.WaitForElement(window, AutomationIds.TitleEntry);
        var previewLabel = _fixture.WaitForElement(window, AutomationIds.PreviewLabel);

        // Act
        _fixture.TypeText(ticketEntry, "PROJ-123");
        _fixture.TypeText(titleEntry, "Add user login");

        // Assert — full format: prefix/ticket_kebab-title
        var previewText = AppTestFixture.WaitForText(previewLabel, t => t == "feature/PROJ-123_add-user-login");
        Assert.Equal("feature/PROJ-123_add-user-login", previewText);
    }

    [Fact]
    public void Preview_PrefixChanged_UpdatesImmediately() // FR7, FR10
    {
        // Arrange — fill in ticket and title first
        var window = GetWindow();
        var ticketEntry = _fixture.WaitForElement(window, AutomationIds.TicketEntry);
        var titleEntry = _fixture.WaitForElement(window, AutomationIds.TitleEntry);
        var prefixPicker = _fixture.WaitForElement(window, AutomationIds.PrefixPicker);
        var previewLabel = _fixture.WaitForElement(window, AutomationIds.PreviewLabel);

        _fixture.TypeText(ticketEntry, "PROJ-123");
        _fixture.TypeText(titleEntry, "Fix bug");
        AppTestFixture.WaitForText(previewLabel, t => t.EndsWith("_fix-bug"));

        // Act — change prefix to hotfix
        var comboBox = prefixPicker.AsComboBox();
        ClickComboItem(comboBox, "hotfix");

        // Assert — preview should now start with "hotfix/"
        var previewText = AppTestFixture.WaitForText(previewLabel, t => t.StartsWith("hotfix/"));
        Assert.StartsWith("hotfix/", previewText);
    }

    [Fact]
    public void TicketEntry_OnWindowOpen_HasFocus() // FR8
    {
        // Arrange — actually open the window (hide, then summon the way a user
        // does), rather than inherit whatever focus the previous test left.
        _fixture.HideMainWindow();
        _fixture.EnsureWindowVisible();
        var window = _fixture.GetMainWindow();
        _fixture.WaitForElement(window, AutomationIds.TicketEntry);

        // Assert — ticket field gets the focus once the window is open
        AppTestFixture.WaitUntil(() =>
            _fixture.Automation.FocusedElement()?.AutomationId == AutomationIds.TicketEntry);

        var focusedElement = _fixture.Automation.FocusedElement();
        Assert.NotNull(focusedElement);
        Assert.Equal(AutomationIds.TicketEntry, focusedElement.AutomationId);
    }
}

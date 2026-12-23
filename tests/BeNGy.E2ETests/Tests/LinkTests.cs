using BeNGy.E2ETests.Helpers;

namespace BeNGy.E2ETests.Tests;

/// <summary>bengy: links, as the browser extension opens them: the link is an argument.</summary>
[Collection("BeNGy App")]
[Trait("Category", "E2E")]
public class LinkTests
{
    private readonly AppTestFixture _fixture;

    public LinkTests(AppTestFixture fixture)
    {
        _fixture = fixture;
        _fixture.ResetForTest();
    }

    [Fact]
    public void Link_WhileBeNGyIsHidden_ShowsItFilledIn()
    {
        _fixture.EnsureRunning();
        _fixture.HideMainWindow();

        _fixture.OpenLink("bengy:new?ticket=PROJ-7&title=Add%20user%20login&prefix=bugfix");

        AssertPreview("bugfix/PROJ-7_add-user-login");
    }

    [Fact]
    public void Link_WhileSettingsAreOpen_LeavesThem()
    {
        _fixture.OpenSettings();

        _fixture.OpenLink("bengy:new?ticket=8&title=From%20settings");

        AssertPreview("feature/8_from-settings");
    }

    [Fact]
    public void Link_WhenBeNGyIsNotRunning_StartsItFilledIn()
    {
        _fixture.LaunchApp(summon: false, link: "bengy:new?ticket=9&title=Cold%20start");

        AssertPreview("feature/9_cold-start");
    }

    [Fact]
    public void Link_FromAMaliciousPage_LeavesNothingToRun()
    {
        _fixture.EnsureRunning();

        _fixture.OpenLink("bengy:new?ticket=1%3Bcalc&title=x%24(calc)%7Ccalc%20%26%20calc&prefix=%24(calc)");

        AssertPreview("feature/x-calc-calc-calc");
    }

    private void AssertPreview(string name)
    {
        string? shown = null;
        AppTestFixture.WaitUntil(() =>
        {
            if (!_fixture.HasVisibleMainWindow()) return false;
            var preview = _fixture.FindByAutomationId(_fixture.GetMainWindow(), AutomationIds.PreviewLabel);
            shown = preview?.Name;
            return shown is not null && shown.Contains(name);
        }, TimeSpan.FromSeconds(20));
        Assert.Contains(name, shown ?? "no preview");
    }
}

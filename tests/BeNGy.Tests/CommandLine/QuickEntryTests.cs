using System.Text.Json;
using BeNGy.CommandLine;

namespace BeNGy.Tests.CommandLine;

public class QuickEntryTests
{
    public sealed record Example(string Line, string Ticket, string Title);

    /// <summary>tests/quick-entry-examples.json is shared with the Raycast extension.</summary>
    public static TheoryData<string, string, string> Examples()
    {
        var data = new TheoryData<string, string, string>();
        var json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "quick-entry-examples.json"));
        foreach (var example in JsonSerializer.Deserialize<Example[]>(json, new JsonSerializerOptions(JsonSerializerDefaults.Web))!)
            data.Add(example.Line, example.Ticket, example.Title);
        return data;
    }

    [Theory]
    [MemberData(nameof(Examples))]
    public void SplitsTheLine(string line, string ticket, string title) =>
        Assert.Equal((ticket, title), QuickEntry.Split(line));

    [Fact]
    public void OneNamePerPrefix_TheDefaultFirst()
    {
        var settings = BranchSettings.Default with { Prefix = "bugfix", Prefixes = "feature, bugfix,task" };

        Assert.Equal(
            ["bugfix/PROJ-1_add-login", "feature/PROJ-1_add-login", "task/PROJ-1_add-login"],
            QuickEntry.Names("PROJ-1 Add login", settings).Select(entry => entry.Name));
    }

    [Fact]
    public void ADefaultPrefixOutsideTheList_IsOfferedToo()
    {
        var settings = BranchSettings.Default with { Prefix = "spike", Prefixes = "feature" };

        Assert.Equal(["spike", "feature"], QuickEntry.Names("Add login", settings).Select(entry => entry.Prefix));
    }

    [Fact]
    public void FollowsTheFormatOfTheSettings()
    {
        var settings = BranchSettings.Default with
        {
            Prefixes = "feature", TitleFormat = "snake_case", PrefixTicketSeparator = "-", TicketTitleSeparator = "/",
        };

        Assert.Equal("feature-PROJ-1/add_login", Assert.Single(QuickEntry.Names("PROJ-1 Add login", settings)).Name);
    }

    [Fact]
    public void SaysWhatGitWouldRefuse()
    {
        var entry = QuickEntry.Names("PROJ-1 Why?", BranchSettings.Default)[0];

        Assert.Contains("'?'", entry.Problem);
        Assert.Equal(string.Empty, QuickEntry.Names("PROJ-1 Why", BranchSettings.Default)[0].Problem);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void NothingTyped_NoNames(string line) => Assert.Empty(QuickEntry.Names(line, BranchSettings.Default));
}

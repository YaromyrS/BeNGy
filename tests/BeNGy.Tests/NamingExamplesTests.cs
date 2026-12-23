using System.Text.Json;
using BeNGy.Models;
using BeNGy.Services;

namespace BeNGy.Tests;

/// <summary>
/// tests/naming-examples.json is shared with the VS Code extension, which has the
/// naming rules a second time, in TypeScript: both must give these names.
/// </summary>
public class NamingExamplesTests
{
    public sealed record Example(
        string Ticket, string Title, string Name, string[]? Problems = null,
        string Prefix = "feature", string Format = "kebab-case",
        string PrefixTicketSeparator = "/", string TicketTitleSeparator = "_");

    public static TheoryData<string> Examples()
    {
        var data = new TheoryData<string>();
        using var file = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "naming-examples.json")));
        foreach (var example in file.RootElement.EnumerateArray()) data.Add(example.GetRawText());
        return data;
    }

    [Theory]
    [MemberData(nameof(Examples))]
    public void AppGivesTheSharedName(string json)
    {
        var example = JsonSerializer.Deserialize<Example>(json, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;

        var name = new BranchNameGenerator().Generate(new BranchInput
        {
            Prefix = example.Prefix,
            TicketNumber = example.Ticket,
            Title = example.Title,
            TitleFormat = example.Format,
            PrefixTicketSeparator = example.PrefixTicketSeparator,
            TicketTitleSeparator = example.TicketTitleSeparator,
        });

        Assert.Equal(example.Name, name);
        Assert.Equal(string.Join("; ", example.Problems ?? []), new GitValidator().Validate(name).ErrorMessage);
    }
}

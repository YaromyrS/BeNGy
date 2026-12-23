using System.Text.Json;
using BeNGy.Helpers;

namespace BeNGy.Tests;

/// <summary>Any web page can open a bengy: link, so most of these are about what is refused.</summary>
public class AppLinkTests
{
    [Fact]
    public void TicketTitleAndPrefix() =>
        Assert.Equal(new AppLink("PROJ-1", "Add user login", "feature"),
            AppLink.Parse("bengy:new?ticket=PROJ-1&title=Add%20user%20login&prefix=feature"));

    [Theory]
    [InlineData("BENGY:new?ticket=1")]
    [InlineData("bengy://new?ticket=1")]      // how some programs rewrite links
    [InlineData("bengy://new/?ticket=1")]
    [InlineData("bengy:new?x=y&ticket=1&")]   // what a later version may add
    public void OtherFormsOfTheSameLink(string link) =>
        Assert.Equal(new AppLink("1", "", null), AppLink.Parse(link));

    [Fact]
    public void OtherScriptsAreDecoded() =>
        Assert.Equal("Додати вхід", AppLink.Parse("bengy:new?title=%D0%94%D0%BE%D0%B4%D0%B0%D1%82%D0%B8%20%D0%B2%D1%85%D1%96%D0%B4")?.Title);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("--minimized")]
    [InlineData("https://example.com/new?ticket=1")]
    [InlineData("bengy:")]
    [InlineData("bengy:run?ticket=1")]
    [InlineData("bengynew?ticket=1")]
    public void NoLinkOfOurs(string? link) => Assert.Null(AppLink.Parse(link));

    [Fact]
    public void AnEndlessLinkIsIgnored() => Assert.Null(AppLink.Parse("bengy:new?title=" + new string('a', 10_000)));

    [Theory]
    [InlineData("%24(calc)")]
    [InlineData("1%3Brm")]
    [InlineData("-x")]
    [InlineData("a%20b")]
    [InlineData("a%0Ab")]
    [InlineData("a%2Fb")]
    public void ATicketWithOtherSignsIsLeftOut(string ticket) =>
        Assert.Equal(new AppLink("", "Title", null), AppLink.Parse($"bengy:new?ticket={ticket}&title=Title"));

    [Fact]
    public void BrokenEncodingIsNoReasonToFail() => Assert.Equal("100 a", AppLink.Parse("bengy:new?title=100%%20a")?.Title);

    [Theory]
    [MemberData(nameof(Titles))]
    public void TitlesAreCleanedLikeInTheBrowserExtension(string text, string title) =>
        Assert.Equal(title, AppLink.Parse("bengy:new?title=" + Uri.EscapeDataString(text))?.Title);

    public static TheoryData<string, string> Titles()
    {
        var data = new TheoryData<string, string>();
        using var file = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "page-title-examples.json")));
        foreach (var example in file.RootElement.EnumerateArray())
            data.Add(example.GetProperty("text").GetString()!, example.GetProperty("title").GetString()!);
        return data;
    }
}

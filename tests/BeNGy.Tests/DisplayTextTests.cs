using System.Globalization;
using System.Resources;
using BeNGy.Helpers;
using BeNGy.Resources;

namespace BeNGy.Tests;

public class DisplayTextTests
{
    [Theory]
    [InlineData("el", "Δημιουργία ονομάτων κλάδων", "ΔΗΜΙΟΥΡΓΙΑ ΟΝΟΜΑΤΩΝ ΚΛΑΔΩΝ")]
    [InlineData("el", "Καθολική συντόμευση", "ΚΑΘΟΛΙΚΗ ΣΥΝΤΟΜΕΥΣΗ")]
    [InlineData("el", "Συμπεριφορά", "ΣΥΜΠΕΡΙΦΟΡΑ")]
    [InlineData("tr", "İş akışı ve dil", "İŞ AKIŞI VE DİL")]
    [InlineData("de", "Globale Tastenkombination", "GLOBALE TASTENKOMBINATION")]
    [InlineData("uk", "Поведінка", "ПОВЕДІНКА")]
    [InlineData("en", "Branch generation", "BRANCH GENERATION")]
    public void Uppercase_follows_the_language(string culture, string text, string expected)
    {
        Assert.Equal(expected, DisplayText.Uppercase(text, CultureInfo.GetCultureInfo(culture)));
    }

    [Fact]
    public void Greek_capitals_keep_the_diaeresis()
    {
        Assert.Equal("ΠΡΩΤΕΪΝΗ", DisplayText.Uppercase("πρωτεΐνη", CultureInfo.GetCultureInfo("el")));
    }

    [Fact]
    public void Latin_accents_in_Greek_text_stay()
    {
        Assert.Equal("CAFÉ ΚΑΦΕ", DisplayText.Uppercase("Café καφέ", CultureInfo.GetCultureInfo("el")));
    }

    [Fact]
    public void No_Greek_section_title_keeps_an_accent_in_capitals()
    {
        var greek = CultureInfo.GetCultureInfo("el");
        var titles = new[]
        {
            nameof(Strings.Settings_SectionBranchGeneration),
            nameof(Strings.Settings_SectionGlobalHotkey),
            nameof(Strings.Settings_SectionAppearance),
            nameof(Strings.Settings_SectionStartup),
            nameof(Strings.Settings_SectionBehavior),
        };
        var resources = new ResourceManager(typeof(Strings));

        foreach (var key in titles)
        {
            var title = DisplayText.Uppercase(resources.GetString(key, greek)!, greek);
            Assert.DoesNotContain(title.Normalize(System.Text.NormalizationForm.FormD), c => c == '\u0301');
        }
    }
}

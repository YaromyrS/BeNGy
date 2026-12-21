using System.Collections;
using System.Globalization;
using System.Resources;
using System.Text.RegularExpressions;
using BeNGy.Helpers;
using BeNGy.Models;
using BeNGy.Resources;
using BeNGy.Services;
using BeNGy.Services.Interfaces;
using BeNGy.ViewModels;
using NSubstitute;

namespace BeNGy.Tests;

/// <summary>
/// Every translation is complete and usable, and the language setting
/// round-trips. Changes the process-wide UI culture, so nothing runs alongside.
/// </summary>
[Collection(CultureCollection.Name)]
public class LocalizationTests
{
    private static readonly ResourceManager Manager = Strings.ResourceManager;

    private static Dictionary<string, string> Entries(CultureInfo culture)
    {
        var set = Manager.GetResourceSet(culture, createIfNotExists: true, tryParents: false)
            ?? throw new InvalidOperationException($"No resources for '{culture.Name}'");
        return set.Cast<DictionaryEntry>().ToDictionary(e => (string)e.Key, e => (string)e.Value!);
    }

    private static readonly Dictionary<string, string> English = Entries(CultureInfo.InvariantCulture);

    public static TheoryData<string> Translated =>
        new(AppLanguages.Translations.Select(l => l.Code).Where(c => c != "en"));

    private static readonly string[] RightToLeft = ["ar", "fa", "he", "ur"];

    [Fact]
    public void Thirty_nine_languages_with_Ukrainian_and_without_Russian()
    {
        var codes = AppLanguages.Translations.Select(l => l.Code).ToList();

        Assert.Equal(39, codes.Count);
        Assert.Equal(codes.Count, codes.Distinct().Count());
        Assert.Equal(codes.Count, AppLanguages.Translations.Select(l => l.Label).Distinct().Count());
        Assert.Contains("uk", codes);
        Assert.Contains("zh-Hans", codes);
        Assert.DoesNotContain(codes, c => c.StartsWith("ru", StringComparison.Ordinal));
    }

    [Fact]
    public void Every_translation_that_ships_is_listed()
    {
        // Satellite folders next to BeNGy.Core.dll, one per Strings.<code>.resx.
        var folder = Path.GetDirectoryName(typeof(Strings).Assembly.Location)!;
        var shipped = Directory.GetDirectories(folder)
            .Where(d => File.Exists(Path.Combine(d, "BeNGy.Core.resources.dll")))
            .Select(Path.GetFileName)
            .Order(StringComparer.Ordinal);

        Assert.Equal(AppLanguages.Translations.Select(l => l.Code).Where(c => c != "en").Order(StringComparer.Ordinal), shipped);
    }

    [Theory]
    [MemberData(nameof(Translated))]
    public void Right_to_left_languages_isolate_code_fragments(string code)
    {
        var culture = CultureInfo.GetCultureInfo(code);
        Assert.Equal(RightToLeft.Contains(code), culture.TextInfo.IsRightToLeft);
        if (!culture.TextInfo.IsRightToLeft) return;

        // Unisolated, "@{" or ".lock" in right-to-left text shows its
        // punctuation on the wrong side.
        var translated = Entries(culture);
        Assert.Contains("\u2066@{\u2069", translated["Validation_ReflogSequence"]);
        Assert.Contains("\u2066.lock\u2069", translated["Validation_LockSuffix"]);
        Assert.Contains("\u2066(..)\u2069", translated["Validation_ConsecutiveDots"]);
        Assert.Contains("\u2066{0}\u2069", translated["Settings_HotkeyCommandHint"]);
    }

    [Theory]
    [MemberData(nameof(Translated))]
    public void Translation_has_every_string_and_nothing_else(string code)
    {
        var translated = Entries(CultureInfo.GetCultureInfo(code));

        Assert.Empty(English.Keys.Except(translated.Keys));
        Assert.Empty(translated.Keys.Except(English.Keys));
        Assert.All(translated, e => Assert.False(string.IsNullOrWhiteSpace(e.Value) && e.Key is not "Validation_ErrorSeparator" and not "Validation_ListSeparator", e.Key));
    }

    [Theory]
    [MemberData(nameof(Translated))]
    public void Translation_keeps_the_placeholders(string code)
    {
        var translated = Entries(CultureInfo.GetCultureInfo(code));

        foreach (var (key, english) in English)
            Assert.True(Placeholders(english).SetEquals(Placeholders(translated[key])), $"{code} {key}: '{translated[key]}'");
    }

    private static HashSet<string> Placeholders(string text) =>
        Regex.Matches(text, @"\{\d+\}").Select(m => m.Value).ToHashSet();

    [Fact]
    public void Ukrainian_interface_validates_in_Ukrainian()
    {
        var before = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("uk");

            var result = new GitValidator().Validate("feature/a b");

            Assert.Equal("Недопустимі символи: пробіл", result.ErrorMessage);
        }
        finally
        {
            CultureInfo.CurrentUICulture = before;
        }
    }

    [Fact]
    public void A_language_without_a_translation_falls_back_to_English()
    {
        var before = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("sw");

            Assert.Equal("Branch name cannot be empty", new GitValidator().Validate("").ErrorMessage);
        }
        finally
        {
            CultureInfo.CurrentUICulture = before;
        }
    }

    [Theory]
    [InlineData("uk")]
    [InlineData("ar")]
    [InlineData("he")]
    [InlineData("zh-Hant")]
    [InlineData("nb")]
    [InlineData("fil")]
    public void Apply_switches_the_interface_language(string code)
    {
        var (before, beforeDefault) = (CultureInfo.CurrentUICulture, CultureInfo.DefaultThreadCurrentUICulture);
        try
        {
            AppLanguages.Apply(code);

            Assert.Equal(code, CultureInfo.CurrentUICulture.Name);
            Assert.Equal(code, CultureInfo.DefaultThreadCurrentUICulture?.Name);
            Assert.Equal(RightToLeft.Contains(code), AppLanguages.IsRightToLeft);
            Assert.Equal(code, AppLanguages.Active);
        }
        finally
        {
            CultureInfo.CurrentUICulture = before;
            CultureInfo.DefaultThreadCurrentUICulture = beforeDefault;
            AppLanguages.Apply(null);
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("ru")]
    [InlineData("xx-not-a-culture")]
    public void Apply_leaves_the_system_language_for_empty_or_unknown_codes(string? code)
    {
        var before = CultureInfo.CurrentUICulture;

        AppLanguages.Apply(code);

        Assert.Equal(before, CultureInfo.CurrentUICulture);
        Assert.Equal("", AppLanguages.Active);
    }

    private static SettingsViewModel CreateSettings(IPreferencesService preferences)
    {
        var theme = Substitute.For<IThemeService>();
        theme.CurrentTheme.Returns(BeNGyTheme.System);
        preferences.Get(PreferenceKeys.AutoCloseDelayMs, PreferenceKeys.AutoCloseDelayMsDefault)
            .Returns(PreferenceKeys.AutoCloseDelayMsDefault);
        return new SettingsViewModel(preferences, theme);
    }

    [Fact]
    public void Settings_lists_system_default_then_the_users_languages_then_the_rest()
    {
        var preferences = Substitute.For<IPreferencesService>();
        preferences.Get(PreferenceKeys.Language, PreferenceKeys.LanguageDefault).Returns("");
        AppLanguages.SystemLanguages = ["uk-UA", "de-DE", "en-US"];
        try
        {
            var vm = CreateSettings(preferences);

            Assert.Equal("", vm.Languages[0].Code);
            Assert.Equal(new[] { "uk", "de", "en", "zh-Hans", "hi" }, vm.Languages.Skip(1).Take(5).Select(l => l.Code));
            Assert.Equal(4, vm.OtherLanguagesStart); // the line goes above 简体中文
            Assert.Equal(AppLanguages.Translations.OrderBy(l => l.Code), vm.Languages.Skip(1).OrderBy(l => l.Code));
            Assert.Equal("", vm.SelectedLanguage.Code);
            Assert.False(vm.IsLanguageRestartNeeded);
        }
        finally
        {
            AppLanguages.SystemLanguages = [];
        }
    }

    [Theory]
    [InlineData("uk-UA", "uk")]
    [InlineData("en-GB", "en")]
    [InlineData("es-419", "es")]
    [InlineData("pt-BR", "pt")]
    [InlineData("pt-PT", "pt")]
    [InlineData("zh-CN", "zh-Hans")]
    [InlineData("zh-SG", "zh-Hans")]
    [InlineData("zh", "zh-Hans")]
    [InlineData("zh-TW", "zh-Hant")]
    [InlineData("zh-HK", "zh-Hant")]
    [InlineData("zh-Hant-TW", "zh-Hant")]
    [InlineData("nb-NO", "nb")]
    [InlineData("nn-NO", "nb")]
    [InlineData("no", "nb")]
    [InlineData("sr-Latn-RS", "sr")]
    [InlineData("sr-Cyrl-RS", "sr")]
    [InlineData("fil-PH", "fil")]
    [InlineData("he-IL", "he")]
    [InlineData("ms-MY", "ms")]
    [InlineData("ca-ES", "ca")]
    [InlineData("ru-RU", null)]
    [InlineData("sw", null)]
    [InlineData("", null)]
    [InlineData(null, null)]
    [InlineData("xx-not-a-culture", null)]
    public void A_system_language_matches_its_translation(string? tag, string? code)
    {
        Assert.Equal(code, AppLanguages.Match(tag)?.Code);
    }

    [Fact]
    public void Without_system_languages_the_line_goes_under_system_default()
    {
        var preferences = Substitute.For<IPreferencesService>();
        preferences.Get(PreferenceKeys.Language, PreferenceKeys.LanguageDefault).Returns("");
        AppLanguages.SystemLanguages = ["ru-RU"];
        try
        {
            var vm = CreateSettings(preferences);

            Assert.Equal(1, vm.OtherLanguagesStart);
            Assert.Equal("en", vm.Languages[1].Code);
        }
        finally
        {
            AppLanguages.SystemLanguages = [];
        }
    }

    [Fact]
    public void Picker_groups_are_the_preferred_languages_and_the_rest()
    {
        var (mine, others) = AppLanguages.InPickerGroups(["de-AT", "en-US", "de-DE"]);

        Assert.Equal(new[] { "de", "en" }, mine.Select(l => l.Code));
        Assert.Equal("zh-Hans", others[0].Code);
        Assert.Equal(AppLanguages.Translations.Count, mine.Count + others.Count);
    }

    [Fact]
    public void Picker_order_puts_preferred_languages_first_once_then_by_speakers()
    {
        var order = AppLanguages.InPickerOrder(["pt-BR", "ru-RU", "pt-PT", "nn-NO"]).Select(l => l.Code).ToList();

        Assert.Equal(new[] { "pt", "nb", "en", "zh-Hans", "hi", "es" }, order.Take(6));
        Assert.Equal(AppLanguages.Translations.Count, order.Count);
        Assert.Equal(order.Count, order.Distinct().Count());
        Assert.Equal(AppLanguages.Translations.Select(l => l.Code), AppLanguages.InPickerOrder([]).Select(l => l.Code));
    }

    [Fact]
    public void Linux_locale_variables_become_language_tags()
    {
        var env = new Dictionary<string, string?>
        {
            ["LANGUAGE"] = "pt_BR:pt::en",
            ["LC_ALL"] = null,
            ["LC_MESSAGES"] = "sr_RS@latin",
            ["LANG"] = "uk_UA.UTF-8",
        };

        Assert.Equal(new[] { "pt-BR", "pt", "en", "sr-Latn-RS", "uk-UA" }, AppLanguages.FromPosixEnvironment(n => env.GetValueOrDefault(n)));
        Assert.Empty(AppLanguages.FromPosixEnvironment(n => n == "LANG" ? "C.UTF-8" : null));
        Assert.Empty(AppLanguages.FromPosixEnvironment(_ => null));
    }

    [Fact]
    public void Choosing_a_language_saves_it_and_asks_for_a_restart()
    {
        var preferences = Substitute.For<IPreferencesService>();
        preferences.Get(PreferenceKeys.Language, PreferenceKeys.LanguageDefault).Returns("");
        var vm = CreateSettings(preferences);

        vm.SelectedLanguage = vm.Languages.First(l => l.Code == "uk");

        preferences.Received().Set(PreferenceKeys.Language, "uk");
        Assert.True(vm.IsLanguageRestartNeeded);

        vm.SelectedLanguage = vm.Languages[0];

        preferences.Received().Set(PreferenceKeys.Language, "");
        Assert.False(vm.IsLanguageRestartNeeded);
    }

    [Fact]
    public void Saved_language_is_preselected()
    {
        var preferences = Substitute.For<IPreferencesService>();
        preferences.Get(PreferenceKeys.Language, PreferenceKeys.LanguageDefault).Returns("pt");
        var (before, beforeDefault) = (CultureInfo.CurrentUICulture, CultureInfo.DefaultThreadCurrentUICulture);
        try
        {
            AppLanguages.Apply("pt"); // as at startup

            var vm = CreateSettings(preferences);

            Assert.Equal("pt", vm.SelectedLanguage.Code);
            Assert.False(vm.IsLanguageRestartNeeded);
        }
        finally
        {
            CultureInfo.CurrentUICulture = before;
            CultureInfo.DefaultThreadCurrentUICulture = beforeDefault;
            AppLanguages.Apply(null);
        }
    }

    [Fact]
    public void Reopened_settings_still_ask_for_a_restart()
    {
        // Ukrainian was chosen and saved, but this process still shows the
        // system language. The settings page is built anew on every visit.
        var preferences = Substitute.For<IPreferencesService>();
        preferences.Get(PreferenceKeys.Language, PreferenceKeys.LanguageDefault).Returns("uk");

        var vm = CreateSettings(preferences);

        Assert.Equal("uk", vm.SelectedLanguage.Code);
        Assert.True(vm.IsLanguageRestartNeeded);
    }

    [Fact]
    public void An_unknown_saved_language_needs_no_restart()
    {
        var preferences = Substitute.For<IPreferencesService>();
        preferences.Get(PreferenceKeys.Language, PreferenceKeys.LanguageDefault).Returns("ru");

        var vm = CreateSettings(preferences);

        Assert.Equal("", vm.SelectedLanguage.Code);
        Assert.False(vm.IsLanguageRestartNeeded);
    }
}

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

    [Fact]
    public void Ten_languages_with_Ukrainian_and_without_Russian()
    {
        var codes = AppLanguages.Translations.Select(l => l.Code).ToList();

        Assert.Equal(10, codes.Count);
        Assert.Equal(codes.Count, codes.Distinct().Count());
        Assert.Contains("uk", codes);
        Assert.DoesNotContain(codes, c => c.StartsWith("ru", StringComparison.Ordinal));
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
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("de");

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
    public void Apply_switches_the_interface_language(string code)
    {
        var (before, beforeDefault) = (CultureInfo.CurrentUICulture, CultureInfo.DefaultThreadCurrentUICulture);
        try
        {
            AppLanguages.Apply(code);

            Assert.Equal(code, CultureInfo.CurrentUICulture.Name);
            Assert.Equal(code, CultureInfo.DefaultThreadCurrentUICulture?.Name);
            Assert.Equal(code == "ar", AppLanguages.IsRightToLeft);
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
    public void Settings_lists_system_default_first_then_every_language()
    {
        var preferences = Substitute.For<IPreferencesService>();
        preferences.Get(PreferenceKeys.Language, PreferenceKeys.LanguageDefault).Returns("");

        var vm = CreateSettings(preferences);

        Assert.Equal("", vm.Languages[0].Code);
        Assert.Equal(AppLanguages.Translations, vm.Languages.Skip(1));
        Assert.Equal("", vm.SelectedLanguage.Code);
        Assert.False(vm.IsLanguageRestartNeeded);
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

using BeNGy.Models;

namespace BeNGy.CommandLine;

/// <summary>What the <c>bengy</c> command and the launchers take from BeNGy's settings.</summary>
/// <param name="Language">A culture name from AppLanguages, or empty for the system's.</param>
public sealed record BranchSettings(
    string Prefix,
    string TitleFormat,
    string PrefixTicketSeparator,
    string TicketTitleSeparator,
    string Language)
{
    /// <summary>All prefixes, comma-joined as the app keeps them (see PrefixCatalog).</summary>
    public string Prefixes { get; init; } = PreferenceKeys.BranchPrefixesDefault;

    public static BranchSettings Default { get; } = new(
        PreferenceKeys.DefaultPrefixValue,
        PreferenceKeys.TitleFormatDefault,
        PreferenceKeys.PrefixTicketSeparatorDefault,
        PreferenceKeys.TicketTitleSeparatorDefault,
        PreferenceKeys.LanguageDefault);
}

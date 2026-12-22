using BeNGy.Models;

namespace BeNGy.CommandLine;

/// <summary>What the <c>bengy</c> command takes from BeNGy's settings.</summary>
/// <param name="Language">A culture name from AppLanguages, or empty for the system's.</param>
public sealed record BranchSettings(
    string Prefix,
    string TitleFormat,
    string PrefixTicketSeparator,
    string TicketTitleSeparator,
    string Language)
{
    public static BranchSettings Default { get; } = new(
        PreferenceKeys.DefaultPrefixValue,
        PreferenceKeys.TitleFormatDefault,
        PreferenceKeys.PrefixTicketSeparatorDefault,
        PreferenceKeys.TicketTitleSeparatorDefault,
        PreferenceKeys.LanguageDefault);
}

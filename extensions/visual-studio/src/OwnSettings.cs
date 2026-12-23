using BeNGy.CommandLine;
using Microsoft.VisualStudio.Extensibility;
using Microsoft.VisualStudio.Extensibility.Settings;

namespace BeNGy.VisualStudio;

/// <summary>Tools | Options | BeNGy. What is left empty there comes from the installed app.</summary>
internal static class OwnSettings
{
    [VisualStudioContribution]
    internal static SettingCategory Category { get; } = new("bengy", "%Settings.Category%")
    {
        Description = "%Settings.Description%",
    };

    [VisualStudioContribution]
    internal static Setting.String Prefixes { get; } = new("prefixes", "%Settings.Prefixes%", Category, defaultValue: "")
    {
        Description = "%Settings.Prefixes.Description%",
    };

    [VisualStudioContribution]
    internal static Setting.String DefaultPrefix { get; } = new("defaultPrefix", "%Settings.DefaultPrefix%", Category, defaultValue: "");

    [VisualStudioContribution]
    internal static Setting.Enum TitleFormat { get; } = new("titleFormat", "%Settings.TitleFormat%", Category,
    [
        new("app", "%Settings.TitleFormat.App%"),
        new("kebab", "%Settings.TitleFormat.Kebab%"),
        new("snake", "%Settings.TitleFormat.Snake%"),
        new("pascal", "%Settings.TitleFormat.Pascal%"),
    ], defaultValue: "app");

    [VisualStudioContribution]
    internal static Setting.String PrefixTicketSeparator { get; } = new("prefixTicketSeparator", "%Settings.PrefixTicketSeparator%", Category, defaultValue: "");

    [VisualStudioContribution]
    internal static Setting.String TicketTitleSeparator { get; } = new("ticketTitleSeparator", "%Settings.TicketTitleSeparator%", Category, defaultValue: "");

    public static async Task<BranchSettings> ReadAsync(VisualStudioExtensibility extensibility, CancellationToken cancellationToken)
    {
        var own = await extensibility.Settings().ReadEffectiveValuesAsync(
            [Prefixes, DefaultPrefix, TitleFormat, PrefixTicketSeparator, TicketTitleSeparator], cancellationToken);
        var format = own.ValueOrDefault(TitleFormat, "app") switch
        {
            "kebab" => "kebab-case",
            "snake" => "snake_case",
            "pascal" => "PascalCase",
            _ => "",
        };
        return Over(
            SettingsFile.Read(SettingsFile.DefaultPath),
            own.ValueOrDefault(Prefixes, ""), own.ValueOrDefault(DefaultPrefix, ""), format,
            own.ValueOrDefault(PrefixTicketSeparator, ""), own.ValueOrDefault(TicketTitleSeparator, ""));
    }

    public static BranchSettings Over(
        BranchSettings app, string prefixes, string defaultPrefix, string titleFormat, string prefixTicketSeparator, string ticketTitleSeparator)
    {
        static string Choose(string own, string app) => own.Trim() is { Length: > 0 } text ? text : app;
        return app with
        {
            Prefixes = Choose(prefixes, app.Prefixes),
            Prefix = Choose(defaultPrefix, app.Prefix),
            TitleFormat = Choose(titleFormat, app.TitleFormat),
            PrefixTicketSeparator = Choose(prefixTicketSeparator, app.PrefixTicketSeparator),
            TicketTitleSeparator = Choose(ticketTitleSeparator, app.TicketTitleSeparator),
        };
    }
}

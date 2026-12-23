using System.Text.RegularExpressions;
using BeNGy.Models;
using BeNGy.Services;

namespace BeNGy.CommandLine;

/// <summary>
/// A ticket and a title typed as one line ("PROJ-123 Add user login"): what the
/// <c>bengy</c> command and the launchers (PowerToys, Raycast) take.
/// </summary>
public static partial class QuickEntry
{
    /// <param name="Problem">Why git would refuse the name; empty when it wouldn't.</param>
    public sealed record Entry(string Prefix, string Name, string Problem);

    /// <summary>The first word is the ticket when it looks like one; the rest is the title.</summary>
    public static (string Ticket, string Title) Split(string line)
    {
        var text = line.Trim();
        var ticket = LeadingTicket().Match(text).Value;
        return (ticket, text[ticket.Length..].Trim());
    }

    /// <summary>The name with every prefix of the settings, the default one first; none for an empty line.</summary>
    public static IReadOnlyList<Entry> Names(string line, BranchSettings settings)
    {
        var (ticket, title) = Split(line);
        if (ticket.Length == 0 && title.Length == 0) return [];

        var generator = new BranchNameGenerator();
        var validator = new GitValidator();
        return PrefixCatalog.Parse(settings.Prefixes).Prepend(settings.Prefix).Distinct().Select(prefix =>
        {
            var name = generator.Generate(new BranchInput
            {
                Prefix = prefix,
                TicketNumber = ticket,
                Title = title,
                TitleFormat = settings.TitleFormat,
                PrefixTicketSeparator = settings.PrefixTicketSeparator,
                TicketTitleSeparator = settings.TicketTitleSeparator,
            });
            return new Entry(prefix, name, validator.Validate(name).ErrorMessage);
        }).ToList();
    }

    /// <summary>A project key, a hyphen and a number (PROJ-123), or only a number.</summary>
    [GeneratedRegex(@"^(\p{L}[\p{L}\p{N}_]*-\d+|\d+)(?!\S)")]
    private static partial Regex LeadingTicket();
}

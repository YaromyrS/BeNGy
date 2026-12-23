using System.Text;
using System.Text.RegularExpressions;

namespace BeNGy.Helpers;

/// <summary>
/// A link that opens BeNGy with its fields filled in, from the browser extension:
/// <c>bengy:new?ticket=PROJ-1&amp;title=Add%20login&amp;prefix=feature</c>. Any web page can
/// open one, so everything in it is cleaned here and nothing is done with it but that.
/// </summary>
public sealed partial record AppLink(string Ticket, string Title, string? Prefix)
{
    /// <summary>Far more than a ticket and a title need.</summary>
    private const int MaxLength = 4000;

    /// <summary>True for an argument that is a bengy: link, whether it makes sense or not.</summary>
    public static bool IsLink(string argument) => argument.StartsWith("bengy:", StringComparison.OrdinalIgnoreCase);

    /// <summary>Null when it is no link of ours.</summary>
    public static AppLink? Parse(string? link)
    {
        if (link is null || link.Length > MaxLength || Form().Match(link) is not { Success: true } match) return null;

        string ticket = "", title = "";
        string? prefix = null;
        foreach (var part in match.Groups["query"].Value.Split('&'))
        {
            var equals = part.IndexOf('=');
            if (equals < 0) continue;
            var value = Uri.UnescapeDataString(part[(equals + 1)..]);
            switch (part[..equals])
            {
                case "ticket": ticket = TicketForm().IsMatch(value) ? value : ""; break;
                case "title": title = CleanTitle(value); break;
                case "prefix": prefix = value; break;
            }
        }
        return new AppLink(ticket, title, prefix);
    }

    /// <summary>
    /// The branch name is pasted into a terminal: of a title only letters, digits, "-",
    /// "_" and "." stay. cleanTitle in extensions/browser/src/ticket.ts is the same rule;
    /// tests/page-title-examples.json holds both to it.
    /// </summary>
    private static string CleanTitle(string text)
    {
        var kept = new StringBuilder(text.Length);
        foreach (var rune in text.EnumerateRunes())
        {
            if (rune.Value is '\'' or '’' or 'ʼ' || Rune.GetUnicodeCategory(rune) == System.Globalization.UnicodeCategory.Format)
                continue;   // "don't" stays one word; no invisible characters
            if (rune.Value is '-' or '_' or '.' || IsLetterMarkOrNumber(rune)) kept.Append(rune);
            else kept.Append(' ');
        }

        var cleaned = Dots().Replace(kept.ToString(), ".");
        cleaned = LoneSigns().Replace(cleaned, " ");
        return Spaces().Replace(cleaned, " ").Trim('-', '_', '.', ' ');
    }

    private static bool IsLetterMarkOrNumber(Rune rune) => Rune.GetUnicodeCategory(rune) is
        <= System.Globalization.UnicodeCategory.OtherNumber;   // letters, marks and numbers come first in the list

    [GeneratedRegex(@"^bengy:(?://)?new/?\?(?<query>.*)$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Singleline)]
    private static partial Regex Form();

    [GeneratedRegex(@"\A[\p{L}\p{N}][\p{L}\p{N}._-]{0,99}\z")]
    private static partial Regex TicketForm();

    [GeneratedRegex(@"\.{2,}")]
    private static partial Regex Dots();

    /// <summary>A dash between words.</summary>
    [GeneratedRegex(@"(?<=^| )[-_.]+(?= |$)")]
    private static partial Regex LoneSigns();

    [GeneratedRegex(" +")]
    private static partial Regex Spaces();
}

using System.Text.RegularExpressions;

namespace BeNGy.CommandLine;

/// <summary>The arguments of the <c>bengy</c> command, taken apart.</summary>
internal sealed partial class BranchArguments
{
    /// <summary>Null: the prefix from the settings.</summary>
    public string? Prefix { get; private set; }
    public string Ticket { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public bool CreateBranch { get; private set; }
    public bool Copy { get; private set; }
    public bool Help { get; private set; }
    public bool Version { get; private set; }

    /// <summary>
    /// Options may stand anywhere, "--" ends them, and short ones can be joined
    /// (-bc). False when the arguments make no sense; <paramref name="problem"/>
    /// says why.
    /// </summary>
    public static bool TryParse(IReadOnlyList<string> args, out BranchArguments parsed, out string problem)
    {
        parsed = new BranchArguments();
        problem = string.Empty;
        string? ticket = null;
        var words = new List<string>();

        for (var i = 0; i < args.Count; i++)
        {
            var arg = args[i];
            if (arg == "--")
            {
                words.AddRange(args.Skip(i + 1));
                break;
            }
            if (arg.Length < 2 || arg[0] != '-')
            {
                words.Add(arg);
                continue;
            }

            foreach (var (name, attachedValue) in SplitOptions(arg))
            {
                var value = attachedValue;
                if (name is "-p" or "--prefix" or "-t" or "--ticket")
                {
                    if (value is null && ++i < args.Count) value = args[i];
                    if (value is null)
                    {
                        problem = $"{name} needs a value.";
                        return false;
                    }
                }
                else if (value is not null)
                {
                    problem = $"{name} takes no value.";
                    return false;
                }

                switch (name)
                {
                    case "-p" or "--prefix": parsed.Prefix = value; break;
                    case "-t" or "--ticket": ticket = value; break;
                    case "-b" or "--branch": parsed.CreateBranch = true; break;
                    case "-c" or "--copy": parsed.Copy = true; break;
                    case "-h" or "--help": parsed.Help = true; break;
                    case "--version": parsed.Version = true; break;
                    default:
                        problem = $"Unknown option {name}.";
                        return false;
                }
            }
        }

        if (parsed.Help || parsed.Version) return true;

        var text = string.Join(' ', words).Trim();
        if (ticket is null)
        {
            // From the joined text, so that a line pasted as one argument
            // ("PROJ-123 Add user login") works like separate words.
            var match = LeadingTicket().Match(text);
            ticket = match.Value;
            text = text[match.Length..];
        }
        parsed.Ticket = ticket.Trim();
        parsed.Title = text.Trim();

        if (parsed.Ticket.Length == 0 && parsed.Title.Length == 0)
        {
            problem = "Give a ticket, a title or both.";
            return false;
        }
        return true;
    }

    /// <summary>
    /// "--prefix=x" is one option with a value, "-bcp" three options, "-pbugfix"
    /// one option with the rest as its value.
    /// </summary>
    private static IEnumerable<(string Name, string? Value)> SplitOptions(string arg)
    {
        if (arg.StartsWith("--", StringComparison.Ordinal))
        {
            var equals = arg.IndexOf('=');
            yield return equals < 0 ? (arg, null) : (arg[..equals], arg[(equals + 1)..]);
            yield break;
        }

        for (var i = 1; i < arg.Length; i++)
        {
            if (arg[i] is 'p' or 't' && i + 1 < arg.Length)
            {
                yield return ($"-{arg[i]}", arg[(i + 1)..]);
                yield break;
            }
            yield return ($"-{arg[i]}", null);
        }
    }

    /// <summary>A project key, a hyphen and a number (PROJ-123), or only a number.</summary>
    [GeneratedRegex(@"^(\p{L}[\p{L}\p{N}_]*-\d+|\d+)(?!\S)")]
    private static partial Regex LeadingTicket();
}

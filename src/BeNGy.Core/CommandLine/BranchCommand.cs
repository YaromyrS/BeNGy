using BeNGy.Models;
using BeNGy.Services;

namespace BeNGy.CommandLine;

public interface ICommandGit
{
    /// <summary>Creates the branch and switches to it; returns git's exit code.</summary>
    int CreateBranch(string name, TextWriter error);
}

public interface ICommandClipboard
{
    /// <summary>False when the text could not be copied, with the reason on <paramref name="error"/>.</summary>
    bool TryCopy(string text, TextWriter error);
}

/// <summary>
/// The <c>bengy</c> command: the branch name the app would make, for a terminal or
/// a script. Only the name goes to <paramref name="output"/>, so
/// <c>$(bengy ...)</c> can be used as it is.
/// </summary>
public sealed class BranchCommand(
    BranchSettings settings,
    ICommandGit git,
    ICommandClipboard clipboard,
    TextWriter output,
    TextWriter error,
    string version)
{
    public const int Done = 0;
    public const int Failed = 1;
    public const int WrongUsage = 2;

    private const string HelpText = """
        Usage: bengy [options] [ticket] [title]

        Prints a git branch name made from a ticket and a title, in the format set
        in BeNGy's settings. The first word is the ticket when it looks like one
        (PROJ-123, 123); the rest is the title, with or without quotes.

          -b, --branch           create the branch and switch to it
          -c, --copy             copy the name to the clipboard
          -p, --prefix <prefix>  use this prefix instead of the default one
          -t, --ticket <ticket>  a ticket of any other form; "" for none
          -h, --help             show this help
              --version          show the version

        Examples:
          bengy PROJ-123 Add user login      feature/PROJ-123_add-user-login
          bengy -p bugfix PROJ-9 "Crash"     bugfix/PROJ-9_crash
          bengy -b PROJ-123 Add user login   creates the branch
          git bengy -b PROJ-123 Add login    the same, as a git command

        Exit codes: 0 done, 1 git would refuse the name or a step failed,
        2 wrong usage.
        """;

    public int Run(IReadOnlyList<string> args)
    {
        if (!BranchArguments.TryParse(args, out var parsed, out var problem))
        {
            error.WriteLine($"bengy: {problem} See: bengy --help");
            return WrongUsage;
        }
        if (parsed.Help)
        {
            output.WriteLine(HelpText);
            return Done;
        }
        if (parsed.Version)
        {
            output.WriteLine($"bengy {version}");
            return Done;
        }

        var name = new BranchNameGenerator().Generate(new BranchInput
        {
            Prefix = parsed.Prefix ?? settings.Prefix,
            TicketNumber = parsed.Ticket,
            Title = parsed.Title,
            TitleFormat = settings.TitleFormat,
            PrefixTicketSeparator = settings.PrefixTicketSeparator,
            TicketTitleSeparator = settings.TicketTitleSeparator,
        });

        var validation = new GitValidator().Validate(name);
        if (!validation.IsValid)
        {
            error.WriteLine($"bengy: {name}: {validation.ErrorMessage}");
            return Failed;
        }

        if (parsed.CreateBranch && git.CreateBranch(name, error) != 0) return Failed;

        output.WriteLine(name);
        return !parsed.Copy || clipboard.TryCopy(name, error) ? Done : Failed;
    }
}

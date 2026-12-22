using System.Text;
using BeNGy.Helpers;

namespace BeNGy.CommandLine;

/// <summary>
/// The <c>bengy</c> command wired to this machine: the app's settings, git, the
/// clipboard and the terminal. Shared by src/BeNGy.Cli and the Linux app.
/// </summary>
public static class BranchProgram
{
    /// <summary>
    /// Names another settings file: for tools/cli/smoke.sh, and for the Microsoft
    /// Store version, whose own settings the command can't read.
    /// </summary>
    private const string SettingsVariable = "BENGY_SETTINGS";

    public static int Run(string[] args, string version)
    {
        var settings = SettingsFile.Read(Environment.GetEnvironmentVariable(SettingsVariable) ?? SettingsFile.DefaultPath);
        AppLanguages.Apply(settings.Language);

        // A terminal on Windows shows Unicode whatever its code page is; "Unicode"
        // is the one encoding that leaves that code page alone.
        if (OperatingSystem.IsWindows() && !(Console.IsOutputRedirected && Console.IsErrorRedirected))
            Console.OutputEncoding = Encoding.Unicode;

        using var output = Writer(Console.IsOutputRedirected, Console.OpenStandardOutput, () => Console.Out);
        using var error = Writer(Console.IsErrorRedirected, Console.OpenStandardError, () => Console.Error);

        ICommandClipboard clipboard = OperatingSystem.IsWindows() ? new WindowsClipboard() : UnixClipboard.ForThisSystem();
        return new BranchCommand(settings, new ProcessGit(Environment.CurrentDirectory), clipboard, output, error, version).Run(args);
    }

    /// <summary>
    /// Into a file or another program: UTF-8 and a bare line feed, like git, or the
    /// name in <c>$(bengy ...)</c> would end with a carriage return in Git Bash.
    /// </summary>
    private static TextWriter Writer(bool redirected, Func<Stream> open, Func<TextWriter> terminal) =>
        redirected
            ? new StreamWriter(open(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false)) { AutoFlush = true, NewLine = "\n" }
            : terminal();
}

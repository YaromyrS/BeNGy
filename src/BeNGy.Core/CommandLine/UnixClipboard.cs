using System.ComponentModel;
using System.Diagnostics;
using System.Text;

namespace BeNGy.CommandLine;

/// <summary>
/// The clipboard on macOS and Linux, through the first of the usual programs that
/// is installed and works.
/// </summary>
public sealed class UnixClipboard(IReadOnlyList<(string Name, string[] Args)> programs) : ICommandClipboard
{
    public static UnixClipboard ForThisSystem() =>
        new(ProgramsFor(OperatingSystem.IsMacOS(), Environment.GetEnvironmentVariable("WAYLAND_DISPLAY")));

    internal static IReadOnlyList<(string Name, string[] Args)> ProgramsFor(bool isMac, string? waylandDisplay)
    {
        if (isMac) return [("pbcopy", [])];

        (string, string[])[] x11 = [("xclip", ["-selection", "clipboard"]), ("xsel", ["--clipboard", "--input"])];
        return string.IsNullOrEmpty(waylandDisplay) ? x11 : [("wl-copy", []), .. x11];
    }

    public bool TryCopy(string text, TextWriter error)
    {
        var problem = "install wl-clipboard or xclip.";
        foreach (var (name, args) in programs)
        {
            if (ProgramFinder.Find(name) is not { } file) continue;

            var start = new ProcessStartInfo(file)
            {
                UseShellExecute = false,
                RedirectStandardInput = true,
                StandardInputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
                // wl-copy and xclip stay in the background to serve the clipboard. With
                // this command's own output they would keep $(bengy -c ...) waiting.
                RedirectStandardOutput = true,
                RedirectStandardError = true,
            };
            foreach (var arg in args) start.ArgumentList.Add(arg);

            try
            {
                using var process = Process.Start(start)!;
                process.StandardInput.Write(text);
                process.StandardInput.Close();
                process.WaitForExit();
                if (process.ExitCode == 0) return true;
                // It failed, so nothing is left in the background to hold the pipe open.
                problem = $"{name}: {process.StandardError.ReadToEnd().Trim()}";
            }
            catch (Exception ex) when (ex is Win32Exception or IOException)
            {
                // Can't be started, or gone before it read its input: try the next one.
            }
        }

        error.WriteLine($"bengy: not copied: {problem}");
        return false;
    }
}

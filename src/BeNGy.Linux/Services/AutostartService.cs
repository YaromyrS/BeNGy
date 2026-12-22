using BeNGy.Helpers;
using BeNGy.Services.Interfaces;

namespace BeNGy.Linux.Services;

/// <summary>
/// "Start when you sign in" through an XDG autostart entry
/// (~/.config/autostart/io.github.yaromyrs.BeNGy.desktop), which GNOME, KDE
/// Plasma, Xfce, Cinnamon and the other desktops read at sign-in. The entry
/// starts BeNGy in the background.
/// </summary>
internal sealed class AutostartService : IStartupService
{
    private readonly string _entryPath;
    private readonly string _command;

    public AutostartService()
        : this(XdgPaths.AutostartDirectory, CurrentCommand())
    {
    }

    internal AutostartService(string autostartDirectory, string command)
    {
        _entryPath = Path.Combine(autostartDirectory, BeNGyApplication.Id + ".desktop");
        _command = command;
    }

    public bool IsStartWithWindows => File.Exists(_entryPath);

    public void SetStartWithWindows(bool enabled)
    {
        try
        {
            if (enabled)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_entryPath)!);
                File.WriteAllText(_entryPath, Entry(_command));
            }
            else
            {
                File.Delete(_entryPath);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // The switch shows the real state (IsStartWithWindows) afterwards.
            Console.Error.WriteLine($"BeNGy: could not change the autostart entry {_entryPath}: {ex.Message}");
        }
    }

    internal static string Entry(string command) =>
        $"""
        [Desktop Entry]
        Type=Application
        Name=BeNGy
        Exec={command} {BeNGyApplication.BackgroundOption}
        Icon={BeNGyApplication.Id}
        NoDisplay=true
        X-GNOME-Autostart-enabled=true

        """;

    /// <summary>
    /// This program as an Exec value: the apphost, or <c>dotnet bengy.dll</c>
    /// when started through dotnet.
    /// </summary>
    private static string CurrentCommand()
    {
        var process = Environment.ProcessPath ?? "bengy";
        return Path.GetFileNameWithoutExtension(process) == "dotnet"
            ? $"{Quote(process)} {Quote(typeof(AutostartService).Assembly.Location)}"
            : Quote(process);
    }

    /// <summary>
    /// Quotes an Exec argument per the Desktop Entry spec: inside double quotes,
    /// escape ", `, $ and \ with a backslash.
    /// </summary>
    internal static string Quote(string argument)
    {
        if (argument.Length > 0 && argument.All(c => char.IsLetterOrDigit(c) || "/._-+".Contains(c)))
            return argument;

        var escaped = argument
            .Replace("\\", "\\\\")
            .Replace("\"", "\\\"")
            .Replace("`", "\\`")
            .Replace("$", "\\$");
        return $"\"{escaped}\"";
    }
}

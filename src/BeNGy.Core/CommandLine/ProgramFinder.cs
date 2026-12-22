namespace BeNGy.CommandLine;

/// <summary>
/// Finds a program on PATH, and only there. Given a bare name, Windows and .NET
/// (on every system) look in the current folder first, and that is a repository
/// someone else may have put a "git" into.
/// </summary>
internal static class ProgramFinder
{
    public static string? Find(string name) => Find(name, Environment.GetEnvironmentVariable("PATH"));

    internal static string? Find(string name, string? path)
    {
        var fileName = OperatingSystem.IsWindows() ? name + ".exe" : name;
        return (path ?? string.Empty)
            .Split(Path.PathSeparator)
            .Select(folder => folder.Trim().Trim('"'))
            .Where(Path.IsPathFullyQualified)   // "" and "." mean the current folder
            .Select(folder => Path.Combine(folder, fileName))
            .FirstOrDefault(IsProgram);
    }

    private static bool IsProgram(string file)
    {
        if (!File.Exists(file)) return false;
        const UnixFileMode execute = UnixFileMode.UserExecute | UnixFileMode.GroupExecute | UnixFileMode.OtherExecute;
        return OperatingSystem.IsWindows() || (File.GetUnixFileMode(file) & execute) != 0;
    }
}

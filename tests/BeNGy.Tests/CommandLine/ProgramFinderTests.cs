using BeNGy.CommandLine;

namespace BeNGy.Tests.CommandLine;

/// <summary>
/// bengy runs inside repositories other people wrote: a "git" lying in the current
/// folder must never be the one that is started.
/// </summary>
public sealed class ProgramFinderTests : IDisposable
{
    private static readonly string FileName = OperatingSystem.IsWindows() ? "tool.exe" : "tool";
    private readonly string _root = Directory.CreateTempSubdirectory("bengy-path-").FullName;

    public void Dispose() => Directory.Delete(_root, recursive: true);

    [Fact]
    public void FindsTheFirstOneOnPath()
    {
        var first = AddProgram("first");
        AddProgram("second");

        Assert.Equal(first, ProgramFinder.Find("tool", PathOf("missing", "first", "second")));
    }

    [Fact]
    public void SkipsEmptyAndRelativeEntries()
    {
        var name = $"bengy-tool-{Guid.NewGuid():N}";
        var planted = Path.Combine(Environment.CurrentDirectory, OperatingSystem.IsWindows() ? name + ".exe" : name);
        File.Copy(AddProgram("source"), planted);
        try
        {
            Assert.Equal(planted, ProgramFinder.Find(name, Environment.CurrentDirectory));   // it could be found
            Assert.Null(ProgramFinder.Find(name, string.Join(Path.PathSeparator, "", ".", "\"\"", " ")));
        }
        finally
        {
            File.Delete(planted);
        }
    }

    [Fact]
    public void NotOnPath_IsNull()
    {
        Assert.Null(ProgramFinder.Find("tool", PathOf("missing")));
        Assert.Null(ProgramFinder.Find("tool", null));
    }

    [Fact]
    public void FileThatIsNotExecutable_IsSkipped()
    {
        if (OperatingSystem.IsWindows()) return;   // no such permission there
        var program = AddProgram("first");
        File.SetUnixFileMode(program, UnixFileMode.UserRead);
        var second = AddProgram("second");

        Assert.Equal(second, ProgramFinder.Find("tool", PathOf("first", "second")));
    }

    private string AddProgram(string folder)
    {
        var file = Path.Combine(Directory.CreateDirectory(Path.Combine(_root, folder)).FullName, FileName);
        File.WriteAllText(file, "");
        if (!OperatingSystem.IsWindows())
            File.SetUnixFileMode(file, UnixFileMode.UserRead | UnixFileMode.UserExecute);
        return file;
    }

    private string PathOf(params string[] folders) =>
        string.Join(Path.PathSeparator, folders.Select(f => Path.Combine(_root, f)));
}

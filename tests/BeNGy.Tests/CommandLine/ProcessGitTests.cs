using System.Diagnostics;
using BeNGy.CommandLine;

namespace BeNGy.Tests.CommandLine;

/// <summary>Runs the real git in throwaway repositories.</summary>
public sealed class ProcessGitTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("bengy-git-").FullName;
    private readonly StringWriter _error = new();

    public void Dispose()
    {
        // git makes its object files read-only, and Windows won't delete those.
        foreach (var file in Directory.EnumerateFiles(_folder, "*", SearchOption.AllDirectories))
            File.SetAttributes(file, FileAttributes.Normal);
        Directory.Delete(_folder, recursive: true);
    }

    [Theory]
    [InlineData("feature/PROJ-1_add-login")]
    [InlineData("feature/PROJ-1_додати-вхід")]
    public void CreatesTheBranchAndSwitchesToIt(string name)
    {
        CreateRepository();

        Assert.Equal(0, new ProcessGit(_folder).CreateBranch(name, _error));

        Assert.Equal(name, CurrentBranch());
        Assert.Equal("", _error.ToString());
    }

    [Fact]
    public void BranchExists_SaysSoAndStaysOnTheCurrentOne()
    {
        CreateRepository();
        Git("branch", "feature/x");

        Assert.NotEqual(0, new ProcessGit(_folder).CreateBranch("feature/x", _error));

        Assert.Equal("main", CurrentBranch());
        Assert.Contains("feature/x", _error.ToString());
    }

    [Fact]
    public void OutsideARepository_PassesOnWhatGitSays()
    {
        Assert.NotEqual(0, new ProcessGit(_folder).CreateBranch("feature/x", _error));

        Assert.Contains("not a git repository", _error.ToString());
    }

    [Fact]
    public void NameThatLooksLikeAnOption_IsNotTakenAsOne()
    {
        CreateRepository();

        Assert.NotEqual(0, new ProcessGit(_folder).CreateBranch("--detach", _error));

        Assert.Equal("main", CurrentBranch());
    }

    [Fact]
    public void GitIsMissing_SaysSo()
    {
        Assert.NotEqual(0, new ProcessGit(_folder, "bengy-no-such-git").CreateBranch("feature/x", _error));

        Assert.Contains("git", _error.ToString());
    }

    private void CreateRepository()
    {
        Git("init", "--quiet", "--initial-branch=main");
        Git("-c", "user.name=Test", "-c", "user.email=test@example.com", "-c", "commit.gpgsign=false",
            "commit", "--quiet", "--allow-empty", "-m", "first");
    }

    private string CurrentBranch() => Git("branch", "--show-current").Trim();

    private string Git(params string[] args)
    {
        var start = new ProcessStartInfo("git")
        {
            WorkingDirectory = _folder,
            RedirectStandardOutput = true,
            StandardOutputEncoding = System.Text.Encoding.UTF8,
        };
        foreach (var arg in args) start.ArgumentList.Add(arg);
        using var git = Process.Start(start)!;
        var output = git.StandardOutput.ReadToEnd();
        git.WaitForExit();
        Assert.Equal(0, git.ExitCode);
        return output;
    }
}

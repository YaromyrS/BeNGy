using BeNGy.CommandLine;

namespace BeNGy.Tests.CommandLine;

public class BranchCommandTests
{
    [Theory]
    [InlineData("feature/PROJ-123_add-user-login", "PROJ-123", "Add user login")]
    [InlineData("feature/PROJ-123_add-user-login", "PROJ-123", "Add", "user", "login")]
    [InlineData("feature/PROJ-123_add-user-login", "PROJ-123 Add user login")]   // pasted as one argument
    [InlineData("feature/add-user-login", "Add user login")]
    [InlineData("feature/PROJ-123", "PROJ-123")]
    [InlineData("feature/42_fix-it", "42", "Fix it")]
    [InlineData("bugfix/PROJ-9_crash", "-p", "bugfix", "PROJ-9", "Crash")]
    [InlineData("bugfix/PROJ-9_crash", "PROJ-9", "Crash", "--prefix=bugfix")]
    [InlineData("feature/gh_7_crash", "-t", "gh_7", "Crash")]
    [InlineData("feature/utf-8-support", "-t", "", "UTF-8", "support")]
    [InlineData("feature/-v-flag", "--", "-v", "flag")]
    [InlineData("feature/PROJ-5_додати-вхід", "PROJ-5", "Додати вхід")]
    public void PrintsTheBranchName(string expected, params string[] args)
    {
        var run = Run(args);

        Assert.Equal(expected + Environment.NewLine, run.Output);
        Assert.Equal("", run.Error);
        Assert.Equal(0, run.ExitCode);
    }

    [Fact]
    public void WithoutOptions_TouchesNeitherGitNorClipboard()
    {
        var run = Run("PROJ-1", "Add login");

        Assert.Empty(run.Git.Created);
        Assert.Empty(run.Clipboard.Copied);
    }

    [Fact]
    public void UsesTheSettings()
    {
        var settings = new BranchSettings("task", "snake_case", "_", "/", "");

        Assert.Equal("task_PROJ-1/add_login" + Environment.NewLine, Run(settings, "PROJ-1", "Add login").Output);
    }

    [Theory]
    [InlineData("Fix login?")]
    [InlineData("-b", "Fix login?")]
    [InlineData("-c", "Fix login?")]
    public void NameGitRefuses_SaysWhyAndDoesNothing(params string[] args)
    {
        var run = Run(args);

        Assert.Equal(1, run.ExitCode);
        Assert.Equal("", run.Output);
        Assert.Contains("feature/fix-login?", run.Error);
        Assert.Contains("'?'", run.Error);
        Assert.Empty(run.Git.Created);
        Assert.Empty(run.Clipboard.Copied);
    }

    [Theory]
    [InlineData]
    [InlineData("   ")]
    [InlineData("-p", "bugfix")]
    [InlineData("-x", "Add login")]
    [InlineData("--branchy", "Add login")]
    [InlineData("Add login", "-p")]
    [InlineData("-b=yes", "Add login")]
    public void WrongUsage_Returns2(params string[] args)
    {
        var run = Run(args);

        Assert.Equal(2, run.ExitCode);
        Assert.Equal("", run.Output);
        Assert.Contains("bengy --help", run.Error);
    }

    [Theory]
    [InlineData("-b")]
    [InlineData("--branch")]
    public void Branch_CreatesItAndPrintsTheName(string option)
    {
        var run = Run("PROJ-1", "Add login", option);

        Assert.Equal(["feature/PROJ-1_add-login"], run.Git.Created);
        Assert.Equal("feature/PROJ-1_add-login" + Environment.NewLine, run.Output);
        Assert.Equal(0, run.ExitCode);
    }

    [Fact]
    public void Branch_GitFails_Returns1AndCopiesNothing()
    {
        var run = Run(BranchSettings.Default, new FakeGit { ExitCode = 128 }, new FakeClipboard(), "-bc", "Add login");

        Assert.Equal(1, run.ExitCode);
        Assert.Equal("", run.Output);
        Assert.Empty(run.Clipboard.Copied);
    }

    [Theory]
    [InlineData("-c")]
    [InlineData("--copy")]
    public void Copy_CopiesTheName(string option)
    {
        var run = Run(option, "Add login");

        Assert.Equal(["feature/add-login"], run.Clipboard.Copied);
        Assert.Equal(0, run.ExitCode);
    }

    [Fact]
    public void Copy_Fails_Returns1ButStillPrintsTheName()
    {
        var run = Run(BranchSettings.Default, new FakeGit(), new FakeClipboard { Works = false }, "-c", "Add login");

        Assert.Equal(1, run.ExitCode);
        Assert.Equal("feature/add-login" + Environment.NewLine, run.Output);
    }

    [Fact]
    public void ShortOptions_CanBeJoined()
    {
        var run = Run("-bcp", "bugfix", "Crash");

        Assert.Equal(["bugfix/crash"], run.Git.Created);
        Assert.Equal(["bugfix/crash"], run.Clipboard.Copied);
    }

    [Theory]
    [InlineData("-h")]
    [InlineData("--help")]
    public void Help_IsPrintedToOutput(string option)
    {
        var run = Run("-b", "PROJ-1", option);

        Assert.Equal(0, run.ExitCode);
        Assert.StartsWith("Usage: bengy", run.Output);
        Assert.Empty(run.Git.Created);
    }

    [Fact]
    public void Version_IsPrintedToOutput()
    {
        var run = Run("--version");

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("bengy 1.2.3" + Environment.NewLine, run.Output);
    }

    private sealed record Result(int ExitCode, string Output, string Error, FakeGit Git, FakeClipboard Clipboard);

    private static Result Run(params string[] args) => Run(BranchSettings.Default, args);

    private static Result Run(BranchSettings settings, params string[] args) =>
        Run(settings, new FakeGit(), new FakeClipboard(), args);

    private static Result Run(BranchSettings settings, FakeGit git, FakeClipboard clipboard, params string[] args)
    {
        var output = new StringWriter();
        var error = new StringWriter();
        var exitCode = new BranchCommand(settings, git, clipboard, output, error, "1.2.3").Run(args);
        return new Result(exitCode, output.ToString(), error.ToString(), git, clipboard);
    }

    private sealed class FakeGit : ICommandGit
    {
        public int ExitCode { get; init; }
        public List<string> Created { get; } = [];

        public int CreateBranch(string name, TextWriter error)
        {
            Created.Add(name);
            return ExitCode;
        }
    }

    private sealed class FakeClipboard : ICommandClipboard
    {
        public bool Works { get; init; } = true;
        public List<string> Copied { get; } = [];

        public bool TryCopy(string text, TextWriter error)
        {
            Copied.Add(text);
            return Works;
        }
    }
}

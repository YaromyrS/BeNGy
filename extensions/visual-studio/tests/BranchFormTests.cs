using BeNGy.CommandLine;

namespace BeNGy.VisualStudio.Tests;

public class BranchFormTests
{
    [Fact]
    public void ShowsTheNameWhileTyping()
    {
        var changed = new List<string?>();
        var form = new BranchForm(BranchSettings.Default);
        form.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        form.Ticket = " PROJ-1 ";
        Assert.Equal("feature/PROJ-1", form.Name);
        form.Title = "Add login";
        Assert.Equal("feature/PROJ-1_add-login", form.Name);
        form.Prefix = "bugfix";
        Assert.Equal("bugfix/PROJ-1_add-login", form.Name);

        Assert.True(form.CanCreate);
        Assert.Contains(nameof(BranchForm.Name), changed);
    }

    [Fact]
    public void NothingTyped_IsNoMistakeButCannotBeCreated()
    {
        var form = new BranchForm(BranchSettings.Default);

        Assert.Equal("", form.Name);
        Assert.Equal("", form.Problem);
        Assert.False(form.CanCreate);
    }

    [Fact]
    public void SaysWhatGitWouldRefuse_InEnglishLikeTheRestOfTheWindow()
    {
        var form = new BranchForm(BranchSettings.Default) { Title = "Why?" };

        Assert.Equal("Invalid characters: '?'", form.Problem);
        Assert.False(form.CanCreate);

        form.Title = "Why";
        Assert.Equal("", form.Problem);
        Assert.True(form.CanCreate);
    }

    /// <summary>Visual Studio stops listening to a form once its window has closed.</summary>
    [Fact]
    public void Again_IsANewFormWithEverythingTheOldOneHad()
    {
        var form = new BranchForm(BranchSettings.Default) { Prefix = "bugfix", Ticket = "PROJ-1", Title = "Add login" };
        form.Refused("fatal: a branch named 'bugfix/PROJ-1_add-login' already exists");

        var again = form.Again();

        Assert.NotSame(form, again);
        Assert.Equal(("bugfix", "PROJ-1", "Add login"), (again.Prefix, again.Ticket, again.Title));
        Assert.Equal(form.Name, again.Name);
        Assert.Equal(form.Problem, again.Problem);
        again.Title = "Add login page";
        Assert.True(again.CanCreate);
    }

    [Fact]
    public void GitsAnswer_StaysUntilTheNameChanges()
    {
        var form = new BranchForm(BranchSettings.Default) { Title = "Add login" };

        form.Refused("fatal: a branch named 'feature/add-login' already exists\n");
        Assert.Equal("fatal: a branch named 'feature/add-login' already exists", form.Problem);

        form.Title = "Add login page";
        Assert.Equal("", form.Problem);
    }

    [Fact]
    public void OffersThePrefixesOfTheSettings_TheDefaultFirst()
    {
        var form = new BranchForm(BranchSettings.Default with { Prefix = "task", Prefixes = "feature,task,spike" });

        Assert.Equal(["task", "feature", "spike"], form.Prefixes);
        Assert.Equal("task", form.Prefix);
    }

    [Fact]
    public void VisualStudiosOwnSettingsComeFirst()
    {
        var app = BranchSettings.Default with { Prefix = "task", TitleFormat = "snake_case", TicketTitleSeparator = "-" };

        Assert.Equal(app, OwnSettings.Over(app, "", " ", "", "", ""));
        Assert.Equal(
            app with { Prefixes = "a,b", Prefix = "b", TitleFormat = "PascalCase", PrefixTicketSeparator = "_", TicketTitleSeparator = "/" },
            OwnSettings.Over(app, "a,b", "b", "PascalCase", "_", "/"));
    }
}

public sealed class RepositoryTests : IDisposable
{
    private readonly DirectoryInfo _root = Directory.CreateTempSubdirectory("bengy-vs-");

    public void Dispose() => _root.Delete(recursive: true);

    [Fact]
    public void FindsTheRepositoryAboveTheFolder()
    {
        var inside = _root.CreateSubdirectory("repo/src/app").FullName;
        Assert.False(Repository.Contains(inside));

        _root.CreateSubdirectory("repo/.git");
        Assert.True(Repository.Contains(inside));
        Assert.False(Repository.Contains(_root.FullName));
    }

    [Fact]
    public void AWorktreeHasAFileInstead()
    {
        File.WriteAllText(Path.Combine(_root.FullName, ".git"), "gitdir: elsewhere");
        Assert.True(Repository.Contains(_root.FullName));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void NoFolder_NoRepository(string? folder) => Assert.False(Repository.Contains(folder));
}

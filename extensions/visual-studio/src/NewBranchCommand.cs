using BeNGy.CommandLine;
using Microsoft.VisualStudio.Extensibility;
using Microsoft.VisualStudio.Extensibility.Commands;
using Microsoft.VisualStudio.Extensibility.Editor;
using Microsoft.VisualStudio.Extensibility.Shell;
using Microsoft.VisualStudio.ProjectSystem.Query;
using Microsoft.VisualStudio.RpcContracts.Notifications;

namespace BeNGy.VisualStudio;

/// <summary>Extensions | New Branch with BeNGy: asks for the name, creates the branch and switches to it.</summary>
[VisualStudioContribution]
internal sealed class NewBranchCommand : Command
{
    public override CommandConfiguration CommandConfiguration => new("%NewBranch.DisplayName%")
    {
        Placements = [CommandPlacement.KnownPlacements.ExtensionsMenu],
        Icon = new(ImageMoniker.KnownValues.Branch, IconSettings.IconAndText),
        TooltipText = "%NewBranch.Tooltip%",
    };

    public override async Task ExecuteCommandAsync(IClientContext context, CancellationToken cancellationToken)
    {
        if (await FindFolderAsync(context, cancellationToken) is not { } folder)
        {
            await Extensibility.Shell().ShowPromptAsync(
                "BeNGy found no Git repository. Open a solution or a file that is in one.", PromptOptions.OK, cancellationToken);
            return;
        }

        var form = new BranchForm(await OwnSettings.ReadAsync(Extensibility, cancellationToken));
        // The window can't keep its OK button from being pressed: it opens again until the name is good.
        while (await AskAsync(form, cancellationToken))
        {
            if (form.CanCreate)
            {
                using var answer = new StringWriter();
                var name = form.Name;
                if (await Task.Run(() => new ProcessGit(folder).CreateBranch(name, answer), cancellationToken) == 0) return;
                form.Refused(answer.ToString());
            }
            form = form.Again();
        }
    }

    private async Task<bool> AskAsync(BranchForm form, CancellationToken cancellationToken)
    {
        using var window = new BranchControl(form);
        return await Extensibility.Shell().ShowDialogAsync(
            window, "New Branch with BeNGy", new DialogOption(DialogButton.OKCancel, DialogResult.OK), cancellationToken) == DialogResult.OK;
    }

    /// <summary>The folder of the open solution, or else of the open file, if it is in a repository.</summary>
    private async Task<string?> FindFolderAsync(IClientContext context, CancellationToken cancellationToken)
    {
        var solutions = await Extensibility.Workspaces().QuerySolutionAsync(solution => solution.With(s => s.Directory), cancellationToken);
        var folder = solutions.FirstOrDefault()?.Directory;
        if (string.IsNullOrEmpty(folder) && await context.GetActiveTextViewAsync(cancellationToken) is { } view && view.Document.Uri.IsFile)
            folder = Path.GetDirectoryName(view.Document.Uri.LocalPath);
        return Repository.Contains(folder) ? folder : null;
    }
}

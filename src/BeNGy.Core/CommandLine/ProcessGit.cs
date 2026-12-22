using System.ComponentModel;
using System.Diagnostics;
using System.Text;

namespace BeNGy.CommandLine;

/// <summary>Runs the user's git. What git has to say goes to the error writer.</summary>
public sealed class ProcessGit(string workingDirectory, string program = "git") : ICommandGit
{
    public int CreateBranch(string name, TextWriter error)
    {
        if (ProgramFinder.Find(program) is not { } file)
        {
            error.WriteLine($"bengy: {program} was not found on PATH.");
            return BranchCommand.Failed;
        }

        var start = new ProcessStartInfo(file)
        {
            WorkingDirectory = workingDirectory,
            UseShellExecute = false,
            RedirectStandardError = true,
            StandardErrorEncoding = Encoding.UTF8,
            // The command's own output is the branch name alone.
            RedirectStandardOutput = true,
        };
        // --quiet: no "Switched to a new branch", the name is printed anyway.
        foreach (var arg in new[] { "switch", "--quiet", "-c", name }) start.ArgumentList.Add(arg);

        try
        {
            using var git = Process.Start(start)!;
            git.OutputDataReceived += (_, _) => { };
            git.BeginOutputReadLine();
            error.Write(git.StandardError.ReadToEnd());
            git.WaitForExit();
            return git.ExitCode;
        }
        catch (Win32Exception ex)
        {
            error.WriteLine($"bengy: can't run git: {ex.Message}");
            return BranchCommand.Failed;
        }
    }
}

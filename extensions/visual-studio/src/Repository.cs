namespace BeNGy.VisualStudio;

internal static class Repository
{
    /// <summary>Is the folder, or one above it, a repository? In a worktree .git is a file.</summary>
    public static bool Contains(string? folder)
    {
        for (var parent = string.IsNullOrEmpty(folder) ? null : new DirectoryInfo(folder); parent is not null; parent = parent.Parent)
            if (Path.Exists(Path.Combine(parent.FullName, ".git"))) return true;
        return false;
    }
}

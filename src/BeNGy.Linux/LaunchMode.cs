using BeNGy.Helpers;

namespace BeNGy.Linux;

/// <summary>
/// On Linux <c>bengy</c> is both the app and the command: without arguments, or
/// with the app's own ones, it opens the window; with a ticket, a title or any
/// other option it prints a branch name (BranchProgram). A bengy: link, which the
/// desktop passes on from a browser, opens the window too.
/// </summary>
internal static class LaunchMode
{
    public static bool IsCommand(string[] args) => !args.All(IsAppOption);

    private static bool IsAppOption(string arg) =>
        arg == BeNGyApplication.BackgroundOption
        || AppLink.IsLink(arg)
        || arg.StartsWith("--gapplication-", StringComparison.Ordinal);   // GApplication's, for D-Bus activation
}

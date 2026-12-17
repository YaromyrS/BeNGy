using AppKit;
using BeNGy.Helpers;

namespace BeNGy.Mac;

/// <summary>
/// Right to left for Arabic. AppleLanguages alone did not mirror the palette
/// (CI screenshot, 2026-12-17: the prefix stayed on the left), so the views
/// that arrange others are set explicitly. Leave out views that must read
/// left to right in every language, such as the ticket and the branch name.
/// </summary>
internal static class LayoutDirection
{
    public static void Apply(params NSView[] views)
    {
        if (!AppLanguages.IsRightToLeft) return;
        foreach (var view in views)
            view.UserInterfaceLayoutDirection = NSUserInterfaceLayoutDirection.RightToLeft;
    }
}

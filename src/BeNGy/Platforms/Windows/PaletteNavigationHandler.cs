using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;
using Microsoft.UI.Xaml.Media.Animation;
using WinUIContentPresenter = Microsoft.UI.Xaml.Controls.ContentPresenter;
using WinUIPage = Microsoft.UI.Xaml.Controls.Page;

namespace BeNGy.Platforms.Windows;

/// <summary>
/// NavigationPage handler whose page switches never animate. MAUI passes a NULL
/// transition to its WinUI Frame for Push/PopAsync(animated: false), and WinUI
/// reads null as "use the default navigation transition": a frame capture
/// (2026-11-11) showed the old page fading out, then ~150 ms of an empty
/// palette and a fade-in of the new one, ~300 ms per switch. An explicit
/// SuppressNavigationTransitionInfo is WinUI's documented "no animation".
///
/// It also takes the old page out of its container before each switch. MAUI 8
/// leaves it there, and BeNGy shows the same two pages again and again: when
/// WinUI had not yet let go of the old container, putting the page into a new
/// one failed and ended the app (0xC000027B, seen about two seconds after
/// launch when Settings was opened and closed quickly). MAUI 9 has a fix of its
/// own (dotnet/maui, StackNavigationManager.OnNavigating).
/// </summary>
public class PaletteNavigationHandler : NavigationViewHandler
{
    protected override StackNavigationManager CreateNavigationManager() =>
        new NoAnimationNavigationManager(MauiContext ?? throw new InvalidOperationException("MauiContext not set"));

    private sealed class NoAnimationNavigationManager(IMauiContext context) : StackNavigationManager(context)
    {
        protected override NavigationTransitionInfo? GetNavigationTransition(NavigationRequest args) =>
            args.Animated ? base.GetNavigationTransition(args) : new SuppressNavigationTransitionInfo();

        public override void NavigateTo(NavigationRequest args)
        {
            // The same page on top means only the stack below it changed: it stays.
            var switchesPage = NavigationStack.Count > 0 && args.NavigationStack[^1] != NavigationStack[^1];
            if (switchesPage && NavigationFrame.Content is WinUIPage { Content: WinUIContentPresenter container })
                container.Content = null;

            base.NavigateTo(args);
        }
    }
}

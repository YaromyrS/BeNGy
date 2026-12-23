using AppKit;
using BeNGy.Helpers;
using BeNGy.Mac.Services;
using BeNGy.Models;
using BeNGy.Resources;
using BeNGy.Services;
using BeNGy.Services.Interfaces;
using BeNGy.ViewModels;
using Foundation;

namespace BeNGy.Mac;

/// <summary>
/// A menu bar app: the status item and the global hotkey open the palette.
/// Opening BeNGy again (Finder, Spotlight) opens it too: macOS runs one copy.
/// </summary>
[Register("AppDelegate")]
internal sealed class AppDelegate : NSApplicationDelegate
{
    // Apple event codes: 'prdt', 'lgit'.
    private const uint PropertyData = 0x70726474;
    private const uint LaunchedAsLoginItem = 0x6C676974;

    private readonly IPreferencesService _preferences;
    private MacThemeService? _theme;
    private CarbonHotkeyService? _hotkey;
    private MainViewModel? _viewModel;
    private PalettePanel? _palette;
    private NSStatusItem? _statusItem;
    private SettingsWindow? _settings;
    private bool _launchedAtLogin;

    public AppDelegate(IPreferencesService preferences) => _preferences = preferences;

    public override void WillFinishLaunching(NSNotification notification)
    {
        // Started by "Start when you sign in": stay in the menu bar.
        var launch = NSAppleEventManager.SharedAppleEventManager.CurrentAppleEvent;
        _launchedAtLogin = launch is not null
            && launch.EventID == AEEventID.OpenApplication
            && launch.ParamDescriptorForKeyword(PropertyData)?.EnumCodeValue() == LaunchedAsLoginItem;
    }

    public override void DidFinishLaunching(NSNotification notification)
    {
        var app = NSApplication.SharedApplication;
        app.ActivationPolicy = NSApplicationActivationPolicy.Accessory;
        app.MainMenu = MainMenu.Create(ShowSettings);

        _theme = new MacThemeService(_preferences);

        var windowService = new MacWindowService();
        _viewModel = new MainViewModel(
            new BranchNameGenerator(), new GitValidator(), new MacClipboardService(), windowService, _preferences);
        _palette = new PalettePanel(_viewModel);
        windowService.Attach(_palette);

        _statusItem = CreateStatusItem();

        _hotkey = new CarbonHotkeyService();
        _hotkey.HotkeyPressed += (_, _) => TogglePalette();
        _hotkey.RegisterHotkey(
            (HotkeyModifiers)_preferences.Get(PreferenceKeys.HotkeyModifiers, PreferenceKeys.HotkeyModifiersDefault),
            (HotkeyKey)_preferences.Get(PreferenceKeys.HotkeyKey, PreferenceKeys.HotkeyKeyDefault));

        if (!_launchedAtLogin)
            ShowPalette();
    }

    public override bool ApplicationShouldHandleReopen(NSApplication sender, bool hasVisibleWindows)
    {
        ShowPalette();
        return false;
    }

    /// <summary>A bengy: link (CFBundleURLTypes in Info.plist), at launch as well.</summary>
    public override void OpenUrls(NSApplication application, NSUrl[] urls)
    {
        if (urls.Select(url => AppLink.Parse(url.AbsoluteString)).FirstOrDefault(link => link is not null) is not { } link)
            return;
        _viewModel!.Fill(link);
        ShowPalette();
    }

    public override void WillTerminate(NSNotification notification) => _hotkey?.Dispose();

    private NSStatusItem CreateStatusItem()
    {
        var item = NSStatusBar.SystemStatusBar.CreateStatusItem(NSStatusItemLength.Variable);
        var image = NSImage.GetSystemSymbol("arrow.triangle.branch", "BeNGy");
        if (image is not null)
        {
            image.Template = true;
            item.Button.Image = image;
        }
        else
        {
            item.Button.Title = "BeNGy";
        }
        item.Button.ToolTip = "BeNGy";

        var menu = new NSMenu();
        menu.AddItem(new NSMenuItem(Strings.Tray_Open, (_, _) => ShowPalette()));
        menu.AddItem(new NSMenuItem(Strings.Tray_Settings, ",", (_, _) => ShowSettings()));
        menu.AddItem(NSMenuItem.SeparatorItem);
        menu.AddItem(new NSMenuItem(Strings.Tray_Exit, "q", (_, _) => NSApplication.SharedApplication.Terminate(this)));
        item.Menu = menu;
        return item;
    }

    private void TogglePalette()
    {
        if (_palette!.IsVisible)
            _viewModel!.DismissCommand.Execute(null);
        else
            ShowPalette();
    }

    private void ShowPalette()
    {
        _viewModel!.RefreshFromPreferences();
        Activate();
        _palette!.Present();
    }

    private void ShowSettings()
    {
        if (_settings is null)
        {
            var viewModel = new SettingsViewModel(_preferences, _theme!, _hotkey, new LoginItemService());
            _settings = new SettingsWindow(viewModel);
            _settings.WillClose += (_, _) =>
            {
                _settings = null;
                _viewModel!.RefreshFromPreferences();
            };
        }
        Activate();
        _settings.Center();
        _settings.MakeKeyAndOrderFront(this);
    }

    private static void Activate()
    {
        var app = NSApplication.SharedApplication;
        if (OperatingSystem.IsMacOSVersionAtLeast(14))
            app.Activate();
        else
            app.ActivateIgnoringOtherApps(true);
    }
}

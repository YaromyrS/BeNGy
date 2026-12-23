using BeNGy.Helpers;
using BeNGy.Linux.Services;
using BeNGy.Services;
using BeNGy.Services.Interfaces;
using BeNGy.ViewModels;

namespace BeNGy.Linux;

/// <summary>
/// One BeNGy per session: GApplication makes the first copy the primary one
/// over D-Bus, and running <c>bengy</c> again opens the palette of that copy.
/// This is how the shortcut works, since a Wayland app can't grab a global
/// key: the desktop's own shortcut runs <c>bengy</c>.
/// BeNGy keeps running with the palette hidden. On Wayland the app that copied
/// serves the clipboard, so the branch name stays pasteable.
/// </summary>
internal sealed class BeNGyApplication
{
    public const string Id = "io.github.yaromyrs.BeNGy";

    /// <summary>Start without opening the palette (start at sign-in).</summary>
    public const string BackgroundOption = "--background";

    private const string LinkAction = "open-link";

    private readonly IPreferencesService _preferences;
    private readonly Adw.Application _app;
    private AdwThemeService? _theme;
    private PaletteWindow? _palette;
    private MainViewModel? _viewModel;
    private bool _startHidden;
    private AppLink? _link;

    public BeNGyApplication(IPreferencesService preferences)
    {
        _preferences = preferences;
        _app = Adw.Application.New(Id, Gio.ApplicationFlags.DefaultFlags);
        _app.OnStartup += (_, _) => Startup();
        _app.OnActivate += (_, _) => Activate();
    }

    public int Run(string[] args)
    {
        _startHidden = args.Contains(BackgroundOption);

        // Signing in while BeNGy already runs: leave it alone.
        if (_startHidden && IsAlreadyRunning())
            return 0;

        if (args.FirstOrDefault(AppLink.IsLink) is { } link && AppLink.Parse(link) is not null)
            HandOver(link);

        // Our options aren't GApplication's: it gets no arguments.
        return _app.RunWithSynchronizationContext(null);
    }

    /// <summary>To the running copy, or to this one when there is none.</summary>
    private void HandOver(string link)
    {
        if (IsAlreadyRunning())
            _app.ActivateAction(LinkAction, GLib.Variant.NewString(link));
        else
            _link = AppLink.Parse(link);
    }

    private bool IsAlreadyRunning()
    {
        try
        {
            _app.Register(null);
            return _app.GetIsRemote();
        }
        catch (GLib.GException)
        {
            // No session bus: nothing to find, so this copy runs on its own.
            return false;
        }
    }

    private void Startup()
    {
        Gtk.Widget.SetDefaultDirection(AppLanguages.IsRightToLeft ? Gtk.TextDirection.Rtl : Gtk.TextDirection.Ltr);
        _theme = new AdwThemeService(_preferences);

        var windowService = new GtkWindowService();
        _viewModel = new MainViewModel(
            new BranchNameGenerator(), new GitValidator(), new GtkClipboardService(), windowService, _preferences);
        _palette = new PaletteWindow(_app, _viewModel);
        windowService.Attach(_palette.Window);

        AddAction("settings", OpenSettings, "<Control>comma");
        AddAction("quit", _app.Quit, "<Control>q");
        AddLinkAction();

        // Hidden is the normal state: keep running without a visible window.
        _app.Hold();
    }

    private void Activate()
    {
        if (_startHidden)
        {
            _startHidden = false;
            return;
        }
        if (_link is not null)
        {
            _viewModel!.Fill(_link);
            _link = null;
        }
        _palette!.Show();
    }

    private void OpenSettings()
    {
        _palette!.Show();
        var viewModel = new SettingsViewModel(_preferences, _theme!, hotkeyService: null, new AutostartService());
        SettingsWindow.Present(_palette.Window, viewModel, onClosed: _palette.Refresh);
    }

    /// <summary>Other copies call it over D-Bus; they activate this one right after.</summary>
    private void AddLinkAction()
    {
        var action = Gio.SimpleAction.New(LinkAction, GLib.VariantType.New("s"));
        action.OnActivate += (_, e) => _link = AppLink.Parse(e.Parameter?.GetString(out nuint _));
        _app.AddAction(action);
    }

    private void AddAction(string name, Action activate, string accelerator)
    {
        var action = Gio.SimpleAction.New(name, null);
        action.OnActivate += (_, _) => activate();
        _app.AddAction(action);
        _app.SetAccelsForAction("app." + name, [accelerator]);
    }
}

using System.ComponentModel;
using BeNGy.Resources;
using BeNGy.ViewModels;

namespace BeNGy.Linux;

/// <summary>
/// The palette: prefix, ticket and title in, the branch name out. Mirrors
/// <see cref="MainViewModel"/> both ways; the view model does all the work.
/// </summary>
internal sealed class PaletteWindow
{
    private const uint KeyEscape = 0xff1b;          // GDK_KEY_Escape
    private const uint KeyTab = 0xff09;             // GDK_KEY_Tab (Shift+Tab is ISO_Left_Tab)
    private const uint NoSelection = uint.MaxValue; // GTK_INVALID_LIST_POSITION

    private readonly MainViewModel _vm;
    private readonly Gtk.DropDown _prefix;
    private readonly Gtk.Entry _ticket;
    private readonly Gtk.Entry _title;
    private readonly Gtk.Label _preview;
    private readonly Gtk.Button _copy;
    private readonly Gtk.Label _warning;
    private string[] _prefixes = [];

    // Set while the view model's values are written into the widgets, so the
    // widgets' change signals don't write them back.
    private bool _syncing;

    public Adw.ApplicationWindow Window { get; }

    public PaletteWindow(Adw.Application app, MainViewModel vm)
    {
        _vm = vm;

        Window = Adw.ApplicationWindow.New(app);
        Window.SetTitle("BeNGy");
        Window.SetDefaultSize(560, -1);
        Window.SetResizable(false);

        var menu = Gio.Menu.New();
        menu.Append(Strings.Tray_Settings, "app.settings");
        menu.Append(Strings.Tray_Exit, "app.quit");
        var menuButton = Gtk.MenuButton.New();
        menuButton.SetIconName("open-menu-symbolic");
        menuButton.SetMenuModel(menu);
        menuButton.SetTooltipText(Strings.Common_Settings);
        var header = Adw.HeaderBar.New();
        header.PackEnd(menuButton);

        _prefix = Gtk.DropDown.NewFromStrings([]);
        _prefix.SetTooltipText(Strings.Palette_PrefixPicker);

        _ticket = Gtk.Entry.New();
        _ticket.SetPlaceholderText("PROJ-123");
        _ticket.SetTooltipText(Strings.Palette_TicketNumber);
        _ticket.SetHexpand(true);
        _ticket.SetDirection(Gtk.TextDirection.Ltr); // ticket keys are Latin in every language

        _title = Gtk.Entry.New();
        _title.SetPlaceholderText(Strings.Palette_TitlePlaceholder);
        _title.SetTooltipText(Strings.Palette_BranchTitle);

        var inputs = Gtk.Box.New(Gtk.Orientation.Horizontal, 8);
        inputs.Append(_prefix);
        inputs.Append(_ticket);

        _preview = Gtk.Label.New(string.Empty);
        _preview.AddCssClass("monospace");
        _preview.SetSelectable(true);
        _preview.SetHexpand(true);
        _preview.SetXalign(0);
        _preview.SetEllipsize(Pango.EllipsizeMode.Middle);
        _preview.SetDirection(Gtk.TextDirection.Ltr); // a branch name reads left to right

        _copy = Gtk.Button.NewWithLabel(vm.CopyButtonText);
        _copy.AddCssClass("suggested-action");
        _copy.SetTooltipText(Strings.Palette_CopyToClipboard);

        var output = Gtk.Box.New(Gtk.Orientation.Horizontal, 8);
        output.Append(_preview);
        output.Append(_copy);

        _warning = Gtk.Label.New(string.Empty);
        _warning.AddCssClass("warning");
        _warning.SetWrap(true);
        _warning.SetXalign(0);
        _warning.SetVisible(false);

        var body = Gtk.Box.New(Gtk.Orientation.Vertical, 12);
        body.SetMarginTop(6);
        body.SetMarginBottom(18);
        body.SetMarginStart(18);
        body.SetMarginEnd(18);
        body.Append(inputs);
        body.Append(_title);
        body.Append(output);
        body.Append(_warning);

        var view = Adw.ToolbarView.New();
        view.AddTopBar(header);
        view.SetContent(body);
        Window.SetContent(view);

        Wire();
        SyncPrefixes();
        SyncAll();
    }

    /// <summary>Shows the palette with the latest settings, focus in the ticket field.</summary>
    public void Show()
    {
        Refresh();
        Window.Present();
        _ticket.GrabFocus();
    }

    /// <summary>Picks up settings changes (prefixes, format, separators).</summary>
    public void Refresh() => _vm.RefreshFromPreferences();

    private void Wire()
    {
        _ticket.OnChanged += (_, _) => { if (!_syncing) _vm.TicketNumber = _ticket.GetText(); };
        _title.OnChanged += (_, _) => { if (!_syncing) _vm.Title = _title.GetText(); };
        _ticket.OnActivate += (_, _) => Copy();
        _title.OnActivate += (_, _) => Copy();
        _copy.OnClicked += (_, _) => Copy();

        _prefix.OnNotify += (_, args) =>
        {
            if (_syncing || args.Pspec.GetName() != "selected") return;
            var index = _prefix.GetSelected();
            if (index != NoSelection && index < _prefixes.Length)
                _vm.Prefix = _prefixes[index];
        };

        var keys = Gtk.EventControllerKey.New();
        keys.OnKeyPressed += (_, args) =>
        {
            if (args.Keyval != KeyEscape) return false;
            _vm.DismissCommand.Execute(null);
            return true;
        };
        Window.AddController(keys);

        // Tab from the ticket goes to the title in every language. GTK orders
        // Tab by position, and right to left (Arabic) that is the prefix first.
        var ticketKeys = Gtk.EventControllerKey.New();
        ticketKeys.OnKeyPressed += (_, args) =>
        {
            if (args.Keyval != KeyTab || (args.State & Gdk.ModifierType.ShiftMask) != 0) return false;
            _title.GrabFocus();
            return true;
        };
        _ticket.AddController(ticketKeys);

        // The title bar's close button hides, like Escape: BeNGy keeps running.
        Window.OnCloseRequest += (_, _) =>
        {
            _vm.DismissCommand.Execute(null);
            return true;
        };

        _vm.PropertyChanged += OnViewModelChanged;
        _vm.PrefixOptions.CollectionChanged += (_, _) => SyncPrefixes();
        _vm.CopyCommand.CanExecuteChanged += (_, _) => _copy.SetSensitive(_vm.CopyCommand.CanExecute(null));
    }

    private void Copy()
    {
        if (_vm.CopyCommand.CanExecute(null))
            _vm.CopyCommand.Execute(null);
    }

    private void OnViewModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(MainViewModel.Prefix):
                SyncPrefixSelection();
                break;
            case nameof(MainViewModel.TicketNumber):
                SyncText(_ticket, _vm.TicketNumber);
                break;
            case nameof(MainViewModel.Title):
                SyncText(_title, _vm.Title);
                break;
            case nameof(MainViewModel.GeneratedBranchName):
                _preview.SetLabel(_vm.GeneratedBranchName);
                break;
            case nameof(MainViewModel.ValidationMessage):
                _warning.SetLabel(_vm.ValidationMessage);
                _warning.SetVisible(!_vm.IsValid);
                break;
            case nameof(MainViewModel.CopyButtonText):
                _copy.SetLabel(_vm.CopyButtonText);
                break;
        }
    }

    private void SyncAll()
    {
        SyncPrefixSelection();
        SyncText(_ticket, _vm.TicketNumber);
        SyncText(_title, _vm.Title);
        _preview.SetLabel(_vm.GeneratedBranchName);
        _warning.SetLabel(_vm.ValidationMessage);
        _warning.SetVisible(!_vm.IsValid);
        _copy.SetLabel(_vm.CopyButtonText);
        _copy.SetSensitive(_vm.CopyCommand.CanExecute(null));
    }

    private void SyncPrefixes()
    {
        _prefixes = [.. _vm.PrefixOptions];
        Sync(() => _prefix.SetModel(Gtk.StringList.New(_prefixes)));
        SyncPrefixSelection();
    }

    private void SyncPrefixSelection()
    {
        var index = Array.IndexOf(_prefixes, _vm.Prefix);
        Sync(() => _prefix.SetSelected(index >= 0 ? (uint)index : NoSelection));
    }

    private void SyncText(Gtk.Entry entry, string text)
    {
        if (entry.GetText() != text)
            Sync(() => entry.SetText(text));
    }

    private void Sync(Action write)
    {
        _syncing = true;
        try { write(); }
        finally { _syncing = false; }
    }
}

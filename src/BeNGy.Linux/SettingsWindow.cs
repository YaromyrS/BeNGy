using BeNGy.Resources;
using BeNGy.ViewModels;

namespace BeNGy.Linux;

/// <summary>
/// Settings in a window of their own: a libadwaita preferences page. (An
/// AdwDialog would open inside the palette, which is too small for it.)
/// Every change is saved at once by <see cref="SettingsViewModel"/>.
/// </summary>
internal static class SettingsWindow
{
    private const uint KeyEscape = 0xff1b; // GDK_KEY_Escape

    /// <summary>The command a desktop shortcut runs to open the palette.</summary>
    public const string Command = "bengy";

    public static void Present(Gtk.Window parent, SettingsViewModel vm, Action onClosed)
    {
        var page = Adw.PreferencesPage.New();

        var branches = Group(Strings.Settings_SectionBranchGeneration);
        branches.Add(Combo(Strings.Settings_DefaultPrefix, [.. vm.AvailablePrefixes], vm.DefaultPrefix, v => vm.DefaultPrefix = v));
        branches.Add(Combo(Strings.Settings_TitleFormat, [.. vm.AvailableTitleFormats], vm.SelectedTitleFormat, v => vm.SelectedTitleFormat = v));
        var separatorLabels = SeparatorLabels(vm.AvailableSeparators);
        branches.Add(Combo(Strings.Settings_PrefixTicketSeparator, [.. vm.AvailableSeparators], vm.PrefixTicketSeparator, v => vm.PrefixTicketSeparator = v, separatorLabels));
        branches.Add(Combo(Strings.Settings_TicketTitleSeparator, [.. vm.AvailableSeparators], vm.TicketTitleSeparator, v => vm.TicketTitleSeparator = v, separatorLabels));
        page.Add(branches);

        // No hotkey of our own here: the desktop's keyboard settings run the command.
        var hotkey = Group(Strings.Settings_SectionGlobalHotkey);
        hotkey.SetDescription(string.Format(Strings.Settings_HotkeyCommandHint, Command));
        page.Add(hotkey);

        var appearance = Group(Strings.Settings_SectionAppearance);
        appearance.Add(Combo(Strings.Settings_Theme, [.. vm.AvailableThemes], vm.SelectedThemeString, v => vm.SelectedThemeString = v));
        var languages = vm.Languages.ToArray();
        var language = Combo(Strings.Settings_Language, languages.Select(l => l.Label).ToArray(), vm.SelectedLanguage.Label,
            label => vm.SelectedLanguage = languages.First(l => l.Label == label));
        vm.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(SettingsViewModel.IsLanguageRestartNeeded))
                language.SetSubtitle(vm.IsLanguageRestartNeeded ? Strings.Settings_LanguageRestart : string.Empty);
        };
        appearance.Add(language);
        page.Add(appearance);

        var startup = Group(Strings.Settings_SectionStartup);
        var atLogin = Adw.SwitchRow.New();
        atLogin.SetTitle(Strings.Settings_StartAtLogin);
        atLogin.SetActive(vm.StartWithWindows);
        atLogin.OnNotify += (_, args) =>
        {
            if (args.Pspec.GetName() != "active") return;
            vm.StartWithWindows = atLogin.GetActive();
            if (atLogin.GetActive() != vm.StartWithWindows)
                atLogin.SetActive(vm.StartWithWindows); // the autostart file couldn't be written
        };
        startup.Add(atLogin);
        page.Add(startup);

        var behavior = Group(Strings.Settings_SectionBehavior);
        var delays = vm.DelayOptions.ToArray();
        behavior.Add(Combo(Strings.Settings_AutoCloseDelay, delays.Select(d => d.Label).ToArray(), vm.SelectedDelayOption.Label,
            label => vm.SelectedDelayOption = delays.First(d => d.Label == label)));
        page.Add(behavior);

        var view = Adw.ToolbarView.New();
        view.AddTopBar(Adw.HeaderBar.New());
        view.SetContent(page);

        var window = Adw.Window.New();
        window.SetTitle(Strings.Common_Settings);
        window.SetDefaultSize(520, 640);
        window.SetTransientFor(parent);
        window.SetContent(view);

        var keys = Gtk.EventControllerKey.New();
        keys.OnKeyPressed += (_, args) =>
        {
            if (args.Keyval != KeyEscape) return false;
            window.Close();
            return true;
        };
        window.AddController(keys);

        window.OnCloseRequest += (_, _) =>
        {
            onClosed();
            return false; // close as usual
        };
        window.Present();
    }

    private static Adw.PreferencesGroup Group(string title)
    {
        var group = Adw.PreferencesGroup.New();
        group.SetTitle(title);
        return group;
    }

    /// <summary>
    /// The separators as the rows show them. AdwComboRow (libadwaita 1.5)
    /// leaves a one-character value such as "/" blank in the row itself;
    /// with spaces around it, it shows.
    /// </summary>
    private static string[] SeparatorLabels(IEnumerable<string> separators) =>
        [.. separators.Select(s => $"  {s}  ")];

    /// <summary>
    /// A drop-down row over <paramref name="items"/>, shown as
    /// <paramref name="labels"/> when given; reports the chosen item.
    /// </summary>
    private static Adw.ComboRow Combo(string title, string[] items, string selected, Action<string> changed, string[]? labels = null)
    {
        var row = Adw.ComboRow.New();
        row.SetTitle(title);
        row.SetModel(Gtk.StringList.New(labels ?? items));
        var index = Array.IndexOf(items, selected);
        if (index >= 0) row.SetSelected((uint)index);
        row.OnNotify += (_, args) =>
        {
            if (args.Pspec.GetName() != "selected") return;
            var chosen = row.GetSelected();
            if (chosen < items.Length) changed(items[chosen]);
        };
        return row;
    }
}

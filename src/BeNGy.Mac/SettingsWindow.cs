using AppKit;
using BeNGy.Resources;
using BeNGy.ViewModels;
using CoreGraphics;

namespace BeNGy.Mac;

/// <summary>
/// Settings in a standard window: one row per setting, saved at once by
/// <see cref="SettingsViewModel"/>.
/// </summary>
internal sealed class SettingsWindow : NSWindow
{
    public SettingsWindow(SettingsViewModel vm)
        : base(new CGRect(0, 0, 520, 420), NSWindowStyle.Titled | NSWindowStyle.Closable, NSBackingStore.Buffered, false)
    {
        Title = Strings.Common_Settings;
        ReleaseWhenClosed(false); // AppDelegate drops its reference on close

        var languages = vm.Languages.ToArray();
        var restartNote = NSTextField.CreateLabel(Strings.Settings_LanguageRestart);
        restartNote.TextColor = NSColor.SecondaryLabel;
        restartNote.Hidden = !vm.IsLanguageRestartNeeded;
        vm.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(SettingsViewModel.IsLanguageRestartNeeded))
                restartNote.Hidden = !vm.IsLanguageRestartNeeded;
        };

        var hotkey = NSTextField.CreateLabel(vm.HotkeyDisplay);
        var hotkeyError = NSTextField.CreateWrappingLabel(vm.HotkeyError);
        hotkeyError.TextColor = NSColor.SystemOrange;
        hotkeyError.Hidden = string.IsNullOrEmpty(vm.HotkeyError);

        var atLogin = new NSSwitch { State = vm.StartWithWindows ? 1 : 0 };
        atLogin.Activated += (_, _) =>
        {
            vm.StartWithWindows = atLogin.State == 1;
            atLogin.State = vm.StartWithWindows ? 1 : 0; // macOS can refuse
        };

        var delays = vm.DelayOptions.ToArray();

        var grid = NSGridView.Create(new NSView[][]
        {
            Header(Strings.Settings_SectionBranchGeneration),
            Row(Strings.Settings_DefaultPrefix, Popup([.. vm.AvailablePrefixes], vm.DefaultPrefix, v => vm.DefaultPrefix = v)),
            Row(Strings.Settings_TitleFormat, Popup([.. vm.AvailableTitleFormats], vm.SelectedTitleFormat, v => vm.SelectedTitleFormat = v)),
            Row(Strings.Settings_PrefixTicketSeparator, Popup([.. vm.AvailableSeparators], vm.PrefixTicketSeparator, v => vm.PrefixTicketSeparator = v)),
            Row(Strings.Settings_TicketTitleSeparator, Popup([.. vm.AvailableSeparators], vm.TicketTitleSeparator, v => vm.TicketTitleSeparator = v)),
            Header(Strings.Settings_SectionGlobalHotkey),
            Row(Strings.Settings_SummonHotkey, hotkey),
            Row(string.Empty, hotkeyError),
            Header(Strings.Settings_SectionAppearance),
            Row(Strings.Settings_Theme, Popup([.. vm.AvailableThemes], vm.SelectedThemeString, v => vm.SelectedThemeString = v)),
            Row(Strings.Settings_Language, Popup(languages.Select(l => l.Label).ToArray(), vm.SelectedLanguage.Label,
                label => vm.SelectedLanguage = languages.First(l => l.Label == label))),
            Row(string.Empty, restartNote),
            Header(Strings.Settings_SectionStartup),
            Row(Strings.Settings_StartAtLogin, atLogin),
            Header(Strings.Settings_SectionBehavior),
            Row(Strings.Settings_AutoCloseDelay, Popup(delays.Select(d => d.Label).ToArray(), vm.SelectedDelayOption.Label,
                label => vm.SelectedDelayOption = delays.First(d => d.Label == label))),
        });
        grid.RowSpacing = 10;
        grid.ColumnSpacing = 16;
        grid.GetColumn(0).X = NSGridCellPlacement.Trailing;
        grid.TranslatesAutoresizingMaskIntoConstraints = false;
        LayoutDirection.Apply(grid);

        var content = ContentView!;
        content.AddSubview(grid);
        NSLayoutConstraint.ActivateConstraints([
            grid.LeadingAnchor.ConstraintEqualTo(content.LeadingAnchor, 24),
            grid.TrailingAnchor.ConstraintLessThanOrEqualTo(content.TrailingAnchor, -24),
            grid.TopAnchor.ConstraintEqualTo(content.TopAnchor, 20),
            grid.BottomAnchor.ConstraintEqualTo(content.BottomAnchor, -20),
        ]);
    }

    private static NSView[] Header(string title)
    {
        var label = NSTextField.CreateLabel(title);
        label.Font = NSFont.BoldSystemFontOfSize(NSFont.SystemFontSize)!;
        return [label, NSGridCell.EmptyContentView];
    }

    private static NSView[] Row(string title, NSView control) =>
        [title.Length > 0 ? NSTextField.CreateLabel(title) : NSGridCell.EmptyContentView, control];

    /// <summary>A pop-up button over <paramref name="items"/>; reports the chosen item.</summary>
    private static NSPopUpButton Popup(string[] items, string selected, Action<string> changed)
    {
        var popup = new NSPopUpButton(CGRect.Empty, false);
        popup.AddItems(items);
        var index = Array.IndexOf(items, selected);
        if (index >= 0) popup.SelectItem(index);
        popup.Activated += (_, _) =>
        {
            var chosen = (int)popup.IndexOfSelectedItem;
            if (chosen >= 0 && chosen < items.Length) changed(items[chosen]);
        };
        return popup;
    }
}

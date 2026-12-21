using BeNGy.Helpers;
using System.Globalization;
using BeNGy.Models;
using BeNGy.Resources;
using BeNGy.Services.Interfaces;

namespace BeNGy.ViewModels;

/// <summary>
/// ViewModel for the Settings page. All settings auto-save on change.
/// Covers Stories 6.2 (prefix), 6.3 (hotkey), 6.4 (theme), 6.5 (startup),
/// 6.6 (start minimized), 6.7 (auto-close delay).
/// </summary>
public partial class SettingsViewModel : BaseViewModel
{
    private readonly IPreferencesService _preferences;
    private readonly IHotkeyService? _hotkeyService;
    private readonly IThemeService _themeService;
    private readonly IStartupService? _startupService;

    public SettingsViewModel(
        IPreferencesService preferences,
        IThemeService themeService,
        IHotkeyService? hotkeyService = null,
        IStartupService? startupService = null)
    {
        _preferences = preferences;
        _themeService = themeService;
        _hotkeyService = hotkeyService;
        _startupService = startupService;

        // Load saved values
        AvailablePrefixes = new ObservableCollection<string>(Services.PrefixCatalog.Load(_preferences));
        _defaultPrefix = _preferences.Get(PreferenceKeys.DefaultPrefix, PreferenceKeys.DefaultPrefixValue);
        _selectedThemeString = ThemeLabel(_themeService.CurrentTheme);
        _startWithWindows = _startupService?.IsStartWithWindows ?? false;
        _startMinimized = _preferences.Get(PreferenceKeys.StartMinimized, PreferenceKeys.StartMinimizedDefault);

        var savedDelay = _preferences.Get(PreferenceKeys.AutoCloseDelayMs, PreferenceKeys.AutoCloseDelayMsDefault);
        _selectedDelayOption = DelayOptions.FirstOrDefault(d => d.Value == savedDelay) ?? DelayOptions[2]; // "Normal"

        // Hotkey display
        var mods = (HotkeyModifiers)_preferences.Get(PreferenceKeys.HotkeyModifiers, PreferenceKeys.HotkeyModifiersDefault);
        var key = (HotkeyKey)_preferences.Get(PreferenceKeys.HotkeyKey, PreferenceKeys.HotkeyKeyDefault);
        _hotkeyDisplay = BeNGy.Helpers.HotkeyFormattingHelper.FormatHotkey(mods, key);

        // Story M2: If hotkey failed during startup, show error in VM immediately
        HotkeyError = RegistrationStatusMessage();

        // Formatting
        _selectedTitleFormat = _preferences.Get(PreferenceKeys.TitleFormat, PreferenceKeys.TitleFormatDefault);
        _prefixTicketSeparator = _preferences.Get(PreferenceKeys.PrefixTicketSeparator, PreferenceKeys.PrefixTicketSeparatorDefault);
        _ticketTitleSeparator = _preferences.Get(PreferenceKeys.TicketTitleSeparator, PreferenceKeys.TicketTitleSeparatorDefault);

        // Language: the saved choice, which may not be on screen yet. The
        // user's own languages come first, so nobody scrolls through 39.
        var savedLanguage = _preferences.Get(PreferenceKeys.Language, PreferenceKeys.LanguageDefault);
        var (mine, others) = AppLanguages.InPickerGroups(AppLanguages.SystemLanguages);
        Languages = new ObservableCollection<LanguageOption>(
            [new LanguageOption(string.Empty, Strings.Settings_LanguageSystem), .. mine, .. others]);
        OtherLanguagesStart = 1 + mine.Count;
        _selectedLanguage = Languages.FirstOrDefault(l => l.Code == savedLanguage) ?? Languages[0];
        _isLanguageRestartNeeded = _selectedLanguage.Code != AppLanguages.Active;

        UpdateDelayLabel();
    }

    // ── Story 6.2: Default Prefix + user-managed prefix catalog ───

    public ObservableCollection<string> AvailablePrefixes { get; }

    [ObservableProperty]
    private string _defaultPrefix;

    partial void OnDefaultPrefixChanged(string value)
    {
        _preferences.Set(PreferenceKeys.DefaultPrefix, value);
    }

    [ObservableProperty]
    private string _newPrefix = string.Empty;

    /// <summary>Prefix manager is collapsed by default; a chevron row expands it.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PrefixChevron))]
    private bool _isPrefixListExpanded;

    /// <summary>Chevron glyph for the prefixes row: down = collapsed, up = expanded.</summary>
    public string PrefixChevron => IsPrefixListExpanded ? "" : "";

    [RelayCommand]
    private void TogglePrefixList() => IsPrefixListExpanded = !IsPrefixListExpanded;

    /// <summary>
    /// Adds the typed prefix to the catalog. Rejects empties and duplicates;
    /// git-rule validation happens naturally in the branch preview.
    /// </summary>
    [RelayCommand]
    private void AddPrefix()
    {
        var candidate = NewPrefix.Trim();
        if (candidate.Length == 0 || AvailablePrefixes.Contains(candidate))
            return;

        AvailablePrefixes.Add(candidate);
        Services.PrefixCatalog.Save(_preferences, AvailablePrefixes);
        NewPrefix = string.Empty;
    }

    /// <summary>
    /// Removes a prefix from the catalog. The last remaining prefix cannot be
    /// removed; removing the current default reassigns it to the first entry.
    /// </summary>
    [RelayCommand]
    private void RemovePrefix(string prefix)
    {
        if (AvailablePrefixes.Count <= 1) return;
        if (!AvailablePrefixes.Remove(prefix)) return;

        Services.PrefixCatalog.Save(_preferences, AvailablePrefixes);

        if (DefaultPrefix == prefix)
            DefaultPrefix = AvailablePrefixes[0];
    }

    // ── Story 6.3: Hotkey Configuration ───────────────────────────

    [ObservableProperty]
    private string _hotkeyDisplay;

    [ObservableProperty]
    private string _hotkeyError = string.Empty;

    [ObservableProperty]
    private bool _isCapturingHotkey;

    [ObservableProperty]
    private string _changeButtonText = Strings.Settings_Change;

    /// <summary>
    /// Re-reads state that can change outside the app (the Run key behind
    /// "Start with Windows"). The page is reused across opens, so its view model
    /// no longer starts fresh each time.
    /// </summary>
    public void RefreshExternalState()
    {
        StartWithWindows = _startupService?.IsStartWithWindows ?? false;
    }

    private string RegistrationStatusMessage() =>
        _hotkeyService is { IsRegistered: false }
            ? Strings.Hotkey_Unavailable
            : string.Empty;

    /// <summary>
    /// Toggles the hotkey capture mode.
    /// </summary>
    [RelayCommand]
    private void ChangeHotkey()
    {
        if (IsCapturingHotkey)
        {
            CancelHotkeyCapture();
            return;
        }

        IsCapturingHotkey = true;
        ChangeButtonText = Strings.Settings_Cancel;
        HotkeyError = string.Empty;   // the view shows the capture prompt itself

        // The CURRENT hotkey never reaches the page's key handler: the global
        // registration swallows it and raises HotkeyPressed instead. Pressing
        // it while capturing means "keep what I have", so it cancels.
        if (_hotkeyService is not null)
            _hotkeyService.HotkeyPressed += OnHotkeyPressedWhileCapturing;
    }

    /// <summary>
    /// Leaves capture mode without changing the hotkey. Safe to call when not
    /// capturing (the page calls it on leaving Settings).
    /// </summary>
    public void CancelHotkeyCapture()
    {
        if (!IsCapturingHotkey) return;
        EndHotkeyCapture();
        HotkeyError = RegistrationStatusMessage();
    }

    private void EndHotkeyCapture()
    {
        IsCapturingHotkey = false;
        ChangeButtonText = Strings.Settings_Change;
        if (_hotkeyService is not null)
            _hotkeyService.HotkeyPressed -= OnHotkeyPressedWhileCapturing;
    }

    private void OnHotkeyPressedWhileCapturing(object? sender, EventArgs e) => CancelHotkeyCapture();

    /// <summary>
    /// Processes a key down event from the view during capture mode.
    /// </summary>
    [RelayCommand]
    private void HandleCaptureKeyDown(object? e)
    {
        if (!IsCapturingHotkey || e is not (HotkeyModifiers mods, HotkeyKey key))
            return;

        // Esc cancels. (The current combination cancels via HotkeyPressed while it
        // is registered; if it reaches us here it is NOT registered, and pressing
        // it again is a retry, so it falls through to registration.)
        if (mods == HotkeyModifiers.None && key == HotkeyKey.Escape)
        {
            CancelHotkeyCapture();
            return;
        }

        // Validation: Must have at least one modifier
        if (mods == HotkeyModifiers.None)
        {
            HotkeyError = Strings.Hotkey_NeedsModifier;
            return;
        }

        // Attempt to register new hotkey
        var result = _hotkeyService?.RegisterHotkey(mods, key);

        if (result?.IsSuccess == true)
        {
            // Save to preferences
            _preferences.Set(PreferenceKeys.HotkeyModifiers, (int)mods);
            _preferences.Set(PreferenceKeys.HotkeyKey, (int)key);
            
            // Update UI
            HotkeyDisplay = BeNGy.Helpers.HotkeyFormattingHelper.FormatHotkey(mods, key);
            EndHotkeyCapture();
            HotkeyError = string.Empty;
        }
        else
        {
            HotkeyError = result?.ErrorMessage ?? Strings.Hotkey_RegisterFailed;
        }
    }

    // ── Story 6.4: Theme Selection ────────────────────────────────

    private static readonly BeNGyTheme[] ThemeOrder = [BeNGyTheme.Light, BeNGyTheme.Dark, BeNGyTheme.System];

    private static string ThemeLabel(BeNGyTheme theme) => theme switch
    {
        BeNGyTheme.Light => Strings.Theme_Light,
        BeNGyTheme.Dark => Strings.Theme_Dark,
        _ => Strings.Theme_System,
    };

    /// <summary>Theme names in the interface language, in <see cref="ThemeOrder"/>.</summary>
    public ObservableCollection<string> AvailableThemes { get; } = new(ThemeOrder.Select(ThemeLabel));

    [ObservableProperty]
    private string _selectedThemeString;

    partial void OnSelectedThemeStringChanged(string value)
    {
        var index = AvailableThemes.IndexOf(value);
        if (index >= 0)
        {
            _themeService.SetTheme(ThemeOrder[index]);
        }
    }

    // ── Interface language ────────────────────────────────────────

    /// <summary>"System default" first, then every translation under its own name.</summary>
    public ObservableCollection<LanguageOption> Languages { get; }

    /// <summary>
    /// Index in <see cref="Languages"/> of the first language that is not one
    /// of the system's: the pickers draw a separator above it. Equal to the
    /// count when every translation is a system language.
    /// </summary>
    public int OtherLanguagesStart { get; }

    [ObservableProperty]
    private LanguageOption _selectedLanguage;

    /// <summary>
    /// True while the chosen language differs from the one on screen. The
    /// settings page is built anew on every visit, so this compares with the
    /// language applied at startup, not with the saved choice.
    /// </summary>
    [ObservableProperty]
    private bool _isLanguageRestartNeeded;

    partial void OnSelectedLanguageChanged(LanguageOption value)
    {
        _preferences.Set(PreferenceKeys.Language, value.Code);
        IsLanguageRestartNeeded = value.Code != AppLanguages.Active;
    }

    // ── Formatting Options (FR19, FR20, FR21) ──────────────────────

    public ObservableCollection<string> AvailableTitleFormats { get; } = new()
    {
        "kebab-case", "snake_case", "PascalCase"
    };

    public ObservableCollection<string> AvailableSeparators { get; } = new()
    {
        "-", "_", "/", "."
    };

    [ObservableProperty]
    private string _selectedTitleFormat;

    [ObservableProperty]
    private string _prefixTicketSeparator;

    [ObservableProperty]
    private string _ticketTitleSeparator;

    partial void OnSelectedTitleFormatChanged(string value) => _preferences.Set(PreferenceKeys.TitleFormat, value);
    partial void OnPrefixTicketSeparatorChanged(string value) => _preferences.Set(PreferenceKeys.PrefixTicketSeparator, value);
    partial void OnTicketTitleSeparatorChanged(string value) => _preferences.Set(PreferenceKeys.TicketTitleSeparator, value);

    // ── Story 6.5: Start with Windows ─────────────────────────────

    [ObservableProperty]
    private bool _startWithWindows;

    partial void OnStartWithWindowsChanged(bool value)
    {
        _startupService?.SetStartWithWindows(value);

        // Windows can refuse (Store build: the user turned BeNGy off in Task
        // Manager's startup apps, which only they can undo). Show what is real.
        if (_startupService is not null && _startupService.IsStartWithWindows != value)
            StartWithWindows = _startupService.IsStartWithWindows;
    }

    // ── Story 6.6: Start Minimized ────────────────────────────────

    [ObservableProperty]
    private bool _startMinimized;

    partial void OnStartMinimizedChanged(bool value)
    {
        _preferences.Set(PreferenceKeys.StartMinimized, value);
    }

    // ── Story 6.7: Auto-Close Delay ───────────────────────────────

    public ObservableCollection<DelayOption> DelayOptions { get; } = new()
    {
        Delay(0, Strings.Delay_Instant),
        Delay(200, Strings.Delay_Fast),
        Delay(500, Strings.Delay_Normal),
        Delay(1000, Strings.Delay_Slow),
        Delay(1500, Strings.Delay_VerySlow)
    };

    private static DelayOption Delay(int ms, string speed) =>
        new(ms, string.Format(CultureInfo.CurrentCulture, Strings.Delay_Option, speed, ms), speed);

    [ObservableProperty]
    private DelayOption _selectedDelayOption;

    [ObservableProperty]
    private string _autoCloseDelayLabel = string.Empty;

    partial void OnSelectedDelayOptionChanged(DelayOption value)
    {
        _preferences.Set(PreferenceKeys.AutoCloseDelayMs, value.Value);
        UpdateDelayLabel();
    }

    private void UpdateDelayLabel()
    {
        AutoCloseDelayLabel = SelectedDelayOption.Value == 0
            ? Strings.Delay_ClosesInstantly
            : string.Format(CultureInfo.CurrentCulture, Strings.Delay_ClosesAfter, SelectedDelayOption.Value);
    }
}

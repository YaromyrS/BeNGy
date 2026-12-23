using BeNGy.Helpers;
using BeNGy.Models;
using BeNGy.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace BeNGy;

public partial class App : Application
{
	private readonly ITrayService? _trayService;
	private readonly IWindowService? _windowService;
	private readonly IHotkeyService? _hotkeyService;
	private readonly IPreferencesService? _preferences;
	private readonly IThemeService? _themeService;
	private readonly SingleInstanceManager? _singleInstance;
	private readonly ILogger<App>? _logger;
	private Window? _mainWindow;
	private bool _isExiting;

	public App(
		ITrayService? trayService = null,
		IWindowService? windowService = null,
		IHotkeyService? hotkeyService = null,
		IPreferencesService? preferences = null,
		IThemeService? themeService = null,
		SingleInstanceManager? singleInstance = null,
		ILogger<App>? logger = null)
	{
		InitializeComponent();
#if WINDOWS
		BeNGy.Platforms.Windows.SystemAccent.Apply(Resources);
#endif
		_trayService = trayService;
		_windowService = windowService;
		_hotkeyService = hotkeyService;
		_preferences = preferences;
		_themeService = themeService;
		_singleInstance = singleInstance;
		_logger = logger;

		if (_singleInstance != null)
		{
			_singleInstance.ActivationRequested += OnActivationRequested;
		}
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		var services = Handler?.MauiContext?.Services;
		var viewModel = services?.GetService<MainViewModel>()
			?? new MainViewModel(
				new BeNGy.Services.BranchNameGenerator(),
				new BeNGy.Services.GitValidator(),
				services?.GetService<IClipboardService>()!,
				services?.GetService<IWindowService>()!);

		var mainPage = new MainPage(viewModel, _windowService);
		var nav = new NavigationPage(mainPage)
		{
			// Arabic mirrors the layout; the pages inherit it.
			FlowDirection = AppLanguages.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight
		};
		// MainPage.OnAppearing picks the right compact surface (plain or
		// expanded-for-InfoBar) when Settings pops, so no hook is needed here.
		_mainWindow = new Window(nav) { Title = "BeNGy" };

		_mainWindow.Created += (_, _) => OnWindowCreated();

		return _mainWindow;
	}

	private void OnWindowCreated()
	{
		_logger?.LogInformation("BeNGy window created, initializing services...");

		InitializeWindowService();
		InitializeTray();
		InitializeHotkey();
		InitializeTheme();

		// Story 6.6: Start minimized check
		if (AppLink.Parse(LaunchLink) is { } link)
		{
			_ = OpenLinkAsync(link);
		}
		else if (ShouldStartMinimized())
		{
			_windowService?.HideWindow();
		}
		else
		{
			_windowService?.ShowWindow();
		}

		PrewarmSettingsPage();

		_logger?.LogInformation("BeNGy startup complete");
	}

	private void InitializeWindowService()
	{
#if WINDOWS
		if (_windowService is Platforms.Windows.WindowService winSvc && _mainWindow?.Handler?.PlatformView is Microsoft.UI.Xaml.Window nativeWindow)
		{
			winSvc.Initialize(nativeWindow);
			_logger?.LogDebug("WindowService initialized with native window");
		}
#endif
	}

	private void InitializeTray()
	{
		if (_trayService == null) return;

		_trayService.Initialize();
		_logger?.LogDebug("TrayService initialized, icon visible");

		_trayService.OpenRequested += (_, _) => _windowService?.ShowWindow();

		_trayService.SettingsRequested += (_, _) => OpenSettings();

		_trayService.ExitRequested += (_, _) => ExitApplication();
	}

	/// <summary>
	/// Registers the global hotkey and wires HotkeyPressed event.
	/// Reads hotkey from preferences (Story 6.3) or falls back to default Ctrl+Shift+B.
	/// On failure, shows balloon notification (Story 5.2).
	/// </summary>
	private void InitializeHotkey()
	{
		if (_hotkeyService == null) return;

		// Story 6.3: Load hotkey from preferences
		var modifiers = (HotkeyModifiers)(_preferences?.Get(
			PreferenceKeys.HotkeyModifiers,
			PreferenceKeys.HotkeyModifiersDefault) ?? PreferenceKeys.HotkeyModifiersDefault);

		var key = (HotkeyKey)(_preferences?.Get(
			PreferenceKeys.HotkeyKey,
			PreferenceKeys.HotkeyKeyDefault) ?? PreferenceKeys.HotkeyKeyDefault);

		var result = _hotkeyService.RegisterHotkey(modifiers, key);

		if (result.IsSuccess)
		{
			_hotkeyService.HotkeyPressed += OnHotkeyPressed;
			_logger?.LogInformation("Hotkey {Modifiers}+{Key} registered successfully", modifiers, key);
		}
		else
		{
			_logger?.LogWarning("Failed to register hotkey: {Error}", result.ErrorMessage);

			_trayService?.ShowBalloon(
				BeNGy.Resources.Strings.Hotkey_UnavailableTitle,
				string.Format(BeNGy.Resources.Strings.Hotkey_UnavailableBody, FormatHotkey(modifiers, key)));
		}
	}

	private void OnHotkeyPressed(object? sender, EventArgs e)
	{
		MainThread.BeginInvokeOnMainThread(() =>
		{
			_windowService?.ShowWindow();
		});
	}

	/// <summary>
	/// Story 6.4: Apply saved theme on startup.
	/// </summary>
	private void InitializeTheme()
	{
		if (_themeService is BeNGy.Services.ThemeService ts)
		{
			ts.ApplyCurrentTheme();
			_logger?.LogDebug("Theme applied: {Theme}", _themeService.CurrentTheme);
		}
	}

	/// <summary>
	/// Story 6.6: Decides whether to start minimized (see LaunchPolicy).
	/// </summary>
	private bool ShouldStartMinimized()
	{
		return _preferences is null
			? PreferenceKeys.StartMinimizedDefault
			: LaunchPolicy.StartsHidden(IsAutoStartLaunch(), _preferences);
	}

	/// <summary>
	/// The bengy: link this process was started with, if any. The Store build gets it
	/// as an argument too (uap3:Protocol Parameters in Package.appxmanifest).
	/// </summary>
	internal static string? LaunchLink => Environment.GetCommandLineArgs().Skip(1).FirstOrDefault(AppLink.IsLink);

	/// <summary>
	/// True when Windows started BeNGy at sign-in ("Start with Windows").
	/// </summary>
	internal static bool IsAutoStartLaunch()
	{
		// The installer builds' Run key passes --minimized.
		var autoStart = Environment.GetCommandLineArgs().Contains("--minimized");

#if WINDOWS
		// Store (MSIX) builds start with Windows through a StartupTask, which
		// passes no arguments: recognise the activation itself.
		autoStart |= Microsoft.Windows.AppLifecycle.AppInstance.GetCurrent().GetActivatedEventArgs().Kind
			== Microsoft.Windows.AppLifecycle.ExtendedActivationKind.StartupTask;
#endif

		return autoStart;
	}

	/// <summary>
	/// Opens the Settings page in the current window.
	/// </summary>
	internal void OpenSettings()
	{
		MainThread.BeginInvokeOnMainThread(async () =>
		{
			if (_mainWindow?.Page is not { } root || GetSettingsPage() is not { } settingsPage)
				return;

			// Already open (e.g. tray "Settings" while on it): one instance can't
			// be pushed twice.
			if (!root.Navigation.NavigationStack.Contains(settingsPage))
			{
				// Push without animation (a palette snaps, it doesn't slide) and
				// grow only once Settings has drawn: growing any earlier showed the
				// main page over a black area for ~100-200 ms (see FrameAwaiter).
				await root.Navigation.PushAsync(settingsPage, animated: false);
#if WINDOWS
				await Platforms.Windows.FrameAwaiter.RenderedAsync(settingsPage);
#endif
			}
			_windowService?.SetPaletteSize(PaletteSurface.Settings);
			_windowService?.ShowWindow();
		});
	}

	/// <summary>
	/// The Settings page is built once and reused: inflating it took 170-320 ms
	/// on EVERY open (measured 2026-11-11, Release barely faster than Debug) --
	/// one of the costs that made switching feel slow, next to the navigation
	/// animation (PaletteNavigationHandler) and the resize lag (FrameAwaiter).
	/// </summary>
	private SettingsPage? GetSettingsPage()
	{
		if (_settingsPage is null && Handler?.MauiContext?.Services.GetService<SettingsViewModel>() is { } settingsVm)
			_settingsPage = new SettingsPage(settingsVm, _windowService);
		return _settingsPage;
	}

	private SettingsPage? _settingsPage;

	/// <summary>
	/// Builds the Settings page and its native controls shortly after startup, so
	/// the FIRST open is not the cold one (measured: ~300 ms cold, ~140 ms after
	/// this prewarm, ~70 ms on later opens). The delay keeps the work off the
	/// startup path and the first summon.
	/// </summary>
	private void PrewarmSettingsPage()
	{
		_mainWindow?.Dispatcher.DispatchDelayed(TimeSpan.FromSeconds(2), () =>
		{
			if (GetSettingsPage() is { } page && _mainWindow?.Handler?.MauiContext is { } context && page.Handler is null)
				Microsoft.Maui.Platform.ElementExtensions.ToHandler(page, context);
		});
	}

	private void OnActivationRequested(object? sender, string message)
	{
		_logger?.LogDebug("Activation requested from second instance");
		if (AppLink.Parse(message) is { } link)
			_ = OpenLinkAsync(link);
		else
			_windowService?.ShowWindow();
	}

	/// <summary>
	/// Shows the palette with the link's ticket and title, from Settings as well.
	/// </summary>
	private async Task OpenLinkAsync(AppLink link)
	{
		if (_mainWindow?.Page is not NavigationPage { RootPage: MainPage { BindingContext: MainViewModel viewModel } } root)
			return;

		if (root.CurrentPage != root.RootPage)
			await root.PopToRootAsync(animated: false);
		viewModel.Fill(link);
		_windowService?.ShowWindow();
	}

	/// <summary>
	/// Performs a clean application shutdown with proper disposal order.
	/// </summary>
	internal void ExitApplication()
	{
		if (_isExiting) return;
		_isExiting = true;

		_logger?.LogInformation("BeNGy exiting...");

		try
		{
			if (_hotkeyService != null)
			{
				_hotkeyService.HotkeyPressed -= OnHotkeyPressed;
				_hotkeyService.Dispose();
			}
			_windowService?.HideWindow();
			_trayService?.Dispose();
			_singleInstance?.Dispose();
		}
		catch (Exception ex)
		{
			_logger?.LogError(ex, "Error during shutdown cleanup");
		}

		_logger?.LogInformation("BeNGy exit complete");
		Current?.Quit();
	}

	private static string FormatHotkey(HotkeyModifiers modifiers, HotkeyKey key)
	{
		return BeNGy.Helpers.HotkeyFormattingHelper.FormatHotkey(modifiers, key);
	}
}

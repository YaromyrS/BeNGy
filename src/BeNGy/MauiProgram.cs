using BeNGy.Helpers;
using BeNGy.Services;
using BeNGy.Services.Interfaces;
using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.LifecycleEvents;

namespace BeNGy;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		// Single-instance enforcement: acquire mutex before building the app
		var singleInstance = new SingleInstanceManager(
			"BeNGy_SingleInstance_20c5be2d",
			"BeNGy_Activation_20c5be2d",
			action => MainThread.BeginInvokeOnMainThread(action));
		// Started at sign-in while another copy runs (the Store and the installer
		// version both set to start with Windows): leave that copy in the tray
		// instead of opening its palette.
		if (!singleInstance.TryAcquire(signalExisting: !App.IsAutoStartLaunch(), message: App.LaunchLink ?? string.Empty))
		{
			// Another instance is already running.
			Environment.Exit(0);
			return null!; // Unreachable
		}

#if WINDOWS
		// Before anything reads Preferences. Unpackaged only: the Store build
		// keeps them in its package's own storage.
		if (AppInfo.Current.PackagingModel == AppPackagingModel.Unpackaged)
		{
			try
			{
				// MAUI's own path for unpackaged Preferences (UnpackagedPreferencesImplementation).
				LegacySettingsMigration.CopyIfMissing(
					LegacySettingsMigration.LegacyPreferencesPath,
					Path.Combine(FileSystem.AppDataDirectory, "..", "Settings", "preferences.dat"));
			}
			catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
			{
				// Settings start fresh, as they would have without the copy;
				// not worth refusing to start over.
				System.Diagnostics.Debug.WriteLine($"Could not carry over 1.1.1 settings: {ex}");
			}
		}
#endif

		// Before any view reads its strings.
#if WINDOWS
		// The languages in Windows Settings, for the language picker.
		AppLanguages.SystemLanguages = global::Windows.System.UserProfile.GlobalizationPreferences.Languages.ToArray();
#endif
		AppLanguages.Apply(Preferences.Default.Get(PreferenceKeys.Language, PreferenceKeys.LanguageDefault));

		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.UseMauiCommunityToolkit()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		builder.Services.AddSingleton(singleInstance);

		// Cross-platform services (Story 6.1)
		builder.Services.AddSingleton<IPreferencesService, PreferencesService>();
		builder.Services.AddSingleton<IThemeService, ThemeService>();

#if WINDOWS
		builder.Services.AddSingleton<ITrayService, BeNGy.Platforms.Windows.TrayService>();
		builder.Services.AddSingleton<IWindowService, BeNGy.Platforms.Windows.WindowService>();
		builder.Services.AddSingleton<IHotkeyService, BeNGy.Platforms.Windows.HotkeyService>();
		builder.Services.AddSingleton<IStartupService, BeNGy.Platforms.Windows.StartupService>();
#endif

		builder.Services.AddSingleton<IBranchNameGenerator, BranchNameGenerator>();
		builder.Services.AddSingleton<IGitValidator, GitValidator>();
		builder.Services.AddSingleton<IClipboardService, ClipboardService>();
		builder.Services.AddTransient<MainViewModel>();
		builder.Services.AddTransient<MainPage>();
		builder.Services.AddTransient<SettingsViewModel>();
		builder.Services.AddTransient<SettingsPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

#if WINDOWS
		// Starting in the tray, WindowService keeps the launch Activate() from
		// taking the foreground; MAUI raises OnLaunched right after it.
		builder.ConfigureLifecycleEvents(events => events.AddWindows(windows =>
			windows.OnLaunched((_, _) =>
				(IPlatformApplication.Current?.Services.GetService<IWindowService>()
					as BeNGy.Platforms.Windows.WindowService)?.EndLaunchActivation())));

		BeNGy.Platforms.Windows.FluentHandlers.Register();
		builder.ConfigureMauiHandlers(handlers =>
			handlers.AddHandler<NavigationPage, BeNGy.Platforms.Windows.PaletteNavigationHandler>());
#endif

		return builder.Build();
	}
}

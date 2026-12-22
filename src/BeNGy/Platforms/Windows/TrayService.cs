using BeNGy.Services.Interfaces;
using H.NotifyIcon.Core;
using Microsoft.Extensions.Logging;

namespace BeNGy.Platforms.Windows;

/// <summary>
/// Windows implementation of <see cref="ITrayService"/> using H.NotifyIcon.Core's
/// Win32 popup menu rather than the WinUI XAML flyout. The flyout variant hosts
/// its menu on a hidden XAML window, which is unreliable on unpackaged WinAppSDK
/// apps (menu items not responding); TrackPopupMenu has no such dependency.
/// <para>
/// The icon can't always be added right away: at sign-in BeNGy may start before
/// Explorer has a taskbar, and an Explorer restart drops every icon. BeNGy runs
/// without the icon then (the hotkey works) and adds it when the taskbar appears.
/// </para>
/// </summary>
public class TrayService : ITrayService
{
    private const int AddAttempts = 5;
    private static readonly TimeSpan AddRetryDelay = TimeSpan.FromSeconds(2);

    private readonly ILogger<TrayService> _logger;
    private readonly object _balloonGate = new();
    private (string Title, string Message)? _pendingBalloon;   // asked for before the icon was there
    private TrayIconWithContextMenu? _trayIcon;
    private System.Drawing.Icon? _icon;   // keeps the HICON alive for the tray's lifetime
    private volatile bool _disposed;

    public event EventHandler? OpenRequested;
    public event EventHandler? SettingsRequested;
    public event EventHandler? ExitRequested;

    public TrayService(ILogger<TrayService> logger)
    {
        _logger = logger;
    }

    public void Initialize()
    {
        if (_trayIcon != null) return;

        // The icon's GUID is hashed from this name, and Windows ties a tray GUID
        // to the executable's path (NOTIFYICONDATA guidItem). A Store (MSIX)
        // install moves to a new versioned folder on every update, so the path
        // is part of the seed or the icon could fail to appear after an update.
        _trayIcon = new TrayIconWithContextMenu($"BeNGy|{Environment.ProcessPath}")
        {
            ContextMenu = new PopupMenu
            {
                Items =
                {
                    // Bold "default action" styling is not available on a Win32
                    // menu; Open stays first, which is the convention that matters.
                    new PopupMenuItem(BeNGy.Resources.Strings.Tray_Open, (_, _) => Raise(OpenRequested)),
                    new PopupMenuItem(BeNGy.Resources.Strings.Tray_Settings, (_, _) => Raise(SettingsRequested)),
                    new PopupMenuSeparator(),
                    new PopupMenuItem(BeNGy.Resources.Strings.Tray_Exit, (_, _) => Raise(ExitRequested)),
                },
            },
        };

        _trayIcon.UpdateToolTip("BeNGy");

        // Load tray icon from embedded resources
        var iconStream = GetTrayIconStream();
        if (iconStream != null)
        {
            _icon = new System.Drawing.Icon(iconStream);
            _trayIcon.UpdateIcon(_icon.Handle);
        }

        // Double-click tray icon to show window (AC #3 of Story 1.4)
        _trayIcon.MessageWindow.MouseEventReceived += (_, e) =>
        {
            if (e.MouseEvent is MouseEvent.IconDoubleClick or MouseEvent.IconLeftDoubleClick)
                Raise(OpenRequested);
        };

        // TrayIconWithContextMenu.Create() would start this thread itself, but an
        // icon that can't be added throws on it, where nothing can catch it, and
        // that ended the app. It also ignores TaskbarCreated.
        var icon = _trayIcon;
        icon.MessageWindow.TaskbarCreated += (_, _) =>
        {
            icon.TryRemove();   // the new taskbar doesn't have it; this resets IsCreated
            AddIcon(icon);
        };
        new Thread(() =>
        {
            AddIcon(icon);
            WindowUtilities.RunMessageLoop();
            GC.KeepAlive(icon);   // owns the window procedure the loop calls
        })
        {
            IsBackground = true,
            Name = "BeNGy tray icon",
        }.Start();
    }

    /// <summary>
    /// Adds the icon to the taskbar. Runs on the tray thread only. The retries are
    /// for a taskbar that exists but is too busy to answer, as during sign-in; one
    /// that appears later announces itself with TaskbarCreated.
    /// </summary>
    private void AddIcon(TrayIconWithContextMenu icon)
    {
        for (var attempt = 1; !_disposed; attempt++)
        {
            try
            {
                ((TrayIcon)icon).Create();   // the base method: adds the icon on this thread
                break;
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Tray icon not added (attempt {Attempt} of {Attempts})", attempt, AddAttempts);
                if (attempt == AddAttempts) return;
                Thread.Sleep(AddRetryDelay);
            }
        }

        (string Title, string Message)? balloon;
        lock (_balloonGate)
        {
            balloon = _pendingBalloon;
            _pendingBalloon = null;
        }
        if (balloon is { } b) ShowBalloon(b.Title, b.Message);
    }

    /// <summary>
    /// Menu callbacks arrive on the tray's message-loop thread; every subscriber
    /// touches AppWindow/XAML, so marshal to the UI thread before raising.
    /// </summary>
    private void Raise(EventHandler? handler)
    {
        MainThread.BeginInvokeOnMainThread(() => handler?.Invoke(this, EventArgs.Empty));
    }

    private static Stream? GetTrayIconStream()
    {
        try
        {
            // Try to load from MAUI raw assets
            var task = FileSystem.OpenAppPackageFileAsync("trayicon.ico");
            task.Wait();
            return task.Result;
        }
        catch
        {
            return null;
        }
    }

    public void ShowIcon() => _trayIcon?.Show();

    public void HideIcon() => _trayIcon?.Hide();

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (_disposed) return;
        if (disposing)
        {
            _trayIcon?.TryRemove();
            _trayIcon?.Dispose();
            _trayIcon = null;
            _icon?.Dispose();
            _icon = null;
        }
        _disposed = true;
    }

    public void ShowBalloon(string title, string message)
    {
        lock (_balloonGate)
        {
            if (_trayIcon is not { IsCreated: true })
            {
                _pendingBalloon = (title, message);
                return;
            }
        }

        try
        {
            _trayIcon.ShowNotification(title, message, NotificationIcon.Info);
        }
        catch (InvalidOperationException ex)
        {
            // Explorer went away in between. The balloon is a courtesy, not worth the app.
            _logger.LogWarning(ex, "Tray notification not shown: {Title}", title);
        }
    }
}

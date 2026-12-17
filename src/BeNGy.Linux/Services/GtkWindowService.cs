using BeNGy.Services.Interfaces;

namespace BeNGy.Linux.Services;

/// <summary>
/// Shows and hides the palette window. Placement and size are the window
/// manager's business on Linux (Wayland doesn't let apps position windows),
/// so those calls do nothing.
/// </summary>
internal sealed class GtkWindowService : IWindowService
{
    private Gtk.Window? _window;

    public event EventHandler? Shown;

    public bool IsVisible => _window?.GetVisible() ?? false;

    /// <summary>The view model needs this service before the window exists.</summary>
    public void Attach(Gtk.Window window) => _window = window;

    public void ShowWindow()
    {
        _window?.Present();
        Shown?.Invoke(this, EventArgs.Empty);
    }

    public void HideWindow() => _window?.SetVisible(false);

    public void CenterOnScreen() { }

    public void SetPaletteSize(PaletteSurface surface) { }

    public void FitPaletteToContent(double contentHeight) { }
}

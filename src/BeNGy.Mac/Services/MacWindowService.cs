using BeNGy.Services.Interfaces;

namespace BeNGy.Mac.Services;

/// <summary>Shows and hides the palette panel. It sizes itself, so the size calls do nothing.</summary>
internal sealed class MacWindowService : IWindowService
{
    private PalettePanel? _panel;

    public event EventHandler? Shown;

    public bool IsVisible => _panel?.IsVisible ?? false;

    /// <summary>The view model needs this service before the panel exists.</summary>
    public void Attach(PalettePanel panel) => _panel = panel;

    public void ShowWindow()
    {
        _panel?.Present();
        Shown?.Invoke(this, EventArgs.Empty);
    }

    public void HideWindow() => _panel?.OrderOut(null);

    public void CenterOnScreen() => _panel?.Center();

    public void SetPaletteSize(PaletteSurface surface) { }

    public void FitPaletteToContent(double contentHeight) { }
}

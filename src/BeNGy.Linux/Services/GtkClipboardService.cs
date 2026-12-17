using BeNGy.Services.Interfaces;

namespace BeNGy.Linux.Services;

/// <summary>The desktop clipboard (Ctrl+V), not the X11 primary selection.</summary>
internal sealed class GtkClipboardService : IClipboardService
{
    public Task<bool> CopyToClipboardAsync(string text)
    {
        var display = Gdk.Display.GetDefault();
        if (display is null)
            return Task.FromResult(false);

        display.GetClipboard().SetText(text);
        return Task.FromResult(true);
    }
}

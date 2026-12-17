using AppKit;
using BeNGy.Services.Interfaces;

namespace BeNGy.Mac.Services;

internal sealed class MacClipboardService : IClipboardService
{
    public Task<bool> CopyToClipboardAsync(string text)
    {
        var pasteboard = NSPasteboard.GeneralPasteboard;
        pasteboard.ClearContents();
        return Task.FromResult(pasteboard.SetStringForType(text, NSPasteboardType.String.GetConstant()!));
    }
}

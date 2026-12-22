using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace BeNGy.CommandLine;

/// <summary>The Windows clipboard, for a program without a window.</summary>
[SupportedOSPlatform("windows")]
public sealed class WindowsClipboard : ICommandClipboard
{
    private const uint CF_UNICODETEXT = 13;
    private const uint GMEM_MOVEABLE = 0x0002;

    public bool TryCopy(string text, TextWriter error)
    {
        try
        {
            Copy(text);
            return true;
        }
        catch (Win32Exception ex)
        {
            error.WriteLine($"bengy: not copied: {ex.Message}");
            return false;
        }
    }

    private static void Copy(string text)
    {
        // Another program may have the clipboard open for a moment.
        for (var attempt = 1; !OpenClipboard(IntPtr.Zero); attempt++)
        {
            if (attempt == 10) throw new Win32Exception();
            Thread.Sleep(50);
        }

        try
        {
            if (!EmptyClipboard()) throw new Win32Exception();

            var characters = (text + '\0').ToCharArray();
            var memory = GlobalAlloc(GMEM_MOVEABLE, (nuint)(characters.Length * sizeof(char)));
            if (memory == IntPtr.Zero) throw new Win32Exception();
            Marshal.Copy(characters, 0, GlobalLock(memory), characters.Length);
            GlobalUnlock(memory);

            // Windows owns the memory once this succeeds.
            if (SetClipboardData(CF_UNICODETEXT, memory) == IntPtr.Zero)
            {
                var failure = new Win32Exception();
                GlobalFree(memory);
                throw failure;
            }
        }
        finally
        {
            CloseClipboard();
        }
    }

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool OpenClipboard(IntPtr newOwner);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool EmptyClipboard();

    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr SetClipboardData(uint format, IntPtr memory);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool CloseClipboard();

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr GlobalAlloc(uint flags, nuint bytes);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr GlobalLock(IntPtr memory);

    [DllImport("kernel32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GlobalUnlock(IntPtr memory);

    [DllImport("kernel32.dll")]
    private static extern IntPtr GlobalFree(IntPtr memory);
}

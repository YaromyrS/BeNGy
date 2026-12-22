using System.Diagnostics;
using System.Runtime.InteropServices;
using BeNGy.E2ETests.Helpers;
using Xunit.Abstractions;

namespace BeNGy.E2ETests.Tests;

/// <summary>
/// BeNGy without a taskbar, as when it starts with Windows before Explorer does,
/// and after Explorer restarts. Both used to cost the tray icon; the first one
/// ended the app.
/// </summary>
[Collection("BeNGy App")]
[Trait("Category", "E2E")]
[Trait("Requirement", "TrayIcon")]
public class TaskbarTests
{
    private readonly AppTestFixture _fixture;
    private readonly ITestOutputHelper _output;

    public TaskbarTests(AppTestFixture fixture, ITestOutputHelper output)
    {
        _fixture = fixture;
        _output = output;
        _fixture.ResetForTest();
    }

    [DisposableDesktopFact]
    public void NoTaskbarAtLaunch_AppRuns_IconComesWithTheTaskbar()
    {
        CloseTaskbar();
        Log("closed");
        try
        {
            var app = _fixture.LaunchApp();   // the second launch shows the palette
            Log("launched");
            Assert.True(_fixture.HasVisibleMainWindow(), "The palette should open without a taskbar.");
            Assert.False(app.HasExited, "BeNGy should keep running without a taskbar.");
        }
        finally
        {
            OpenTaskbar();
            Log("opened");
        }

        AssertTrayIconAppears();
    }

    [DisposableDesktopFact]
    public void ExplorerRestarts_IconComesBack()
    {
        _fixture.EnsureRunning();
        Assert.NotNull(_fixture.FindTrayIcon());

        CloseTaskbar();
        Log("closed");
        OpenTaskbar();
        Log("opened");

        AssertTrayIconAppears();
    }

    private void AssertTrayIconAppears()
    {
        FlaUI.Core.AutomationElements.AutomationElement? icon = null;
        AppTestFixture.WaitUntil(() =>
        {
            CloseSetupPage();
            return (icon = _fixture.FindTrayIcon(TimeSpan.FromSeconds(3))) is not null;
        }, TimeSpan.FromSeconds(30));
        if (icon is null) _fixture.CaptureDiagnostics("no-tray-icon");
        Assert.NotNull(icon);
    }

    /// <summary>
    /// On a new Windows account Explorer opens a full-screen "finish setting up your
    /// device" page every time it starts, and Windows shows no tray icons until that
    /// page is closed. CI machines have such accounts.
    /// </summary>
    private static void CloseSetupPage()
    {
        foreach (var page in Process.GetProcessesByName("WWAHost"))
            using (page) page.Kill();
    }

    private void Log(string step) => _output.WriteLine(
        $"{DateTime.Now:HH:mm:ss.fff} {step}: taskbar {FindWindow("Shell_TrayWnd", null)}, "
        + $"BeNGy [{string.Join(",", Process.GetProcessesByName("BeNGy").Select(p => p.Id))}], "
        + $"explorer [{string.Join(",", Process.GetProcessesByName("explorer").Select(p => p.Id))}]");

    /// <summary>
    /// Asks Explorer to exit, as "Exit Explorer" in the taskbar's menu does.
    /// Windows starts it again by itself only after a crash.
    /// </summary>
    private static void CloseTaskbar()
    {
        var taskbar = FindWindow("Shell_TrayWnd", null);
        if (taskbar == IntPtr.Zero) return;
        GetWindowThreadProcessId(taskbar, out var explorerId);
        using var explorer = Process.GetProcessById((int)explorerId);
        PostMessage(taskbar, WM_EXIT_EXPLORER, IntPtr.Zero, IntPtr.Zero);
        // The window goes first and the process a little later. An explorer.exe started
        // in between leaves the taskbar to the old one, so there would be none.
        Assert.True(explorer.WaitForExit(TimeSpan.FromSeconds(15)), "Explorer did not exit.");
        Assert.Equal(IntPtr.Zero, FindWindow("Shell_TrayWnd", null));
    }

    private static void OpenTaskbar()
    {
        // Through the shell: a direct child would inherit this process's output
        // pipe and keep "dotnet test" waiting for as long as Explorer runs.
        Process.Start(new ProcessStartInfo("explorer.exe") { UseShellExecute = true })?.Dispose();
        AppTestFixture.WaitUntil(() => FindWindow("Shell_TrayWnd", null) != IntPtr.Zero, TimeSpan.FromSeconds(30));
        Assert.NotEqual(IntPtr.Zero, FindWindow("Shell_TrayWnd", null));
    }

    private const uint WM_EXIT_EXPLORER = 0x5B4;   // WM_USER + 436

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr FindWindow(string className, string? windowName);

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool PostMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);
}

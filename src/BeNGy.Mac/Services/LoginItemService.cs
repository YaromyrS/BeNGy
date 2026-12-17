using BeNGy.Services.Interfaces;
using Foundation;
using ServiceManagement;

namespace BeNGy.Mac.Services;

/// <summary>
/// "Start when you sign in" as a login item (System Settings > General >
/// Login Items), where the user can also turn it off.
/// </summary>
internal sealed class LoginItemService : IStartupService
{
    public bool IsStartWithWindows => SMAppService.MainApp.Status == SMAppServiceStatus.Enabled;

    public void SetStartWithWindows(bool enabled)
    {
        NSError? error;
        var done = enabled
            ? SMAppService.MainApp.Register(out error)
            : SMAppService.MainApp.Unregister(out error);

        // The switch shows the real state (IsStartWithWindows) afterwards.
        if (!done)
            Console.Error.WriteLine($"BeNGy: could not change the login item: {error?.LocalizedDescription}");
    }
}

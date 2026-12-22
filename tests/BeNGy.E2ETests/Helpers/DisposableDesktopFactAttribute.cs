namespace BeNGy.E2ETests.Helpers;

/// <summary>
/// A test that disturbs the whole desktop (it closes Explorer), so it only runs
/// where the desktop is thrown away afterwards: Windows Sandbox and CI machines,
/// which set BENGY_DISPOSABLE_DESKTOP=1.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class DisposableDesktopFactAttribute : FactAttribute
{
    public DisposableDesktopFactAttribute()
    {
        if (Environment.GetEnvironmentVariable("BENGY_DISPOSABLE_DESKTOP") != "1")
            Skip = "Closes Explorer: runs only in Windows Sandbox and on CI (BENGY_DISPOSABLE_DESKTOP=1).";
    }
}

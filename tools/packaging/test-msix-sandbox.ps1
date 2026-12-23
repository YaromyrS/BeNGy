<#
.SYNOPSIS
    Installs, runs and uninstalls the Store build (MSIX) in a disposable
    Windows Sandbox, to test what only a packaged BeNGy does.

.DESCRIPTION
    Installs the .msixbundle, the file the Store gets, and checks that Windows
    picks the x64 package out of it; without a bundle, the x64 .msix.

    The packages from build-release.ps1 -Msix are unsigned (Partner Center signs
    them). To sideload one, this signs a copy with a throwaway self-signed
    certificate whose subject matches the manifest's Publisher. The
    certificate exists in the host's CurrentUser\My store only while signing,
    and its private key only in a temp folder that is deleted afterwards; the
    sandbox trusts the public part.

    The Store installs the Windows App Runtime framework the package depends
    on; the offline sandbox gets the copy MSBuild left next to the package.

    In the sandbox it checks: install, Start menu entry, launch through the
    package (not the exe), the first launch opening the palette with the
    keyboard focus, the next one starting in the tray without taking the
    focus, the tray icon, single instance, the global hotkey, "Start with
    Windows" switching the manifest's StartupTask on and off, a setting
    surviving a restart, and a clean uninstall. Not covered: an actual
    sign-in launching the startup task.

    Results: artifacts\sandbox-msix-<version>\results.txt (+ transcript, PNGs).

.EXAMPLE
    powershell -File tools\packaging\build-release.ps1 -Msix
    powershell -File tools\packaging\test-msix-sandbox.ps1

.EXAMPLE
    powershell -File tools\packaging\test-msix-sandbox.ps1 -Version trial
    Tests artifacts\trial, a build made with -OutDir artifacts\trial.
#>
param(
    [string]$Version = '',
    [int]$TimeoutMinutes = 20,
    [switch]$KeepOpen
)

$ErrorActionPreference = 'Stop'
$repo = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
if (-not $Version) {
    [xml]$csproj = Get-Content -Raw (Join-Path $repo 'src\BeNGy\BeNGy.csproj')
    $Version = @($csproj.Project.PropertyGroup | ForEach-Object { $_.ApplicationDisplayVersion } | Where-Object { $_ })[0]
}
$artifacts = Join-Path $repo "artifacts\$Version"
$msix = Get-ChildItem $artifacts -Filter 'BeNGy_*_x64.msix' -File -ErrorAction SilentlyContinue | Select-Object -First 1
if (-not $msix) { throw "No BeNGy_*_x64.msix in $artifacts. Run build-release.ps1 -Msix first." }
$bundle = Get-ChildItem $artifacts -Filter 'BeNGy_*.msixbundle' -File | Select-Object -First 1
$framework = Get-ChildItem (Join-Path $artifacts 'msix-x64') -Recurse -Filter 'Microsoft.WindowsAppRuntime.*.msix' |
    Where-Object { $_.Directory.Name -eq 'x64' } | Select-Object -First 1
if (-not $framework) { throw "Windows App Runtime framework package not found under $artifacts\msix-x64." }
$signtool = Get-ChildItem 'C:\Program Files (x86)\Windows Kits\10\bin' -Recurse -Filter signtool.exe -ErrorAction SilentlyContinue |
    Where-Object { $_.Directory.Name -eq 'x64' } | Sort-Object FullName -Descending | Select-Object -First 1
if (-not $signtool) { throw 'signtool.exe (Windows SDK) not found.' }
if (-not (Test-Path (Join-Path $env:windir 'System32\WindowsSandbox.exe'))) { throw 'Windows Sandbox is not available.' }
if ((Get-Command wsb.exe -ErrorAction SilentlyContinue) -and ((wsb list) | Where-Object { "$_".Trim() })) {
    throw 'A Windows Sandbox session is already running; only one is allowed at a time.'
}

# The identity the certificate and the guest checks must match.
Add-Type -AssemblyName System.IO.Compression.FileSystem
$zip = [IO.Compression.ZipFile]::OpenRead($msix.FullName)
try {
    $reader = New-Object IO.StreamReader($zip.GetEntry('AppxManifest.xml').Open())
    [xml]$manifest = $reader.ReadToEnd(); $reader.Dispose()
} finally { $zip.Dispose() }
$identity = $manifest.Package.Identity
Write-Host "Package $($identity.Name) $($identity.Version), publisher $($identity.Publisher)"

$work = Join-Path $repo "artifacts\sandbox-msix-$Version"
if (Test-Path $work) { Remove-Item $work -Recurse -Force }
New-Item -ItemType Directory $work | Out-Null
# test-wack-sandbox.ps1 reuses the signed BeNGy.msix, so it is made either way.
$copies = @(Join-Path $work 'BeNGy.msix')
Copy-Item $msix.FullName $copies[0]
if ($bundle) {
    $copies += Join-Path $work 'BeNGy.msixbundle'
    Copy-Item $bundle.FullName $copies[1]
}
Copy-Item $framework.FullName (Join-Path $work 'WindowsAppRuntime.msix')

# -- Sign the copy with a throwaway certificate --------------------------------
$keyDir = Join-Path $env:TEMP ("bengy-msix-key-" + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory $keyDir | Out-Null
$cert = $null
try {
    $cert = New-SelfSignedCertificate -Type CodeSigningCert -Subject $identity.Publisher `
        -KeyUsage DigitalSignature -FriendlyName 'BeNGy MSIX sandbox test (temporary)' `
        -CertStoreLocation Cert:\CurrentUser\My -NotAfter (Get-Date).AddDays(1) `
        -TextExtension @('2.5.29.19={text}')
    $password = [guid]::NewGuid().ToString('N')
    $pfx = Join-Path $keyDir 'test.pfx'
    Export-PfxCertificate -Cert $cert -FilePath $pfx -Password (ConvertTo-SecureString $password -AsPlainText -Force) | Out-Null
    Export-Certificate -Cert $cert -FilePath (Join-Path $work 'BeNGy-test.cer') | Out-Null
    & $signtool.FullName sign /fd SHA256 /f $pfx /p $password $copies | Out-Null
    if ($LASTEXITCODE) { throw "signtool failed (exit $LASTEXITCODE)" }
} finally {
    if ($cert) { Remove-Item "Cert:\CurrentUser\My\$($cert.Thumbprint)" -Force }
    Remove-Item $keyDir -Recurse -Force
}
Write-Host 'Signed a test copy; temporary certificate and key removed from this PC.'

# A MappedFolder without SandboxFolder appears on the guest desktop under the
# host folder's own name.
$guestWork = "C:\Users\WDAGUtilityAccount\Desktop\$(Split-Path $work -Leaf)"

$guestScript = @'
$ErrorActionPreference = 'Continue'
$work = '{WORK}'
$name = '{NAME}'
Start-Transcript -Path "$work\transcript.txt" -Force
$script:failed = 0
$results = New-Object System.Collections.Generic.List[string]
function Check([string]$label, [bool]$ok, [string]$detail = '') {
    $line = '{0}  {1}  {2}' -f $(if ($ok) { 'PASS' } else { 'FAIL' }), $label, $detail
    $results.Add($line); Write-Host $line
    if (-not $ok) { $script:failed++ }
}
function Finish {
    $results | Set-Content "$work\results.txt"
    "failed=$script:failed" | Set-Content "$work\DONE.txt"
    Stop-Transcript
    exit
}

Add-Type -AssemblyName System.Drawing, System.Windows.Forms, UIAutomationClient, UIAutomationTypes
Add-Type @"
using System; using System.Runtime.InteropServices; using System.Text;
public static class G {
    [DllImport("user32.dll")] public static extern bool SetProcessDpiAwarenessContext(IntPtr v);
    [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern void keybd_event(byte vk, byte scan, uint flags, UIntPtr extra);
    public static int ForegroundPid() { uint p; GetWindowThreadProcessId(GetForegroundWindow(), out p); return (int)p; }
    public static string ForegroundInfo() { IntPtr h = GetForegroundWindow(); uint p; GetWindowThreadProcessId(h, out p);
        var sb = new StringBuilder(128); GetClassName(h, sb, 128);
        return String.Format("pid {0} {1} {2}", p, sb, IsWindowVisible(h) ? "visible" : "hidden"); }
    public delegate bool EnumProc(IntPtr h, IntPtr l);
    [DllImport("user32.dll")] static extern bool EnumWindows(EnumProc cb, IntPtr l);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder sb, int n);
    public static IntPtr FindTop(int pid) { IntPtr f = IntPtr.Zero;
        EnumWindows((h, l) => { uint p; GetWindowThreadProcessId(h, out p); if (p != (uint)pid) return true;
            var sb = new StringBuilder(128); GetClassName(h, sb, 128);
            if (sb.ToString() == "WinUIDesktopWin32WindowClass") { f = h; return false; } return true; }, IntPtr.Zero);
        return f; }
    public static void Chord(byte[] keys) {
        foreach (var k in keys) keybd_event(k, 0, 0, UIntPtr.Zero);
        for (int i = keys.Length - 1; i >= 0; i--) keybd_event(keys[i], 0, 2, UIntPtr.Zero); }
}
"@
[void][G]::SetProcessDpiAwarenessContext([IntPtr]-4)

function Save-Screen([string]$file) {
    $b = [System.Windows.Forms.Screen]::PrimaryScreen.Bounds
    $bmp = New-Object System.Drawing.Bitmap($b.Width, $b.Height)
    $g = [System.Drawing.Graphics]::FromImage($bmp); $g.CopyFromScreen(0, 0, 0, 0, $bmp.Size); $g.Dispose()
    $bmp.Save("$work\$file"); $bmp.Dispose()
}
function Get-App { @(Get-Process BeNGy -ErrorAction SilentlyContinue) }
function Wait-Window([int]$seconds) {
    $sw = [Diagnostics.Stopwatch]::StartNew()
    while ($sw.Elapsed.TotalSeconds -lt $seconds) {
        foreach ($p in Get-App) {
            $h = [G]::FindTop($p.Id)
            if ($h -ne [IntPtr]::Zero) { return [pscustomobject]@{ Process = $p; Hwnd = $h; Seconds = $sw.Elapsed.TotalSeconds } }
        }
        Start-Sleep -Milliseconds 500
    }
    return $null
}
function Wait-Visible($hwnd, [bool]$visible, [int]$seconds) {
    $sw = [Diagnostics.Stopwatch]::StartNew()
    while ($sw.Elapsed.TotalSeconds -lt $seconds) {
        if ([G]::IsWindowVisible($hwnd) -eq $visible) { return $true }
        Start-Sleep -Milliseconds 250
    }
    return $false
}
function Find-ById($hwnd, [string]$id, [int]$seconds = 10) {
    $cond = New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::AutomationIdProperty, $id)
    $sw = [Diagnostics.Stopwatch]::StartNew()
    while ($sw.Elapsed.TotalSeconds -lt $seconds) {
        $el = [System.Windows.Automation.AutomationElement]::FromHandle($hwnd).FindFirst([System.Windows.Automation.TreeScope]::Descendants, $cond)
        if ($el) { return $el }
        Start-Sleep -Milliseconds 500
    }
    return $null
}
function Invoke-Id($hwnd, [string]$id) {
    $el = Find-ById $hwnd $id
    if (-not $el) { return $false }
    $el.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke(); return $true
}
function Get-Toggle($hwnd, [string]$id) {
    $el = Find-ById $hwnd $id
    if ($el) { $el.GetCurrentPattern([System.Windows.Automation.TogglePattern]::Pattern) } else { $null }
}

# -- Install ------------------------------------------------------------------------
try {
    Import-Certificate -FilePath "$work\BeNGy-test.cer" -CertStoreLocation Cert:\LocalMachine\TrustedPeople -ErrorAction Stop | Out-Null
    Check 'Test certificate trusted' $true
} catch { Check 'Test certificate trusted' $false $_.Exception.Message }
try {
    $file = @('BeNGy.msixbundle', 'BeNGy.msix') | Where-Object { Test-Path "$work\$_" } | Select-Object -First 1
    Write-Host "Installing $file"
    Add-AppxPackage -Path "$work\$file" -DependencyPath "$work\WindowsAppRuntime.msix" -ErrorAction Stop
    Check 'Install (Add-AppxPackage + Windows App Runtime framework)' $true
} catch { Check 'Install (Add-AppxPackage + Windows App Runtime framework)' $false ($_.Exception.Message -replace '\s+', ' ') }

$pkg = Get-AppxPackage -Name $name
Check 'Package registered' ($null -ne $pkg) $(if ($pkg) { $pkg.PackageFullName } else { '' })
if (-not $pkg) { Finish }
Check 'It is the x64 package' ("$($pkg.Architecture)" -eq 'X64') "$($pkg.Architecture), from $file"
$pfn = $pkg.PackageFamilyName
$aumid = "$pfn!App"
$deps = @($pkg.Dependencies | ForEach-Object { "$($_.Name) $($_.Version)" })
Check 'Depends on the Windows App Runtime framework' (($deps -join ';') -like '*Microsoft.WindowsAppRuntime*') ($deps -join '; ')
$entry = Get-StartApps | Where-Object { $_.AppID -eq $aumid }
Check 'Start menu entry' ($null -ne $entry) $(if ($entry) { "'$($entry.Name)'" } else { '' })

# -- Launch through the package ------------------------------------------------------
# The first launch after installing opens the palette, so the Store's Launch
# button shows something, and takes the keyboard focus.
Start-Process "shell:AppsFolder\$aumid"
$w = Wait-Window 60
Check 'Starts from the Start menu entry (main window created)' ($null -ne $w) $(if ($w) { '{0:N1} s' -f $w.Seconds } else { '' })
if (-not $w) { Save-Screen 'launch-failed.png'; Finish }
Check 'Runs from the package (WindowsApps)' ($w.Process.Path -like '*\WindowsApps\*') $w.Process.Path
Check 'First launch opens the palette' (Wait-Visible $w.Hwnd $true 10)
$sw = [Diagnostics.Stopwatch]::StartNew()
while ($sw.Elapsed.TotalSeconds -lt 5 -and [G]::ForegroundPid() -ne $w.Process.Id) { Start-Sleep -Milliseconds 100 }
Check 'First launch: the palette has the keyboard focus' ([G]::ForegroundPid() -eq $w.Process.Id) "foreground: $([G]::ForegroundInfo())"
Save-Screen 'first-launch.png'
Start-Sleep -Seconds 2   # lets it record the first launch
Stop-Process -Id $w.Process.Id -Force; Start-Sleep -Seconds 3

# Every later launch follows "Start minimized" (on by default): the tray.
# A packaged launch may take the foreground (a direct exe launch from this
# script may not). MAUI's Activate once made the HIDDEN window the foreground
# window, so watch the foreground for the whole 5 s rather than look once.
$foregroundBefore = [G]::ForegroundInfo()
Start-Process "shell:AppsFolder\$aumid"
$w = Wait-Window 60
Check 'Next launch: main window created' ($null -ne $w) $(if ($w) { '{0:N1} s' -f $w.Seconds } else { '' })
if (-not $w) { Save-Screen 'relaunch-failed.png'; Finish }
$tookFocus = $null
$sw = [Diagnostics.Stopwatch]::StartNew()
while ($sw.Elapsed.TotalSeconds -lt 5) {
    if (-not $tookFocus -and [G]::ForegroundPid() -eq $w.Process.Id) { $tookFocus = '{0:N1} s: {1}' -f $sw.Elapsed.TotalSeconds, [G]::ForegroundInfo() }
    Start-Sleep -Milliseconds 100
}
Check 'Still running 5 s later' (-not $w.Process.HasExited)
Check 'Next launch starts in the tray (window hidden)' (-not [G]::IsWindowVisible($w.Hwnd))
Check 'Hidden start leaves keyboard focus alone' ($null -eq $tookFocus) $(if ($tookFocus) { "app took the foreground at $tookFocus (before: $foregroundBefore)" } else { "foreground: $([G]::ForegroundInfo())" })
$icons = @(Get-ChildItem 'HKCU:\Control Panel\NotifyIconSettings' -ErrorAction SilentlyContinue |
    Get-ItemProperty | Where-Object { $_.ExecutablePath -match 'BeNGy' })
Check 'Tray icon registered' ($icons.Count -ge 1) (($icons | ForEach-Object { $_.ExecutablePath }) -join '; ')

# -- Single instance, close, hotkey -----------------------------------------------------
Start-Process "shell:AppsFolder\$aumid"
$shown = Wait-Visible $w.Hwnd $true 15
Start-Sleep -Seconds 5
$procs = Get-App
Check 'Second launch shows the palette' $shown
Check 'Second launch hands over and exits (one process)' ($procs.Count -eq 1 -and -not $w.Process.HasExited) "$($procs.Count) process(es)"
Check 'Close button hides to the tray' ((Invoke-Id $w.Hwnd 'CloseButton') -and (Wait-Visible $w.Hwnd $false 5))
[G]::Chord([byte[]](0x11, 0x10, 0x42))   # Ctrl+Shift+B
Check 'Global hotkey Ctrl+Shift+B shows the palette' (Wait-Visible $w.Hwnd $true 5)

# A bengy: link, opened the way a browser does. The package passes it on as an
# argument (uap3:Protocol), so the running copy gets it and fills the palette in.
[void](Invoke-Id $w.Hwnd 'CloseButton'); [void](Wait-Visible $w.Hwnd $false 5)
Start-Process 'bengy:new?ticket=PROJ-1&title=Add%20login'
Check 'A bengy: link shows the palette' (Wait-Visible $w.Hwnd $true 15)
$preview = Find-ById $w.Hwnd 'PreviewLabel'
Check 'The link fills the palette in' ("$($preview.Current.Name)" -like '*feature/PROJ-1_add-login*') "$($preview.Current.Name)"
Start-Sleep -Seconds 1
Save-Screen 'palette.png'

# -- Start with Windows (manifest StartupTask) -------------------------------------------
# Windows keeps a packaged startup task's state here: 0 disabled, 1 disabled
# by the user, 2 enabled.
$taskKey = "HKCU:\Software\Classes\Local Settings\Software\Microsoft\Windows\CurrentVersion\AppModel\SystemAppData\$pfn\BeNGyStartup"
function Get-TaskState { $v = (Get-ItemProperty $taskKey -Name State -ErrorAction SilentlyContinue).State; if ($null -eq $v) { 'none' } else { "$v" } }
Check 'Settings opens' (Invoke-Id $w.Hwnd 'SettingsButton')
$start = Get-Toggle $w.Hwnd 'StartWithWindowsSwitch'
Check 'Start with Windows switch found' ($null -ne $start)
if ($start) {
    Check 'Start with Windows initially off' ("$($start.Current.ToggleState)" -eq 'Off') "task state $(Get-TaskState)"
    $start.Toggle(); Start-Sleep -Seconds 3
    Check 'Switch on -> startup task enabled' ((Get-TaskState) -eq '2' -and "$($start.Current.ToggleState)" -eq 'On') "task state $(Get-TaskState), switch $($start.Current.ToggleState)"
    Save-Screen 'settings-startup-on.png'
    $start.Toggle(); Start-Sleep -Seconds 3
    Check 'Switch off -> startup task disabled' ((Get-TaskState) -eq '0' -and "$($start.Current.ToggleState)" -eq 'Off') "task state $(Get-TaskState), switch $($start.Current.ToggleState)"
}

# -- A setting survives a restart ----------------------------------------------------------
# "Start minimized" off: the next launch must open the palette instead of
# staying in the tray, which proves the packaged settings store persisted it.
$minimized = Get-Toggle $w.Hwnd 'StartMinimizedSwitch'
Check 'Start minimized switch found (on by default)' ($null -ne $minimized -and "$($minimized.Current.ToggleState)" -eq 'On')
if ($minimized) {
    $minimized.Toggle(); Start-Sleep -Seconds 2
    Stop-Process -Id $w.Process.Id -Force; Start-Sleep -Seconds 3
    Start-Process "shell:AppsFolder\$aumid"
    $w = Wait-Window 60
    Check 'Setting persisted: relaunch opens the palette' ($null -ne $w -and (Wait-Visible $w.Hwnd $true 10))
}

# -- Uninstall ---------------------------------------------------------------------------
try {
    Remove-AppxPackage -Package $pkg.PackageFullName -ErrorAction Stop
    Check 'Uninstall (Remove-AppxPackage, app running)' $true
} catch { Check 'Uninstall (Remove-AppxPackage, app running)' $false ($_.Exception.Message -replace '\s+', ' ') }
Start-Sleep -Seconds 3
Check 'Package gone' ($null -eq (Get-AppxPackage -Name $name))
Check 'App process gone' ((Get-App).Count -eq 0)
Check 'Start menu entry gone' ($null -eq (Get-StartApps | Where-Object { $_.AppID -eq $aumid }))
Check 'App data removed (%LocalAppData%\Packages)' (-not (Test-Path "$env:LOCALAPPDATA\Packages\$pfn"))
Check 'Startup task state removed' (-not (Test-Path $taskKey))
Finish
'@
$guestScript = $guestScript.Replace('{WORK}', $guestWork).Replace('{NAME}', $identity.Name)
Set-Content -Path (Join-Path $work 'run-tests.ps1') -Value $guestScript -Encoding ascii

$wsb = @"
<Configuration>
  <vGPU>Enable</vGPU>
  <Networking>Disable</Networking>
  <ClipboardRedirection>Disable</ClipboardRedirection>
  <MemoryInMB>4096</MemoryInMB>
  <MappedFolders>
    <MappedFolder>
      <HostFolder>$work</HostFolder>
      <ReadOnly>false</ReadOnly>
    </MappedFolder>
  </MappedFolders>
  <LogonCommand>
    <Command>powershell.exe -ExecutionPolicy Bypass -File "$guestWork\run-tests.ps1"</Command>
  </LogonCommand>
</Configuration>
"@
$wsbPath = Join-Path $work 'msix.wsb'
Set-Content -Path $wsbPath -Value $wsb -Encoding utf8

Write-Host "Launching Windows Sandbox for the $Version MSIX (minimize it and keep working)..."
Start-Process $wsbPath
$deadline = (Get-Date).AddMinutes($TimeoutMinutes)
$done = Join-Path $work 'DONE.txt'
while ((Get-Date) -lt $deadline -and -not (Test-Path $done)) { Start-Sleep -Seconds 10 }

function Close-Sandbox {
    if (Get-Command wsb.exe -ErrorAction SilentlyContinue) {
        foreach ($id in (wsb list)) { $id = "$id".Trim(); if ($id) { wsb stop --id $id 2>$null | Out-Null } }
    }
}
if (-not (Test-Path $done)) {
    Write-Warning "No result after $TimeoutMinutes minutes. See $work\transcript.txt"
    if (-not $KeepOpen) { Close-Sandbox }
    exit 2
}
Get-Content (Join-Path $work 'results.txt')
if (-not $KeepOpen) { Close-Sandbox }
$failed = [int]((Get-Content $done) -replace 'failed=', '')
Write-Host "Failed checks: $failed  (details: $work)"
exit $failed

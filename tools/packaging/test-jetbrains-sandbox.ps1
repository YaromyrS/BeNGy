<#
.SYNOPSIS
    Tries the JetBrains plugin in a disposable Windows Sandbox.

.DESCRIPTION
    Uses this PC's Android Studio, which needs neither a licence nor an account, and
    its Git, both mapped read-only. In a new repository it opens "New Branch with
    BeNGy" through Find Action, types a ticket and a title, and asks git which branch
    is checked out.

    Results: artifacts\sandbox-jetbrains\results.txt (+ transcript, PNGs, idea.log).

.PARAMETER Plugin
    The zip "gradle buildPlugin" makes in extensions\jetbrains\build\distributions.
#>
param(
    [Parameter(Mandatory)][string]$Plugin,
    [string]$Studio = "$env:LOCALAPPDATA\Programs\Android Studio",
    [int]$TimeoutMinutes = 5,
    [switch]$KeepOpen
)

$ErrorActionPreference = 'Stop'
$repo = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$git = Split-Path (Split-Path (Get-Command git).Source)
if (-not (Test-Path "$Studio\bin\studio64.exe")) { throw "Android Studio not found in $Studio." }
if ((wsb list) | Where-Object { "$_".Trim() }) { throw 'A Windows Sandbox session is already running.' }

$work = Join-Path $repo 'artifacts\sandbox-jetbrains'
if (Test-Path $work) { Remove-Item $work -Recurse -Force }
New-Item -ItemType Directory $work | Out-Null
Expand-Archive $Plugin "$work\plugins"

$guest = 'C:\Users\WDAGUtilityAccount\Desktop\sandbox-jetbrains'
$script = @'
$work = '{WORK}'
Start-Transcript "$work\transcript.txt" -Force
$script:failed = 0
function Check([string]$label, [bool]$ok, [string]$detail = '') {
    $line = '{0}  {1}  {2}' -f $(if ($ok) { 'PASS' } else { 'FAIL' }), $label, $detail
    Add-Content "$work\results.txt" $line; Write-Host $line
    if (-not $ok) { $script:failed++ }
}
Add-Type -AssemblyName System.Drawing, System.Windows.Forms
Add-Type @"
using System; using System.Collections.Generic; using System.Runtime.InteropServices; using System.Text;
public static class G {
    [DllImport("user32.dll")] public static extern bool SetProcessDpiAwarenessContext(IntPtr v);
    [DllImport("user32.dll")] static extern void keybd_event(byte vk, byte scan, uint flags, UIntPtr extra);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
    public static void Chord(byte[] keys) {
        foreach (var k in keys) keybd_event(k, 0, 0, UIntPtr.Zero);
        for (int i = keys.Length - 1; i >= 0; i--) keybd_event(keys[i], 0, 2, UIntPtr.Zero); }
    delegate bool EnumProc(IntPtr h, IntPtr l);
    [DllImport("user32.dll", EntryPoint = "EnumWindows")] static extern bool Enum(EnumProc cb, IntPtr l);
    public static string[] Titles() { var all = new List<string>();
        Enum((h, l) => { if (IsWindowVisible(h)) { var s = new StringBuilder(256); GetWindowText(h, s, 256); if (s.Length > 0) all.Add(s.ToString()); } return true; }, IntPtr.Zero);
        return all.ToArray(); }
}
"@
[void][G]::SetProcessDpiAwarenessContext([IntPtr]-4)
function Save-Screen([string]$file) {
    $b = [System.Windows.Forms.Screen]::PrimaryScreen.Bounds
    $bmp = New-Object System.Drawing.Bitmap($b.Width, $b.Height)
    $g = [System.Drawing.Graphics]::FromImage($bmp); $g.CopyFromScreen(0, 0, 0, 0, $bmp.Size); $g.Dispose()
    $bmp.Save("$work\$file"); $bmp.Dispose()
}
function Wait-Title([string]$pattern, [int]$seconds) {
    $sw = [Diagnostics.Stopwatch]::StartNew()
    while ($sw.Elapsed.TotalSeconds -lt $seconds) { if ([G]::Titles() -match $pattern) { return $true }; Start-Sleep -Milliseconds 500 }
    $false
}
function Send([string]$keys) { [System.Windows.Forms.SendKeys]::SendWait($keys); Start-Sleep -Milliseconds 700 }
function Stop-Here([string]$picture) {
    # Nothing after this can work; the picture says what is in the way.
    Save-Screen $picture
    Copy-Item "$local\log\idea.log" $work -ErrorAction SilentlyContinue
    "failed=$script:failed" | Set-Content "$work\DONE.txt"
    Stop-Transcript
    exit
}
function Open-Action([string]$name, [string]$window) {
    # Right after the start a search can stay at "Searching..." for good: then ask again.
    foreach ($try in 1..6) {
        [G]::Chord([byte[]](0x11, 0x10, 0x41))   # Ctrl+Shift+A
        Start-Sleep -Seconds 2
        Send $name
        Start-Sleep -Seconds 3
        Send '{ENTER}'
        if (Wait-Title $window 4) { return $true }
        Send '{ESC}'
    }
    $false
}

$env:PATH = "C:\git\cmd;$env:PATH"
$project = "$env:USERPROFILE\demo"
New-Item -ItemType Directory $project | Out-Null
Set-Content "$project\README.md" 'demo'
git config --global user.name test; git config --global user.email test@example.com
git -C $project init -q -b main; git -C $project add .; git -C $project commit -qm first

$local = "$env:USERPROFILE\studio"
New-Item -ItemType Directory "$local\config" | Out-Null
Copy-Item "$work\plugins" "$local\plugins" -Recurse
$slash = $local -replace '\\', '/'
Set-Content "$local\idea.properties" "idea.config.path=$slash/config`nidea.system.path=$slash/system`nidea.plugins.path=$slash/plugins`nidea.log.path=$slash/log`ndisable.android.first.run=true"
Set-Content "$local\studio.vmoptions" "-Xmx2048m`n-Didea.trust.all.projects=true`n-Didea.initially.ask.config=never`n-Djb.consents.confirmation.enabled=false`n-Djb.privacy.policy.text=<!--999.999-->`n-Dide.show.tips.on.startup.default.value=false`n-Dide.no.platform.update=true`n-Ddisable.android.analytics.consent.dialog=true"
$env:STUDIO_PROPERTIES = "$local\idea.properties"
$env:STUDIO_VM_OPTIONS = "$local\studio.vmoptions"

Start-Process 'C:\studio\bin\studio64.exe' "`"$project`""
$open = Wait-Title '^demo' 90
Check 'The IDE opens the repository' $open ([G]::Titles() -join ' | ')
if (-not $open) { Stop-Here '1-ide.png' }
Start-Sleep -Seconds 20
Save-Screen '1-ide.png'

$open = Open-Action 'New Branch with BeNGy' 'New Branch with BeNGy'
Check 'The window opens from Find Action' $open
if (-not $open) { Stop-Here '2-no-window.png' }
Start-Sleep -Seconds 1
Send 'PROJ-1'; Send '{TAB}'; Send 'Why{?}'
Save-Screen '2-refused.png'
Send '{ENTER}'; Start-Sleep -Seconds 1
Check 'A name git refuses is not created' ("$(git -C $project branch --show-current)" -eq 'main' -and (Wait-Title 'New Branch with BeNGy' 1))
Send '{BACKSPACE}'
Save-Screen '3-name.png'
Send '{ENTER}'
$sw = [Diagnostics.Stopwatch]::StartNew(); $branch = ''
while ($sw.Elapsed.TotalSeconds -lt 20 -and $branch -notlike 'feature*') { Start-Sleep -Milliseconds 500; $branch = "$(git -C $project branch --show-current)" }
Check 'The branch is created and checked out' ($branch -ceq 'feature/PROJ-1_why') $branch
Start-Sleep -Seconds 2
Save-Screen '4-created.png'

# The first thing found is the page in the settings.
Check 'The settings page opens' (Open-Action 'BeNGy' '^Settings')
Start-Sleep -Seconds 2
Save-Screen '5-settings.png'
Copy-Item "$local\log\idea.log" $work -ErrorAction SilentlyContinue
$errors = @(Select-String "$local\log\idea.log" -Pattern 'yaromyrs|BeNGy' | Where-Object { $_.Line -match 'ERROR|SEVERE|WARN' } | ForEach-Object { $_.Line })
Check 'Nothing about the plugin in the log' ($errors.Count -eq 0) ($errors | Select-Object -First 3 | Out-String).Trim()
"failed=$script:failed" | Set-Content "$work\DONE.txt"
Stop-Transcript
'@
Set-Content "$work\run-tests.ps1" $script.Replace('{WORK}', $guest) -Encoding ascii
Set-Content "$work\jetbrains.wsb" -Encoding utf8 -Value @"
<Configuration>
  <vGPU>Enable</vGPU>
  <Networking>Disable</Networking>
  <ClipboardRedirection>Disable</ClipboardRedirection>
  <MemoryInMB>6144</MemoryInMB>
  <MappedFolders>
    <MappedFolder><HostFolder>$work</HostFolder><ReadOnly>false</ReadOnly></MappedFolder>
    <MappedFolder><HostFolder>$Studio</HostFolder><SandboxFolder>C:\studio</SandboxFolder><ReadOnly>true</ReadOnly></MappedFolder>
    <MappedFolder><HostFolder>$git</HostFolder><SandboxFolder>C:\git</SandboxFolder><ReadOnly>true</ReadOnly></MappedFolder>
  </MappedFolders>
  <LogonCommand><Command>powershell.exe -ExecutionPolicy Bypass -File "$guest\run-tests.ps1"</Command></LogonCommand>
</Configuration>
"@
Start-Process "$work\jetbrains.wsb"
$deadline = (Get-Date).AddMinutes($TimeoutMinutes)
while ((Get-Date) -lt $deadline -and -not (Test-Path "$work\DONE.txt")) { Start-Sleep -Seconds 3 }
if (-not $KeepOpen) { foreach ($id in (wsb list)) { $id = "$id".Trim(); if ($id) { wsb stop --id $id | Out-Null } } }
if (Test-Path "$work\results.txt") { Get-Content "$work\results.txt" }
if (-not (Test-Path "$work\DONE.txt")) { Write-Warning "No result after $TimeoutMinutes minutes, see $work\transcript.txt"; exit 2 }
$failed = [int]((Get-Content "$work\DONE.txt") -replace 'failed=', '')
Write-Host "Failed checks: $failed  (details: $work)"
exit $failed

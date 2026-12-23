<#
.SYNOPSIS
    Tries the Command Palette extension in a disposable Windows Sandbox.

.DESCRIPTION
    Installs Command Palette from this PC's PowerToys and the extension built into
    artifacts\cmdpal, signed with a throwaway certificate (see test-msix-sandbox.ps1),
    then types a ticket and a title on Command Palette's first page and on BeNGy's.

    Results: artifacts\sandbox-cmdpal\results.txt (+ transcript, PNGs).

.EXAMPLE
    dotnet build extensions\command-palette -c Release -p:Platform=x64 -p:GenerateAppxPackageOnBuild=true -p:AppxPackageDir=<repo>\artifacts\cmdpal\
    powershell -File tools\packaging\test-command-palette-sandbox.ps1
#>
param([int]$TimeoutMinutes = 6, [switch]$KeepOpen)

$ErrorActionPreference = 'Stop'
$repo = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$msix = Get-ChildItem (Join-Path $repo 'artifacts\cmdpal') -Recurse -Filter 'BeNGy.CommandPalette_*_x64.msix' | Sort-Object LastWriteTime | Select-Object -Last 1
if (-not $msix) { throw 'Build the extension first (see the example).' }
$palette = "$env:LOCALAPPDATA\PowerToys", "$env:ProgramFiles\PowerToys" | Where-Object { Test-Path $_ } |
    ForEach-Object { Get-ChildItem "$_\WinUI3Apps\CmdPal" -Filter '*_x64.msix' -ErrorAction SilentlyContinue } | Select-Object -First 1
if (-not $palette) { throw 'PowerToys with Command Palette is not installed here.' }
$signtool = Get-ChildItem 'C:\Program Files (x86)\Windows Kits\10\bin' -Recurse -Filter signtool.exe |
    Where-Object { $_.Directory.Name -eq 'x64' } | Sort-Object FullName -Descending | Select-Object -First 1
if ((wsb list) | Where-Object { "$_".Trim() }) { throw 'A Windows Sandbox session is already running.' }

$work = Join-Path $repo 'artifacts\sandbox-cmdpal'
if (Test-Path $work) { Remove-Item $work -Recurse -Force }
New-Item -ItemType Directory $work | Out-Null
Copy-Item $msix.FullName "$work\extension.msix"
Copy-Item $palette.FullName "$work\cmdpal.msix"

$keyDir = Join-Path $env:TEMP ('bengy-msix-key-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory $keyDir | Out-Null
$cert = $null
try {
    [xml]$manifest = Get-Content -Raw (Join-Path $repo 'extensions\command-palette\Package.appxmanifest')
    $cert = New-SelfSignedCertificate -Type CodeSigningCert -Subject $manifest.Package.Identity.Publisher -KeyUsage DigitalSignature `
        -FriendlyName 'BeNGy MSIX sandbox test (temporary)' -CertStoreLocation Cert:\CurrentUser\My -NotAfter (Get-Date).AddDays(1) -TextExtension @('2.5.29.19={text}')
    $password = [guid]::NewGuid().ToString('N')
    Export-PfxCertificate -Cert $cert -FilePath "$keyDir\test.pfx" -Password (ConvertTo-SecureString $password -AsPlainText -Force) | Out-Null
    Export-Certificate -Cert $cert -FilePath "$work\test.cer" | Out-Null
    & $signtool.FullName sign /fd SHA256 /f "$keyDir\test.pfx" /p $password "$work\extension.msix" | Out-Null
    if ($LASTEXITCODE) { throw "signtool failed (exit $LASTEXITCODE)" }
} finally {
    if ($cert) { Remove-Item "Cert:\CurrentUser\My\$($cert.Thumbprint)" -Force }
    Remove-Item $keyDir -Recurse -Force
}

$guest = 'C:\Users\WDAGUtilityAccount\Desktop\sandbox-cmdpal'
$script = @'
$work = '{WORK}'
Start-Transcript "$work\transcript.txt" -Force
$script:failed = 0
function Check([string]$label, [bool]$ok, [string]$detail = '') {
    $line = '{0}  {1}  {2}' -f $(if ($ok) { 'PASS' } else { 'FAIL' }), $label, $detail
    Add-Content "$work\results.txt" $line; Write-Host $line
    if (-not $ok) { $script:failed++ }
}
Add-Type -AssemblyName System.Drawing, System.Windows.Forms, UIAutomationClient, UIAutomationTypes
Add-Type @"
using System; using System.Runtime.InteropServices;
public static class G {
    [DllImport("user32.dll")] public static extern bool SetProcessDpiAwarenessContext(IntPtr v);
    [DllImport("user32.dll")] static extern void keybd_event(byte vk, byte scan, uint flags, UIntPtr extra);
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
$root = [System.Windows.Automation.AutomationElement]::RootElement
function Get-Texts {
    foreach ($p in Get-Process Microsoft.CmdPal.UI -ErrorAction SilentlyContinue) {
        $mine = New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::ProcessIdProperty, $p.Id)
        foreach ($w in $root.FindAll('Children', $mine)) {
            foreach ($e in $w.FindAll('Descendants', [System.Windows.Automation.Condition]::TrueCondition)) { $e.Current.Name }
        }
    }
}
function Wait-Text([string]$text, [int]$seconds = 15) {
    $sw = [Diagnostics.Stopwatch]::StartNew()
    while ($sw.Elapsed.TotalSeconds -lt $seconds) {
        if (@(Get-Texts) -contains $text) { return $true }
        Start-Sleep -Milliseconds 300
    }
    $false
}
function Open-Palette { [G]::Chord([byte[]](0x5B, 0x12, 0x20)); Start-Sleep -Seconds 2 }   # Win+Alt+Space
function Send([string]$keys) { [System.Windows.Forms.SendKeys]::SendWait($keys); Start-Sleep -Milliseconds 700 }

try {
    Import-Certificate "$work\test.cer" -CertStoreLocation Cert:\LocalMachine\TrustedPeople -ErrorAction Stop | Out-Null
    Add-AppxPackage "$work\cmdpal.msix" -ErrorAction Stop
    Add-AppxPackage "$work\extension.msix" -ErrorAction Stop
    Check 'Command Palette and the extension install' $true
} catch { Check 'Command Palette and the extension install' $false ($_.Exception.Message -replace '\s+', ' ') }

Set-Clipboard 'nothing yet'
Start-Process 'shell:AppsFolder\Microsoft.CommandPalette_8wekyb3d8bbwe!App'
Start-Sleep -Seconds 12
Save-Screen '1-start.png'
if (-not (@(Get-Texts).Count)) { Open-Palette; Save-Screen '1-hotkey.png' }

Send 'PROJ-7 Fix crash on start'
Check 'First page: the typed ticket gives a name' (Wait-Text 'feature/PROJ-7_fix-crash-on-start')
Save-Screen '2-first-page.png'

[G]::Chord([byte[]](0x11, 0x41))   # Ctrl+A; SendKeys' ^a only types an "a" here
Send 'BeNGy'
Check 'BeNGy is among the commands' (Wait-Text 'Git branch name from a ticket and a title')
Save-Screen '3-command.png'
Send '{ENTER}'
Send 'PROJ-1 Add login'
Check 'Its page: a name for every prefix' ((Wait-Text 'feature/PROJ-1_add-login') -and (Wait-Text 'task/PROJ-1_add-login' 3))
Save-Screen '4-names.png'
[G]::Chord([byte[]](0x11, 0x41)); Send 'PROJ-1 Why?'
Check 'A name git refuses says why' (Wait-Text "Invalid characters: '?'")
Save-Screen '4-refused.png'
[G]::Chord([byte[]](0x11, 0x41)); Send 'PROJ-1 Add login'
[void](Wait-Text 'feature/PROJ-1_add-login')
Send '{DOWN}'; Send '{ENTER}'; Start-Sleep -Seconds 1
$copied = "$(Get-Clipboard)"
Check 'Enter copies the chosen name' ($copied -ceq 'bugfix/PROJ-1_add-login') $copied
Save-Screen '5-copied.png'
"failed=$script:failed" | Set-Content "$work\DONE.txt"
Stop-Transcript
'@
Set-Content "$work\run-tests.ps1" $script.Replace('{WORK}', $guest) -Encoding ascii
Set-Content "$work\cmdpal.wsb" -Encoding utf8 -Value @"
<Configuration>
  <vGPU>Enable</vGPU>
  <Networking>Disable</Networking>
  <ClipboardRedirection>Disable</ClipboardRedirection>
  <MemoryInMB>4096</MemoryInMB>
  <MappedFolders><MappedFolder><HostFolder>$work</HostFolder><ReadOnly>false</ReadOnly></MappedFolder></MappedFolders>
  <LogonCommand><Command>powershell.exe -ExecutionPolicy Bypass -File "$guest\run-tests.ps1"</Command></LogonCommand>
</Configuration>
"@
Start-Process "$work\cmdpal.wsb"
$deadline = (Get-Date).AddMinutes($TimeoutMinutes)
while ((Get-Date) -lt $deadline -and -not (Test-Path "$work\DONE.txt")) { Start-Sleep -Seconds 3 }
if (-not $KeepOpen) { foreach ($id in (wsb list)) { $id = "$id".Trim(); if ($id) { wsb stop --id $id | Out-Null } } }
if (Test-Path "$work\results.txt") { Get-Content "$work\results.txt" }
if (-not (Test-Path "$work\DONE.txt")) { Write-Warning "No result after $TimeoutMinutes minutes, see $work\transcript.txt"; exit 2 }
$failed = [int]((Get-Content "$work\DONE.txt") -replace 'failed=', '')
Write-Host "Failed checks: $failed  (details: $work)"
exit $failed

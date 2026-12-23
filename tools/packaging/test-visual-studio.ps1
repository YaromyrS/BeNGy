<#
.SYNOPSIS
    Tries the Visual Studio extension in the Visual Studio of a GitHub runner.

.DESCRIPTION
    Installs the package, opens a solution in a new repository, creates a branch through
    Extensions | New Branch with BeNGy and asks git which branch is checked out.
    It installs into Visual Studio and types on the desktop, so it runs on GitHub's
    machines only: Visual Studio can't be mapped into Windows Sandbox.

    Results: artifacts\visual-studio\results.txt and PNGs.
#>
param([Parameter(Mandatory)][string]$Vsix)

$ErrorActionPreference = 'Stop'
if (-not $env:GITHUB_ACTIONS) { throw 'This runs on a GitHub runner, not on a PC somebody works on.' }

$out = Join-Path (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path 'artifacts\visual-studio'
New-Item -ItemType Directory -Force $out | Out-Null
$script:failed = 0
function Check([string]$label, [bool]$ok, [string]$detail = '') {
    $line = '{0}  {1}  {2}' -f $(if ($ok) { 'PASS' } else { 'FAIL' }), $label, $detail
    Add-Content "$out\results.txt" $line; Write-Host $line
    if (-not $ok) { $script:failed++ }
}
Add-Type -AssemblyName System.Drawing, System.Windows.Forms, UIAutomationClient, UIAutomationTypes
function Save-Screen([string]$file) {
    $b = [System.Windows.Forms.Screen]::PrimaryScreen.Bounds
    $bmp = New-Object System.Drawing.Bitmap($b.Width, $b.Height)
    $g = [System.Drawing.Graphics]::FromImage($bmp); $g.CopyFromScreen(0, 0, 0, 0, $bmp.Size); $g.Dispose()
    $bmp.Save("$out\$file"); $bmp.Dispose()
}
function Find-Element($from, [string]$name, [int]$seconds) {
    $named = New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::NameProperty, $name)
    $sw = [Diagnostics.Stopwatch]::StartNew()
    do {
        $found = $from.FindFirst([System.Windows.Automation.TreeScope]::Descendants, $named)
        if ($found) { return $found }
        Start-Sleep -Milliseconds 500
    } while ($sw.Elapsed.TotalSeconds -lt $seconds)
}
# The labels have the same names as their fields.
function Set-Field($dialog, [string]$name, [string]$keys) {
    $field = New-Object System.Windows.Automation.AndCondition(
        (New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::NameProperty, $name)),
        (New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::ControlTypeProperty, [System.Windows.Automation.ControlType]::Edit)))
    $dialog.FindFirst([System.Windows.Automation.TreeScope]::Descendants, $field).SetFocus()
    Send $keys
}
function Send([string]$keys) { [System.Windows.Forms.SendKeys]::SendWait($keys); Start-Sleep -Milliseconds 700 }

$vs = & "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -latest -format json | ConvertFrom-Json
Write-Host "$($vs.displayName) $($vs.installationVersion)"
# Visual Studio Installer installs extensions of this kind (VSIXInstaller only hands them
# over to it), and in quiet mode it refuses unsigned ones unless told otherwise.
$setup = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\setup.exe"
$install = Start-Process $setup "modify --installPath `"$($vs.installationPath)`" --vsix `"$((Resolve-Path $Vsix).Path)`" --quiet --norestart --allowUnsignedExtensions" -Wait -PassThru
"Visual Studio Installer: exit code $($install.ExitCode)"
$sw = [Diagnostics.Stopwatch]::StartNew(); $quiet = 0
while ($sw.Elapsed.TotalSeconds -lt 300 -and $quiet -lt 5) {
    Start-Sleep -Seconds 2
    if (Get-Process setup, vs_installer* -ErrorAction Ignore) { $quiet = 0 } else { $quiet++ }
}
$places = "$env:LOCALAPPDATA\Microsoft\VisualStudio", "$($vs.installationPath)\Common7\IDE\Extensions", "$($vs.installationPath)\Common7\IDE\VSExtensions", "$env:ProgramData\Microsoft\VisualStudio"
$installed = Get-ChildItem $places -Recurse -Filter BeNGy.VisualStudio.dll -ErrorAction Ignore | Select-Object -First 1
Check 'The package installs' ($null -ne $installed) "$($installed.DirectoryName) after $([int]$sw.Elapsed.TotalSeconds) s"
if (-not $installed) {
    Get-ChildItem $env:TEMP -Filter *.log | Where-Object LastWriteTime -gt (Get-Date).AddMinutes(-10) | Sort-Object LastWriteTime | ForEach-Object {
        "=== $($_.Name)"; Get-Content $_.FullName -Tail 25 | ForEach-Object { $_.Substring(0, [Math]::Min(300, $_.Length)) } }
    exit $script:failed
}

$demo = Join-Path $env:RUNNER_TEMP 'demo'
dotnet new console -o "$demo\app" | Out-Null
dotnet new sln -n demo -o $demo | Out-Null
$solution = (Get-ChildItem $demo -Filter 'demo.sln*').FullName
dotnet sln $solution add "$demo\app" | Out-Null
git -C $demo init -q -b main; git -C $demo add .
git -C $demo -c user.name=test -c user.email=test@example.com commit -qm first

# The first start asks to sign in and for a theme; resetting the settings answers both.
Start-Process $vs.productPath '/ResetSettings General /Command File.Exit' -Wait
$devenv = Start-Process $vs.productPath "`"$solution`"" -PassThru
$sw = [Diagnostics.Stopwatch]::StartNew()
while ($sw.Elapsed.TotalSeconds -lt 150 -and $devenv.MainWindowTitle -notlike 'demo*') { Start-Sleep 1; $devenv.Refresh() }
Check 'Visual Studio opens the solution' ($devenv.MainWindowTitle -like 'demo*') $devenv.MainWindowTitle
Start-Sleep -Seconds 20
Save-Screen '1-visual-studio.png'

$window = [System.Windows.Automation.AutomationElement]::FromHandle($devenv.MainWindowHandle)
$menu = Find-Element $window 'Extensions' 10
if ($menu) { $menu.GetCurrentPattern([System.Windows.Automation.ExpandCollapsePattern]::Pattern).Expand() }
$command = Find-Element $window 'New Branch with BeNGy...' 20
Save-Screen '2-menu.png'
Check 'The command is in the Extensions menu' ($null -ne $command)
if ($command) {
    # Invoke waits for the window to close when that window is modal: Enter doesn't.
    $command.SetFocus(); Send '{ENTER}'
    $dialog = Find-Element ([System.Windows.Automation.AutomationElement]::RootElement) 'New Branch with BeNGy' 30
    Check 'The window opens' ($null -ne $dialog)
    if ($dialog) {
        Start-Sleep -Seconds 2
        Save-Screen '3-window.png'
        Set-Field $dialog 'Ticket' 'PROJ-1{TAB}Why{?}'
        Save-Screen '4-refused.png'
        Send '{ENTER}'; Start-Sleep -Seconds 3
        Save-Screen '5-again.png'
        $dialog = Find-Element ([System.Windows.Automation.AutomationElement]::RootElement) 'New Branch with BeNGy' 5
        Check 'A name git refuses is not created and the window is back' ($null -ne $dialog -and "$(git -C $demo branch --show-current)" -eq 'main')
        Set-Field $dialog 'Title' '{END}{BACKSPACE}'
        Save-Screen '6-name.png'
        Send '{ENTER}'
        $sw.Restart(); $branch = ''
        while ($sw.Elapsed.TotalSeconds -lt 20 -and $branch -notlike 'feature*') { Start-Sleep -Milliseconds 500; $branch = "$(git -C $demo branch --show-current)" }
        Check 'The branch is created and checked out' ($branch -ceq 'feature/PROJ-1_why') $branch
        Start-Sleep -Seconds 5
        Save-Screen '7-created.png'
    }
}
Stop-Process -Id $devenv.Id -Force
exit $script:failed

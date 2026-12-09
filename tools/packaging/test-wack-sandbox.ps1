<#
.SYNOPSIS
    Runs the Windows App Certification Kit (WACK) on the Store build (MSIX) in
    a disposable Windows Sandbox.

.DESCRIPTION
    WACK installs and launches the app, so it runs in the sandbox, not on your
    desktop. It tests the signed copy that test-msix-sandbox.ps1 leaves in
    artifacts\sandbox-msix-<version>\: run that first.

    The kit comes from the host's Windows SDK: App Certification Kit, TAEF (the
    test runner it starts) and UnionMetadata are copied into the sandbox, with
    the registry entries the kit looks for.

    Expected, and not counted as failures (as of WACK 10.0.26100):
      - The six WinRT metadata tests ("ExclusiveTo attribute", "Type location",
        ...) fail in the sandbox with "The platform metadata directory  does not
        exist": the kit passes them an empty path there.
      - "Blocked executables" (optional): matters only on Windows in S mode,
        and the hits are strings such as "cmd" and "reg" inside .NET, MAUI and
        Windows App SDK assemblies.
      - "Platform appropriate files" (optional) fails without a message. Every
        native binary in the package is x64; the rest is AnyCPU .NET.
      - "DPIAwarenessValidation" warns "not DPI Aware" after "An error occurred
        in the test". BeNGy.exe declares PerMonitorV2 in its embedded manifest.
    The exit code counts the other required tests that failed.

    Report: artifacts\sandbox-wack-<version>\report.xml.

.EXAMPLE
    powershell -File tools\packaging\test-msix-sandbox.ps1
    powershell -File tools\packaging\test-wack-sandbox.ps1
#>
param(
    [string]$Version = '',
    [int]$TimeoutMinutes = 45,
    [switch]$KeepOpen
)

$ErrorActionPreference = 'Stop'
$repo = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
if (-not $Version) {
    [xml]$csproj = Get-Content -Raw (Join-Path $repo 'src\BeNGy\BeNGy.csproj')
    $Version = @($csproj.Project.PropertyGroup | ForEach-Object { $_.ApplicationDisplayVersion } | Where-Object { $_ })[0]
}
$signed = Join-Path $repo "artifacts\sandbox-msix-$Version"
foreach ($f in 'BeNGy.msix', 'WindowsAppRuntime.msix', 'BeNGy-test.cer') {
    if (-not (Test-Path (Join-Path $signed $f))) { throw "$f is missing in $signed. Run test-msix-sandbox.ps1 first." }
}
$kits = 'C:\Program Files (x86)\Windows Kits\10'
$kitParts = @{ ack = 'App Certification Kit'; taef = 'Testing\Runtimes\TAEF'; union = 'UnionMetadata' }
foreach ($part in $kitParts.Values) {
    if (-not (Test-Path (Join-Path $kits $part))) { throw "$kits\$part not found (Windows SDK)." }
}
if ((Get-Command wsb.exe -ErrorAction SilentlyContinue) -and ((wsb list) | Where-Object { "$_".Trim() })) {
    throw 'A Windows Sandbox session is already running; only one is allowed at a time.'
}

$work = Join-Path $repo "artifacts\sandbox-wack-$Version"
if (Test-Path $work) { Remove-Item $work -Recurse -Force }
New-Item -ItemType Directory $work | Out-Null
foreach ($f in 'BeNGy.msix', 'WindowsAppRuntime.msix', 'BeNGy-test.cer') { Copy-Item (Join-Path $signed $f) $work }
foreach ($k in $kitParts.Keys) { Copy-Item (Join-Path $kits $kitParts[$k]) (Join-Path $work $k) -Recurse }
$guestWork = "C:\Users\WDAGUtilityAccount\Desktop\$(Split-Path $work -Leaf)"

$guestScript = @'
$ErrorActionPreference = 'Continue'
$work = '{WORK}'
$kits = 'C:\Program Files (x86)\Windows Kits\10'
Start-Transcript -Path "$work\transcript.txt" -Force
foreach ($part in @{ ack = 'App Certification Kit'; taef = 'Testing\Runtimes\TAEF'; union = 'UnionMetadata' }.GetEnumerator()) {
    New-Item -ItemType Directory -Force "$kits\$($part.Value)" | Out-Null
    Copy-Item "$work\$($part.Key)\*" "$kits\$($part.Value)" -Recurse -Force
}
foreach ($key in 'HKLM:\SOFTWARE\WOW6432Node\Microsoft\Windows Kits\Installed Roots', 'HKLM:\SOFTWARE\Microsoft\Windows Kits\Installed Roots') {
    New-Item $key -Force | Out-Null
    New-ItemProperty $key -Name KitsRoot10 -Value "$kits\" -PropertyType String -Force | Out-Null
}
$ack = "$kits\App Certification Kit"
$key = 'HKLM:\SOFTWARE\Microsoft\Windows App Certification Kit'
New-Item $key -Force | Out-Null
New-ItemProperty $key -Name InstallLocation -Value "$ack\" -PropertyType String -Force | Out-Null
New-ItemProperty $key -Name FirstRun -Value 1 -PropertyType DWord -Force | Out-Null

Import-Certificate -FilePath "$work\BeNGy-test.cer" -CertStoreLocation Cert:\LocalMachine\TrustedPeople | Out-Null
Add-AppxPackage -Path "$work\WindowsAppRuntime.msix"
& "$ack\appcert.exe" reset *> "$work\appcert-reset.txt"
$p = Start-Process "$ack\appcert.exe" -Wait -PassThru -NoNewWindow `
    -ArgumentList @('test', '-appxpackagepath', "`"$work\BeNGy.msix`"", '-reportoutputpath', '"C:\wack-report.xml"') `
    -RedirectStandardOutput "$work\appcert-out.txt" -RedirectStandardError "$work\appcert-err.txt"
if (Test-Path C:\wack-report.xml) { Copy-Item C:\wack-report.xml "$work\report.xml" }
"exit=$($p.ExitCode)" | Set-Content "$work\DONE.txt"
Stop-Transcript
'@
Set-Content -Path (Join-Path $work 'run-wack.ps1') -Value $guestScript.Replace('{WORK}', $guestWork) -Encoding ascii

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
    <Command>powershell.exe -ExecutionPolicy Bypass -File "$guestWork\run-wack.ps1"</Command>
  </LogonCommand>
</Configuration>
"@
$wsbPath = Join-Path $work 'wack.wsb'
Set-Content -Path $wsbPath -Value $wsb -Encoding utf8

Write-Host "Launching Windows Sandbox for WACK on the $Version MSIX (takes about 5 minutes)..."
Start-Process $wsbPath
$done = Join-Path $work 'DONE.txt'
$deadline = (Get-Date).AddMinutes($TimeoutMinutes)
while ((Get-Date) -lt $deadline -and -not (Test-Path $done)) { Start-Sleep -Seconds 15 }
if (-not $KeepOpen -and (Get-Command wsb.exe -ErrorAction SilentlyContinue)) {
    foreach ($id in (wsb list)) { $id = "$id".Trim(); if ($id) { wsb stop --id $id 2>$null | Out-Null } }
}
if (-not (Test-Path $done)) { Write-Warning "No result after $TimeoutMinutes minutes. See $work\transcript.txt"; exit 2 }
$report = Join-Path $work 'report.xml'
if (-not (Test-Path $report)) { Write-Warning "WACK wrote no report ($(Get-Content $done)). See $work\appcert-err.txt"; exit 3 }

$expected = @('Blocked executables', 'Platform appropriate files', 'DPIAwarenessValidation')
[xml]$xml = Get-Content -Raw $report
Write-Host "WACK $($xml.REPORT.VERSION): $($xml.REPORT.OVERALL_RESULT)"
$failed = 0
foreach ($requirement in $xml.REPORT.REQUIREMENTS.REQUIREMENT) {
    foreach ($test in @($requirement.TEST)) {
        $result = $test.RESULT.'#cdata-section'
        $messages = @($test.MESSAGES.MESSAGE | ForEach-Object { $_.TEXT }) -join ' | '
        $note = ''
        if ($result -ne 'PASS') {
            if ($test.NAME -in $expected -or $messages -like '*platform metadata directory  does not exist*') { $note = '(expected, see script help)' }
            elseif ($test.OPTIONAL -eq 'TRUE') { $note = '(optional)' }
            elseif ($result -eq 'FAIL') { $failed++ }
        }
        if ($messages.Length -gt 200) { $messages = $messages.Substring(0, 200) + '...' }
        Write-Host ('{0,-8} {1} {2}{3}' -f $result, $test.NAME, $note, $(if ($result -ne 'PASS' -and $messages) { "`n         $messages" } else { '' }))
    }
}
Write-Host "Unexpected failures: $failed  (report: $report)"
exit $failed

<#
.SYNOPSIS
    Builds the BeNGy release artifacts into artifacts\<version>\.

.DESCRIPTION
    Website downloads, for x64 and for Windows on Arm (arm64). Attach them to
    the GitHub release; the site links to releases/latest/download/<name>, so
    these names must not change:
      BeNGy-Setup-<arch>.exe       WiX bundle that installs the MSI (recommended)
      BeNGy-<arch>.msi             per-user MSI, %LocalAppData%\Programs\BeNGy
      BeNGy-<arch>-portable.zip    the app folder; run BeNGy.exe from anywhere
      SHA256SUMS.txt
    All three have the bengy command in cli\; the installers put that folder on
    the user's PATH.
    With -Msix, also the Microsoft Store upload:
      BeNGy_<version>.0.msixbundle    both packages in one, unsigned; Partner
                                      Center re-signs it. Needs the Partner
                                      Center identity in Package.appxmanifest
                                      first (docs/store-release.md).
      BeNGy_<version>.0_<arch>.msix   what is in it, for the sandbox tests

    The version comes from ApplicationDisplayVersion in src\BeNGy\BeNGy.csproj.
    Installers are not code-signed: SmartScreen warns on first run.

.EXAMPLE
    powershell -File tools\packaging\build-release.ps1 -Msix
#>
param(
    [switch]$Msix,
    # Pass one to build only that: -Arch x64
    [ValidateSet('x64', 'arm64')][string[]]$Arch = @('x64', 'arm64'),
    # Where to build; emptied first. A trial build of a version that is already
    # out needs its own folder, or it replaces the files that were released.
    [string]$OutDir,
    # A folder with bengy-win-<arch>\bengy.exe, the command as GitHub built it
    # ("Command" workflow). For an architecture this PC has no C++ tools for.
    [string]$CliFrom
)

$ErrorActionPreference = 'Stop'
$repo = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$project = Join-Path $repo 'src\BeNGy\BeNGy.csproj'
$tfm = 'net8.0-windows10.0.19041.0'

[xml]$csproj = Get-Content -Raw $project
$version = @($csproj.Project.PropertyGroup | ForEach-Object { $_.ApplicationDisplayVersion } | Where-Object { $_ })[0]
if (-not $version) { throw "ApplicationDisplayVersion not found in $project" }

$out = if ($OutDir) { $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutDir) }
       else { Join-Path $repo "artifacts\$version" }
if (Test-Path $out) { Remove-Item $out -Recurse -Force }
New-Item -ItemType Directory -Force $out | Out-Null

function Invoke-Step([string]$name, [scriptblock]$step) {
    Write-Host "== $name"
    & $step
    if ($LASTEXITCODE) { throw "$name failed (exit $LASTEXITCODE)" }
}

# --no-incremental on both WiX builds: their up-to-date check covers the .wxs
# sources only, not the version or the published files, so a plain build
# re-copied the previous release's MSI and Setup.exe from installer\obj (the
# first 1.1.1 build shipped 1.1.0 byte for byte). Assert-Version backs it up.
function Assert-Version([string]$file, [string]$actual) {
    if ($actual -ne $version) { throw "$file is version '$actual', expected $version" }
}

# The CPU a program was built for, from its PE header: a build that silently
# fell back to x64 would run on Arm too, only slower, and nobody would notice.
function Assert-Architecture([string]$file, [string]$expected) {
    $bytes = [IO.File]::ReadAllBytes($file)
    $machine = [BitConverter]::ToUInt16($bytes, [BitConverter]::ToInt32($bytes, 0x3C) + 4)
    $actual = @{ 0x8664 = 'x64'; 0xAA64 = 'arm64' }[[int]$machine]
    if ($actual -ne $expected) { throw ("{0} is built for {1} (0x{2:X4}), expected {3}" -f $file, $actual, $machine, $expected) }
}

function Get-MsiProperty([string]$msi, [string]$query) {
    $installer = New-Object -ComObject WindowsInstaller.Installer
    # A plain string: COM late binding rejects Join-Path's PSObject-wrapped one.
    $db = $installer.GetType().InvokeMember('OpenDatabase', 'InvokeMethod', $null, $installer, @("$msi", 0))
    $view = $db.GetType().InvokeMember('OpenView', 'InvokeMethod', $null, $db, @($query))
    [void]$view.GetType().InvokeMember('Execute', 'InvokeMethod', $null, $view, $null)
    $record = $view.GetType().InvokeMember('Fetch', 'InvokeMethod', $null, $view, $null)
    $value = $record.GetType().InvokeMember('StringData', 'GetProperty', $null, $record, 1)
    [void]$view.GetType().InvokeMember('Close', 'InvokeMethod', $null, $view, $null)
    $view, $db, $installer | ForEach-Object { [void][Runtime.InteropServices.Marshal]::ReleaseComObject($_) }
    return $value
}

# The native build of the command runs vswhere.exe by name to find the C++
# linker, and Visual Studio does not put it on the PATH.
$vsInstaller = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer"
if (Test-Path "$vsInstaller\vswhere.exe") { $env:PATH = "$vsInstaller;$env:PATH" }

Add-Type -AssemblyName System.IO.Compression.FileSystem

foreach ($cpu in $Arch) {
    $publish = Join-Path $out "publish\win-$cpu\"

    Invoke-Step "Publish app $version (win-$cpu, self-contained, ReadyToRun)" {
        dotnet publish $project -c Release -f $tfm -r "win-$cpu" --self-contained `
            -p:PublishReadyToRun=true -o $publish -v minimal
    }
    # The published app must carry the release version too (Explorer's
    # Properties, crash reports).
    $dllVersion = (Get-Item (Join-Path $publish 'BeNGy.dll')).VersionInfo.FileVersion
    if ($dllVersion -ne "$version.0") { throw "BeNGy.dll is file version '$dllVersion', expected $version.0" }
    'BeNGy.exe', 'coreclr.dll', 'Microsoft.WindowsAppRuntime.dll' |
        ForEach-Object { Assert-Architecture (Join-Path $publish $_) $cpu }

    # The bengy command, in a folder of its own: bengy.exe and BeNGy.exe are the
    # same name on Windows. git runs git-bengy.exe for "git bengy".
    $cli = Join-Path $publish 'cli'
    New-Item -ItemType Directory $cli | Out-Null
    $built = if ($CliFrom) { Join-Path $CliFrom "bengy-win-$cpu\bengy.exe" }
    if ($built -and (Test-Path $built)) {
        Write-Host "== Command (win-$cpu) from $built"
    } else {
        $built = Join-Path $out "cli-$cpu\bengy.exe"
        try {
            Invoke-Step "Command (win-$cpu, native)" {
                dotnet publish (Join-Path $repo 'src\BeNGy.Cli\BeNGy.Cli.csproj') -c Release -r "win-$cpu" `
                    -o (Split-Path $built) -v minimal
            }
        } catch {
            throw ("$_`nA native program needs Visual Studio's C++ tools for $cpu. Without them take the one GitHub built: " +
                "gh run download <id of the `"Command`" run of this commit> -n bengy-win-$cpu -D <folder>\bengy-win-$cpu, " +
                "then add -CliFrom <folder>.")
        }
    }
    Assert-Architecture $built $cpu
    Assert-Version "bengy.exe ($cpu)" (Get-Item $built).VersionInfo.ProductVersion
    'bengy.exe', 'git-bengy.exe' | ForEach-Object { Copy-Item $built (Join-Path $cli $_) }

    Write-Host "== Portable zip ($cpu)"
    [IO.Compression.ZipFile]::CreateFromDirectory(
        $publish.TrimEnd('\'), (Join-Path $out "BeNGy-$cpu-portable.zip"),
        [IO.Compression.CompressionLevel]::Optimal, $false)

    Invoke-Step "MSI ($cpu)" {
        dotnet build (Join-Path $repo 'installer\BeNGy.Msi.wixproj') -c Release --no-incremental `
            "-p:Platform=$cpu" "-p:PublishDir=$publish" "-p:Version=$version" "-p:OutputPath=$out\msi-$cpu\" -v minimal
    }
    Copy-Item (Join-Path $out "msi-$cpu\BeNGy-$cpu.msi") $out
    Assert-Version "BeNGy-$cpu.msi" (Get-MsiProperty "$out\BeNGy-$cpu.msi" "SELECT Value FROM Property WHERE Property='ProductVersion'")

    # The bundle needs a real .ico; MAUI generated this one from appicon.svg
    # during the Release publish above.
    $icon = Join-Path $repo "src\BeNGy\obj\Release\$tfm\win-$cpu\resizetizer\r\appicon.ico"
    if (-not (Test-Path $icon)) { throw "App icon not generated: $icon" }

    Invoke-Step "Setup.exe ($cpu)" {
        dotnet build (Join-Path $repo 'installer\BeNGy.Setup.wixproj') -c Release --no-incremental `
            "-p:Platform=$cpu" "-p:MsiPath=$out\BeNGy-$cpu.msi" "-p:IconFile=$icon" "-p:Version=$version" `
            "-p:OutputPath=$out\setup-$cpu\" -v minimal
    }
    Copy-Item (Join-Path $out "setup-$cpu\BeNGy-Setup-$cpu.exe") $out
    Assert-Version "BeNGy-Setup-$cpu.exe" (Get-Item (Join-Path $out "BeNGy-Setup-$cpu.exe")).VersionInfo.ProductVersion

    if ($Msix) {
        # MAUI's resizetizer caches the manifest it generates here and does not
        # regenerate it for a new ApplicationDisplayVersion: the 1.1.1 build came
        # out as a 1.1.0.0 package. Drop the cache so the version is current.
        Remove-Item (Join-Path $repo "src\BeNGy\obj\Release\$tfm\win-$cpu\resizetizer\m") `
            -Recurse -Force -ErrorAction SilentlyContinue
        Invoke-Step "MSIX ($cpu, Store upload, unsigned)" {
            dotnet publish $project -c Release -f $tfm "-p:RuntimeIdentifier=win-$cpu" "-p:RuntimeIdentifierOverride=win-$cpu" `
                -p:WindowsPackageType=MSIX -p:AppxPackageSigningEnabled=false `
                "-p:AppxPackageDir=$out\msix-$cpu\" -v minimal
        }
        # ApplicationVersion (0) is the fourth part of the package version.
        $package = Get-ChildItem (Join-Path $out "msix-$cpu") -Recurse -Filter "BeNGy_$version.0_$cpu.msix" | Select-Object -First 1
        if (-not $package) {
            $found = (Get-ChildItem (Join-Path $out "msix-$cpu") -Recurse -Filter 'BeNGy_*.msix').Name -join ', '
            throw "Expected BeNGy_$version.0_$cpu.msix, the build produced: $found"
        }
        Copy-Item $package.FullName $out
    }
}

if ($Msix -and $Arch.Count -gt 1) {
    # One bundle rather than two uploads: for two packages of the same version
    # the Store ranks x64 above arm64 and doesn't say what an Arm PC, which can
    # run both, gets. From a bundle Windows installs the native one.
    $makeappx = Get-ChildItem "$env:USERPROFILE\.nuget\packages\microsoft.windows.sdk.buildtools\*\bin\*\x64\makeappx.exe" |
        Sort-Object FullName | Select-Object -Last 1
    if (-not $makeappx) { throw 'makeappx.exe not found in the NuGet cache (microsoft.windows.sdk.buildtools).' }
    $content = Join-Path $out 'bundle'
    New-Item -ItemType Directory $content | Out-Null
    Copy-Item (Join-Path $out "BeNGy_$version.0_*.msix") $content
    Invoke-Step 'MSIX bundle (Store upload, unsigned)' {
        & $makeappx.FullName bundle /d $content /p (Join-Path $out "BeNGy_$version.0.msixbundle") /bv "$version.0" /o | Select-Object -Last 1
    }
}

Write-Host '== Checksums'
$files = Get-ChildItem $out -File | Where-Object { $_.Extension -in '.exe', '.msi', '.zip', '.msix', '.msixbundle' }
# SHA256SUMS.txt ships with the GitHub release, so it lists the website
# downloads only; the unsigned packages go to Partner Center, not to users.
# With LF: "sha256sum -c" takes a CR for a part of the file name.
$sums = $files | Where-Object { $_.Extension -notin '.msix', '.msixbundle' } |
    ForEach-Object { "{0}  {1}`n" -f (Get-FileHash $_.FullName -Algorithm SHA256).Hash.ToLower(), $_.Name }
[IO.File]::WriteAllText((Join-Path $out 'SHA256SUMS.txt'), -join $sums)

Write-Host "== Done: $out"
$files | ForEach-Object { "{0,8:N1} MB  {1}" -f ($_.Length / 1MB), $_.Name }

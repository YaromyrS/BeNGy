<#
.SYNOPSIS
    Writes the winget manifest and the Scoop manifest of a published release.

.DESCRIPTION
    Takes the versions and checksums from the release's SHA256SUMS.txt, so it runs
    after the files are on GitHub. A build that is not in that list (no arm64 up to
    1.1.4) is left out.

    winget: artifacts\<version>\winget\manifests\y\YaromyrS\BeNGy\<version>, the
    three files for a pull request to microsoft/winget-pkgs. Checked with
    "winget validate" when winget is here.
    Scoop: packaging\scoop\bengy.json. People install from its address:
        scoop install https://raw.githubusercontent.com/YaromyrS/BeNGy/main/packaging/scoop/bengy.json

.EXAMPLE
    powershell -File tools\packaging\package-managers.ps1 -Version 1.1.5
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)][ValidatePattern('^\d+\.\d+\.\d+$')][string]$Version,
    # Another list of checksums, for a build that is not published.
    [string]$Sums
)

$ErrorActionPreference = 'Stop'
$repo = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$release = "https://github.com/YaromyrS/BeNGy/releases/download/v$Version"
$list = if ($Sums) { Get-Content -Raw $Sums } else { (New-Object Net.WebClient).DownloadString("$release/SHA256SUMS.txt") }
$hashes = @{}
foreach ($line in $list -split '\r?\n') {
    if ($line -match '^([0-9a-f]{64})\s+(\S+)$') { $hashes[$Matches[2]] = $Matches[1] }
}
$architectures = 'x64', 'arm64' | Where-Object { $hashes["BeNGy-Setup-$_.exe"] -and $hashes["BeNGy-$_-portable.zip"] }
if (-not $architectures) { throw 'No BeNGy-Setup-<arch>.exe with its portable zip in the list of checksums.' }

# UTF-8 without a byte order mark and bare line feeds: what both repositories have.
function Write-Text([string]$path, [string]$text) {
    [IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($path)) | Out-Null
    [IO.File]::WriteAllText($path, ($text.Trim() -replace '\r\n', "`n") + "`n")
}

# -- winget ---------------------------------------------------------------------
# winget warns about a schema newer than itself, and GitHub's Windows has 1.10 or 1.11.
$schema = '1.10.0'
$folder = Join-Path $repo "artifacts\$Version\winget\manifests\y\YaromyrS\BeNGy\$Version"
function Get-Header([string]$type) {
    "# yaml-language-server: `$schema=https://aka.ms/winget-manifest.$type.$schema.schema.json`n"
}
$common = "PackageIdentifier: YaromyrS.BeNGy`nPackageVersion: $Version"

Write-Text "$folder\YaromyrS.BeNGy.yaml" @"
$(Get-Header 'version')
$common
DefaultLocale: en-US
ManifestType: version
ManifestVersion: $schema
"@

$installers = foreach ($arch in $architectures) {
@"
- Architecture: $arch
  InstallerUrl: $release/BeNGy-Setup-$arch.exe
  InstallerSha256: $($hashes["BeNGy-Setup-$arch.exe"].ToUpperInvariant())
"@
}
Write-Text "$folder\YaromyrS.BeNGy.installer.yaml" @"
$(Get-Header 'installer')
$common
Platform:
- Windows.Desktop
MinimumOSVersion: 10.0.19041.0
InstallerType: burn
Scope: user
InstallModes:
- interactive
- silent
- silentWithProgress
UpgradeBehavior: install
Commands:
- bengy
Protocols:
- bengy
Installers:
$($installers -join "`n")
ManifestType: installer
ManifestVersion: $schema
"@

Write-Text "$folder\YaromyrS.BeNGy.locale.en-US.yaml" @"
$(Get-Header 'defaultLocale')
$common
PackageLocale: en-US
Publisher: YaromyrS
PublisherUrl: https://github.com/YaromyrS
PublisherSupportUrl: https://github.com/YaromyrS/BeNGy/issues
PackageName: BeNGy
PackageUrl: https://getbengy.vercel.app
License: MIT
LicenseUrl: https://github.com/YaromyrS/BeNGy/blob/main/LICENSE
ShortDescription: Turns a ticket and a title into a Git branch name in your team's format.
Description: |-
  BeNGy is a small tray app. Press Ctrl+Shift+B in any app, type a ticket number and a title, and copy a Git branch name like feature/PROJ-1234_add-user-login. It checks the name against Git's rules while you type. The bengy command does the same in a terminal.
Moniker: bengy
Tags:
- branch
- developer-tools
- git
- jira
- naming
- ticket
ReleaseNotesUrl: https://github.com/YaromyrS/BeNGy/releases/tag/v$Version
ManifestType: defaultLocale
ManifestVersion: $schema
"@
Write-Host "winget: $folder"
if (Get-Command winget -ErrorAction SilentlyContinue) {
    winget validate --manifest $folder --disable-interactivity
    if ($LASTEXITCODE) { throw "winget validate found problems (exit code $LASTEXITCODE)." }
}

# -- Scoop ----------------------------------------------------------------------
$names = @{ x64 = '64bit'; arm64 = 'arm64' }
$download = 'https://github.com/YaromyrS/BeNGy/releases/download'
$now = [ordered]@{}; $next = [ordered]@{}
foreach ($arch in $architectures) {
    $now[$names[$arch]] = [ordered]@{ url = "$release/BeNGy-$arch-portable.zip"; hash = $hashes["BeNGy-$arch-portable.zip"] }
    $next[$names[$arch]] = [ordered]@{ url = "$download/v`$version/BeNGy-$arch-portable.zip" }
}
$scoop = [ordered]@{
    version      = $Version
    description  = "Turns a ticket and a title into a Git branch name in your team's format."
    homepage     = 'https://getbengy.vercel.app'
    license      = 'MIT'
    architecture = $now
    bin          = @('cli\bengy.exe', 'cli\git-bengy.exe')
    shortcuts    = @(, @('BeNGy.exe', 'BeNGy'))
    checkver     = [ordered]@{ github = 'https://github.com/YaromyrS/BeNGy' }
    autoupdate   = [ordered]@{ architecture = $next; hash = [ordered]@{ url = '$baseurl/SHA256SUMS.txt' } }
}
# Windows PowerShell writes ' and & as codes and indents by the column.
$json = $scoop | ConvertTo-Json -Depth 6 -Compress | ForEach-Object { [regex]::Replace($_, '\\u0027', "'") }
$file = Join-Path $repo 'packaging\scoop\bengy.json'
Write-Text $file $json
if (Get-Command node -ErrorAction SilentlyContinue) {
    # Through the file: what a pipe puts in front of the text depends on the console.
    node -e "const fs=require('fs'),f=process.argv[1];fs.writeFileSync(f,JSON.stringify(JSON.parse(fs.readFileSync(f,'utf8')),null,4)+'\n')" $file
    if ($LASTEXITCODE) { throw "The Scoop manifest is not valid JSON (exit code $LASTEXITCODE)." }
}
Write-Host "Scoop:  $file"

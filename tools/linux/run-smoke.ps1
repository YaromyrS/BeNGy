<#
.SYNOPSIS
    Runs BeNGy for Linux in a Docker container (Ubuntu 24.04, headless X
    server) and brings back screenshots and a pass/fail list.

.DESCRIPTION
    Publishes src\BeNGy.Linux for linux-x64 (self-contained), builds the
    tools\linux\Dockerfile image, and runs tools\linux\smoke.sh in it.
    Screenshots and app logs land in artifacts\linux-smoke.

    Needs Docker Desktop running with the Linux engine. Nothing touches the
    desktop: the app draws on a virtual screen inside the container.

.EXAMPLE
    powershell -File tools\linux\run-smoke.ps1 -Languages en,uk,ar
#>
param(
    [string[]]$Languages = @('en', 'uk', 'ar', 'zh-Hans', 'hi')
)
$ErrorActionPreference = 'Stop'
$repo = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$publish = Join-Path $repo 'artifacts\linux-x64'
$out = Join-Path $repo 'artifacts\linux-smoke'
$image = 'bengy-linux-smoke'

foreach ($dir in $publish, $out) { if (Test-Path $dir) { Remove-Item $dir -Recurse -Force } }
New-Item -ItemType Directory -Force $out | Out-Null

dotnet publish (Join-Path $repo 'src\BeNGy.Linux\BeNGy.Linux.csproj') -c Release -r linux-x64 --self-contained -o $publish -v minimal
if ($LASTEXITCODE) { throw 'dotnet publish failed' }

docker build -t $image (Join-Path $repo 'tools\linux')
if ($LASTEXITCODE) { throw 'docker build failed' }

# smoke.sh is mounted read-only; CRLF from a Windows checkout would break bash.
$script = Join-Path $out 'smoke.sh'
[IO.File]::WriteAllText($script, ([IO.File]::ReadAllText((Join-Path $PSScriptRoot 'smoke.sh')) -replace "`r`n", "`n"))

docker run --rm `
    -v "${publish}:/app:ro" -v "${out}:/out" `
    -e APP=/app/bengy -e OUT=/out `
    $image dbus-run-session -- bash /out/smoke.sh @Languages
$code = $LASTEXITCODE
Remove-Item $script
Write-Host "Screenshots and logs: $out"
exit $code

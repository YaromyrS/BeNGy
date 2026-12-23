# BeNGy in PowerToys Command Palette

Open Command Palette (Win+Alt+Space) and type a ticket and a title:

```
PROJ-123 Add user login   →   feature/PROJ-123_add-user-login
```

The name with your default prefix is in the list below, under "Fallbacks"; Command
Palette's settings can move it up. Enter on it copies it. Under **BeNGy** the same line
gives a name for every prefix, and says what Git would refuse.

Prefixes, format, separators and language are those of the BeNGy app if it is
installed, or its defaults. The settings of the app's Microsoft Store version are out
of reach.

## Build and test

Needs the .NET 10 SDK. From this folder:

```
dotnet build -c Release -p:Platform=x64 -p:GenerateAppxPackageOnBuild=true -p:AppxPackageDir=<repo>\artifacts\cmdpal\
powershell -File ..\..\tools\packaging\test-command-palette-sandbox.ps1
```

The test runs in Windows Sandbox with the Command Palette of the PowerToys installed
on this PC. The rules are `QuickEntry` in `src/BeNGy.Core`, with their own unit tests.

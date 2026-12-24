# BeNGy - Branch Name Generator

A lightweight Windows desktop utility that helps developers generate consistently formatted Git branch names instantly. Press **Ctrl+Shift+B** from any application, enter your ticket number and description, and get a ready-to-use branch name copied to your clipboard.

<a href="https://apps.microsoft.com/detail/9p6d3v6frlrb?mode=direct"><img src="https://get.microsoft.com/images/en-us%20dark.svg" width="200" alt="Get it from Microsoft"></a>

**Download:** get it from the [Microsoft Store](https://apps.microsoft.com/detail/9p6d3v6frlrb), from [getbengy.vercel.app](https://getbengy.vercel.app), or grab the installer, the MSI, or the portable zip from [the latest release](https://github.com/YaromyrS/BeNGy/releases/latest): `x64` for most PCs, `arm64` for Windows on Arm. It runs on Windows 10 (version 2004 or later) and Windows 11, and needs nothing else installed.

With [Scoop](https://scoop.sh): `scoop install https://raw.githubusercontent.com/YaromyrS/BeNGy/main/packaging/scoop/bengy.json`

**Linux:** `.deb`, `.rpm` and `.tar.gz` for x64 and ARM64, from the same release page. **macOS:** a preview you build from source. Both are in [docs/macos-and-linux.md](docs/macos-and-linux.md).

## Features

- **Global Hotkey** -- Summon BeNGy from anywhere with Ctrl+Shift+B
- **Real-time Branch Name Preview** -- See the generated branch name update as you type
- **Git Validation** -- Real-time validation against Git branch naming rules with specific feedback on invalid characters
- **Customizable Formats** -- Configure branch prefixes (feature, bugfix, hotfix, release), title formats (kebab-case, snake_case, PascalCase), and separators
- **One-Click Copy** -- Branch name copied to clipboard via button or Enter key, with optional auto-close
- **System Tray** -- Runs quietly in the system tray with a context menu for quick access
- **Single Instance** -- Enforces only one running instance; re-activation signals the existing window
- **Theme Support** -- Follows Windows light/dark theme preference automatically, with real-time switching
- **Persistent Settings** -- User preferences saved across sessions
- **39 Languages** -- from English, Chinese, Hindi, Spanish and Arabic to Lithuanian, with Arabic, Hebrew, Persian and Urdu laid out right to left; follows Windows, or pick one in Settings, where your Windows languages come first

## The `bengy` command

The same branch names in a terminal or a script:

```
bengy PROJ-123 "Add user login"      feature/PROJ-123_add-user-login
bengy "Add user login"               feature/add-user-login
bengy -p bugfix PROJ-9 "Crash"       bugfix/PROJ-9_crash
bengy -b PROJ-123 "Add user login"   creates the branch and switches to it
bengy -c PROJ-123 "Add user login"   copies the name to the clipboard
git bengy PROJ-123 "Add user login"  the same, as a git command
```

It uses the prefix, title format and separators from BeNGy's settings. Without
`-b` it only prints the name, so `git switch -c "$(bengy PROJ-123 Add login)"`
works too. A name git would refuse is not printed: you get the reason and exit
code 1. `bengy --help` has the rest.

The Windows installers put it on your PATH (open a new terminal); in the portable
zip it is in the `cli` folder. On Linux `bengy` without arguments opens the window.
The Microsoft Store version doesn't include it. The settings of that version are
out of its reach as well: point `BENGY_SETTINGS` to a JSON file with
`default_prefix`, `title_format`, `prefix_ticket_separator` and
`ticket_title_separator` instead.

## Prerequisites

- **Windows 10** (build 19041 or later) or **Windows 11**
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) with the MAUI workload installed

To install the MAUI workload:

```
dotnet workload install maui
```

## Building

Clone the repository and restore dependencies:

```
dotnet restore BeNGy.sln
```

Build in Debug mode:

```
dotnet build BeNGy.sln
```

Build in Release mode:

```
dotnet build BeNGy.sln -c Release
```

## Running

Run the application directly:

```
dotnet run --project src/BeNGy/BeNGy.csproj
```

Or, after building, run the compiled executable from `src/BeNGy/bin/Debug/net8.0-windows10.0.19041.0/win-x64/`.

## Publishing

Release builds come from one script:

```
powershell -File tools\packaging\build-release.ps1        # Setup.exe, MSI, portable zip
powershell -File tools\packaging\build-release.ps1 -Msix  # ...plus the Microsoft Store package
```

It publishes a self-contained, ReadyToRun folder build of the app and wraps it
into `BeNGy-Setup-x64.exe` (WiX bundle), `BeNGy-x64.msi` (per-user, installs to
`%LocalAppData%\Programs\BeNGy`, no admin prompt) and `BeNGy-x64-portable.zip`,
then does the same for Windows on Arm (`arm64` in the names), all under
`artifacts\<version>\`. `-Arch x64` builds only one of them. The installers use the WiX Toolset 5 MSBuild
SDK (`installer\`), which NuGet restores. Nothing needs to be installed first.

The Store build is the same app packaged as MSIX. The release process and the
Microsoft Store checklist are in [docs/store-release.md](docs/store-release.md).

Publishing as a single-file exe is not supported: it crashed at start
(`DllNotFoundException` in `Program.Main`), and MSIX can't use it either.

## Running Tests

### Unit tests

Fast, headless, safe to run anywhere. xUnit with NSubstitute for mocking:

```
dotnet test tests/BeNGy.Tests/BeNGy.Tests.csproj
```

### UI end-to-end tests

**Recommended: run them in Windows Sandbox** so they cannot steal focus,
keystrokes, or your clipboard while you work:

```
powershell -File tests/BeNGy.E2ETests/run-e2e-sandbox.ps1
```

This launches a disposable VM (Windows Pro/Enterprise feature) with the repo and
the host's .NET install mapped in read-only, clipboard redirection disabled, and
networking off. Minimize the sandbox window and keep working; results are copied
back to `tests/BeNGy.E2ETests/TestResults/sandbox.trx`. The settings the tests
change stay in the VM's throwaway profile. Add `-Filter "FullyQualifiedName~Epic6"`
to run a part of the suite.

To run directly on your own desktop instead:

```
dotnet test tests/BeNGy.E2ETests/BeNGy.E2ETests.csproj
```

**These are not headless.** FlaUI (UIA3) drives the real desktop: it opens real
windows, synthesizes real keystrokes including the global <kbd>Ctrl</kbd>+<kbd>Shift</kbd>+<kbd>B</kbd>
hotkey, and reads the real system clipboard. While a run is in progress:

- focus will be stolen periodically,
- **your clipboard will be overwritten**,
- typing can corrupt a test, since your keystrokes interleave with synthesized ones.

They cannot run on a locked workstation or in a container, and they write to your
real BeNGy settings: they put back what they change, but one test deletes the
settings file to check the first launch. Build the app first, or set `BENGY_EXE_PATH` to point at an existing `BeNGy.exe`.

Runs are guarded against hangs by `tests/BeNGy.E2ETests/e2e.runsettings`, applied
automatically via `RunSettingsFilePath`. A single test that stops making progress
for 120s aborts the run and writes a hang dump to `TestResults/`; the whole
session is capped at 900s. For reference, the slowest test takes ~10s and a full
run ~2 minutes, plus half a minute for the sandbox to start. All tests are
expected to pass.

When adding tests: the suite shares one app instance, and `ResetForTest` puts it
back to an empty main page before each test. Wait for the thing the test needs
(`WaitForElement`, `WaitForText`, `WaitUntil`), not for a fixed time; keep a fixed
wait only to check that something does *not* happen.

## Project Structure

```
BeNGy.sln                          Solution file
global.json                        Pins .NET SDK 8.0
src/
  BeNGy.Core/
    BeNGy.Core.csproj              Logic for every platform - plain net8.0, no UI
    ViewModels/
      BaseViewModel.cs             Shared ViewModel base
      MainViewModel.cs             Branch generation logic + UI state
      SettingsViewModel.cs         Settings management
    Models/
      BranchInput.cs               Input model for branch generation
      ValidationResult.cs          Git validation result
      PreferenceKeys.cs            Constants for preference storage keys
      DelayOption.cs               Delay option model
    Services/
      BranchNameGenerator.cs       Builds branch names from structured input
      GitValidator.cs              Validates branch names against Git rules
      PrefixCatalog.cs             The user's list of branch prefixes
      JsonPreferencesService.cs    Settings in a JSON file (macOS and Linux)
      Interfaces/                  What each platform implements (ITrayService, etc.)
    Helpers/
      AppLanguages.cs              The interface languages and switching between them
      DisplayText.cs               Capitals by the rules of each language (Turkish, Greek)
      StringTransformers.cs        kebab-case, snake_case, PascalCase transforms
      SingleInstanceManager.cs     Mutex-based single instance enforcement
      HotkeyFormattingHelper.cs    Hotkey display formatting
      LaunchPolicy.cs              Tray or palette on start
      PaletteDrag.cs               Window drag arithmetic
    Resources/
      Strings.resx                 English texts (with notes for translators)
      Strings.<language>.resx      The 38 translations
  BeNGy/
    BeNGy.csproj                   The Windows app - .NET MAUI (WinUI 3)
    MauiProgram.cs                 App bootstrap, DI registration
    App.xaml.cs                    Application lifecycle
    Views/
      MainPage.xaml(.cs)           Branch name generator UI
      SettingsPage.xaml(.cs)       User settings UI
    Services/
      ClipboardService.cs          Clipboard access
      PreferencesService.cs        Persistent user preferences
      ThemeService.cs              Windows theme detection
    Helpers/
      LegacySettingsMigration.cs   Settings from 1.1.1 and earlier
      NativeMethods.cs             P/Invoke declarations
      *Converter.cs                XAML value converters
      SectionTitleExtension.cs     Settings section titles in capitals
    Platforms/
      Windows/
        TrayService.cs             System tray icon (H.NotifyIcon.WinUI)
        WindowService.cs           Window show/hide management
        HotkeyService.cs           Global hotkey registration
        StartupService.cs          Windows startup integration
        App.xaml.cs                WinUI app entry point
    Resources/                     Icons, splash screen, fonts, images
  BeNGy.Linux/                     Preview: GTK 4 / libadwaita app (GirCore)
  BeNGy.Mac/                       Preview: AppKit menu bar app (net10.0-macos)
tests/
  BeNGy.E2ETests/
    BeNGy.E2ETests.csproj          UI end-to-end tests (FlaUI / UIA3)
    e2e.runsettings                Hang timebomb + session cap (auto-applied)
    Helpers/
      AppTestFixture.cs            Launch/attach, window lookup, clipboard, input
      AutomationIds.cs             Constants mirroring the XAML AutomationIds
    Tests/
      Epic{1-7}_*.cs               Functional coverage per epic
      HiddenWindowRecoveryTests.cs Harness regression: hidden window must not hang
      LayoutFitTests.cs            Geometry: controls must fit the fixed window
  BeNGy.Tests/
    BeNGy.Tests.csproj             xUnit + NSubstitute, over BeNGy.Core
    BranchNameGeneratorTests.cs    Branch generation unit tests
    GitValidatorTests.cs           Git validation unit tests
    LocalizationTests.cs           Every translation complete, placeholders intact
    MainViewModelTests.cs          ViewModel unit tests
    SettingsViewModelTests.cs      Settings VM tests
    StringTransformersTests.cs     String transform tests
    SingleInstanceManagerTests.cs  Single instance tests
    WorkflowIntegrationTests.cs    End-to-end workflow tests
  BeNGy.Linux.Tests/               Autostart entry and XDG paths
  BeNGy.Mac.Tests/                 Hotkey key codes (net10.0; runs on Windows too)
tools/
  linux/                           Docker smoke test: the Linux app on a virtual screen
  mac/                             Smoke test for the macOS build (CI)
```

## Key Dependencies

| Package | Purpose |
|---|---|
| Microsoft.Maui.Controls 8.0 | UI framework |
| CommunityToolkit.Mvvm | MVVM source generators and base classes |
| CommunityToolkit.Maui | MAUI community extensions |
| H.NotifyIcon.WinUI | System tray icon support |
| xUnit | Test framework |
| NSubstitute | Mocking library |

## License

MIT -- see [LICENSE](LICENSE) for details.

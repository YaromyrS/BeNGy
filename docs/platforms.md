# Where BeNGy could run

Every place a developer names a git branch is a place BeNGy could be. This is
the long list, with what each one would take and what is already done.

**Status:** Shipped · In progress · Candidate

## How the code is split

- **`src/BeNGy.Core`** (plain `net8.0`, no operating system in the target):
  branch naming, git validation, settings keys, view models, and the
  translated strings in 39 languages. Every .NET front end references it.
- **Front ends** are native to their platform and stay thin: windows, tray or
  menu bar, global hotkey, start at sign-in, clipboard.
- Front ends that can't run .NET (JavaScript/TypeScript, Kotlin) need a port of
  the naming and validation rules, about 200 lines. Shared test vectors (input,
  expected branch name, expected validation errors) generated from the .NET
  tests keep the ports in agreement.

## Desktop operating systems

| Platform | What it takes | Status |
|---|---|---|
| Windows 10 2004+ / 11, x64 | WinUI 3 through .NET MAUI (`src/BeNGy`) | Shipped |
| Windows 11 on Arm (Snapdragon X, Surface Pro, Copilot+ PCs) | A native `win-arm64` build next to x64, tested on GitHub's Arm machines. Until its first release, the x64 build runs under emulation | In progress |
| Windows Server, Azure Virtual Desktop, Windows 365, Dev Box | Developers in cloud desktops: the same build, the MSI for admins | Works today, untested |
| macOS 13+ (Apple Silicon and Intel) | AppKit through .NET for macOS (`net10.0-macos`): menu bar item (`NSStatusItem`), palette (`NSPanel`), global hotkey through Carbon `RegisterEventHotKey` (no Accessibility permission), start at login through `SMAppService`. Builds need a Mac, so CI runs on GitHub's macOS runners | In progress |
| Linux (x64, ARM64) | GTK 4 + libadwaita through Gir.Core. Hotkey: the desktop's own custom shortcut running `bengy` (works on every desktop, X11 and Wayland); later the XDG GlobalShortcuts portal (KDE Plasma, GNOME 48+, Hyprland). Tray: StatusNotifierItem (KDE, Ubuntu's AppIndicator) | In progress |
| ChromeOS | The Linux build in Crostini, or the web app | Candidate |

## Stores and package managers

| Where | Platform | Notes | Status |
|---|---|---|---|
| GitHub Releases | Windows | Setup.exe, MSI, portable zip | Shipped |
| Microsoft Store | Windows | Store ID 9P6D3V6FRLRB | Shipped |
| winget (`msstore` source) | Windows | Comes with the Store listing | Shipped |
| winget (`winget-pkgs` manifest for the installer) | Windows | A pull request per release; `tools/packaging/package-managers.ps1` writes the manifest, `package-managers.yml` tries it | In progress |
| Scoop | Windows | The manifest is written by the same script and installed from its address in this repository. Scoop's main bucket wants 500 stars | In progress |
| Chocolatey | Windows | A package pointing at the MSI | Candidate |
| Homebrew cask | macOS | Wants a signed, notarized app | Candidate |
| Mac App Store | macOS | Sandboxed: Carbon hotkeys and the clipboard are allowed; start at login through `SMAppService` | Candidate |
| Direct download (DMG) | macOS | Notarization needs the Apple Developer Program ($99/year); without it Gatekeeper blocks the app | Candidate |
| Flathub (Flatpak) | Linux | The broadest reach across distributions. Its rules allow neither an AI-assisted manifest nor a submission by an AI tool, so a person has to write and send it | On hold |
| Snap Store | Linux | Ubuntu | Candidate |
| AppImage, .deb, .rpm | Linux | Direct downloads | Candidate |
| AUR, Nixpkgs, Fedora COPR | Linux | Community packaging | Candidate |

## Inside other programs (extensions)

BeNGy can live inside tools developers already have open. Some of these are
better than a standalone app: a browser extension can read the ticket number
and title straight off the ticket page.

### Browsers

| Where | Idea | Status |
|---|---|---|
| Chrome Web Store, Edge Add-ons, Firefox Add-ons, Safari | A button on the ticket page of Jira, Linear, GitHub Issues, GitLab, Azure Boards, YouTrack, ClickUp, Asana, Trello, Shortcut and Notion. It reads the ticket key and title from the page and copies the branch name: nothing to type (`extensions/browser`, one package for all but Safari). Not published yet: each store needs an account; Safari needs Apple's | In progress |

### Editors and IDEs

| Where | Idea | Status |
|---|---|---|
| VS Code Marketplace + Open VSX (VSCodium, Cursor, Windsurf, code-server, Gitpod, Theia) | "BeNGy: New Branch..." command: prefix, ticket and title in a quick input, then the branch is created and checked out through VS Code's Git API (`extensions/vscode`). Not published yet: needs a Marketplace and an Open VSX account | In progress |
| JetBrains Marketplace (IntelliJ IDEA, Rider, WebStorm, PyCharm, GoLand, PhpStorm, CLion, Android Studio) | "New Branch with BeNGy..." in the Git menu and the branches popup, in Kotlin; the IDE creates the branch (`extensions/jetbrains`). Not published yet: needs a vendor account with a public email address | In progress |
| Visual Studio Marketplace (Visual Studio 2022 17.14 and later) | "New Branch with BeNGy..." in the Extensions menu, on BeNGy.Core (`extensions/visual-studio`). Not published yet: needs a Marketplace account | In progress |
| Neovim, Vim, Emacs (Magit) | A small plugin or a call to the `bengy` CLI | Candidate, niche |

### Git clients

| Where | Idea | Status |
|---|---|---|
| Fork, Tower, Sourcetree, GitKraken, SmartGit, Sublime Merge, lazygit | Their custom commands or actions call the `bengy` CLI; documented recipes, no plugin needed | Candidate |
| `git` itself | `git bengy PROJ-123 "Add user login"` as a git subcommand (the CLI on the PATH) | In progress |
| GitHub Desktop | No plugin API | Not possible |

### Launchers and command palettes

| Where | Platform | Notes | Status |
|---|---|---|---|
| PowerToys Command Palette (and the older PowerToys Run) | Windows | `extensions/command-palette`, on BeNGy.Core. A second product in the Microsoft Store | In progress |
| Flow Launcher, Wox | Windows | C# plugins | Candidate |
| Raycast | macOS and Windows | `extensions/raycast`, TypeScript. The Raycast Store needs an account there | In progress |
| Alfred | macOS | Workflow around the CLI | Candidate |
| KRunner, Ulauncher, Albert, GNOME Shell search provider | Linux | Plugins around the CLI or Core | Candidate |

### Issue trackers and team tools

| Where | Idea | Status |
|---|---|---|
| Jira Cloud (Forge app) | "Copy branch name" in the issue panel, with the team's convention stored once for the whole site | Candidate |
| Azure DevOps (Marketplace extension) | The same on the work item form | Candidate |
| YouTrack, GitLab | Apps or the browser extension | Candidate |
| Slack, Microsoft Teams | `/branch PROJ-123 Add user login` | Candidate, low |

### Everywhere else

| Where | Idea | Status |
|---|---|---|
| `bengy` command line tool (`src/BeNGy.Cli`) | Prints or creates the branch; the base for the git client recipes and scripts. In the Windows installers and the Linux app; a native file for each system from the "Command" workflow. Later: `dotnet tool`, Homebrew formula, npm | In progress |
| Web app / PWA on getbengy.vercel.app | Works with nothing installed: ChromeOS, a locked-down work PC, an iPad | Candidate |
| Phones | No git work happens there | Not planned |

## Order

1. macOS and Linux apps, Windows on Arm, the `bengy` command and the VS Code
   extension: written, waiting for the next release or a store account.
2. The browser extension that reads the ticket from the page.
3. Package managers: the winget installer manifest and Scoop.
4. Raycast and PowerToys Command Palette.
5. JetBrains plugin and Visual Studio extension.
6. A ready macOS app, once an Apple Developer account pays off.

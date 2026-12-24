# Changelog

All notable changes to BeNGy will be documented in this file.

## [Unreleased]

## [1.1.5] - 2026-12-24

### Added

- **The `bengy` command**: `bengy PROJ-123 "Add user login"` prints the branch name in a terminal, in the format from your settings. `-b` creates the branch and switches to it, `-c` copies the name, and `git bengy` does the same. The Windows installers put it on your PATH.
- **Windows on Arm**: Setup, MSI, portable and Microsoft Store builds that run natively on Arm PCs (Snapdragon X, Surface Pro) instead of under x64 emulation.
- **Linux downloads**: `.deb`, `.rpm` and `.tar.gz` for x64 and ARM64, tried on Ubuntu, Debian, Fedora, openSUSE and Arch. The `bengy` command comes with the app.
- **`bengy:` links**: `bengy:new?ticket=PROJ-123&title=Add%20user%20login` opens BeNGy with the fields filled in, from a browser, a script or a launcher. A link only fills the fields in; copying stays with you.

### Fixed

- **BeNGy no longer closes by itself when you leave Settings**: Opening and closing Settings quickly could end the app without a message.
- **A name git would refuse is no longer shown as fine**: A title like ".NET 8 upgrade" without a ticket makes `feature/.net-8-upgrade`, and git allows no part of a name to start with a dot (or to end with `.lock`). BeNGy now says so.
- **Escape and Ctrl+C work right after BeNGy starts**: Until Settings had been opened once, Escape didn't close the window and Ctrl+C didn't copy the branch name.
- **BeNGy starts without a taskbar**: When Windows couldn't add the tray icon, for example because BeNGy started before the taskbar did or while Windows showed its "finish setting up your device" page, BeNGy closed right away. It now runs, and adds the icon as soon as Windows lets it.
- **The tray icon comes back after Explorer restarts**: It used to stay away until BeNGy was started again.

## [1.1.4] - 2026-12-21

### Fixed

- **Settings keep their header in view**: The back and close buttons scrolled away with the settings. They now stay at the top of the window while the settings scroll under them.

## [1.1.3] - 2026-12-21

### Added

- **39 interface languages**: English, Chinese (Simplified and Traditional), Hindi, Spanish, Arabic, French, Bengali, Portuguese, Indonesian, Urdu, German, Japanese, Vietnamese, Turkish, Filipino, Korean, Persian, Malay, Italian, Thai, Polish, Ukrainian, Dutch, Romanian, Greek, Hungarian, Swedish, Czech, Hebrew, Catalan, Serbian (Latin), Bulgarian, Slovak, Danish, Finnish, Croatian, Norwegian Bokmål and Lithuanian. BeNGy uses the language of Windows. To choose another one, go to Settings > Appearance > Language and restart BeNGy; the list starts with your Windows languages and, below a line, has the rest by number of speakers. In Arabic, Hebrew, Persian and Urdu the window is laid out right to left. Branch names stay as they are in every language.

### Changed

- **Auto-close delay**: The list shows the speed (Fast, Normal and so on), and the time in milliseconds is written under the setting's name, so the choice fits the list in every language.

### Fixed

- **No palette at sign-in with both versions installed**: With the Microsoft Store version and the installer version both set to "Start with Windows", the palette opened every time you signed in. The second copy to start now closes without opening it.

## [1.1.2] - 2026-12-09

### Changed

- **The first launch opens the palette**: Right after installing, launching BeNGy (for example with the Microsoft Store's Launch button) showed nothing but a tray icon. The first launch now opens the palette. Later launches follow "Start minimized to tray" as before, and "Start with Windows" always starts in the tray.

### Fixed

- **Starting in the tray leaves the keyboard focus alone**: Launched from Start (seen with the Microsoft Store build), BeNGy's hidden window could take the focus, so the next keys you typed went nowhere.
- **Updating keeps your settings**: This version stores its settings in a new place. Your settings from 1.1.1 or earlier are copied there the first time it starts.

## [1.1.1] - 2026-12-09

### Fixed

- **"Start minimized" works**: BeNGy starts in the tray as the setting says, instead of opening the palette on every launch. This includes signing in to Windows with "Start with Windows" on.

## [1.1.0] - 2026-11-11

### Added

- **Ctrl+C copies the branch name**: It keeps BeNGy open and the form filled, unlike Enter or the Copy button. With text selected in a field, Ctrl+C copies that selection as usual.
- **Installers**: `BeNGy-Setup-x64.exe` and `BeNGy-x64.msi` install per user to `%LocalAppData%\Programs\BeNGy` without an admin prompt. A portable zip is also available.
- **Microsoft Store packaging**: An MSIX build where "Start with Windows" uses a Windows startup task. Turning BeNGy off in Task Manager's startup apps is respected.

### Changed

- **PowerToys-style palette window**: The main window is now a borderless, rounded launcher palette with an acrylic backdrop (Mica, then a solid fill, when acrylic is unavailable). It opens horizontally centered at a quarter of the screen height, like PowerToys Run, with a short fade-and-rise entrance. Drag it by its header strip to move it.
- **Recording a new summon hotkey**: Settings no longer greys out. The hotkey card is outlined while recording, and Esc or the current hotkey cancels.
- **Fluent design tokens**: Colors, type, and icons follow Fluent: the Windows system accent color, Segoe UI Variable, Segoe Fluent Icons, and Cascadia Mono for the branch preview. Inputs and dropdowns are restyled at the WinUI level.
- **Main page layout**: Prefix and ticket share a row, the branch name sits in a preview card with a copy button, and validation problems appear as a one-line warning bar. The palette grows and shrinks to fit its content.
- **Settings as cards**: Settings opens inside the same palette and is laid out as PowerToys-style settings cards.

### Fixed

- Branch names without a ticket now use the prefix separator after the prefix (`feature/add-user-login`, not `feature_add-user-login`), so git tools group them under the prefix folder.
- The palette is sized in device-independent pixels, so it fits on displays scaled above 100%.
- The ticket field gets keyboard focus every time BeNGy is summoned.
- The Settings page no longer has an invisible back button that took keyboard focus, showed a stray "Back" tooltip, and added a hidden Tab stop.
- Screen readers announce the branch preview by the branch name itself.
- Switching between the form and Settings is immediate. It used to fade through an empty or partly black palette for up to half a second.
- Dragging the palette works again after the Windows updates of November 2026.

## [1.0.0] - 2026-03-15

### Added

- **Project Foundation & App Shell**: Launch from Windows Start Menu, system tray icon with context menu, single-instance enforcement, main window with hide/show pattern, and app lifecycle management.
- **Branch Name Generation Core**: MVVM-based branch generator with prefix dropdown (feature, bugfix, hotfix, release), ticket number input, title/description input, and real-time branch name preview with automatic title transformation (kebab-case, snake_case, PascalCase).
- **Validation & Error Prevention**: Real-time git branch name validation against git naming rules, visual validation status indicators, and specific invalid character feedback with helpful guidance.
- **Clipboard & Completion Flow**: Copy to clipboard via button or Enter key, auto-close after copy, and Escape key to dismiss without copying.
- **Global Hotkey Activation**: Summon BeNGy from any application using Ctrl+Shift+B, hotkey conflict detection with user warnings, and tray menu fallback access.
- **User Settings & Configuration**: Settings panel accessible from main window and tray, configurable default prefix, title format, prefix-ticket and ticket-title separators, auto-close toggle, and persistent settings across sessions.
- **Theme & Visual Polish**: Automatic light/dark theme detection following Windows system preference, real-time theme switching without restart, and PowerToys-inspired Fluent Design styling.

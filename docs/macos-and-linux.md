# BeNGy on macOS and Linux (preview)

Both apps are native to their platform and share everything else with the
Windows app through `src/BeNGy.Core`: branch naming, git validation, settings
and the ten interface languages. There are no downloads yet; build them from
source as below. See [platforms.md](platforms.md) for what comes next.

## macOS

A menu bar app for macOS 13 or later, Apple silicon and Intel
(`src/BeNGy.Mac`, AppKit through .NET for macOS).

- **Open the palette** with Control+Shift+B in any app, from the menu bar
  icon, or by opening BeNGy again.
- **Return** copies the branch name; **Escape** hides the palette.
- **Start when you sign in** adds BeNGy to System Settings > General >
  Login Items, where you can also remove it.
- Settings are in `~/Library/Application Support/BeNGy/settings.json`.

The hotkey uses Carbon's `RegisterEventHotKey`, which needs no Accessibility
permission. Changing the hotkey in Settings isn't there yet; the saved
hotkey (shared with Windows: Win is Command) applies at start.

### Build

On a Mac with Xcode and the .NET 10 SDK:

```
cd src/BeNGy.Mac
dotnet workload install macos
dotnet build -c Release
open bin/Release/net10.0-macos/BeNGy.app
```

The macOS workload has to match your Xcode: the newest one needs the newest
Xcode. With Xcode 26.6 and a .NET 10.0.4xx SDK, install the workload that
goes with it: `dotnet workload install macos --version 10.0.401` (the CI
does this).

The build isn't signed or notarized, so macOS only runs it from where you
built it. Downloadable builds need an Apple Developer ID.

## Linux

A GTK 4 and libadwaita app (`src/BeNGy.Linux`, through Gir.Core). It needs
GTK 4.14 and libadwaita 1.5 or later: Ubuntu 24.04, Fedora 40, Debian 13 and
newer, on any desktop (GNOME, KDE Plasma, Xfce, Cinnamon and others), X11 or
Wayland.

- **Open the palette** by running `bengy`. A running BeNGy opens its palette
  instead of starting a second copy, so a desktop shortcut that runs `bengy`
  is the hotkey (see below).
- **Enter** copies the branch name; **Escape** or the close button hides the
  palette. BeNGy keeps running in the background, so the copied name stays
  pasteable; **Ctrl+Q** or Quit in the menu ends it.
- **Start when you sign in** writes `~/.config/autostart/io.github.yaromyrs.BeNGy.desktop`,
  which starts BeNGy hidden (`bengy --background`).
- Settings are in `~/.config/bengy/settings.json` (`$XDG_CONFIG_HOME` is respected).

### The hotkey

Wayland doesn't let apps grab keys for themselves, so the desktop does it:

- **GNOME**: Settings > Keyboard > View and Customize Shortcuts > Custom
  Shortcuts > Add: command `bengy`, shortcut Ctrl+Shift+B.
- **KDE Plasma**: System Settings > Keyboard > Shortcuts > Add New >
  Command or Script: `bengy`, then set the shortcut.
- **Xfce**: Settings > Keyboard > Application Shortcuts > Add: `bengy`.

Use the full path if `bengy` isn't on your `PATH`.

### Build and install

With the .NET 8 SDK and GTK 4 and libadwaita installed:

```
dotnet publish src/BeNGy.Linux -c Release -r linux-x64 --self-contained -o ~/.local/share/bengy
ln -s ~/.local/share/bengy/bengy ~/.local/bin/bengy
bengy
```

For ARM64, use `-r linux-arm64`.

## Testing

- `tests/BeNGy.Linux.Tests` and `tests/BeNGy.Mac.Tests` cover the parts that
  need no GTK or AppKit, and run on any OS.
- `tools/linux/run-smoke.ps1` runs the Linux app in Docker (Ubuntu 24.04, a
  virtual screen): it types a branch, checks the clipboard, the second
  `bengy`, `bengy --background` and Settings, and keeps screenshots in
  `artifacts/linux-smoke`.
- GitHub Actions builds and smoke-tests both on every change
  (`.github/workflows/linux.yml`, `.github/workflows/macos.yml`).

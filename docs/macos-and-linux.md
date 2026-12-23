# BeNGy on macOS and Linux (preview)

Both apps are native to their platform and share everything else with the
Windows app through `src/BeNGy.Core`: branch naming, git validation, settings
and the 39 interface languages. Linux has ready downloads from the release after
1.1.4 on; the macOS app has to be built from source for now. See [platforms.md](platforms.md) for what comes next.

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

### Install

From [the latest release](https://github.com/YaromyrS/BeNGy/releases/latest), for
x64 and ARM64 (ARM computers: `arm64` in place of `x64`):

| System | File | Install | Remove |
|---|---|---|---|
| Ubuntu 24.04, Debian 13 and newer | `BeNGy-x64.deb` | `sudo apt install ./BeNGy-x64.deb` | `sudo apt remove bengy` |
| Fedora | `BeNGy-x64.rpm` | `sudo dnf install ./BeNGy-x64.rpm` | `sudo dnf remove bengy` |
| openSUSE Tumbleweed | `BeNGy-x64.rpm` | `sudo zypper install --allow-unsigned-rpm ./BeNGy-x64.rpm` | `sudo zypper remove bengy` |
| Arch and others | `BeNGy-linux-x64.tar.gz` | unpack it, then `./bengy/install.sh` (no root needed) | `./bengy/install.sh --uninstall` |

BeNGy is then in the applications menu, and `bengy` with a ticket and a title is
the command: `bengy PROJ-123 "Add user login"`. The last file needs GTK 4,
libadwaita and ICU from your distribution (on Arch:
`sudo pacman -S gtk4 libadwaita icu`).

There is no package repository yet: for an update, install the new file over the
old one. `SHA256SUMS-linux.txt` has the checksums.

### The hotkey

Wayland doesn't let apps grab keys for themselves, so the desktop does it:

- **GNOME**: Settings > Keyboard > View and Customize Shortcuts > Custom
  Shortcuts > Add: command `bengy`, shortcut Ctrl+Shift+B.
- **KDE Plasma**: System Settings > Keyboard > Shortcuts > Add New >
  Command or Script: `bengy`, then set the shortcut.
- **Xfce**: Settings > Keyboard > Application Shortcuts > Add: `bengy`.

Use the full path if `bengy` isn't on your `PATH`.

### Build

With the .NET 8 SDK and GTK 4 and libadwaita installed:

```
dotnet publish src/BeNGy.Linux -c Release -r linux-x64 --self-contained -o artifacts/linux-x64
artifacts/linux-x64/bengy
```

For ARM64, use `linux-arm64`. `installer/linux/build-packages.sh` makes the
downloads from it.

## Testing

- `tests/BeNGy.Linux.Tests` and `tests/BeNGy.Mac.Tests` cover the parts that
  need no GTK or AppKit, and run on any OS.
- `tools/linux/run-smoke.ps1` runs the Linux app in Docker (Ubuntu 24.04, a
  virtual screen): it types a branch, checks the clipboard, the second
  `bengy`, `bengy --background` and Settings, and keeps screenshots in
  `artifacts/linux-smoke`.
- `installer/linux/test-package.sh` installs a download on a clean system in a
  container, uses it and removes it.
- GitHub Actions does all this for both apps on every change
  (`.github/workflows/linux.yml`, `.github/workflows/macos.yml`).

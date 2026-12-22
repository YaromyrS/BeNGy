# Ready-made Linux builds: design

Approved by the user on 2026-12-22 as part of the plan "command, Linux builds,
VS Code extension".

**Why.** BeNGy for Linux exists only as source. People should be able to
download a file, install it and find BeNGy in the applications menu.

**What.** Six files with every release, built and tested by GitHub:

| File | For |
|---|---|
| `BeNGy-x64.deb`, `BeNGy-arm64.deb` | Ubuntu 24.04, Debian 13 and newer |
| `BeNGy-x64.rpm`, `BeNGy-arm64.rpm` | Fedora, openSUSE Tumbleweed |
| `BeNGy-linux-x64.tar.gz`, `BeNGy-linux-arm64.tar.gz` | Everything else (Arch and others); `install.sh` puts it in `~/.local` without root |

The names never change, so a site can link to `releases/latest/download/<name>`.
`SHA256SUMS-linux.txt` goes with them.

**What gets installed.** The app in `lib/bengy` (with .NET inside), `bengy` and
`git-bengy` in `bin`, a menu entry, an icon and AppStream metadata. GTK 4.14,
libadwaita 1.5 and ICU come from the system as dependencies.

**Approaches considered.**

1. `dpkg-deb` and `rpmbuild` over one staged folder (chosen): both are in
   Ubuntu, and one `install.sh` decides the layout for all three formats.
2. nfpm: one config for deb and rpm, but one more program to download and trust.
3. Flatpak only: works everywhere, but needs a review at Flathub first, and
   from inside the sandbox `bengy` is no command. It is the next step.

**Not in this step.** An apt or dnf repository (updates mean downloading the new
file), signing, Flathub, Snap, AppImage.

**Tests.** CI installs every package on a clean system (Ubuntu 24.04, Debian 13,
Fedora, openSUSE Tumbleweed; both architectures), runs the command and
`git bengy`, drives the window with `tools/linux/smoke.sh`, removes the package
and checks nothing is left behind.

**Release.** Publishing a GitHub release starts the same build for its tag and
adds the files to it. No release happens without the user.

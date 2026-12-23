#!/usr/bin/env bash
# Installs one Linux download on a clean system, uses it and removes it. Runs as
# root in a container; tools/ and artifacts/ are the repository's:
#
#   docker run --rm -v "$PWD:/bengy:ro" -v "$PWD/artifacts/out:/out" debian:13 \
#     bash /bengy/installer/linux/test-package.sh /bengy/artifacts/packages/BeNGy-x64.deb
set -euo pipefail

package=$1
tools=$(cd "$(dirname "$0")/../../tools" && pwd)
. /etc/os-release
echo "== $PRETTY_NAME, $(uname -m), $(basename "$package")"

failed=0
check() { if [ "$2" = "$3" ]; then echo "ok   $1"; else echo "FAIL $1: expected '$2', got '$3'"; failed=$((failed + 1)); fi; }
bengy_files() { find / -xdev \( -path /proc -o -path /bengy -o -path /out -o -path /tmp -o -path /var -o -path /root/.config \) -prune -o -iname '*bengy*' -print 2>/dev/null | sort; }

test_tools_deb="git xvfb x11-utils xdotool xclip imagemagick dbus fonts-dejavu-core adwaita-icon-theme desktop-file-utils appstream librsvg2-bin"
export DEBIAN_FRONTEND=noninteractive
case $package in
    *.deb)
        apt-get update -q >/dev/null
        # Alone first: the package has to bring everything the app needs.
        apt-get install -yq --no-install-recommends "$package" >/dev/null
        bin=/usr/bin; remove() { apt-get purge -yq bengy >/dev/null; } ;;
    *.rpm)
        if command -v dnf >/dev/null; then
            dnf install -yq --setopt=install_weak_deps=False "$package" >/dev/null
            remove() { dnf remove -yq bengy >/dev/null; }
        else
            zypper -q --non-interactive --no-gpg-checks install --no-recommends --allow-unsigned-rpm "$package" >/dev/null
            remove() { zypper -q --non-interactive remove bengy >/dev/null; }
        fi
        bin=/usr/bin ;;
    *.tar.gz)
        # The libraries it asks for, and desktop-file-utils: every desktop has it (the file
        # manager needs it), and without it nothing learns about bengy: links.
        if command -v pacman >/dev/null; then
            pacman -Syu --noconfirm --needed gtk4 libadwaita icu desktop-file-utils >/dev/null
        else
            apt-get update -q >/dev/null
            apt-get install -yq --no-install-recommends libgtk-4-1 libadwaita-1-0 libicu74 desktop-file-utils >/dev/null
        fi
        mkdir /tmp/download && tar -xzf "$package" -C /tmp/download
        sh /tmp/download/bengy/install.sh
        bin=$HOME/.local/bin; remove() { sh /tmp/download/bengy/install.sh --uninstall; } ;;
esac

check 'the command works right after installing' 'feature/PROJ-1_add-login' "$("$bin/bengy" PROJ-1 'Add login' 2>&1)"

if command -v apt-get >/dev/null; then
    # shellcheck disable=SC2086
    apt-get install -yq --no-install-recommends $test_tools_deb >/dev/null
elif command -v dnf >/dev/null; then
    dnf install -yq --setopt=install_weak_deps=False git-core xorg-x11-server-Xvfb xdpyinfo xdotool xclip ImageMagick dbus-daemon \
        dejavu-sans-fonts adwaita-icon-theme desktop-file-utils appstream procps-ng librsvg2-tools >/dev/null
elif command -v pacman >/dev/null; then
    pacman -S --noconfirm --needed git xorg-server-xvfb xorg-xdpyinfo xdotool xclip imagemagick dbus \
        ttf-dejavu adwaita-icon-theme desktop-file-utils appstream procps-ng librsvg >/dev/null
else
    zypper -q --non-interactive install --no-recommends git-core xorg-x11-server-Xvfb xdpyinfo xdotool xclip ImageMagick dbus-1 dbus-1-daemon \
        dejavu-fonts adwaita-icon-theme desktop-file-utils AppStream findutils rsvg-convert >/dev/null
fi

export PATH="$bin:$PATH"
check 'git bengy' 'bugfix/PROJ-9_crash' "$(git bengy -p bugfix PROJ-9 Crash 2>&1)"

share=$(dirname "$bin")/share
entry=$share/applications/io.github.yaromyrs.BeNGy.desktop
check 'the menu entry is valid' '' "$(desktop-file-validate "$entry" 2>&1)"
check 'the menu entry starts BeNGy' "Exec=\"$bin/bengy\" %u" "$(grep ^Exec= "$entry")"
check 'bengy: links open BeNGy' "x-scheme-handler/bengy=io.github.yaromyrs.BeNGy.desktop;" "$(grep ^x-scheme-handler/bengy= "$share/applications/mimeinfo.cache")"
appstreamcli validate --no-net "$share/metainfo/io.github.yaromyrs.BeNGy.metainfo.xml" || check 'the metadata is valid' yes no
# Drawn by the library GTK itself draws icons with.
icon=$share/icons/hicolor/scalable/apps/io.github.yaromyrs.BeNGy.svg
check 'the icon can be drawn' '128 x 128' "$(rsvg-convert -w 128 -h 128 "$icon" -o /tmp/icon.png 2>&1 && identify -format '%w x %h' /tmp/icon.png 2>&1)"
cp /tmp/icon.png "${OUT:-/out}/icon.png" 2>/dev/null || true

echo '-- the window'
APP=$bin/bengy OUT=${OUT:-/out} dbus-run-session -- bash "$tools/linux/smoke.sh" en || failed=$((failed + 1))

remove
check 'nothing is left after removing it' '' "$(bengy_files)"

echo "Failed checks: $failed"
[ "$failed" -eq 0 ]

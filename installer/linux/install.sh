#!/bin/sh
# Installs BeNGy for you alone, no root needed, or removes it again:
#
#   ./install.sh                 into ~/.local
#   ./install.sh --uninstall
#
# PREFIX=/usr/local ./install.sh (as root) installs it for everyone.
# The .deb and .rpm packages are made with this script too (DESTDIR).
set -eu

prefix=${PREFIX:-$HOME/.local}
root=${DESTDIR:-}$prefix
id=io.github.yaromyrs.BeNGy
here=$(CDPATH='' cd -- "$(dirname -- "$0")" && pwd)

app=$root/lib/bengy
desktop=$root/share/applications/$id.desktop
icon=$root/share/icons/hicolor/scalable/apps/$id.svg
metainfo=$root/share/metainfo/$id.metainfo.xml
license=$root/share/doc/bengy/copyright

remove() {
    # Only a folder that is BeNGy's.
    if [ -f "$app/bengy.dll" ]; then rm -rf "$app"; fi
    rm -f "$root/bin/bengy" "$root/bin/git-bengy" "$desktop" "$icon" "$metainfo" "$license"
    rmdir "$root/share/doc/bengy" 2>/dev/null || true
}

# The menu and the icons, for desktops that don't notice by themselves.
refresh() {
    [ -z "${DESTDIR:-}" ] || return 0
    update-desktop-database -q "$root/share/applications" 2>/dev/null || true
    gtk-update-icon-cache -qtf "$root/share/icons/hicolor" 2>/dev/null || true
}

case ${1:-} in
    '') ;;
    --uninstall)
        remove; refresh
        echo "BeNGy is removed from $prefix. Your settings are still in ${XDG_CONFIG_HOME:-$HOME/.config}/bengy."
        exit 0 ;;
    *) echo "Usage: ./install.sh [--uninstall]" >&2; exit 2 ;;
esac

remove
mkdir -p "$root/lib" "$root/bin" "$(dirname "$desktop")" "$(dirname "$icon")" "$(dirname "$metainfo")" "$(dirname "$license")"
cp -R "$here/app" "$app"
chmod -R u=rwX,go=rX "$app"
chmod 755 "$app/bengy"
ln -s ../lib/bengy/bengy "$root/bin/bengy"
ln -s ../lib/bengy/bengy "$root/bin/git-bengy"
install -m 644 "$here/share/$id.svg" "$icon"
install -m 644 "$here/share/$id.metainfo.xml" "$metainfo"
install -m 644 "$here/LICENSE" "$license"

# The full path: ~/.local/bin is not on every desktop's PATH.
while IFS= read -r line; do
    case $line in
        Exec=*) printf 'Exec="%s/bin/bengy" %%u\n' "$prefix" ;;
        *) printf '%s\n' "$line" ;;
    esac
done < "$here/share/$id.desktop" > "$desktop"
chmod 644 "$desktop"
refresh

[ -z "${DESTDIR:-}" ] || exit 0
echo "BeNGy is installed: look for it in the applications menu, or run $prefix/bin/bengy"
case :$PATH: in
    *:"$prefix/bin":*) ;;
    *) echo "To use the bengy command by name, add $prefix/bin to your PATH." ;;
esac

#!/usr/bin/env bash
# Drives BeNGy for Linux on a headless X server and photographs it, per
# interface language: the palette with a valid and an invalid branch name, and
# Settings. Checks that Enter copies the branch name and hides the palette,
# that running `bengy` again opens the running copy, and that
# `bengy --background` leaves it hidden.
#
# Runs inside the tools/linux/Dockerfile image (or any Linux desktop
# environment with Xvfb, xdotool, xclip and ImageMagick):
#   APP=/app/bengy OUT=/out dbus-run-session -- bash smoke.sh en uk ar
set -euo pipefail

app=${APP:-/app/bengy}
out=${OUT:-/out}
languages=("$@")
[ ${#languages[@]} -gt 0 ] || languages=(en)
mkdir -p "$out"

export DISPLAY=:99 GDK_BACKEND=x11 NO_AT_BRIDGE=1 GSK_RENDERER=cairo
Xvfb :99 -screen 0 1280x900x24 -nolisten tcp &
xvfb=$!
trap 'kill $xvfb 2>/dev/null || true' EXIT
for _ in $(seq 50); do xdpyinfo >/dev/null 2>&1 && break; sleep 0.1; done

failures=0
fail() { echo "FAIL [$lang]: $*"; failures=$((failures + 1)); }
pass() { echo "ok   [$lang]: $*"; }

# The visible BeNGy window, empty when there is none.
palette() { xdotool search --onlyvisible --name '^BeNGy$' 2>/dev/null | head -1 || true; }

wait_palette() {
    for _ in $(seq 100); do
        local id; id=$(palette)
        [ -n "$id" ] && { echo "$id"; return 0; }
        sleep 0.2
    done
    return 1
}

wait_hidden() {
    for _ in $(seq 50); do [ -z "$(palette)" ] && return 0; sleep 0.2; done
    return 1
}

shot() { import -window "$1" "$out/$lang-$2.png"; }

type_branch() { # ticket, title: types into the focused ticket field, Tab, title
    xdotool type --delay 20 "$1"
    xdotool key Tab
    xdotool type --delay 20 "$2"
    sleep 1
}

for lang in "${languages[@]}"; do
    config=$(mktemp -d)
    mkdir -p "$config/bengy"
    printf '{ "language": "%s" }\n' "$lang" > "$config/bengy/settings.json"
    export XDG_CONFIG_HOME=$config
    printf '' | xclip -selection clipboard

    "$app" > "$out/$lang-app.log" 2>&1 &
    pid=$!

    if ! win=$(wait_palette); then
        fail "no palette within 20 s"; kill $pid 2>/dev/null || true; continue
    fi
    pass "the first start opens the palette"
    xdotool windowfocus --sync "$win" 2>/dev/null || true
    sleep 1

    type_branch 'PROJ-1234' 'Add user login'
    shot "$win" 1-valid
    xdotool key Return
    sleep 0.5
    copied=$(xclip -o -selection clipboard 2>/dev/null || true)
    [ "$copied" = 'feature/PROJ-1234_add-user-login' ] && pass "Enter copies '$copied'" || fail "clipboard has '$copied'"
    wait_hidden && pass "the palette hides after copying" || fail "the palette stayed open"

    "$app" --background || fail "bengy --background failed"
    sleep 1
    [ -z "$(palette)" ] && pass "--background leaves the running copy hidden" || fail "--background opened the palette"

    # A link from the browser extension, to the running copy.
    "$app" 'bengy:new?ticket=PROJ-9&title=From%20a%20link&prefix=bugfix' || fail "bengy with a link failed"
    if win=$(wait_palette); then
        xdotool windowfocus --sync "$win" 2>/dev/null || true
        sleep 1
        xdotool key Return
        sleep 0.5
        copied=$(xclip -o -selection clipboard 2>/dev/null || true)
        [ "$copied" = 'bugfix/PROJ-9_from-a-link' ] && pass "a link fills the palette in" || fail "after a link the clipboard has '$copied'"
        wait_hidden || fail "the palette stayed open after a link"
    else
        fail "a link opened nothing"
    fi

    "$app" || fail "a second bengy failed"
    if win=$(wait_palette); then
        pass "running bengy again opens the palette"
        xdotool windowfocus --sync "$win" 2>/dev/null || true
        sleep 1
        type_branch 'PROJ-1234' 'Fix login bug? [draft]'
        shot "$win" 2-invalid

        # Settings: a window of its own.
        xdotool key ctrl+comma
        sleep 2
        settings=
        for id in $(xdotool search --onlyvisible --name '.' 2>/dev/null); do
            [ "$id" != "$win" ] && settings=$id
        done
        if [ -n "$settings" ]; then
            pass "Ctrl+, opens Settings"
            shot "$settings" 3-settings
        else
            fail "no Settings window"
        fi
    else
        fail "a second bengy opened nothing"
    fi

    kill $pid 2>/dev/null || true
    wait $pid 2>/dev/null || true
    rm -rf "$config"
done

echo "failures: $failures"
exit $failures

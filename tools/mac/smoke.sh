#!/usr/bin/env bash
# Starts the built BeNGy.app once per interface language, waits for its
# palette (a launch by hand opens it), photographs the screen and quits it.
# Run from the repo root after building src/BeNGy.Mac:
#   OUT=artifacts/mac-smoke bash tools/mac/smoke.sh en uk ar
set -euo pipefail

out=${OUT:-artifacts/mac-smoke}
languages=("$@")
[ ${#languages[@]} -gt 0 ] || languages=(en)
mkdir -p "$out"

app=$(find src/BeNGy.Mac/bin -name BeNGy.app -type d -maxdepth 5 | head -1)
[ -n "$app" ] || { echo "FAIL: no BeNGy.app under src/BeNGy.Mac/bin"; exit 1; }
echo "app: $app"

# Lists BeNGy's on-screen windows (layer and bounds) without needing the
# screen recording permission, which window titles would.
windows=$(mktemp -d)/windows
cat > "$windows.swift" <<'SWIFT'
import CoreGraphics
let all = CGWindowListCopyWindowInfo(.optionOnScreenOnly, kCGNullWindowID) as? [[String: Any]] ?? []
for w in all where (w[kCGWindowOwnerName as String] as? String) == "BeNGy" {
    print("layer \(w[kCGWindowLayer as String] ?? "?") bounds \(w[kCGWindowBounds as String] ?? "?")")
}
SWIFT
swiftc -O -o "$windows" "$windows.swift"

settings="$HOME/Library/Application Support/BeNGy/settings.json"
mkdir -p "$(dirname "$settings")"
failures=0

for lang in "${languages[@]}"; do
    printf '{ "language": "%s" }\n' "$lang" > "$settings"

    "$app/Contents/MacOS/BeNGy" > "$out/$lang-app.log" 2>&1 &
    pid=$!

    # The palette is a normal-level panel; the status item lives in layer 25.
    shown=
    for second in $(seq 30); do
        sleep 1
        kill -0 "$pid" 2>/dev/null || break
        if "$windows" | grep -q '^layer 3 '; then shown=$second; break; fi
    done

    if ! kill -0 "$pid" 2>/dev/null; then
        echo "FAIL [$lang]: BeNGy exited"
        cat "$out/$lang-app.log"
        failures=$((failures + 1))
        continue
    fi
    "$windows" | sed "s/^/     [$lang] window: /"
    if [ -n "$shown" ]; then
        echo "ok   [$lang]: the palette opened after ${shown} s"
    else
        echo "FAIL [$lang]: no palette within 30 s"
        failures=$((failures + 1))
    fi
    sleep 1
    screencapture -x "$out/$lang-screen.png" || echo "note [$lang]: no screenshot (screen recording not allowed here)"

    kill "$pid" 2>/dev/null || true
    wait "$pid" 2>/dev/null || true
done

echo "failures: $failures"
exit $failures

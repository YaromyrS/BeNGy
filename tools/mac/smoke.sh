#!/usr/bin/env bash
# Starts the built BeNGy.app once per interface language, checks that it keeps
# running (menu bar app, palette open on a launch by hand), photographs the
# screen and quits it. Run from the repo root after building src/BeNGy.Mac:
#   OUT=artifacts/mac-smoke bash tools/mac/smoke.sh en uk ar
set -euo pipefail

out=${OUT:-artifacts/mac-smoke}
languages=("$@")
[ ${#languages[@]} -gt 0 ] || languages=(en)
mkdir -p "$out"

app=$(find src/BeNGy.Mac/bin -name BeNGy.app -type d -maxdepth 5 | head -1)
[ -n "$app" ] || { echo "FAIL: no BeNGy.app under src/BeNGy.Mac/bin"; exit 1; }
echo "app: $app"

settings="$HOME/Library/Application Support/BeNGy/settings.json"
mkdir -p "$(dirname "$settings")"
failures=0

for lang in "${languages[@]}"; do
    printf '{ "language": "%s" }\n' "$lang" > "$settings"

    "$app/Contents/MacOS/BeNGy" > "$out/$lang-app.log" 2>&1 &
    pid=$!
    sleep 8

    if kill -0 "$pid" 2>/dev/null; then
        echo "ok   [$lang]: BeNGy is running"
        screencapture -x "$out/$lang-screen.png" || echo "note [$lang]: no screenshot (screen recording not allowed here)"
    else
        echo "FAIL [$lang]: BeNGy exited"
        cat "$out/$lang-app.log"
        failures=$((failures + 1))
    fi

    kill "$pid" 2>/dev/null || true
    wait "$pid" 2>/dev/null || true
done

echo "failures: $failures"
exit $failures

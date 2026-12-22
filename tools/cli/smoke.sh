#!/usr/bin/env bash
# Checks a built bengy command the way people use it: names, pipes, git, wrong
# usage. Runs on Linux, macOS and Windows (Git Bash), with throwaway settings and
# repositories.
#   bash tools/cli/smoke.sh path/to/bengy
#   DESKTOP_APP=1 bash tools/cli/smoke.sh path/to/bengy   # the Linux app
set -uo pipefail

bengy=$(cd "$(dirname "$1")" && pwd)/$(basename "$1")
work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT
export HOME=$work/home XDG_CONFIG_HOME=$work/config
# Windows asks the system for the settings folder, whatever the environment says.
case $(uname -s) in
    Darwin) settings="$HOME/Library/Application Support/BeNGy/settings.json" ;;
    Linux) settings=$XDG_CONFIG_HOME/bengy/settings.json ;;
    *) settings=$work/settings.json; export BENGY_SETTINGS=$(cygpath -w "$settings") ;;
esac
export GIT_CONFIG_GLOBAL=$work/gitconfig LC_ALL=C.UTF-8
mkdir -p "$HOME" "$work/bin" "$work/repo"
printf '[user]\n\tname = Test\n\temail = test@example.com\n' > "$GIT_CONFIG_GLOBAL"

failures=0
check() { # name, expected, actual
    if [ "$2" = "$3" ]; then echo "ok    $1"; else echo "FAIL  $1: expected '$2', got '$3'"; failures=$((failures + 1)); fi
}

check 'ticket and title'    'feature/PROJ-123_add-user-login' "$("$bengy" PROJ-123 'Add user login')"
check 'words without quotes' 'feature/PROJ-123_add-user-login' "$("$bengy" PROJ-123 Add user login)"
check 'title only'          'feature/add-user-login'          "$("$bengy" 'Add user login')"
check 'another prefix'      'bugfix/PROJ-9_crash'             "$("$bengy" -p bugfix PROJ-9 Crash)"
check 'Ukrainian through a pipe' 'feature/PROJ-1_додати-вхід'  "$("$bengy" PROJ-1 'Додати вхід' | cat)"
check 'only a line feed at the end' '1' "$("$bengy" PROJ-1 x | tail -c 2 | od -An -c | grep -c '1*x  *\\n')"

message=$("$bengy" 'Fix login?' 2>&1 >/dev/null); check 'a refused name: exit code' 1 $?
case $message in *"'?'"*) echo 'ok    a refused name: the reason';; *) echo "FAIL  a refused name: '$message'"; failures=$((failures + 1));; esac
check 'a refused name: no output' '' "$("$bengy" 'Fix login?' 2>/dev/null)"
"$bengy" --nonsense x >/dev/null 2>&1; check 'wrong usage: exit code' 2 $?
# (Without arguments the Linux app opens its window instead.)
[ -n "${DESKTOP_APP:-}" ] || { "$bengy" >/dev/null 2>&1; check 'no arguments: exit code' 2 $?; }
"$bengy" --help | grep -q '^Usage: bengy'; check 'help' 0 $?
"$bengy" --version | grep -Eq '^bengy [0-9]+\.[0-9]+\.[0-9]+$'; check 'version' 0 $?

cd "$work/repo" || exit 1
"$bengy" -b PROJ-1 x >/dev/null 2>&1; check 'outside a repository: exit code' 1 $?
git init --quiet --initial-branch=main && git commit --quiet --allow-empty -m first
# A repository may come with a program called git: it must not be the one that runs.
for name in git git.exe; do cp "$bengy" "$name"; chmod +x "$name"; done
# (This variable would make Windows itself skip the current folder.)
env -u NoDefaultCurrentDirectoryInExePath "$bengy" -b PROJ-9 planted >/dev/null 2>&1
check 'git in the repository is not run' 'feature/PROJ-9_planted' "$(command git branch --show-current)"
rm -f git git.exe; git switch --quiet main
check 'without -b nothing changes' 'main' "$("$bengy" PROJ-1 'Add login' >/dev/null; git branch --show-current)"
check '-b prints the name'  'feature/PROJ-1_add-login' "$("$bengy" -b PROJ-1 'Add login')"
check '-b switches to it'   'feature/PROJ-1_add-login' "$(git branch --show-current)"
git switch --quiet main
"$bengy" -b PROJ-1 'Add login' >/dev/null 2>&1; check 'the branch exists: exit code' 1 $?
check 'the branch exists: stays' 'main' "$(git branch --show-current)"

case $bengy in *.exe) cp "$bengy" "$work/bin/git-bengy.exe";; *) ln -s "$bengy" "$work/bin/git-bengy";; esac
check 'git bengy'           'feature/PROJ-2_add-login' "$(PATH="$work/bin:$PATH" git bengy PROJ-2 'Add login')"

mkdir -p "$(dirname "$settings")"
printf '{ "default_prefix": "task", "title_format": "snake_case", "language": "uk" }' > "$settings"
check 'the app'\''s settings' 'task/PROJ-1_add_login' "$("$bengy" PROJ-1 'Add login')"
message=$("$bengy" 'x?' 2>&1); [[ $message == *символ* ]]; check 'messages in the app'\''s language' 0 $?

echo "Failed checks: $failures"
[ "$failures" -eq 0 ]

# The `bengy` command

Approved on 2026-12-22. First of three pieces, in this order: the command, ready
Linux builds (they carry the command), the VS Code extension.

## Why

BeNGy names branches from a window. Developers who are already in a terminal, or
in a script, need the same names without leaving it.

## What it does

```
bengy PROJ-123 "Add user login"      -> feature/PROJ-123_add-user-login
bengy "Add user login"               -> feature/add-user-login
bengy -p bugfix PROJ-9 "Crash"       -> bugfix/PROJ-9_crash
bengy -b PROJ-123 "Add user login"   creates the branch and switches to it
bengy -c PROJ-123 "Add user login"   copies the name
git bengy ...                        the same
```

- Without `-b` it only prints the name and changes nothing. Standard output has
  the name alone, so `git switch -c "$(bengy ...)"` works.
- Prefix, title format and separators come from BeNGy's settings; `-p` overrides
  the prefix.
- A name git would refuse is not printed: the reason goes to standard error and
  the exit code is 1. Wrong usage is 2. A failed `git` or clipboard call is 1.
- On Linux `bengy` without arguments still opens the window (also with
  `--background` and GApplication's own `--gapplication-*`). Anything else is the
  command.

## Goals, non-goals

- **Goal:** the same input gives the same name as the app, always.
- **Goal:** quick enough to type without noticing it.
- **Non-goals:** talking to Jira or GitHub, changing settings, pushing, a
  translated `--help`.
- **Would make it a failure:** renaming or touching a branch when not asked to.

## Approaches

| | Trade-off |
|---|---|
| **C# on `BeNGy.Core`, one native binary per platform (chosen)** | The naming rules stay in one place. Native AOT needs care with the settings JSON |
| Go, Rust or Node | Smaller or easier to install, but a second copy of the rules to keep in step |
| `BeNGy.exe` itself takes arguments | No new file, but a windowed Windows program can't print to the terminal it was started from, and it starts slowly |

## Calls made while writing this up

- **What is a ticket.** The first word, when it looks like one: a project key, a
  hyphen and a number (`PROJ-123`), or only a number (`123`). The rest is the
  title, with or without quotes. `-t` names a ticket of any other shape; with `-t`
  every word belongs to the title, so `-t ""` means "no ticket".
- **Where the code lives.** The command itself is in `src/BeNGy.Core/CommandLine`,
  without a console or process of its own, so tests can run it; `src/BeNGy.Cli` is
  the program; the Linux app calls the same code.
- **Settings.** Linux and macOS read the app's `settings.json`, Windows the
  installed app's `preferences.dat`. The file is only read. Missing or unreadable:
  the defaults. The Microsoft Store version keeps its settings inside its package,
  where the command can't see them: it uses the defaults there.
- **Windows file names.** `bengy.exe` and `BeNGy.exe` are the same name on Windows,
  so the command gets a folder of its own, `cli`, next to the app. The installer
  puts that folder on the user's PATH and takes it off again on uninstall.
- **`git bengy`** is a second copy named `git-bengy`: git runs any `git-<name>` it
  finds on PATH.
- **Clipboard:** `clip.exe` on Windows, `pbcopy` on macOS, `wl-copy` or `xclip` on
  Linux.

## Left to the builder

Exact help text, class names, and how the native binaries are built in CI.

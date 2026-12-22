# `bengy` command Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** `bengy PROJ-123 "Add user login"` prints the branch name the app would make; `-b` creates the branch, `-c` copies the name.

**Architecture:** The command is a class in `BeNGy.Core/CommandLine` that takes its arguments, settings, git, clipboard and writers from outside, so tests run it without a process. `src/BeNGy.Cli` is a thin Native AOT program around it; the Linux app calls the same class when it gets arguments.

**Tech Stack:** .NET 8, xUnit, Native AOT, WiX 5, GitHub Actions. No new packages.

**Spec:** `docs/superpowers/specs/2026-12-22-bengy-command-design.md`

## Global Constraints

- Standard output has the branch name alone; everything else goes to standard error.
- Exit codes: 0 done, 1 invalid name or failed git/clipboard, 2 wrong usage.
- Without `-b` nothing in the repository changes. Settings are only read.
- git and clipboard programs start with an argument list, never through a shell.
- Messages from `GitValidator` stay translated; `--help` is English.
- No AOT or trim warnings: no reflection-based JSON.

## Review Focus

1. `bengy "PROJ-123 Add user login"`, pasted as one argument: the same name as with two. (Task 1)
2. A Ukrainian title through a pipe or `$(...)`: UTF-8, not `?`. (Task 3)
3. A damaged or hand-edited settings file, or a value of another type: the defaults, not a crash. (Task 2)
4. `-b` outside a repository, or for a branch that exists: git's own message, exit 1, the current branch stays. (Task 3)
5. An option after the title, and a title that starts with a hyphen: options work anywhere, `--` ends them. (Task 1)

---

### Task 1: The command

**Files:**
- Create: `src/BeNGy.Core/CommandLine/BranchArguments.cs`, `BranchSettings.cs`, `BranchCommand.cs`
- Test: `tests/BeNGy.Tests/CommandLine/BranchCommandTests.cs`

**Interfaces, produces:**
- `record BranchSettings(string Prefix, string TitleFormat, string PrefixTicketSeparator, string TicketTitleSeparator, string Language)` with `static BranchSettings Default`, from `PreferenceKeys`
- `interface ICommandGit { int CreateBranch(string name, TextWriter error); }`
- `interface ICommandClipboard { bool TryCopy(string text, TextWriter error); }`
- `class BranchCommand(BranchSettings settings, ICommandGit git, ICommandClipboard clipboard, TextWriter output, TextWriter error, string version)` with `int Run(IReadOnlyList<string> args)`
- `static class BranchArguments` with `TryParse(IReadOnlyList<string> args, out ParsedArguments parsed, out string problem)`

- [ ] **Step 1: Failing tests.** One theory, arguments -> name, with default settings:

| Arguments | Output |
|---|---|
| `PROJ-123` `Add user login` | `feature/PROJ-123_add-user-login` |
| `PROJ-123` `Add` `user` `login` | `feature/PROJ-123_add-user-login` |
| `PROJ-123 Add user login` (one argument) | `feature/PROJ-123_add-user-login` |
| `Add user login` | `feature/add-user-login` |
| `PROJ-123` | `feature/PROJ-123` |
| `42` `Fix it` | `feature/42_fix-it` |
| `-p` `bugfix` `PROJ-9` `Crash` | `bugfix/PROJ-9_crash` |
| `PROJ-9` `Crash` `--prefix=bugfix` | `bugfix/PROJ-9_crash` |
| `-t` `gh_7` `Crash` | `feature/gh_7_crash` |
| `-t` `` `UTF-8` `support` | `feature/utf-8-support` |
| `--` `-v` `flag` | `feature/-v-flag` |

  Also: other settings are used (`snake_case`, `_`, `/` give `feature_PROJ-1/add_login`); `Fix login?` prints nothing on output, the reason on error, returns 1 and never calls git, even with `-b`; no words, `-x`, and `-p` without a value return 2; `-b` calls git with the name and returns its code; `-c` copies, and a failed copy returns 1; `-bc` does both; `--help` and `--version` print on output and return 0.
- [ ] **Step 2:** `dotnet test tests/BeNGy.Tests --filter BranchCommand`: fails to compile.
- [ ] **Step 3:** Implement. Ticket: first word of all words joined, matching `^(\p{L}[\p{L}\p{N}_]*-\d+|\d+)$`. The name is printed after git and clipboard succeed, and git runs first.
- [ ] **Step 4:** The filter passes. **Step 5:** Commit.

### Task 2: Settings files

**Files:**
- Create: `src/BeNGy.Core/CommandLine/SettingsFile.cs`
- Test: `tests/BeNGy.Tests/CommandLine/SettingsFileTests.cs`

**Interfaces, produces:** `static BranchSettings SettingsFile.Read(string? path)`; `static string? SettingsFile.DefaultPath()` for Windows, macOS and Linux.

- [ ] **Step 1: Failing tests.** `{"default_prefix":"task","title_format":"snake_case"}` (JsonPreferencesService) and `{"":{"default_prefix":"task","ticket_title_separator":"/"}}` (the Windows app) are read, with defaults for what is missing; a missing file, `{ broken`, `[]` and `{"default_prefix":5}` give the defaults; a file written by `JsonPreferencesService.Set` reads back.
- [ ] **Step 2:** Fails. **Step 3:** Implement with `JsonDocument`. **Step 4:** Passes. **Step 5:** Commit.

### Task 3: The program

**Files:**
- Create: `src/BeNGy.Cli/BeNGy.Cli.csproj` (AssemblyName `bengy`, `PublishAot`), `Program.cs`; `src/BeNGy.Core/CommandLine/ProcessGit.cs`, `ProcessClipboard.cs`
- Test: `tests/BeNGy.Tests/CommandLine/ProcessGitTests.cs` (temporary repositories)
- Modify: `BeNGy.sln`

**Interfaces, consumes:** Tasks 1 and 2. **Produces:** `static int BranchProgram.Run(string[] args)` in Core, which wires settings, language, UTF-8 output, git and clipboard; both programs call it.

- [ ] **Step 1: Failing tests.** In a new repository `CreateBranch("feature/x")` returns 0 and `git branch --show-current` says `feature/x`; for an existing branch, and outside a repository, it returns non-zero, git's message is on error, and the current branch is unchanged.
- [ ] **Step 2:** Fails. **Step 3:** Implement (`git switch -c <name>`). Clipboard: `clip.exe` with UTF-16LE input, `pbcopy`, `wl-copy` when `WAYLAND_DISPLAY` is set, else `xclip -selection clipboard`.
- [ ] **Step 4:** Passes. Then `dotnet publish src/BeNGy.Cli -c Release -r win-x64`: no warnings, and the native file prints `feature/PROJ-1_додати-вхід` as UTF-8 through a pipe, creates a branch in a scratch repository, and works as `git bengy` when copied to `git-bengy.exe`.
- [ ] **Step 5:** Commit.

### Task 4: Linux: one `bengy` for both

**Files:** Modify `src/BeNGy.Linux/Program.cs`, `tools/linux/smoke.sh`. Test: `tests/BeNGy.Linux.Tests`.

**Interfaces, produces:** `static bool LaunchMode.IsCommand(string[] args)`.

- [ ] **Step 1: Failing test.** `[]`, `--background` and `--gapplication-service` open the app; `PROJ-1 x`, `--help` and `-b x` are the command.
- [ ] **Step 2:** Fails. **Step 3:** Implement before any GTK type is touched; the smoke test also runs the command without a display.
- [ ] **Step 4:** Unit tests pass; the smoke test passes in Docker or CI. **Step 5:** Commit.

### Task 5: Windows installer and downloads

**Files:** Modify `tools/packaging/build-release.ps1`, `installer/Package.wxs`, `tools/packaging/test-installers-sandbox.ps1`.

- [ ] **Step 1:** Failing checks in the sandbox test, for Setup.exe and the MSI: `cli\bengy.exe PROJ-1 "Add login"` prints the name, `cli\git-bengy.exe` exists, the user's PATH has the folder after install and not after uninstall, and other PATH entries are unchanged.
- [ ] **Step 2:** The build publishes the command into `<publish>\cli` for each architecture (so the portable zip has it too); the MSI adds `[INSTALLFOLDER]cli` to the user's PATH with `<Environment Permanent="no" Part="last" System="no">`.
- [ ] **Step 3:** Trial build with `-OutDir artifacts\trial`; the sandbox test passes. **Step 4:** Commit.

### Task 6: CI and docs

**Files:** Create `.github/workflows/cli.yml`; modify `README.md`, `CHANGELOG.md`, `docs/platforms.md`.

- [ ] **Step 1:** CI builds the native command on Windows, macOS and Linux (x64 and arm64) and runs the examples from the spec against each.
- [ ] **Step 2:** README section with the spec's examples; changelog; platforms table. **Step 3:** Green in CI. Commit.

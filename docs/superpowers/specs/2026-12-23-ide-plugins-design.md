# BeNGy in JetBrains IDEs and Visual Studio

Approved in chat on 2026-12-23: both, after the launchers.

## What a person gets

"New Branch with BeNGy..." in the IDE's own menu. A window with prefix, ticket and title;
below them the name as it will be, or what git would refuse. The button creates the
branch and switches to it. Nothing is copied and no other window opens.

## Approaches considered

1. **A window of its own, next to the IDE's "New Branch" (chosen).** All three fields and
   the name in sight at once, like the app.
2. Filling in the IDE's own "New Branch" window. JetBrains has a place for suggested
   names, but they come before anything is typed; Visual Studio has no such place.
3. Opening the app through a `bengy:` link. Needs the app and leaves the IDE.

## Calls made while writing this up

- **JetBrains:** Kotlin, for 2025.2 and later. The rules are written a fourth time
  (C#, TypeScript, and a copy of that for Raycast); `tests/naming-examples.json` holds
  them to the same names. The branch is created through the IDE's `GitBrancher`, so its
  log, notifications and rollback work as always. With several repositories in the
  project the window asks which one.
- **Visual Studio:** the newer VisualStudio.Extensibility model, outside Visual Studio's
  process, for 2022 (17.14) and later. It runs on .NET and uses BeNGy.Core as it is. That
  model gives no access to Visual Studio's own Git, so it runs `git switch -c` like the
  `bengy` command; Visual Studio notices the new branch by itself. It can't disable the
  window's OK button either: with a bad name the window opens again and says why.
- **Settings:** the IDE's own come first; what is empty there is the installed app's, or
  BeNGy's default.
- **English only** for now, like the VS Code extension.

## Publishing (needs the owner's accounts)

- JetBrains Marketplace: a vendor account with a website and an email address that
  everybody sees.
- Visual Studio Marketplace: the same publisher as for VS Code.

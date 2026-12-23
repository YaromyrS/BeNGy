# BeNGy in Raycast and PowerToys Command Palette

Approved in chat on 2026-12-23: both, after the browser extension.

## What a person gets

One line, as for the `bengy` command: `PROJ-123 Add user login`. The first word is the
ticket when it looks like one. Below the line stands the finished name with every
prefix, the default one first; Enter copies it. A name git would refuse says why and
can't be copied.

In Command Palette the same line works on its first page too, without opening BeNGy
first: then only the default prefix is offered, and only for a ticket with a title, so
that BeNGy stays out of other searches.

## Approaches considered

1. **A list that follows the typing (chosen).** One line, one Enter; all prefixes in
   sight. The same in both launchers.
2. A form with prefix, ticket and title, like the app's window. More keys for the same
   name, and the app itself already opens with one shortcut.
3. Only opening the app through a `bengy:` link. Little work, but needs the app and
   adds a window.

## Calls made while writing this up

- **One rule for the line.** `QuickEntry` in BeNGy.Core, taken out of the command's
  arguments. Raycast has it in TypeScript; `tests/quick-entry-examples.json` holds both
  to the same answers.
- **Settings** are the installed app's, read like the command reads them. Raycast has
  preferences too, which come first; Command Palette has none of its own.
- **Raycast** takes a folder that stands alone, so the shared TypeScript files are
  copied into it and a test compares them. English only: Raycast allows nothing else.
- **Command Palette** finds extensions by their package, so this is a package of its
  own and not a part of the app. It uses the app's 39 languages.

## Publishing (needs the owner's accounts)

- Raycast: a Raycast account whose name goes into `author`, then `npm run publish`,
  which opens a pull request in raycast/extensions.
- Command Palette: a second product in Partner Center, whose identity goes into
  `Package.appxmanifest`; the package is tagged for the gallery there or on winget.

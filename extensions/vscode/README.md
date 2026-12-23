# BeNGy: Git Branch Names

Type a ticket and a title, get a branch in your team's format:

```
PROJ-123 + "Add user login"   →   feature/PROJ-123_add-user-login
```

Run **BeNGy: New Branch...** from the Command Palette (or the `...` menu of Source
Control), pick a prefix, type the ticket (or leave it empty) and the title. The
name shows while you type, together with anything git would refuse. Enter creates
the branch and switches to it. Escape changes nothing.

## Settings

| Setting | Default | |
|---|---|---|
| `bengy.prefixes` | feature, bugfix, hotfix, release, task | The prefixes to choose from |
| `bengy.defaultPrefix` | feature | The one offered first |
| `bengy.titleFormat` | kebab-case | Or `snake_case`, `PascalCase` |
| `bengy.prefixTicketSeparator` | `/` | What stands after the prefix |
| `bengy.ticketTitleSeparator` | `_` | What stands between the ticket and the title |

Put them in the workspace's `.vscode/settings.json` and the whole team gets the
same names.

## With the BeNGy app

You don't need [the app](https://getbengy.vercel.app). If it is installed, the
extension uses its settings until you change them here. (The Microsoft Store
version keeps its settings where other programs can't read them.)

The extension collects nothing and connects to nothing.

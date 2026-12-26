# Microsoft Store listing

Text for Partner Center. Paste it as is; the limits are Partner Center's.
Keep it in step with the website (getbengy.vercel.app) and the app.

## Properties

| Field | Value |
|---|---|
| Category | Developer tools |
| Privacy policy URL | https://getbengy.vercel.app/privacy |
| Website | https://getbengy.vercel.app |
| Support contact info | https://github.com/YaromyrS/BeNGy/issues |

## Store listing (English)

The other 38 languages are in [store-listing/](store-listing/), one file
each, in the same order. Claude translated them; native speakers have not
reviewed them, and no such review is planned.

**Product name:** BeNGy

**Short description** (up to 1,000 characters):

> Git branch names, one hotkey away. Press Ctrl+Shift+B in any app, type a
> ticket number and a title, and copy a branch name that git will accept.

**Description** (up to 10,000 characters):

> BeNGy is a small Windows tray app for developers who name a git branch after
> every ticket.
>
> Press Ctrl+Shift+B in any app. BeNGy opens with the cursor in the ticket
> field. Pick a prefix, type the ticket number and a title as a normal
> sentence, and the branch name builds as you type:
> feature/PROJ-1234_add-user-login. Press Enter to copy it and close BeNGy,
> then paste it wherever you create the branch.
>
> The name is checked against git's rules as you type. If git would reject it,
> BeNGy names the characters that are the problem.
>
> Make the names match your team's convention:
> • Prefixes: feature, bugfix, hotfix, release and task are built in. Add your
>   own and remove the ones you don't use.
> • Title format: kebab-case, snake_case or PascalCase.
> • Separators between the prefix, ticket and title: / _ - or .
>
> BeNGy waits quietly in the system tray, one instance at a time. Turn on Start
> with Windows to have it ready after you sign in. It follows your light or
> dark theme and your Windows accent color, and you can record a different
> shortcut in Settings.
>
> BeNGy speaks 39 languages. It uses the language of Windows, and you can
> choose another one in Settings.
>
> No account, no telemetry, no network requests. Your settings stay on your PC.
>
> BeNGy is free and open source: https://github.com/YaromyrS/BeNGy

**What's new in this version** (up to 1,500 characters):

> BeNGy now speaks 39 languages. It uses the language of Windows. To choose
> another one, go to Settings > Appearance > Language and restart BeNGy; your
> Windows languages are at the top of the list. In Arabic, Hebrew, Persian and
> Urdu the window is laid out right to left. Branch names stay as they are in
> every language.
>
> BeNGy now runs natively on Windows PCs with an Arm processor.
>
> Fixed: with both the Microsoft Store version and the installer version set
> to Start with Windows, the palette opened every time you signed in. It no
> longer does.
>
> Also fixed: BeNGy could close by itself when you left Settings, and its tray
> icon did not come back after the Windows taskbar restarted.

**Product features** (up to 20, each up to 200 characters):

1. Opens from any app with a global shortcut (Ctrl+Shift+B by default, change it in Settings)
2. Builds the branch name as you type: prefix, ticket number and title
3. Checks the name against git's rules and points out the characters git would reject
4. Prefixes feature, bugfix, hotfix, release and task, plus your own
5. Title formats: kebab-case, snake_case or PascalCase
6. Choose the separators: / _ - or .
7. Enter copies and closes, Ctrl+C copies and keeps BeNGy open, Esc closes without copying
8. Lives in the system tray; optional Start with Windows
9. Follows your light or dark theme and your accent color
10. 39 interface languages; Arabic, Hebrew, Persian and Urdu are laid out right to left
11. No account, no telemetry, no network access

**Search terms** (up to 7, 30 characters each, 21 words in all):

1. git branch name
2. branch name generator
3. git
4. developer tools
5. jira ticket
6. hotkey
7. clipboard

**Copyright and trademark info:** © 2026 YaromyrS

**Screenshots** (PNG, at least 1366×768; captions up to 200 characters), in
[store-screenshots/](store-screenshots/), upload in this order:

| File | Caption |
|---|---|
| `1-desktop-light.png` (1920×1080) | Press Ctrl+Shift+B in any app and BeNGy opens near the top of your screen. |
| `2-branch-name-dark.png` | Type a ticket number and a title. The branch name builds as you type; Enter copies it. |
| `3-git-rules-light.png` | Checked against git's rules: BeNGy names the characters git would reject. |
| `4-settings-dark.png` | Choose your prefixes, title format, separators, shortcut and theme. |
| `5-settings-light.png` | Language, light or dark theme, and Start with Windows. |

They were taken from version 1.1.3 in Windows Sandbox at 100% scale, on a
generated wallpaper (not a Windows Spotlight image, which we have no rights to).
Each translated listing has the same five shots of the app in its language, in
`store-screenshots/<language>/`.

## Submission options: notes for certification

**Restricted capability `runFullTrust`:**

> BeNGy is a desktop app (WinUI 3 / .NET MAUI) packaged with the Desktop
> Bridge. It needs full trust to register a global keyboard shortcut
> (RegisterHotKey), to show a notification-area (tray) icon, and to copy the
> branch name to the clipboard from a window that is summoned from any app.
> It makes no network requests and collects no data.

**Notes for certification:**

> BeNGy lives in the system tray. The first launch after installing opens
> its window; later launches start in the tray (Settings > "Start minimized
> to tray", on by default). To open it from the tray: press Ctrl+Shift+B,
> double-click the BeNGy tray icon, or launch it from Start again. Type a
> ticket number (for example PROJ-1234) and a title (for example "Add user
> login"); the branch name appears below. Press Enter to copy it. The tray
> icon's menu has Open, Settings and Exit.

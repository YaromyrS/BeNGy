# BeNGy in the browser

Click the button on a ticket page and the branch name is on the clipboard:

```
[PROJ-123] Add user login - Jira   →   feature/PROJ-123_add-user-login
```

Works on Jira, GitHub, GitLab, Azure DevOps, Linear, YouTrack, Redmine, Bugzilla,
Forgejo and Gitea, also on your company's own server. On any other page the
heading becomes the title. Select text first, and that is the title.

The popup shows the prefix, ticket and title to change; Enter copies again.
**Open in BeNGy** hands them to [the app](https://getbengy.vercel.app), if it is
installed. The shortcut is Alt+Shift+B; browsers let you change it.

Prefixes, title format and separators are in the extension's options: a browser
extension can't read the app's settings.

## What it may do

It reads a page only when you click the button, and asks for no access to any site.
It collects nothing and connects to nothing. Of a ticket's title only letters,
digits, `-`, `_` and `.` get into the name, so that nothing a stranger wrote into a
ticket can run when you paste it into a terminal.

## Build and test

```
npm ci
npm run build          # dist/ is the extension: "Load unpacked" in Chrome or Edge
npm run test:unit
npm run test:browser   # needs: npx playwright-core install chromium
```

The languages come from the app's own texts (`src/BeNGy.Core/Resources`) and
`texts.json`. The naming rules are `extensions/vscode/src/naming.ts`.

# BeNGy - Git Branch Names

Type a ticket and a title, pick a prefix, press Enter:

```
PROJ-123 Add user login   →   feature/PROJ-123_add-user-login
```

The first word is the ticket when it looks like one (`PROJ-123`, `123`). A title
alone is fine too. The command shows the name with every prefix, says what Git would
refuse, and copies the name or pastes it into the app you came from.

## Settings

Prefixes, title format and separators are in the extension's preferences. What you
leave empty comes from [the BeNGy app](https://getbengy.vercel.app) if it is
installed (not from its Microsoft Store version, whose settings no other app can
read), or is BeNGy's default. The app isn't needed.

The extension connects to nothing.

## Development

The source is in [BeNGy's repository](https://github.com/YaromyrS/BeNGy/tree/main/extensions/raycast).
`src/shared` are copies of the VS Code extension's files: `npm run sync` renews them.

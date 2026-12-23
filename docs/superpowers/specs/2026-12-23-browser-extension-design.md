# BeNGy in the browser

Approved in chat on 2026-12-23: the extension takes the ticket and the title from
the page by itself, copies the branch name, and can open BeNGy through a protocol
of its own.

## What a person gets

A click on the toolbar button (or Alt+Shift+B) on a ticket page: the branch name is
on the clipboard, and a small window shows it with the prefix, ticket and title to
change. A change is copied with Enter or Copy. "Open in BeNGy" hands ticket, title
and prefix to the installed app.

One package for Chrome, Edge, Brave, Opera, Vivaldi and Firefox, in BeNGy's 39
languages. Safari needs an Apple account, which is postponed.

## Approaches considered

1. **A popup that reads the page when it is opened (chosen).** Needs no access to
   any site in advance (`activeTab`), so the browser shows no "read all your data"
   warning, and it works on self-hosted Jira and GitLab too.
2. A button inside every ticket page. Nicer to find, but needs permission for each
   site, breaks when a site changes its page, and can't know self-hosted ones.
3. One click without a window. Fastest, but the prefix could not be chosen.

## Reading the page

The ticket comes from the address, the title from the page's heading or tab title.
Rules go by the form of the address (`/browse/KEY-1`, `/issues/1`), not by a list of
sites. Text selected on the page is the title. Nothing found: empty fields.

**The page is untrusted.** Anyone can write a ticket, and the name is pasted into a
terminal. Only letters, digits, `-`, `_`, `.` and spaces of a title are kept; a
ticket with any other sign is ignored. `tests/page-title-examples.json` holds the
extension and the app to the same rule.

## The bengy: link

`bengy:new?ticket=PROJ-1&title=Add%20login&prefix=feature`. Any page can open such a
link, so the app only fills the fields in, cleaned by the same rule; it never copies,
creates or runs anything from it. A prefix that is not among the app's own is ignored.

## Settings

Prefixes, default prefix, title format and both separators, in the browser's synced
storage: an extension can't read the app's settings.

## Naming rules

`extensions/vscode/src/naming.ts` is used as it is, so all front ends keep to
`tests/naming-examples.json`.

## Left out

Creating the branch (a browser can't), a list of sites, statistics of any kind.

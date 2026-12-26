# Releasing BeNGy

BeNGy ships two ways from the same code:

| Channel | Artifact | Packaging |
|---|---|---|
| Website / GitHub Releases | `BeNGy-Setup-<arch>.exe`, `BeNGy-<arch>.msi`, `BeNGy-<arch>-portable.zip` | unpackaged |
| Microsoft Store | `BeNGy_<version>.0.msixbundle` | MSIX (packaged), x64 and arm64 in one file |

`<arch>` is `x64` or `arm64` (Windows on Arm).

`powershell -File tools\packaging\build-release.ps1 -Msix` builds all of them into
`artifacts\<version>\`, plus `SHA256SUMS.txt`. It empties that folder first: to try
the build of a version that is already out, add `-OutDir artifacts\trial`. The version is
`ApplicationDisplayVersion` in `src\BeNGy\BeNGy.csproj`. Keep `ApplicationVersion`
at `0`: it becomes the fourth part of the MSIX version, and the Store rejects a
non-zero fourth part.

## Website release

1. Bump `ApplicationDisplayVersion`, update `CHANGELOG.md`, merge to `main`, tag `vX.Y.Z`.
2. Build: `powershell -File tools\packaging\build-release.ps1`.
3. Test: `powershell -File tools\packaging\test-installers-sandbox.ps1` installs,
   runs and uninstalls the three x64 downloads in Windows Sandbox. The arm64 ones
   can't run there: the "Windows on Arm" workflow installs the MSI and runs the UI
   tests on GitHub's Arm machines, so wait until it is green for the release commit.
4. `gh release create vX.Y.Z (Get-ChildItem artifacts\X.Y.Z -File | Where-Object Extension -notin '.msix', '.msixbundle').FullName --notes-file <notes>`
   (PowerShell): both architectures and `SHA256SUMS.txt`, without the Store packages.

The website links to `releases/latest/download/<file name>`, so keep the file
names exactly as the script produces them.

The installers are not code-signed, so SmartScreen warns on first run until the
files build reputation. A code-signing certificate removes that.

## Microsoft Store (first submission)

BeNGy has been live since 1.1.2 (published 2026-12-10): Store ID `9P6D3V6FRLRB`,
[apps.microsoft.com/detail/9p6d3v6frlrb](https://apps.microsoft.com/detail/9p6d3v6frlrb).
The steps below are how it got there.

1. **Account.** Register as an individual developer at
   [storedeveloper.microsoft.com](https://storedeveloper.microsoft.com). It's free
   (identity check with an ID photo and a selfie). Start from that URL: other
   entry points still show the old paid flow.
2. **Reserve the name.** In Partner Center, create a new **MSIX or PWA app**
   and reserve "BeNGy".
3. **Identity.** Product management > Product identity gives three values, set in
   `src\BeNGy\Platforms\Windows\Package.appxmanifest` (done for BeNGy):
   - `Package/Identity/Name`: `YaromyrS.BeNGy`
   - `Package/Identity/Publisher`: `CN=B19AFDA4-3343-4E3D-9111-C47676CDB174`
   - `PublisherDisplayName`: `YaromyrS`

   The MAUI build also names the unpackaged app's settings folder after these
   (`%LocalAppData%\<PublisherDisplayName>\<Name>`), so changing them moved
   it: `Helpers\LegacySettingsMigration.cs` copies 1.1.1's settings over.
   Changing them again needs the same.
4. **Build.** Run `powershell -File tools\packaging\build-release.ps1 -Msix`. The
   `.msix` is unsigned on purpose: the Store signs it.
5. **Test the packaged build** before submitting:
   - Run `powershell -File tools\packaging\test-msix-sandbox.ps1`. It signs a
     copy with a throwaway certificate and, in Windows Sandbox, installs it with
     the Windows App Runtime framework, then checks the Start menu entry, the
     first launch opening the palette, the next one starting in the tray
     (without taking the keyboard focus), the tray icon, single instance, the
     global hotkey, the Start with Windows switch driving the `StartupTask`,
     settings persisting, and a clean uninstall.
   - Start with Windows uses the manifest's `StartupTask` (`BeNGyStartup`), not
     the registry. A user can turn it off in Task Manager > Startup apps, and the
     app can't turn it back on: the Settings toggle then reverts to Off.
   - Not covered by the script: a sign-in actually launching the startup task
     (it starts minimized to the tray).
   - Settings start fresh: packaged MAUI Preferences live in the package's own
     storage, not where the unpackaged app keeps them.
   - Then run `powershell -File tools\packaging\test-wack-sandbox.ps1`: the
     Windows App Certification Kit on the same signed copy, also in the
     sandbox. Its help lists the results that are expected there (the WinRT
     metadata tests can't run in the sandbox, and three more are not about
     BeNGy); the exit code counts anything else.
6. **Submission.**
   - Pricing: Free.
   - Category: Developer tools.
   - Age rating: fill in the IARC questionnaire (no user-generated content, no
     purchases).
   - Store listing: description, at least one screenshot (PNG, 1366×768 or
     larger), and the privacy policy URL from the website (`/privacy`). The
     privacy policy is required for desktop (full-trust) apps even when they
     collect nothing.
   - Submission options: explain `runFullTrust`. BeNGy is a desktop (WinUI 3)
     app that needs a global hotkey, a tray icon and per-user startup
     registration.
   - Package: upload the `.msix` (x64).

## Microsoft Store update

1. Build and test as above (`build-release.ps1 -Msix`, `test-msix-sandbox.ps1`,
   `test-wack-sandbox.ps1`).
2. In Partner Center, open BeNGy and start an **update** submission.
   If an update is still waiting for "Publish now", "Cancel certification" turns
   it back into a draft with its listings and screenshots, ready for a newer package.
3. **Packages:** upload the new `.msixbundle`. Partner Center reads the listing
   languages from the manifest's `<Resources>` (all 39 interface languages).
4. **Store listings:** one per language. English is in
   [store-listing.md](store-listing.md), the others in
   [store-listing/](store-listing/). Each language needs its own screenshots:
   [store-screenshots/](store-screenshots/) holds English, and one folder per
   language holds the app in that language.
5. Update "What's new in this version" in every language.
   Type it into each language's own page. A CSV import keeps the screenshots but
   can shuffle their order.
6. Paste right-to-left texts (Arabic, Hebrew, Persian, Urdu) as they are: the
   branch name in them sits between invisible direction marks (U+2066 and
   U+2069) that keep it readable, and every paragraph starts with a word in
   that script so Partner Center lays it out right to left.

### Notes

- The tray icon's GUID includes the executable path. Windows ties a tray GUID
  to one path, and every Store update installs to a new versioned folder.
- `--minimized` exists only in the unpackaged Run-key entry. Packaged launches
  are recognised by `ExtendedActivationKind.StartupTask`.

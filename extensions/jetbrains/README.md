# BeNGy in JetBrains IDEs

**Git | New Branch with BeNGy...** in IntelliJ IDEA, Rider, WebStorm, PyCharm, GoLand,
PhpStorm, CLion, RubyMine and Android Studio, from version 2025.2 on. Also in the
branches popup.

```
PROJ-123 + Add user login   →   feature/PROJ-123_add-user-login
```

The window shows the name while you type and says what Git would refuse. **Create
Branch** creates it through the IDE and switches to it.

Prefixes, title format and separators are in **Settings | Version Control | BeNGy**.
What you leave empty comes from [the BeNGy app](https://getbengy.vercel.app) if it is
installed (not from its Microsoft Store version, whose settings no other program can
read), or is BeNGy's default. The plugin connects to nothing.

## Build and test

Needs JDK 21 and Gradle 9.

```
gradle check          # the naming rules, and the window in the IDE's test environment
gradle buildPlugin    # build/distributions/*.zip: Settings | Plugins | Install Plugin from Disk
gradle verifyPlugin   # JetBrains' compatibility check against the newest IDEs
```

On Windows, `tools\packaging\test-jetbrains-sandbox.ps1 -Plugin <zip>` clicks through it
in Windows Sandbox with the Android Studio of this PC.

`Naming.kt` has the app's rules once more; `tests/naming-examples.json` holds both to the
same names.

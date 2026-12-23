# BeNGy in Visual Studio

**Extensions | New Branch with BeNGy...** in Visual Studio 2022 (17.14) and later.

```
PROJ-123 + Add user login   →   feature/PROJ-123_add-user-login
```

The window shows the name while you type and says what Git would refuse. OK creates the
branch in the repository of the open solution, or of the open file, and switches to it.

Prefixes, title format and separators are in **Tools | Options | BeNGy**. What you leave
empty comes from [the BeNGy app](https://getbengy.vercel.app) if it is installed (not
from its Microsoft Store version, whose settings no other program can read), or is
BeNGy's default. The extension connects to nothing.

## Build and test

Needs the .NET 10 SDK. From this folder:

```
dotnet test tests
dotnet build src -c Release    # src/bin/Release/net8.0-windows8.0/BeNGy.VisualStudio.vsix
```

It runs outside Visual Studio's own process and uses `src/BeNGy.Core` as it is.

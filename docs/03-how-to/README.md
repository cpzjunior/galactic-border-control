| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 3. How-to recipes

## Add an item

1. Add a value to `ItemKind` in `Core/Items.cs`.
2. Add its row (class and weight range) to `ItemCatalog`.
3. Draw it in `Rendering/ItemArt.cs`, inside a box of about 120 x 100.
4. Add `item.{Name}` to the five files in `Content/Lang/`.

Generator, rules and reports need no change: they ask for the class, never for the item.

## Add a protocol rule

1. Add a value **at the end** of `ProtocolRule`. Its position is the career shift that teaches it.
2. Teach it to `Inspector`: `Breaks` for a "return" rule, `Judge` for anything else.
3. Teach `CargoGenerator` to create a cargo that breaks only this rule.
4. Add a row to `ShiftCatalog`.
5. Show the new field in `Scenes/ShiftHud.cs`, only when the rule is active.
6. Translate `rule.*`, `briefing.*`, `citation.*`, `shift.{N}.title` and `shift.{N}.memo`.

Run the tests: if the generator and the inspector disagree, they tell you the level and the seed.

## Add an incident

Add a value to `IncidentKind`, a row to `IncidentCatalog` with the effects of both choices, and
the texts `incident.{Name}`, `incident.{Name}.0` and `incident.{Name}.1`.

## Add a human message

Raise `Transmission.PerLevel` and write one more `transmission.{Level}.{Index}` **for each
level**. Keep it clearly inside one level: the three definitions on screen must be enough.

## Add an upgrade

Add a value to `UpgradeKind`, a row to `UpgradeCatalog.All` (prices and first shift), its effect
in `UpgradeCatalog.Apply`, and the texts `upgrade.{Name}` and `upgrade.{Name}.help`.

## Add a text or a language

- **Text:** add the key to every file in `Content/Lang/` and read it with `Text.Get(key)` or
  `Text.Format(key, values)`. Draw it with a box from `UI/TextLayout.cs` and tell
  `TextFitTests.Boxes` which one. Tests fail on missing keys, different placeholders, characters
  outside Latin-1, keys without a box and texts that do not fit.
- **Language:** copy `en.json`, translate it and register it in
  `Localization/LanguageCatalog.cs`. Scripts beyond Latin-1 need new `CharacterRegion` entries
  and a font that covers them.

`TextFitTests` opens a small window for an instant, because fonts need a graphics device. If a Linux
machine without a display refuses it, run `xvfb-run -a dotnet test`. On macOS it is skipped: windows
only work on the main thread there.

## Add a screen

Create a class in `Scenes/` that derives from `Scene`, build a `Menu` in the constructor,
implement `Update` and `Draw`, and open it with `Services.Scenes.Switch(new MyScene(Services))`.

## Add an option

Add a property to `Settings/GameSettings.cs` (and fix it in `Sanitize`), a method to
`Scenes/GameServices.cs` that applies and saves it, a row to `Scenes/OptionsScene.cs` and its text.

## Tune the difficulty

Each career shift is one row in `Core/Career/ShiftCatalog.cs`: ships, fault chance, messages,
incidents, questions, trust penalty and contamination per leak. Change it, then run
`BalanceTests`: penalties must never get softer from one shift to the next. To see numbers, play many shifts:

```csharp
var result = SimulatedOfficer.Play(ShiftCatalog.Get(10), OfficerState.Rookie, seed: 7, OfficerProfile.Medium);
```

## Debug keys

Debug builds only: **F9** completes the current shift and **F10** fails it, through the normal
events. Release builds do not contain them.

## Capture screenshots and video

Both work in Debug and Release builds.

- **F2** saves a 1280x720 PNG to `Pictures/Galactic Border Control/`.
- **F3** starts and stops an MP4 (H.264, 60 fps) in `Videos/Galactic Border Control/`. A blinking
  red dot shows on the window while recording; it is not in the video.

Recording needs [ffmpeg](https://ffmpeg.org) on the `PATH` (on Windows:
`winget install Gyan.FFmpeg`, then reopen the terminal). Without it, a message says so.

How it works (`Rendering/FrameCapture.cs`): the game draws on a `RenderTarget2D`. The screenshot
saves it with `SaveAsPng`; the recorder copies it with `GetData` and writes the raw pixels to an
`ffmpeg` process.

- The video is silent: MonoGame does not expose the mixed audio. Use OBS Studio when a trailer
  needs sound.
- If ffmpeg falls behind, the game waits: it gets slower, but no frame is lost.
- Closing the game finishes the file. Killing the process (the debugger's Stop button) may break it.

## Build the browser and Android versions

Both compile the same source files as the desktop game; each project only adds an entry point
and one platform class. They are not in the solution, because they need extra tools and the
desktop game does not.

### Browser

**Uses:** the project `src/GalacticBorderControl.Web`, .NET compiled to WebAssembly, and a preview of
MonoGame, the first with web support.

**Install**, only once (`dotnet-serve` is a small web server for testing):

```bash
dotnet workload restore src/GalacticBorderControl.Web/GalacticBorderControl.Web.csproj
dotnet tool install -g dotnet-serve
```

**Build and test:**

```bash
dotnet publish src/GalacticBorderControl.Web -c Release -o artifacts/web
dotnet serve -d artifacts/web/wwwroot -p 8080
```

Open `http://localhost:8080`. Opening `index.html` from the disk does not work. To publish, send
the content of `artifacts/web/wwwroot` to itch.io or GitHub Pages as it is. Saves stay in the
player's browser.

### Android

**Uses:** the project `src/GalacticBorderControl.Android`, the stable MonoGame, the Android SDK and a JDK.
Visual Studio is not required.

**Install**, only once. The second command downloads the Android SDK and the JDK to `C:\android`
and accepts the Android licenses; the last two tell the build where they are. On Linux and macOS,
change the folders and set the two variables in your shell.

```powershell
dotnet workload install android
dotnet build src/GalacticBorderControl.Android -t:InstallAndroidDependencies -f net10.0-android "-p:AndroidSdkDirectory=C:\android\sdk" "-p:JavaSdkDirectory=C:\android\jdk" -p:AcceptAndroidSDKLicenses=True
[Environment]::SetEnvironmentVariable('ANDROID_HOME', 'C:\android\sdk', 'User')
[Environment]::SetEnvironmentVariable('JAVA_HOME', 'C:\android\jdk', 'User')
```

Open a new terminal afterwards. If you use Visual Studio, its ".NET Multi-platform App UI
development" workload replaces this step.

**Build and test**, with a phone connected (USB debugging on) or an emulator open:

```bash
dotnet build src/GalacticBorderControl.Android -t:Run
```

To get an `.apk` to copy to the phone, use `./scripts/publish.ps1 -Android`
([Publish a release](#publish-a-release)).

To support another system, implement `Platform/IGamePlatform.cs` in a new project like these.

## Publish a release

`scripts/publish.ps1` builds the packages players download. It runs on PowerShell 7.4+
(Windows, Linux or macOS):

1. Change the version in **two** places: `<Version>` in `GalacticBorderControl.csproj` and
   `GameInfo.Version` (shown on the menu). The script stops if they disagree.
2. Run `./scripts/publish.ps1` from the repository root. It runs the tests, publishes a
   self-contained Release build per system (players do not need .NET) and packs each one into
   `artifacts/release/<version>/`.
3. Create the `v<version>` tag (for example `v1.1.0`) on GitHub and attach the packages to the release.

The default is every desktop system MonoGame supports: Windows, Linux and macOS, each for x64
and ARM64. Choose fewer with `-Runtimes win-x64, linux-x64`. Release builds do not include the
debug keys (F9/F10). Windows packages are `.zip`; Linux and macOS ones are `.tar.gz`, which
keeps the permission to run the game. The macOS build is not notarized by Apple, so on the
first launch the player has to allow it in the system's privacy and security settings.

The script comes from the skill and finds the project, the name and the version by itself.
`-Web` adds the browser version as a `.zip` and `-Android` adds an `.apk`, signed with the
debug key of the computer that builds it: a phone only updates the game if the new `.apk` has
the same key.

Next: [4. The career](../04-career/README.md)

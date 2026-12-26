| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# Galactic Border Control: Human Quarantine

A satirical inspection game built with MonoGame (C#/.NET). Earth is under quarantine, and you
are the officer at the window: compare papers with crates, keep alien technology away from humans,
keep human culture away from everybody else, and fill in the report.

This is a **didactic game**, built with the skill
[create-didactic-monogame](https://github.com/cpzjunior/skills/tree/main/game-development/create-didactic-monogame):
the code is fully documented, and the [documentation](#learn-from-the-code) explains how and why it
is built this way.

<table>
<tr>
<td align="center" colspan="2"><img src="docs/media/images/main-menu.png" alt="The main menu, with Earth inside its quarantine fence"><br><sub>Main menu</sub></td>
</tr>
<tr>
<td align="center"><img src="docs/media/images/desk.png" alt="The desk: a ship, its crate, the manifest and the protocol"><br><sub>The desk</sub></td>
<td align="center"><img src="docs/media/images/false-bottom.png" alt="The scanner finds a telepathic toaster under the tea"><br><sub>A false bottom</sub></td>
</tr>
<tr>
<td align="center"><img src="docs/media/images/transmission.png" alt="An intercepted human message to classify"><br><sub>Listening without permission</sub></td>
<td align="center"><img src="docs/media/images/incident.png" alt="An incident with two choices and their prices"><br><sub>An incident</sub></td>
</tr>
</table>

## Features

- **Inspection:** compare the manifest with the item, weight, seal and port of the crate, then
  stamp *approve*, *confiscate* or *return*.
- **Both directions:** technology must not reach Earth, and violent culture must not leave it.
- **Scanner:** contraband hides under false bottoms, and the battery is never enough for everything.
- **Monitoring:** classify intercepted human messages.
- **Incidents:** eight absurd situations, each with two choices and a visible price.
- **Reports:** at the end of the shift, bureaucracy asks what you did.
- **Career:** ten shifts in five chapters, one new rule per shift, six upgrades and three endings.
- **Free duty:** choose rules, ships, clock and seed, and beat your own record.
- **Options:** 5 languages (English, Português, Español, Italiano, Deutsch), three volumes, career
  without a clock, fullscreen, 4 color themes and a switch for motion effects.
- **No art or sound files:** everything is drawn with shapes and synthesized in code.

## Videos

> **Note:** the videos have no sound. MonoGame does not expose the mixed audio, so the game's recorder
> (F3) captures only the picture.

Click an image to open the video.

<table>
<tr>
<td align="center"><a href="docs/media/videos/video-20261224-212504.mp4"><img src="docs/media/images/citation.png" alt="A citation for a wrong stamp"></a><br><sub>▶ Shift 1: the first day</sub></td>
<td align="center"><a href="docs/media/videos/video-20261224-212546.mp4"><img src="docs/media/images/report.png" alt="A question of the end-of-shift report"></a><br><sub>▶ Shift 2: manifests that lie, and the report</sub></td>
<td align="center"><a href="docs/media/videos/video-20261224-212904.mp4"><img src="docs/media/images/shift-4-memo.png" alt="The memo of shift 4"></a><br><sub>▶ Shift 4: the scale and human messages</sub></td>
</tr>
</table>

## Requirements

The desktop game only needs the [.NET 10 SDK](https://dotnet.microsoft.com/download). The other
versions are optional:

| Version | Project | MonoGame | Install besides .NET |
|---|---|---|---|
| Desktop (Windows, Linux, macOS) | `src/GalacticBorderControl` | DesktopGL 3.8.6.1 | Nothing |
| Browser | `src/GalacticBorderControl.Web` | WebGL2 3.8.7-preview.1 (a preview) | `wasm-tools` workload |
| Android 9 or newer | `src/GalacticBorderControl.Android` | Android 3.8.6.1 | `android` workload, Android SDK and a JDK |

The commands are in [Build the browser and Android versions](docs/03-how-to/README.md#build-the-browser-and-android-versions).

## Run

```bash
dotnet run --project src/GalacticBorderControl
dotnet test
```

The first build restores the MonoGame content tools and builds the fonts.

## How to play

| | Keyboard | Mouse | Gamepad | Touch |
|---|---|---|---|---|
| Buttons 1, 2, 3 | 1, 2, 3 | Click | A, X, B | Tap |
| Scan | Space or 4 | Click | Y | Tap |
| Put away a citation | Enter or Space | Click | A | Tap anywhere |
| Enlarge the crate, the manifest or the protocol | | | | Hold a finger on it |
| Menus | Arrows, Enter, Esc | Hover, click, wheel | D-pad, A, B | Pad, **OK** and **X** on the screen |
| Pause | Esc | | Start | Button in the top right corner |
| Fullscreen | F11 or Alt+Enter | | | |
| Screenshot | F2 | | | |
| Record video (needs ffmpeg) | F3 | | | |

All devices work at the same time. The clock does not stop while a panel is enlarged; slide the finger away
to uncover the text, and lift it to close the panel.

1. **Contraband?** Confiscate it. Nothing beats this rule.
2. **Any other problem?** Return the ship.
3. **All in order?** Approve it.

The rules of the day are always on the right side of the screen. You lose if contamination reaches
100 or the Command's trust reaches 0.

In Debug builds, **F9** completes and **F10** fails the current shift.

## Learn from the code

| Chapter | What you will learn |
|---|---|
| [1. Architecture](docs/01-architecture/README.md) | Layers, the "Core doesn't know MonoGame" rule, patterns, saves |
| [2. The shift and its rules](docs/02-shift-and-rules/README.md) | A rulebook as a pure function, generating fair puzzles, a state machine |
| [3. How-to recipes](docs/03-how-to/README.md) | Add an item, a rule, an incident, an upgrade, a language; captures; releases |
| [4. The career](docs/04-career/README.md) | Teaching one rule at a time, economy, balance by simulation |
| [5. Audio](docs/05-audio/README.md) | Sounds and music without files |

## Contributing and license

Contributions are welcome: see [CONTRIBUTING](CONTRIBUTING.md). The code is under the
[MIT License](LICENSE).

## Credits

Original concept:
[Galactic Border Control: Human Quarantine](https://github.com/cpzjunior/project-ideas/tree/main/game-concepts/beginner/galactic-border-control-human-quarantine),
from the [project-ideas](https://github.com/cpzjunior/project-ideas) repository.

Fonts: [Archivo Black](https://github.com/Omnibus-Type/ArchivoBlack) and Anonymous Pro (Mark
Simonson), both under the SIL Open Font License (see `src/GalacticBorderControl/Content/Fonts`).
Music and sound effects: original, generated by the game's code.

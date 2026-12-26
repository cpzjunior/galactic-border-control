| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 1. Architecture

This chapter explains **how the code is organized and why**.

## The one rule: Core does not know MonoGame

```mermaid
flowchart TD
    Program --> Game[GalacticBorderControlGame]
    Game -->|creates| Services[GameServices]
    Game --> Scenes
    Scenes --> UI
    Scenes --> Rendering
    Scenes --> Input
    Scenes --> Audio
    Scenes --> Localization
    Scenes --> Settings
    Scenes --> Core
    Rendering --> Core
    UI --> Core
    Input --> Core
    Settings --> Core
    subgraph Core [Core: pure C#, no MonoGame]
        Shift
        Inspector
        CargoGenerator
        SimulatedOfficer
        Career
        EventBus
    end
```

Everything in `Core/` is plain C#. Arrows only point **into** Core, never out of it.

- **Testable.** A whole shift runs inside a unit test, in milliseconds, without a window.
- **Reusable.** Career and free duty use the same `Shift`; only the `ShiftRules` change.
- **Simulatable.** The difficulty was tuned with thousands of simulated shifts
  ([chapter 4](../04-career/README.md#balance-by-simulation)).

## Folder by folder

| Folder | What lives there | Business-app equivalent |
|---|---|---|
| `Core/` | Items, cargo, protocol, inspector, generator, shift, incidents, reports | Domain |
| `Core/Controllers/` | The officer command, the controller interface, the simulated officer | Domain services |
| `Core/Career/` | Shift catalog, upgrades, career progress and endings | Domain (another aggregate) |
| `Core/Events/` | The event bus and the shift events | Domain events |
| `Scenes/` | One class per screen, the scene state machine, the HUD | Application / controllers |
| `UI/` | The `Menu` widget and the `DeskLayout` | UI components |
| `Rendering/` | Primitives, text, themes, item and station art, captures | Infrastructure (output) |
| `Input/` | Keyboard, mouse, gamepad, touch and the human officer | Infrastructure (input) |
| `Platform/` | What differs between desktop, browser and phone | Adapters |
| `Audio/`, `Audio/Music/` | Sounds and music synthesized in code | Infrastructure |
| `Localization/` | Translations from `Content/Lang/*.json` | Infrastructure |
| `Settings/` | Preferences and saves as JSON | Infrastructure (persistence) |
| `GalacticBorderControlGame.cs` | Creates and wires everything | Composition root |

There is a single game project: layers are folders and namespaces, not assemblies. That is
enough for a game this size and keeps the build simple.

## One frame, from key to screen

1. `InputState` takes a snapshot of keyboard, mouse, gamepad and fingers.
2. `DeskController` turns it into an `OfficerCommand` ("button 2", "scan", "confirm").
3. `Shift.Update` applies the command, changes phase and **publishes events**.
4. `ShiftScene` hears the events and plays sounds or shows a short notice.
5. `ShiftHud` reads the shift and draws it. It never changes anything.

The simulated officer replaces only step 2. That is the whole trick behind the balance tests.

## Layout in one place

`UI/DeskLayout.cs` holds the rectangles of the desk. The HUD draws with them and the mouse
clicks on them, so a button cannot be drawn in one place and pressed in another.

`UI/TextLayout.cs` does the same for texts: each `TextBox` says which font, width, height and size
a text has. Scenes draw with the boxes, and `TextFitTests` measures all five languages against them
with the real fonts. The first run found menu rows in Spanish and Italian where label and value
overlapped: nobody had seen it in the screenshots.

## One game, several platforms

`Platform/IGamePlatform.cs` lists everything that changes between systems: where the saves go,
whether the game can quit, how a number is typed on a phone. Scenes ask it questions
("can I quit?") and never check which system they run on.

| Project | Platform class | Saves | Left out |
|---|---|---|---|
| `src/GalacticBorderControl` | `DesktopPlatform` | Files | — |
| `src/GalacticBorderControl.Web` | `WebPlatform` | The browser's `localStorage` | Captures, "Quit" |
| `src/GalacticBorderControl.Android` | `AndroidPlatform` | Files of the app | Captures, window options |

The web and Android projects include the source files of the desktop project, instead of
referencing a library, because each one compiles against a different MonoGame package.

### Small documents on a small screen

The buttons of the desk were already large enough for a finger. The papers were not: on a phone, their
letters are tiny. `Input/PanelLens.cs` enlarges a panel while a finger holds it. Three decisions matter:

- **The papers are laid out again, wider.** A tall sheet cannot grow much on a wide screen, so the manifest
  gets two columns and the protocol gets longer lines. `ShiftHud` uses the same methods for both sizes.
- **The clock keeps running**, or the lens would be free inspection time.
- **Stamps are blocked meanwhile**, because the enlarged panel covers them and a stamp cannot be undone.

## Three saves, one store

`Settings/JsonFileStore<T>` saves any object as JSON and sanitizes it when loading: a broken file becomes a fresh object, never a crash.

| File | Class | Content |
|---|---|---|
| `settings.json` | `GameSettings` | Preferences and the last free duty choices |
| `career.json` | `CareerProgress` | Seed, next shift, meters, upgrades, grades |
| `records.json` | `DutyRecords` | Best score for each number of rules |

`Settings/SaveFolder.cs` finds a folder that really accepts files, in this order:

1. the system's application data folder, created if missing;
2. the user's home folder;
3. the temporary folder, with a warning on the screen, because the system may erase it.

The first step is not enough. On a Linux home without `~/.config`, .NET returns an **empty text**
instead of an error, and an empty text plus a file name means "wherever the game was started from".

## Patterns, and where to find them

| Pattern | Where | In one sentence |
|---|---|---|
| State machine | `SceneManager`, `Shift` (`ShiftPhase`) | One state at a time; transitions are explicit |
| Observer / event bus | `Core/Events/` | Publishers don't know their listeners |
| Strategy | `IOfficerController`: human, simulated | Same interface, interchangeable brains |
| Command | `OfficerCommand` | Controllers say what they want; the shift decides what is allowed |
| Pure function | `Inspector.Judge` | The rulebook lives in one place, without state |
| Records and `with` | `Cargo`, `ShiftRules`, `Verdict` | Immutable data, changed by copying |
| Data-driven rules | `ItemCatalog`, `ShiftCatalog`, `UpgradeCatalog`, `IncidentCatalog` | A new variant is a new row, not a new `if` |
| Seeded randomness | `Shift`, `CargoGenerator` | Same seed, same shift |
| Composition root | `GalacticBorderControlGame.LoadContent` | All services are created in one place |

## Quality rules enforced by the build

- **Warnings are errors** (`TreatWarningsAsErrors`).
- **No implicit usings**: every file lists what it uses.
- **Nullable reference types**: the compiler flags possible `null`s.
- **Mandatory XML documentation**: a public member without `/// <summary>` breaks the build
  (warning `CS1591`).

Next: [2. The shift and its rules](../02-shift-and-rules/README.md)

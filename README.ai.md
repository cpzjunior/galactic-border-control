# AI Index

Machine-oriented semantic index for retrieval agents.

## About the Project

Galactic Border Control: Human Quarantine is a single-player satirical inspection and management game written in C# with MonoGame (DesktopGL, .NET 10). It is a didactic game built with the skill create-didactic-monogame (https://github.com/cpzjunior/skills/tree/main/game-development/create-didactic-monogame): the code is fully documented and the docs explain design decisions, not only usage.

The player is an officer enforcing Earth's quarantine. Each ship brings a manifest (claims) and a crate (facts); the player compares them under the protocol of the day and stamps Approve, Confiscate (contraband) or Return (any other problem). Alien technology must not reach Earth and violent human culture must not leave it. Between ships the player classifies intercepted human messages (Harmless, Suspicious, Threat) and solves incidents with two priced choices; the shift ends with a multiple-choice report about what the player did. A ten-shift career adds one rule per shift, sells six upgrades and has three endings; free duty is one customizable, seedable shift with records.

It implements the concept https://github.com/cpzjunior/project-ideas/tree/main/game-concepts/beginner/galactic-border-control-human-quarantine

## Project Facts

* Run: `dotnet run --project src/GalacticBorderControl`. Tests: `dotnet test`. Solution: `GalacticBorderControl.sln` (one game project, one xUnit project).
* `Directory.Build.props`: net10.0, nullable, implicit usings disabled, warnings as errors; public members need XML docs (CS1591).
* Layer rule: `Core/` is pure C# and never references MonoGame; dependencies point only into Core.
* Rulebook: `Inspector.Judge(Cargo, Protocol)` in `Core/Protocol.cs` is the only place that decides the right stamp. Priority: visible contraband, hidden contraband, diplomatic forgiveness, paperwork problems, approve.
* `CargoGenerator` plans faults first, then breaks a clean cargo with exactly one fault; tests check generator and inspector agree on 60,000 ships.
* `Shift` is the state machine (`ShiftPhase`); input arrives as `OfficerCommand` from an `IOfficerController` (`DeskController` for humans, `SimulatedOfficer` for balance).
* Meters (`OfficerState`): credits, trust (0 = Dismissed), contamination (100 = QuarantineLost).
* Data tables: `ItemCatalog`, `ShiftCatalog`, `UpgradeCatalog`, `IncidentCatalog`. All randomness of a shift comes from one seeded `Random`.
* Saves (`JsonFileStore<T>`, sanitized on load): settings.json, career.json, records.json in the folder chosen by `SaveFolder.Find` (application data, else home, else temporary with a warning).
* Screen: 1280x720 virtual, letterboxed; `UI/DeskLayout.cs` holds the desk rectangles for both drawing and clicking.
* Texts: `src/GalacticBorderControl/Content/Lang/{en,pt-BR,es,it,de}.json`, same keys and placeholders, Latin-1 only; every text must fit its `UI/TextLayout.cs` box in every language (all enforced by tests).
* Controls: 1/2/3 or A/X/B for the three buttons, Space/4 or Y to scan, Enter/A to confirm, Esc/Start to pause; mouse and touch everywhere. F2 screenshot, F3 video (ffmpeg), F11 fullscreen; Debug only F9 complete, F10 fail.
* Platforms: desktop (`src/GalacticBorderControl`), browser (`src/GalacticBorderControl.Web`) and Android (`src/GalacticBorderControl.Android`) share the source files; differences are behind `Platform/IGamePlatform.cs`. The last two are not in the solution and need .NET workloads. With touch, menus draw a directional pad, a confirm and a back button (`Rendering/TouchLayout.cs`, `UI/Menu.cs`) and a tap only selects a row; a second tap activates it. `IGamePlatform.Quit` closes the game (Android asks first and ends its process, because MonoGame's `Exit` only sends it to the background). During an inspection, holding a finger on the crate, the manifest or the protocol enlarges it (`Input/PanelLens.cs`, drawn by `ShiftHud.DrawEnlarged`) while the clock runs and the stamps are blocked. The desk buttons are tapped; the bar has a pause button.
* Art is primitive shapes, audio is synthesized; media: screenshots (PNG, 1280x720) in `docs/media/images/` and silent gameplay videos (MP4, H.264, 1280x720, 60 fps) in `docs/media/videos/`: 20261224-212504 is career shift 1, 20261224-212546 is shift 2 with the report, 20261224-212904 is shift 4 with the scale and human messages. They appear in the README and chapters 2 and 4, with the UI in English.
* Release: `scripts/publish.ps1` (PowerShell 7.4+), one self-contained package per runtime (Windows `.zip`, Linux and macOS `.tar.gz`, each x64 and ARM64); tag `v<version>`. License: MIT. Contribution rules: `CONTRIBUTING.ai.md`.

## Content Index

GBC-01 slug: architecture topics: layering, pure-core, composition-root, event-bus, state-machine, strategy, command, records, data-driven-rules, persistence thesis: pure rules in Core and presentation around it make shifts testable and simulatable; one frame goes input, command, shift, events, HUD.
source: docs/01-architecture/README.ai.md

GBC-02 slug: shift-and-rules topics: inspection, rulebook, pure-function, procedural-generation, fairness, scanner-economy, phases, consequences, seeds thesis: planning the fault before the cargo guarantees one clear answer; one pure function decides it for everybody.
source: docs/02-shift-and-rules/README.ai.md

GBC-03 slug: how-to topics: add-item, add-rule, add-incident, add-message, add-upgrade, add-text, add-language, add-scene, add-option, tune-difficulty, capture, publish-release thesis: common changes are recipes over a few known files, guarded by tests.
source: docs/03-how-to/README.ai.md

GBC-04 slug: career topics: progressive-disclosure, carry-over, retry, upgrades, economy, balance-simulation, endings thesis: each shift teaches one rule and shows only the fields that matter; softened carry-over avoids a death spiral; simulated officers validate the difficulty curve.
source: docs/04-career/README.ai.md

GBC-05 slug: audio topics: procedural-audio, oscillators, envelope, pcm, a-minor-pentatonic, looping thesis: every sound and the menu music are synthesized at startup.
source: docs/05-audio/README.ai.md

Core is pure C#; Scenes, UI, Rendering, Input, Audio, Localization and Settings may depend on Core, never the reverse. There is one game project: layers are folders and namespaces. `GalacticBorderControlGame.LoadContent` is the composition root and creates `GameServices`, which every scene receives.

Frame flow: `InputState` snapshot, `DeskController.Decide` to `OfficerCommand(Choice, Scan, Confirm)`, `Shift.Update` applies it and publishes events, `ShiftScene` reacts with sounds and notices, `ShiftHud` only reads and draws. `SimulatedOfficer` replaces the second step, which makes balance tests possible. `DeskLayout` rectangles are shared by drawing and clicking.

Texts have the same guarantee: `UI/TextLayout.cs` holds a `TextBox` (font, width, scale, height, minimum fit) per place, scenes draw with it, and `TextFitTests` measures every key of every language with the real fonts.

Saves through `JsonFileStore<T>` with sanitizing: `settings.json` (`GameSettings`, includes `DutySettings`), `career.json` (`CareerProgress`), `records.json` (`DutyRecords`). `SaveFolder.Find` picks the first writable folder: application data (created if missing), home, temporary folder with an on-screen warning (`saves.temporary`). `GetFolderPath` returns an empty string when the folder is missing, hence the `Create` option and the rooted-path check.

Patterns: state machine (`SceneManager`, `Shift`), observer (`EventBus`), strategy (`IOfficerController`), command (`OfficerCommand`), pure function (`Inspector.Judge`), records changed with `with` (`Cargo`, `ShiftRules`), data tables (`ItemCatalog`, `ShiftCatalog`, `UpgradeCatalog`, `IncidentCatalog`), seeded randomness.

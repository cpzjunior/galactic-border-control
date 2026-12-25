Add an item: `ItemKind` value, `ItemCatalog` row (class, weight range), drawing in `Rendering/ItemArt.cs` (about 120 x 100), `item.{Name}` in five languages.

Add a protocol rule: append to `ProtocolRule` (position equals career shift), extend `Inspector` (`Breaks` for return rules, `Judge` otherwise), extend `CargoGenerator`, add a `ShiftCatalog` row, show the field in `ShiftHud` only when active, translate `rule.*`, `briefing.*`, `citation.*`, `shift.{N}.title`, `shift.{N}.memo`.

Add an incident: `IncidentKind`, `IncidentCatalog` row, `incident.{Name}`, `.0`, `.1`. Add messages: raise `Transmission.PerLevel` and write one per level. Add an upgrade: `UpgradeKind`, `UpgradeCatalog.All`, `UpgradeCatalog.Apply`, `upgrade.{Name}` and `.help`.

Add a text to all files in `Content/Lang/`, draw it with a `TextLayout` box and map the key in `TextFitTests.Boxes` (the test opens a small window; `xvfb-run -a dotnet test` if a headless Linux refuses it; skipped on macOS); add a language by copying `en.json` and registering it in `LanguageCatalog`. Add a screen by deriving from `Scene`. Add an option through `GameSettings` (with `Sanitize`), `GameServices`, `OptionsScene`.

Tune difficulty in `ShiftCatalog` rows (penalties never get softer between shifts) and validate with `BalanceTests` or `SimulatedOfficer.Play`. Debug keys: F9 completes, F10 fails the shift.

Captures: F2 saves a 1280x720 PNG in `Pictures/Galactic Border Control/`, F3 toggles a silent MP4 in `Videos/Galactic Border Control/` through an external ffmpeg on the `PATH`; frames are never dropped, the game slows down instead; feedback is drawn on the window only. Release: equal `<Version>` and `GameInfo.Version`, then `scripts/publish.ps1` (PowerShell 7.4+, copied unchanged from the skill) writes self-contained packages (Windows `.zip`, Linux and macOS `.tar.gz`, each x64 and ARM64) and SHA-256 hashes to `artifacts/release/<version>/`.

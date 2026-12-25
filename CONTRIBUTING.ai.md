Contribute only changes that improve Galactic Border Control's gameplay, correctness, clarity, accessibility or value as a didactic codebase.

When editing: keep `Core/` free of MonoGame references; keep every inspection rule in `Inspector` (`Core/Protocol.cs`) and make `CargoGenerator` produce a cargo that breaks only the planned rule (guarded by `CargoGeneratorTests`); communicate between systems through `EventBus`; document every public member with `/// <summary>` (CS1591 is an error); write every `using` explicitly; write comments in English that explain why; run `dotnet build` and `dotnet test` (warnings are errors).

Add every UI text key to all five files in `src/GalacticBorderControl/Content/Lang/` (en, pt-BR, es, it, de), Latin-1 only and short. Satire targets bureaucracy and humanity in general: no real countries, religions, parties or people. Human messages must fit exactly one threat level as defined on screen.

Back balance changes with `SimulatedOfficer.Play` results and keep `BalanceTests` passing. Append new `ProtocolRule` values at the end: the position is the career shift that teaches the rule. Keep `.md`, `.pt-BR.md` and `.ai.md` in sync. Keep `<Version>` and `GameInfo.Version` equal. Add no images, sounds or fonts without redistribution rights. Contributions are distributed under the MIT License.

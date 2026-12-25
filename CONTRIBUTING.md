| 🇺🇸 [en](CONTRIBUTING.md) | 🇧🇷 [pt-BR](CONTRIBUTING.pt-BR.md) | 🤖 [ai](CONTRIBUTING.ai.md) |
|---|---|---|

# Contributing

Contributions to Galactic Border Control are welcome. The code is meant to be read as much as
played, so clearer code and better docs count as much as features.

## Issues

For a bug, provide when possible:

* Game version (on the main menu) and operating system
* The career shift, or the free duty options and the seed (on the result screen)
* What happened and what you expected

For an idea, explain how it changes the way the game is played. Open an issue before large changes.

## Pull requests

* Keep them focused and explain what changed and why.
* Run `dotnet build` and `dotnet test`. Warnings are errors.
* Play the change at least once: tests do not show whether something is fun.

## Code

* Keep `Core/` free of MonoGame.
* Keep every inspection rule inside `Core/Protocol.cs` (`Inspector`), and cover it with tests.
* Communicate through events (`EventBus`) instead of direct calls between systems.
* Document every public member with `/// <summary>` and write every `using` explicitly.
* Write comments in English and explain why, not only what.
* Back balance changes with simulated shifts ([how](docs/03-how-to/README.md#tune-the-difficulty)).

## Texts and translations

* A new text needs its key in every file in `src/GalacticBorderControl/Content/Lang/`.
* Use Latin-1 characters only and keep texts short: papers and buttons have fixed sizes.
* The satire is about bureaucracy and humanity in general. Leave out real countries, religions,
  parties and people.
* Documentation exists in English, Brazilian Portuguese and the `.ai.md` format. If you cannot
  translate a change, say so in the pull request.

## Assets

Art is primitive shapes, and sound is synthesized. Do not add images, sounds or fonts without the
right to share them.

## License

By contributing, you agree that your contributions are distributed under the [MIT License](LICENSE).

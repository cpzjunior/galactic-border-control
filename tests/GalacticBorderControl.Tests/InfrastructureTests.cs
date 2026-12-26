using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GalacticBorderControl.Audio;
using GalacticBorderControl.Core;
using GalacticBorderControl.Core.Career;
using GalacticBorderControl.Core.Events;
using GalacticBorderControl.Localization;
using GalacticBorderControl.Settings;
using Xunit;

namespace GalacticBorderControl.Tests;

public class EventBusTests
{
    private sealed record Ping(int Value);

    [Fact]
    public void Subscribers_receive_events_until_disposed()
    {
        var bus = new EventBus();
        var received = new List<int>();
        var subscription = bus.Subscribe<Ping>(ping => received.Add(ping.Value));

        bus.Publish(new Ping(1));
        subscription.Dispose();
        bus.Publish(new Ping(2));

        Assert.Equal(new[] { 1 }, received);
    }

    [Fact]
    public void Publishing_without_subscribers_is_a_no_op()
    {
        new EventBus().Publish(new Ping(1));
    }
}

public class LocalizationTests
{
    private static string LangFile(string code) => Path.Combine(AppContext.BaseDirectory, "Lang", $"{code}.json");

    private static IReadOnlyDictionary<string, string> Table(string code)
    {
        using var stream = File.OpenRead(LangFile(code));
        return Localizer.ParseTable(stream);
    }

    private static Localizer LoadLocalizer(string code) =>
        Localizer.Load(language => File.OpenRead(LangFile(language)), code);

    /// <summary>The sprite fonts contain Basic Latin and Latin-1 only (see Content/Fonts/*.spritefont).</summary>
    private static bool IsSupportedByFont(char character) =>
        character is >= ' ' and <= '~' or >= '\u00A0' and <= '\u00FF';

    [Fact]
    public void Every_language_has_exactly_the_same_keys_as_english()
    {
        var englishKeys = Table(LanguageCatalog.English.Code).Keys.OrderBy(k => k).ToArray();

        foreach (var language in LanguageCatalog.All)
        {
            Assert.Equal(englishKeys, Table(language.Code).Keys.OrderBy(k => k).ToArray());
        }
    }

    [Fact]
    public void Every_key_built_from_game_data_exists()
    {
        // Many keys are built at runtime from enum names (e.g. $"stage.{stage}"), so a typo or
        // a new enum value would only show up as [missing.key] on screen. This test lists them all.
        var keys = new List<string>();
        for (var number = 1; number <= ShiftCatalog.Count; number++)
        {
            keys.AddRange(new[] { $"shift.{number}.title", $"shift.{number}.memo", $"chapter.{ShiftCatalog.ChapterOf(number)}" });
        }

        foreach (var incident in Enum.GetValues<IncidentKind>())
        {
            keys.AddRange(new[] { $"incident.{incident}", $"incident.{incident}.0", $"incident.{incident}.1" });
        }

        keys.AddRange(Enum.GetValues<ProtocolRule>().SelectMany(rule => new[] { $"rule.{rule}", $"briefing.{rule}", $"citation.{rule}" }));
        keys.AddRange(Enum.GetValues<Decision>().SelectMany(d => new[] { $"decision.{d}", $"stamp.{d}", $"protocol.guide.{d}" }));
        keys.AddRange(Enum.GetValues<ThreatLevel>().SelectMany(l => new[] { $"threat.{l}", $"threat.{l}.help" }));
        keys.AddRange(Transmission.Shuffled(new Random(1)).Select(message => message.TextKey));
        keys.AddRange(Enumerable.Range(0, Cargo.CaptainLines).Select(i => $"captain.{i}"));
        keys.AddRange(Enum.GetValues<UpgradeKind>().SelectMany(u => new[] { $"upgrade.{u}", $"upgrade.{u}.help" }));
        keys.AddRange(Enum.GetValues<CareerEnding>().SelectMany(e => new[] { $"ending.{e}.title", $"ending.{e}.text" }));
        keys.AddRange(Enum.GetValues<ShiftOutcome>().SelectMany(o => new[] { $"result.{o}", $"result.{o}.text" }));
        keys.AddRange(Enum.GetValues<ItemKind>().Select(i => $"item.{i}"));
        keys.AddRange(Enum.GetValues<CargoDirection>().Select(d => $"direction.{d}"));
        keys.AddRange(Enum.GetValues<ReportTopic>().Select(r => $"report.{r}"));
        keys.AddRange(Enum.GetValues<ShiftGrade>().Select(g => $"grade.{g}"));
        keys.AddRange(Enum.GetValues<DutyClock>().Select(c => $"dutyClock.{c}"));
        keys.AddRange(Enum.GetValues<ThemeId>().Select(t => $"theme.{t}"));

        var table = Table(LanguageCatalog.English.Code);
        var missing = keys.Where(key => !table.ContainsKey(key)).ToArray();

        Assert.True(missing.Length == 0, "Missing keys: " + string.Join(", ", missing));
    }

    [Fact]
    public void Placeholders_are_the_same_in_every_language()
    {
        // A translation that forgets "{0}" would hide a number; one with an extra "{1}" would crash.
        var english = Table(LanguageCatalog.English.Code);
        foreach (var language in LanguageCatalog.All)
        {
            var table = Table(language.Code);
            foreach (var (key, text) in english)
            {
                for (var i = 0; i < 4; i++)
                {
                    var placeholder = "{" + i + "}";
                    Assert.True(text.Contains(placeholder) == table[key].Contains(placeholder), $"{language.Code} {key} {placeholder}");
                }
            }
        }
    }

    [Fact]
    public void Every_displayed_text_fits_the_font_character_set()
    {
        var texts = LanguageCatalog.All.SelectMany(language => Table(language.Code).Values)
            .Concat(LanguageCatalog.All.Select(language => language.NativeName))
            .Concat(Names.Ships)
            .Concat(Names.AlienPorts)
            .Concat(Names.EarthPorts);

        foreach (var text in texts)
        {
            var unsupported = text.Where(c => !IsSupportedByFont(c)).ToArray();
            Assert.True(unsupported.Length == 0, $"'{text}' has unsupported characters: {new string(unsupported)}");
        }
    }

    [Fact]
    public void Translates_and_switches_language_at_runtime()
    {
        var localizer = LoadLocalizer("en");
        Assert.Equal("Free duty", localizer.Get("menu.freeDuty"));

        localizer.SetLanguage("pt-BR");

        Assert.Equal("Plantão livre", localizer.Get("menu.freeDuty"));
        Assert.Equal("Turno 3", localizer.Format("desk.shift", 3));
        Assert.Equal("Elige tu idioma", localizer.GetIn("es", "language.choose"));
    }

    [Fact]
    public void Unknown_key_is_shown_in_brackets()
    {
        Assert.Equal("[nope]", LoadLocalizer("en").Get("nope"));
    }

    [Fact]
    public void Unknown_language_falls_back_to_english()
    {
        Assert.Equal(LanguageCatalog.English, LoadLocalizer("xx").Current);
    }
}

public class JsonFileStoreTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "galactic-border-control-tests-" + Guid.NewGuid());

    private string FilePath(string name) => Path.Combine(_directory, name);

    private FileSaves Storage() => new(new SaveFolder(_directory, IsTemporary: false));

    private JsonFileStore<GameSettings> SettingsStore() =>
        new(Storage(), "settings.json", settings => settings.Sanitize(LanguageCatalog.Codes));

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Fact]
    public void Missing_file_returns_defaults_without_language()
    {
        var settings = SettingsStore().Load();

        Assert.Null(settings.Language);
        Assert.Equal(80, settings.MasterVolume);
    }

    [Fact]
    public void Settings_round_trip()
    {
        var store = SettingsStore();
        var original = new GameSettings
        {
            Language = "de",
            MasterVolume = 30,
            MusicVolume = 10,
            CareerClock = false,
            Theme = ThemeId.Amber,
            VisualEffects = false,
        };
        original.FreeDuty.Level = 7;
        original.FreeDuty.Ships = 20;
        original.FreeDuty.Clock = DutyClock.Rushed;
        original.FreeDuty.Seed = "0042";
        store.Save(original);

        var loaded = store.Load();

        Assert.Equal("de", loaded.Language);
        Assert.Equal(30, loaded.MasterVolume);
        Assert.Equal(10, loaded.MusicVolume);
        Assert.False(loaded.CareerClock);
        Assert.Equal(ThemeId.Amber, loaded.Theme);
        Assert.False(loaded.VisualEffects);
        Assert.Equal(7, loaded.FreeDuty.Level);
        Assert.Equal(20, loaded.FreeDuty.Ships);
        Assert.Equal(DutyClock.Rushed, loaded.FreeDuty.Clock);
        Assert.Equal(42, loaded.FreeDuty.FixedSeed());
    }

    [Fact]
    public void Corrupted_file_falls_back_to_defaults()
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(FilePath("settings.json"), "{ not json");

        Assert.Equal(80, SettingsStore().Load().SfxVolume);
    }

    [Fact]
    public void Out_of_range_values_are_sanitized()
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(
            FilePath("settings.json"),
            """{ "Language": "klingon", "MasterVolume": 400, "SfxVolume": -3, "FreeDuty": { "Level": 99, "Ships": 7, "Clock": 42, "Seed": "12x34567890123" } }""");

        var settings = SettingsStore().Load();

        Assert.Null(settings.Language);
        Assert.Equal(100, settings.MasterVolume);
        Assert.Equal(0, settings.SfxVolume);
        Assert.Equal(10, settings.FreeDuty.Level);
        Assert.Equal(12, settings.FreeDuty.Ships);
        Assert.Equal(DutyClock.Normal, settings.FreeDuty.Clock);
        Assert.Equal("123456789", settings.FreeDuty.Seed);
    }

    [Fact]
    public void Career_round_trip_keeps_everything()
    {
        var store = new JsonFileStore<CareerProgress>(Storage(), "career.json", career => career.Sanitize());
        var career = new CareerProgress();
        career.Start(42);
        career.NextShift = 6;
        career.Attempt = 2;
        career.Credits = 500;
        career.Grades.AddRange(Enumerable.Repeat(ShiftGrade.Satisfactory, 5));
        career.Buy(UpgradeCatalog.Get(UpgradeKind.SealLamp));
        store.Save(career);

        var loaded = store.Load();

        Assert.Equal(career.NextSeed(), loaded.NextSeed());
        Assert.Equal(career.State, loaded.State);
        Assert.Equal(1, loaded.LevelOf(UpgradeKind.SealLamp));
        Assert.Equal(career.Grades, loaded.Grades);
    }

    [Fact]
    public void Saves_of_version_1_1_still_load()
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(FilePath("settings.json"), """
            {
              "Language": "it", "MasterVolume": 80, "MusicVolume": 60, "SfxVolume": 80, "CareerClock": false,
              "Fullscreen": true, "Theme": "Phosphor", "VisualEffects": false,
              "FreeDuty": { "Level": 8, "Ships": 16, "Clock": "Relaxed", "Seed": "77" }
            }
            """);
        File.WriteAllText(FilePath("career.json"), """
            {
              "Seed": 42, "NextShift": 3, "Attempt": 1, "Credits": 90, "Trust": 61, "Contamination": 12,
              "Upgrades": { "SealLamp": 1 }, "Grades": [ "Satisfactory", "Satisfactory" ]
            }
            """);
        File.WriteAllText(FilePath("records.json"), """{ "Best": { "5": 1234 } }""");

        var settings = SettingsStore().Load();
        var career = new JsonFileStore<CareerProgress>(Storage(), "career.json", loaded => loaded.Sanitize()).Load();
        var records = new JsonFileStore<DutyRecords>(Storage(), "records.json", loaded => loaded.Sanitize()).Load();

        Assert.Equal(ThemeId.Phosphor, settings.Theme);
        Assert.Equal(DutyClock.Relaxed, settings.FreeDuty.Clock);
        Assert.Equal(77, settings.FreeDuty.FixedSeed());
        Assert.Equal(3, career.NextShift);
        Assert.Equal(1, career.LevelOf(UpgradeKind.SealLamp));
        Assert.Equal(new[] { ShiftGrade.Satisfactory, ShiftGrade.Satisfactory }, career.Grades);
        Assert.Equal(1234, records.BestOf(5));
    }

    [Fact]
    public void Records_round_trip()
    {
        var store = new JsonFileStore<DutyRecords>(Storage(), "records.json", records => records.Sanitize());
        var records = new DutyRecords();
        records.Submit(5, 1234);
        store.Save(records);

        Assert.Equal(1234, store.Load().BestOf(5));
    }
}

public class SaveFolderTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "galactic-border-control-folders-" + Guid.NewGuid());

    private string Place(string name) => Path.Combine(_root, name);

    public void Dispose()
    {
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }
    }

    [Fact]
    public void The_first_place_that_works_is_used_and_nothing_is_left_behind()
    {
        var folder = SaveFolder.Choose(new[] { () => Place("first"), () => Place("second") }, Place("temporary"));

        Assert.Equal(new SaveFolder(Path.Combine(Place("first"), SaveFolder.FolderName), IsTemporary: false), folder);
        Assert.Empty(Directory.GetFileSystemEntries(folder.FullPath));
        Assert.False(Directory.Exists(Place("second")));
    }

    [Fact]
    public void Empty_failing_and_unusable_places_are_skipped()
    {
        Directory.CreateDirectory(_root);
        File.WriteAllText(Place("file"), "a file cannot hold a folder");

        var folder = SaveFolder.Choose(
            new Func<string>[]
            {
                () => string.Empty,
                () => throw new UnauthorizedAccessException(),
                () => throw new IOException(),
                () => Place("file"),
                () => Place("home"),
            },
            Place("temporary"));

        Assert.False(folder.IsTemporary);
        Assert.StartsWith(Place("home"), folder.FullPath, StringComparison.Ordinal);
    }

    [Fact]
    public void Without_any_place_saves_are_temporary_but_still_work()
    {
        var folder = SaveFolder.Choose(new[] { () => string.Empty }, Place("temporary"));
        var store = new JsonFileStore<DutyRecords>(new FileSaves(folder), "records.json");
        var records = new DutyRecords();
        records.Submit(1, 10);

        store.Save(records);

        Assert.True(folder.IsTemporary);
        Assert.Equal(10, store.Load().BestOf(1));
    }
}

public class ToneGeneratorTests
{
    [Fact]
    public void Generates_16_bit_mono_pcm_of_the_requested_length()
    {
        var buffer = ToneGenerator.Generate(440f, 440f, 0.1f);

        Assert.Equal((int)(ToneGenerator.SampleRate * 0.1f) * 2, buffer.Length);
    }

    [Theory]
    [InlineData(Waveform.Triangle)]
    [InlineData(Waveform.Square)]
    [InlineData(Waveform.Noise)]
    public void Samples_stay_within_the_requested_amplitude(Waveform waveform)
    {
        var buffer = ToneGenerator.Generate(300f, 900f, 0.2f, waveform, amplitude: 0.5f);

        for (var i = 0; i < buffer.Length; i += 2)
        {
            var sample = (short)(buffer[i] | (buffer[i + 1] << 8));
            Assert.InRange(Math.Abs((int)sample), 0, (int)(short.MaxValue * 0.5f) + 1);
        }
    }

    [Fact]
    public void Noise_is_the_same_every_time()
    {
        // Effects are synthesized at every start; a fixed seed keeps them identical.
        Assert.Equal(
            ToneGenerator.Generate(1000f, 300f, 0.1f, Waveform.Noise),
            ToneGenerator.Generate(1000f, 300f, 0.1f, Waveform.Noise));
    }
}

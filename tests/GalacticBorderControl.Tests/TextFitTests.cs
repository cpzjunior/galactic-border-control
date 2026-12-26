using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using GalacticBorderControl.Core;
using GalacticBorderControl.Core.Career;
using GalacticBorderControl.Localization;
using GalacticBorderControl.Rendering;
using GalacticBorderControl.Settings;
using GalacticBorderControl.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Xunit;

namespace GalacticBorderControl.Tests;

/// <summary>
/// Measures every text of every language with the real fonts against its box in
/// <see cref="TextLayout"/>. Fonts need a graphics device, so a small window opens for an
/// instant. If a Linux machine without a display refuses it, use <c>xvfb-run -a dotnet test</c>.
/// </summary>
public class TextFitTests
{
    /// <summary>One text in the place where it is drawn.</summary>
    private sealed record Placement(string What, TextBox Box, string Text);

    /// <summary>The smallest possible game: it only loads the fonts.</summary>
    private sealed class FontLoader : Game
    {
        public FontLoader()
        {
            _ = new GraphicsDeviceManager(this) { PreferredBackBufferWidth = 320, PreferredBackBufferHeight = 180 };
            Content.RootDirectory = Path.Combine(AppContext.BaseDirectory, "Content");
        }

        public Dictionary<TextFont, SpriteFont> Fonts { get; } = new();

        protected override void LoadContent()
        {
            Fonts[TextFont.Title] = Content.Load<SpriteFont>("Fonts/Title");
            Fonts[TextFont.Ui] = Content.Load<SpriteFont>("Fonts/Ui");
            Fonts[TextFont.Small] = Content.Load<SpriteFont>("Fonts/Small");
        }
    }

    [Fact]
    public void Every_text_fits_its_box_in_every_language()
    {
        // macOS only allows windows on the main thread, which belongs to the test runner.
        if (OperatingSystem.IsMacOS())
        {
            return;
        }

        var problems = new List<string>();
        using var game = new FontLoader();
        game.RunOneFrame();

        foreach (var language in LanguageCatalog.Codes)
        {
            var texts = Load(language);
            foreach (var placement in Placements(texts))
            {
                if (Check(game.Fonts, placement) is { } problem)
                {
                    problems.Add($"{language} {placement.What}: {problem} | {placement.Text}");
                }
            }

            if (ProtocolHeight(game.Fonts[TextFont.Small], texts) is var height && height > TextLayout.ProtocolRules.Height)
            {
                problems.Add($"{language} protocol: ten rules need {height:0} of {TextLayout.ProtocolRules.Height:0}");
            }
        }

        Assert.True(problems.Count == 0, string.Join(Environment.NewLine, problems));
    }

    [Fact]
    public void Every_text_has_a_known_place()
    {
        // A new key must say where it is drawn, otherwise nobody would measure it.
        var texts = Load(LanguageCatalog.English.Code);
        var lost = texts.Keys.Where(key => Boxes(key, texts[key], texts).Count == 0).ToArray();

        Assert.True(lost.Length == 0, "Add these keys to TextFitTests: " + string.Join(", ", lost));
    }

    private static Dictionary<string, string> Load(string language) =>
        JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Lang", $"{language}.json")))!;

    /// <summary>Null if the text fits, otherwise what is wrong.</summary>
    private static string? Check(IReadOnlyDictionary<TextFont, SpriteFont> fonts, Placement placement)
    {
        var (_, box, text) = placement;
        var font = fonts[box.Font];
        if (!box.Wraps)
        {
            var width = font.MeasureString(text).X * box.Scale;
            return width * box.MinFit <= box.Width ? null : $"{width:0} px in {box.Width:0}";
        }

        var lines = Renderer.WrapLines(font, text, box.Width, box.Scale);
        var height = lines.Count * font.LineSpacing * box.Scale;
        if (height > box.Height)
        {
            return $"{lines.Count} lines need {height:0} of {box.Height:0}";
        }

        // A single very long word cannot wrap.
        var widest = lines.Max(line => font.MeasureString(line).X) * box.Scale;
        return widest <= box.Width ? null : $"a word needs {widest:0} of {box.Width:0}";
    }

    /// <summary>Height of the longest rulebook in its smallest print.</summary>
    private static float ProtocolHeight(SpriteFont font, Dictionary<string, string> texts) =>
        Enum.GetValues<ProtocolRule>().Sum(rule =>
        {
            var text = Fill(texts[$"rule.{rule}"], rule == ProtocolRule.Embargo ? Longest(Names.AlienPorts) : LongestItem(texts));
            var lines = Renderer.WrapLines(font, text, TextLayout.ProtocolRules.Width, TextLayout.ProtocolSmallScale).Count;
            return lines * font.LineSpacing * TextLayout.ProtocolSmallScale + TextLayout.ProtocolRuleGap;
        });

    private static IEnumerable<Placement> Placements(Dictionary<string, string> texts) =>
        texts.SelectMany(pair => Boxes(pair.Key, pair.Value, texts))
            .Concat(ValueRows(texts));

    /// <summary>Menu rows with a label on the left and a value on the right share one line.</summary>
    private static IEnumerable<Placement> ValueRows(Dictionary<string, string> texts)
    {
        Placement Row(TextBox menu, string key, string value) => InMenu(menu, key, $"{texts[key]}  {value}");
        string LongestOf(string prefix) => Longest(texts.Where(pair => pair.Key.StartsWith(prefix, StringComparison.Ordinal)).Select(pair => pair.Value));
        var onOff = Longest(new[] { texts["options.on"], texts["options.off"] });

        yield return Row(TextLayout.OptionsMenu, "options.language", $"<  {Longest(LanguageCatalog.All.Select(language => language.NativeName))}  >");
        yield return Row(TextLayout.OptionsMenu, "options.masterVolume", "<  100%  >");
        yield return Row(TextLayout.OptionsMenu, "options.musicVolume", "<  100%  >");
        yield return Row(TextLayout.OptionsMenu, "options.sfxVolume", "<  100%  >");
        yield return Row(TextLayout.OptionsMenu, "options.careerClock", $"<  {onOff}  >");
        yield return Row(TextLayout.OptionsMenu, "options.visualEffects", $"<  {onOff}  >");
        yield return Row(TextLayout.OptionsMenu, "options.display", $"<  {LongestOf("display.")}  >");
        yield return Row(TextLayout.OptionsMenu, "options.theme", $"<  {LongestOf("theme.")}  >");
        yield return Row(TextLayout.FreeDutyMenu, "free.level", "<  10  >");
        yield return Row(TextLayout.FreeDutyMenu, "free.ships", "<  20  >");
        yield return Row(TextLayout.FreeDutyMenu, "free.clock", $"<  {LongestOf("dutyClock.")}  >");
        yield return Row(TextLayout.FreeDutyMenu, "free.seed", new string('9', DutySettings.MaxSeedDigits) + "_");

        foreach (var upgrade in UpgradeCatalog.All)
        {
            var status = Longest(new[] { texts["upgrade.owned"], Fill(texts["upgrade.locked"], "10"), Fill(texts["meter.credits"], "150") });
            yield return Row(TextLayout.UpgradeMenu, $"upgrade.{upgrade.Kind}", upgrade.MaxLevel > 1 ? $"0/2  {status}" : status);
        }
    }

    /// <summary>
    /// Every place where a key is drawn. Placeholders get their longest value.
    /// </summary>
    private static List<Placement> Boxes(string key, string text, Dictionary<string, string> texts)
    {
        var four = DeskLayout.Buttons(ShiftPhase.Inspecting, hasScanner: true)[0].Width;
        var three = DeskLayout.Buttons(ShiftPhase.Report, hasScanner: true)[0].Width;
        var two = DeskLayout.Buttons(ShiftPhase.Incident, hasScanner: true)[0].Width;
        var group = key.Split('.')[0];
        var found = new List<Placement>();

        void In(TextBox box, string? shown = null) => found.Add(new Placement(key, box, shown ?? text));
        void Row(TextBox menu, string? shown = null) => found.Add(InMenu(menu, key, shown ?? text));

        switch (key)
        {
            case "language.choose": In(TextLayout.Headline); break;
            case "menu.subtitle": In(TextLayout.Headline); break;
            case "menu.motto": In(TextLayout.Motto); break;
            case "menu.hint" or "menu.hint.touch": In(TextLayout.Footer); break;
            case "quit.confirm" or "quit.yes" or "quit.no": Row(TextLayout.Menu); break;
            case "menu.career" or "menu.quit": Row(TextLayout.Menu); break;
            case "menu.options": Row(TextLayout.Menu); break;
            case "menu.freeDuty": Row(TextLayout.Menu); In(TextLayout.ScreenTitle); In(TextLayout.TopBarTitle); break;
            case "options.title" or "career.title" or "pause.title": In(TextLayout.ScreenTitle); break;
            case "options.back": Row(TextLayout.Menu); Row(TextLayout.BriefingMenu); break;
            case "options.careerClock.help" or "options.visualEffects.help": In(TextLayout.Footer); break;
            case "career.intro": In(TextLayout.CareerIntro); break;
            case "career.equipment": Row(TextLayout.CareerMenu); In(TextLayout.ScreenTitle); break;
            case "meter.credits": In(TextLayout.TopBarCredits, Fill(text, "9999")); In(TextLayout.Headline, Fill(text, "9999")); break;
            case "meter.trust": In(TextLayout.TrustLabel); In(TextLayout.ResultLabel); In(TextLayout.MeterLine, Meters(texts)); break;
            case "meter.contamination": In(TextLayout.ContaminationLabel); In(TextLayout.ResultLabel); break;
            case "briefing.newRule": In(TextLayout.NewRuleTitle); break;
            case "briefing.start": Row(TextLayout.BriefingMenu); break;
            case "protocol.title" or "manifest.title": In(TextLayout.PanelTitle); break;
            case "manifest.diplomatic": In(TextLayout.DiplomaticMark); break;
            case "desk.shift" or "desk.ship": In(TextLayout.TopBarTitle, Fill(text, "20", "20")); break;
            case "desk.scan": In(TextLayout.ButtonLabel(four)); break;
            case "desk.energy": In(TextLayout.ButtonDetail(four), Fill(text, "150", "25")); break;
            case "scan.clear": In(TextLayout.ScanResult); break;
            case "scan.found":
                // Hidden items are always contraband, so only those names matter here.
                foreach (var item in ItemCatalog.OfClass(ItemClass.AlienTech).Concat(ItemCatalog.OfClass(ItemClass.ViolentCulture)))
                {
                    In(TextLayout.ScanResult, Fill(text, texts[$"item.{item}"]));
                }

                break;
            case "citation.title": In(TextLayout.CitationTitle); break;
            case "citation.expected": In(TextLayout.CitationExpected, Fill(text, Longest(Enum.GetValues<Decision>().Select(decision => texts[$"stamp.{decision}"])))); break;
            case "citation.continue" or "citation.continue.touch": In(TextLayout.CitationFooter); break;
            case "transmission.title" or "incident.title" or "report.title": In(TextLayout.ModalTitle); break;
            case "report.progress": In(TextLayout.ReportProgress, Fill(text, "3", "3")); break;
            case "result.continue" or "result.again" or "result.menu": Row(TextLayout.ResultMenu); break;
            case "result.record": In(TextLayout.ResultFooter); break;
            case "free.start": Row(TextLayout.FreeDutyMenu); break;
            case "free.best" or "free.noBest": In(TextLayout.Headline, Fill(text, "10", "9999")); break;
            case "free.level.help": In(TextLayout.Help, Fill(text, Longest(Enumerable.Range(1, ShiftCatalog.Count).Select(number => texts[$"shift.{number}.title"])))); break;
            case "free.help" or "free.seed.help": In(TextLayout.Help); break;
        }

        if (found.Count > 0)
        {
            return found;
        }

        // Families of keys.
        switch (group)
        {
            case "chapter":
                In(TextLayout.CareerChapter);
                In(TextLayout.MemoHeading, $"{text}  ·  {Fill(texts["desk.shift"], "10")}");
                break;
            case "shift" when key.EndsWith(".title", StringComparison.Ordinal): In(TextLayout.MemoTitle); In(TextLayout.CareerShift); break;
            case "shift": In(TextLayout.Memo); break;
            case "briefing": In(TextLayout.NewRule); break;
            case "rule": In(TextLayout.ProtocolRules, Fill(text, LongestItem(texts))); break;
            case "protocol": In(TextLayout.ProtocolGuide); break;
            case "decision": In(TextLayout.ButtonLabel(four)); break;
            case "stamp": In(TextLayout.Stamp); break;
            case "manifest": In(TextLayout.ManifestLabel); break;
            case "direction": In(TextLayout.ManifestValue); break;
            case "crate": In(TextLayout.ReadoutLabel); break;
            case "item": In(TextLayout.ManifestValue); In(TextLayout.ReadoutValue); In(TextLayout.ButtonLabel(three)); break;
            case "citation": In(TextLayout.Citation, Fill(text, LongestItem(texts))); break;
            case "notice": In(TextLayout.Notice, Fill(text, Longest(Enum.GetValues<ThreatLevel>().Select(level => texts[$"threat.{level}"])))); break;
            case "captain": In(TextLayout.CaptainLine); break;
            case "transmission": In(TextLayout.Message, $"\"{text}\""); break;
            case "threat" when key.EndsWith(".help", StringComparison.Ordinal): In(TextLayout.ThreatHelp); break;
            case "threat": In(TextLayout.ButtonLabel(three)); break;
            case "incident" when key.Count(character => character == '.') == 2: In(TextLayout.ButtonLabel(two)); break;
            case "incident": In(TextLayout.IncidentText); break;
            case "effect": In(TextLayout.ButtonDetail(two), Fill(text, "-100") + "   " + Fill(texts["effect.contamination"], "+10")); break;
            case "report": In(TextLayout.ReportQuestion, Fill(text, Longest(Names.Ships))); break;
            case "result" when key.EndsWith(".text", StringComparison.Ordinal): In(TextLayout.ResultText); break;
            case "result" when Enum.TryParse<ShiftOutcome>(key.Split('.')[1], out _): In(TextLayout.ResultTitle); break;
            case "result": In(TextLayout.ResultLabel); break;
            case "grade": In(TextLayout.ResultFooter); break;
            case "ending" when key.EndsWith(".text", StringComparison.Ordinal): In(TextLayout.EndingText); break;
            case "ending": In(TextLayout.EndingTitle); In(TextLayout.CareerShift); break;
            case "career": Row(TextLayout.CareerMenu, Fill(text, "10")); break;
            case "pause": Row(TextLayout.Menu); break;
            case "upgrade" when key.EndsWith(".help", StringComparison.Ordinal): In(TextLayout.Help); break;
            case "capture" or "saves": In(TextLayout.Toast); break;

            // Labels and values of menu rows: measured together in ValueRows.
            case "options" or "display" or "theme" or "free" or "dutyClock": Row(TextLayout.OptionsMenu); break;
            case "upgrade": Row(TextLayout.UpgradeMenu, Fill(text, "10")); break;
        }

        return found;
    }

    /// <summary>A menu row: the text needs its padding on both sides.</summary>
    private static Placement InMenu(TextBox menu, string what, string text) =>
        new(what, menu with { Width = menu.Width - TextLayout.MenuPadding * 2f }, text);

    private static string Meters(Dictionary<string, string> texts) =>
        $"{Fill(texts["meter.credits"], "9999")}    {texts["meter.trust"]} 100    {texts["meter.contamination"]} 100";

    private static string Fill(string text, params string[] values)
    {
        for (var i = 0; i < values.Length; i++)
        {
            text = text.Replace("{" + i + "}", values[i], StringComparison.Ordinal);
        }

        return text;
    }

    private static string Longest(IEnumerable<string> texts) => texts.MaxBy(text => text.Length)!;

    private static string LongestItem(Dictionary<string, string> texts) =>
        Longest(Enum.GetValues<ItemKind>().Select(item => texts[$"item.{item}"]));
}

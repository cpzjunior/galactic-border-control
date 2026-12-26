using System;
using System.Linq;
using Microsoft.Xna.Framework;
using GalacticBorderControl.Core;
using GalacticBorderControl.Localization;
using GalacticBorderControl.Rendering;
using GalacticBorderControl.UI;

namespace GalacticBorderControl.Scenes;

/// <summary>
/// Draws the desk. It only reads the <see cref="Shift"/>: every decision about what happens
/// was already taken in Core.
/// </summary>
public sealed class ShiftHud
{
    private const float Pad = 14f;

    /// <summary>What the magnifying glass takes from the title of a panel.</summary>
    private const float LoupeWidth = 30f;

    /// <summary>What the board of the protocol has around the rules, side to side.</summary>
    private static readonly float ProtocolSides = DeskLayout.Protocol.Width - TextLayout.ProtocolRules.Width;

    /// <summary>What the board of the protocol has above and below the rules.</summary>
    private static readonly float ProtocolFrame = DeskLayout.Protocol.Height - TextLayout.ProtocolRules.Height;

    /// <summary>How much an enlarged panel grows.</summary>
    private const float MaxZoom = 2f;

    /// <summary>The least it grows, with the longest rulebook.</summary>
    private const float MinZoom = 1.2f;

    private readonly Shift _shift;
    private readonly ShiftSetup _setup;
    private readonly GameServices _services;

    /// <summary>Creates the HUD of a shift.</summary>
    /// <param name="shift">The shift to show.</param>
    /// <param name="setup">Where it comes from (career or free duty).</param>
    /// <param name="services">Shared game services.</param>
    public ShiftHud(Shift shift, ShiftSetup setup, GameServices services)
    {
        _shift = shift;
        _setup = setup;
        _services = services;
    }

    /// <summary>Button to highlight, or -1.</summary>
    public int HoveredButton { get; set; } = -1;

    /// <summary>Short feedback above the buttons ("Correct", "Time is up"...), or empty.</summary>
    public string Notice { get; set; } = string.Empty;

    /// <summary>True if <see cref="Notice"/> is good news.</summary>
    public bool NoticeIsGood { get; set; }

    /// <summary>Panel that a finger is holding, drawn large over the desk, or null.</summary>
    public DeskPanel? EnlargedPanel { get; set; }

    private Localizer Text => _services.Localizer;

    private bool UsingTouch => _services.Input.UsingTouch;

    private bool HasMotion => _services.Settings.VisualEffects;

    /// <summary>Draws the whole desk.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="time">Running time, for animations.</param>
    public void Draw(Renderer renderer, float time)
    {
        renderer.FillVerticalGradient(new Rectangle(0, 0, renderer.Width, renderer.Height), renderer.Theme.Background, renderer.Theme.BackgroundLow);
        DrawTopBar(renderer, time);
        DrawWindow(renderer, time);
        DrawBelt(renderer, time);
        DrawManifest(renderer, DeskLayout.Manifest);
        DrawProtocol(renderer, DeskLayout.Protocol);
        if (UsingTouch)
        {
            DrawLoupe(renderer, DeskLayout.Belt, renderer.Theme.Accent);
            DrawLoupe(renderer, DeskLayout.Manifest, PaperColors.Label);
            DrawLoupe(renderer, DeskLayout.Protocol, renderer.Theme.Accent);
        }

        if (_shift.Phase is ShiftPhase.Transmission or ShiftPhase.Incident or ShiftPhase.Report)
        {
            renderer.FillRect(0f, DeskLayout.TopBar.Bottom, renderer.Width, 546f, Color.Black * 0.62f);
            DrawModal(renderer, time);
        }
        else if (_shift.Phase == ShiftPhase.Citation)
        {
            DrawCitation(renderer);
        }

        DrawButtons(renderer);
        DrawNotice(renderer);
        if (EnlargedPanel is { } panel && _shift.Phase == ShiftPhase.Inspecting)
        {
            DrawEnlarged(renderer, panel, time);
        }
    }

    /// <summary>Title of a sheet or board. With a finger, it leaves room for the magnifying glass.</summary>
    private void DrawPanelTitle(Renderer renderer, Rectangle panel, string title, Color color)
    {
        var loupe = UsingTouch ? LoupeWidth : 0f;
        var box = TextLayout.PanelTitle with { Width = TextLayout.PanelTitle.Width - loupe };
        renderer.DrawFitted(box, title, new Vector2(panel.Center.X + loupe / 2f, panel.Y + 28f), color);
    }

    /// <summary>A magnifying glass: this panel grows under a finger.</summary>
    private static void DrawLoupe(Renderer renderer, Rectangle panel, Color color)
    {
        var center = new Vector2(panel.X + 19f, panel.Y + 19f);
        renderer.DrawLine(center + new Vector2(5f, 5f), center + new Vector2(12f, 12f), color, 4f);
        renderer.FillCircle(center, 9f, color);
        renderer.FillRect(center.X - 5f, center.Y - 1f, 10f, 2f, renderer.Theme.Panel);
        renderer.FillRect(center.X - 1f, center.Y - 5f, 2f, 10f, renderer.Theme.Panel);
    }

    /// <summary>
    /// The held panel over the whole desk. The papers are laid out again, wider, because just
    /// stretching a tall sheet would not make its letters much larger.
    /// </summary>
    private void DrawEnlarged(Renderer renderer, DeskPanel panel, float time)
    {
        var room = DeskLayout.Lens;
        renderer.FillRect(0f, DeskLayout.TopBar.Bottom, renderer.Width, renderer.Height, Color.Black * 0.8f);
        var source = panel == DeskPanel.Crate ? DeskLayout.Belt : new Rectangle(0, 0, 0, 0);
        var scale = MaxZoom;
        if (panel != DeskPanel.Crate)
        {
            // The largest letters with which the rules of the day still fit.
            while (panel == DeskPanel.Protocol && scale > MinZoom && ProtocolHeight(renderer, room.Width / scale) > room.Height / scale)
            {
                scale -= 0.05f;
            }

            source = new Rectangle(0, 0, (int)(room.Width / scale), (int)(room.Height / scale));
        }

        renderer.PushTransform(
            Matrix.CreateTranslation(-source.Center.X, -source.Center.Y, 0f)
            * Matrix.CreateScale(scale, scale, 1f)
            * Matrix.CreateTranslation(room.Center.X, room.Center.Y, 0f));
        switch (panel)
        {
            case DeskPanel.Crate:
                DrawBelt(renderer, time);
                break;
            case DeskPanel.Manifest:
                DrawManifest(renderer, source);
                break;
            default:
                DrawProtocol(renderer, source);
                break;
        }

        renderer.PopTransform();
    }

    /// <summary>Progress, clock and meters.</summary>
    private void DrawTopBar(Renderer renderer, float time)
    {
        var theme = renderer.Theme;
        var font = renderer.SmallFont;
        renderer.FillRect(DeskLayout.TopBar, theme.Panel);
        renderer.FillRect(0f, DeskLayout.TopBar.Bottom - 2f, renderer.Width, 2f, theme.Accent * 0.5f);

        var title = _setup.IsCareer ? Text.Format("desk.shift", _setup.CareerShift) : Text.Get("menu.freeDuty");
        var ship = Text.Format("desk.ship", _shift.ShipNumber, _shift.Rules.ShipCount);
        renderer.DrawText(font, title, new Vector2(16f, 5f), theme.Text);
        renderer.DrawText(font, ship, new Vector2(16f, 26f), theme.TextDim);

        if (_shift.Rules.HasClock)
        {
            var hurry = _shift.ClockLeft <= Shift.WarningSeconds;
            var color = hurry && time % 0.5f < 0.25f ? theme.Bad : theme.Accent;
            renderer.DrawText(renderer.UiFont, ShiftText.Clock(_shift.ClockLeft), new Vector2(322f, 6f), _shift.IsClockRunning ? color : theme.TextDim, TextAlign.Center);
        }

        renderer.DrawText(font, Text.Format("meter.credits", _shift.State.Credits), new Vector2(490f, 16f), theme.Text, TextAlign.Center);
        if (UsingTouch)
        {
            // Shorter bars leave the corner to the pause button.
            DrawMeter(renderer, 570f, Text.Get("meter.trust"), _shift.State.Trust, _shift.State.Trust < 30 ? theme.Bad : theme.Good, 80f);
            DrawMeter(renderer, 850f, Text.Get("meter.contamination"), _shift.State.Contamination, _shift.State.Contamination > 60 ? theme.Bad : new Color(224, 190, 80), 80f);
            renderer.FillCircle(TouchLayout.Pause, TouchLayout.PauseRadius, theme.Text * 0.25f);
            renderer.FillRect(TouchLayout.Pause.X - 9f, TouchLayout.Pause.Y - 9f, 6f, 18f, theme.Text);
            renderer.FillRect(TouchLayout.Pause.X + 3f, TouchLayout.Pause.Y - 9f, 6f, 18f, theme.Text);
            return;
        }

        DrawMeter(renderer, 580f, Text.Get("meter.trust"), _shift.State.Trust, _shift.State.Trust < 30 ? theme.Bad : theme.Good);
        DrawMeter(renderer, 906f, Text.Get("meter.contamination"), _shift.State.Contamination, _shift.State.Contamination > 60 ? theme.Bad : new Color(224, 190, 80));
    }

    /// <summary>A label, a bar and a number.</summary>
    private static void DrawMeter(Renderer renderer, float x, string label, int value, Color color, float barWidth = 130f)
    {
        var font = renderer.SmallFont;
        var labelWidth = renderer.MeasureWidth(font, label);
        renderer.DrawText(font, label, new Vector2(x, 16f), renderer.Theme.TextDim);
        var bar = x + labelWidth + 10f;
        renderer.FillRect(bar, 17f, barWidth, 18f, Color.Black * 0.5f);
        renderer.FillRect(bar, 17f, barWidth * value / OfficerState.Max, 18f, color);
        renderer.DrawText(font, $"{value}", new Vector2(bar + barWidth + 8f, 16f), renderer.Theme.Text);
    }

    /// <summary>Space, Earth, the ship and the captain.</summary>
    private void DrawWindow(Renderer renderer, float time)
    {
        var area = DeskLayout.Window;
        StationArt.DrawSpace(renderer, area, new Color(6, 8, 20), new Color(18, 20, 48), 60, HasMotion ? time : 0f);
        StationArt.DrawEarth(renderer, new Vector2(area.X + 70f, area.Y + 76f), 42f, HasMotion ? time : 0f);

        if (_shift.CurrentCargo is not { } cargo || _shift.Phase == ShiftPhase.Finished)
        {
            renderer.DrawRectOutline(area, renderer.Theme.Panel, 4);
            return;
        }

        // Earth is on the left: ships going there face left, ships leaving it face right.
        var facing = cargo.Direction == CargoDirection.ToEarth ? -1 : 1;
        var ship = new Vector2(area.X + 290f, area.Y + 78f);
        if (HasMotion)
        {
            ship += ShipOffset(facing) + new Vector2(0f, MathF.Sin(time * 1.6f) * 3f);
        }

        if (ship.X > area.X + 80f && ship.X < area.Right - 80f)
        {
            StationArt.DrawShip(renderer, ship, 0.95f, cargo.CaptainLook, facing, time);
        }

        var font = renderer.SmallFont;
        renderer.DrawText(font, cargo.Ship, new Vector2(area.Right - 12f, area.Y + 8f), Color.White, TextAlign.Right);

        var bubble = new Rectangle(area.X + 112, area.Bottom - 88, area.Width - 124, 78);
        renderer.FillRect(bubble, Color.Black * 0.6f);
        renderer.DrawParagraph(TextLayout.CaptainLine, Text.Get($"captain.{cargo.CaptainLine}"), new Vector2(bubble.X + 10f, bubble.Y + 7f), Color.White);

        var intercom = new Rectangle(area.X + 12, area.Bottom - 98, 90, 88);
        StationArt.DrawCaptain(renderer, intercom, cargo, time);
        renderer.DrawRectOutline(intercom, renderer.Theme.Accent, 2);
        renderer.DrawRectOutline(area, renderer.Theme.Panel, 4);
    }

    /// <summary>Where the ship is relative to the dock: flying in, waiting or flying out.</summary>
    private Vector2 ShipOffset(int facing)
    {
        switch (_shift.Phase)
        {
            case ShiftPhase.Arriving:
                var left = 1f - Math.Clamp(_shift.PhaseSeconds / Shift.ArrivalSeconds, 0f, 1f);
                return new Vector2(-facing * 260f * left * left, 0f);

            case ShiftPhase.Approved:
                // Approved ships go on; the others go back where they came from.
                var go = _shift.Log[^1].Stamp == Decision.Approve ? facing : -facing;
                var gone = _shift.PhaseSeconds / Shift.ApprovalSeconds;
                return new Vector2(go * 300f * gone * gone, 0f);

            default:
                return Vector2.Zero;
        }
    }

    /// <summary>The crate and what the instruments say about it.</summary>
    private void DrawBelt(Renderer renderer, float time)
    {
        var theme = renderer.Theme;
        var area = DeskLayout.Belt;
        renderer.FillRect(area, theme.Panel);
        renderer.FillRect(area.X, area.Bottom - 46f, area.Width, 46f, Color.Black * 0.45f);
        for (var i = 0; i < 13; i++)
        {
            renderer.FillCircle(new Vector2(area.X + 20f + i * 37f, area.Bottom - 22f), 13f, new Color(84, 92, 110));
            renderer.FillCircle(new Vector2(area.X + 20f + i * 37f, area.Bottom - 22f), 5f, new Color(40, 44, 58));
        }

        if (_shift.CurrentCargo is not { } cargo || _shift.Phase is ShiftPhase.Arriving or ShiftPhase.Finished)
        {
            return;
        }

        var center = new Vector2(area.X + 116f, area.Y + 142f);
        StationArt.DrawCrate(renderer, center, cargo, _shift.Scan == ScanState.Found, time);

        var protocol = _shift.Protocol;
        var x = area.X + 226f;
        var y = area.Y + 12f;
        y = DrawReadout(renderer, x, y, "crate.content", ShiftText.Item(Text, cargo.VisibleItem), false, 62f);

        if (protocol.Has(ProtocolRule.Embargo))
        {
            y = DrawReadout(renderer, x, y, "crate.port", cargo.CratePort, false, 42f);
        }

        if (protocol.Has(ProtocolRule.WeightMatches))
        {
            var wrong = _shift.Rules.HighlightsWeight && cargo.ScaleKg != cargo.Declared.WeightKg;
            y = DrawReadout(renderer, x, y, "crate.scale", $"{cargo.ScaleKg} kg", wrong, 42f);
        }

        if (protocol.Has(ProtocolRule.SealMatches))
        {
            var wrong = _shift.Rules.HighlightsSeal && cargo.CrateSeal != cargo.Declared.Seal;
            y = DrawReadout(renderer, x, y, "crate.seal", cargo.CrateSeal, wrong, 42f);
        }

        if (_shift.Scan != ScanState.NotScanned)
        {
            var found = _shift.Scan == ScanState.Found;
            var message = found ? Text.Format("scan.found", ShiftText.Item(Text, cargo.HiddenItem!.Value)) : Text.Get("scan.clear");
            renderer.DrawParagraph(TextLayout.ScanResult, message, new Vector2(x, y), found ? theme.Bad : theme.Good);
        }
    }

    /// <summary>A small label with a value below it. Returns the Y of the next one.</summary>
    private float DrawReadout(Renderer renderer, float x, float y, string labelKey, string value, bool wrong, float height)
    {
        renderer.DrawText(renderer.SmallFont, Text.Get(labelKey), new Vector2(x, y), renderer.Theme.TextDim, TextAlign.Left, TextLayout.ReadoutLabel.Scale);
        renderer.DrawParagraph(TextLayout.ReadoutValue, value, new Vector2(x, y + 17f), wrong ? renderer.Theme.Bad : renderer.Theme.Text);
        return y + height;
    }

    /// <summary>The captain's paperwork, with the stamp on top once it is decided.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="paper">The sheet; a wide one gets two columns.</param>
    private void DrawManifest(Renderer renderer, Rectangle paper)
    {
        renderer.FillRect(paper.X + 5f, paper.Y + 6f, paper.Width, paper.Height, Color.Black * 0.4f);
        renderer.FillRect(paper, PaperColors.Paper);
        DrawPanelTitle(renderer, paper, Text.Get("manifest.title"), PaperColors.Ink);
        renderer.FillRect(paper.X + Pad, paper.Y + 52f, paper.Width - Pad * 2f, 2f, PaperColors.Ink);

        if (_shift.CurrentCargo is not { } cargo || _shift.Phase is ShiftPhase.Arriving or ShiftPhase.Finished)
        {
            return;
        }

        var protocol = _shift.Protocol;
        const float fieldHeight = 60f;
        var columns = paper.Width > paper.Height ? 2 : 1;
        var column = new Rectangle(paper.X, paper.Y, paper.Width / columns, paper.Height);
        var fields = 0;
        void Field(string labelKey, string value)
        {
            DrawField(renderer, column with { X = paper.X + fields % columns * column.Width }, paper.Y + 62f + fields / columns * fieldHeight, labelKey, value);
            fields++;
        }

        Field("manifest.ship", cargo.Ship);
        Field("manifest.route", Text.Get($"direction.{cargo.Direction}"));
        Field("manifest.item", ShiftText.Item(Text, cargo.Declared.Item));
        if (protocol.Has(ProtocolRule.Embargo))
        {
            Field("manifest.port", cargo.Declared.Port);
        }

        if (protocol.Has(ProtocolRule.WeightMatches))
        {
            Field("manifest.weight", $"{cargo.Declared.WeightKg} kg");
        }

        if (protocol.Has(ProtocolRule.SealMatches))
        {
            Field("manifest.seal", cargo.Declared.Seal);
        }

        if (cargo.Declared.Diplomatic)
        {
            var y = paper.Y + 62f + (fields + columns - 1) / columns * fieldHeight;
            var badge = new Rectangle(paper.X + (int)Pad, (int)y + 4, paper.Width - (int)Pad * 2, 34);
            renderer.FillRect(badge, new Color(98, 62, 140));
            renderer.DrawFitted(TextLayout.DiplomaticMark, Text.Get("manifest.diplomatic"), badge.Center.ToVector2(), Color.White);
        }

        if (_shift.Phase is ShiftPhase.Approved or ShiftPhase.Citation)
        {
            DrawStamp(renderer, _shift.Log[^1].Stamp, new Vector2(paper.Center.X, paper.Y + 330f));
        }
    }

    /// <summary>A field of the form.</summary>
    private void DrawField(Renderer renderer, Rectangle paper, float y, string labelKey, string value)
    {
        renderer.DrawText(renderer.SmallFont, Text.Get(labelKey), new Vector2(paper.X + Pad, y), PaperColors.Label, TextAlign.Left, TextLayout.ManifestLabel.Scale);

        // Values are bigger than labels, but long item names must still fit on one line.
        var preferred = TextLayout.ManifestValue.Scale;
        var width = renderer.MeasureWidth(renderer.SmallFont, value, preferred);
        var scale = MathF.Min(preferred, preferred * (paper.Width - Pad * 2f) / width);
        renderer.DrawText(renderer.SmallFont, value, new Vector2(paper.X + Pad, y + 18f), PaperColors.Ink, TextAlign.Left, scale);
        renderer.FillRect(paper.X + Pad, y + 48f, paper.Width - Pad * 2f, 1f, PaperColors.Line);
    }

    /// <summary>The stamp lands big and settles, slightly crooked.</summary>
    private void DrawStamp(Renderer renderer, Decision decision, Vector2 center)
    {
        var landing = HasMotion ? Math.Clamp(_shift.PhaseSeconds / 0.12f, 0f, 1f) : 1f;
        var text = Text.Get($"stamp.{decision}");
        var fit = MathF.Min(TextLayout.Stamp.Scale, TextLayout.Stamp.Width / renderer.MeasureWidth(renderer.TitleFont, text));
        var scale = fit * (1.8f - 0.8f * landing);
        var color = StampColor(decision) * (0.35f + 0.55f * landing);
        const float tilt = -0.14f;

        var width = renderer.MeasureWidth(renderer.TitleFont, text, scale) + 28f;
        var height = renderer.TitleFont.LineSpacing * scale + 8f;
        var across = new Vector2(MathF.Cos(tilt), MathF.Sin(tilt));
        var down = new Vector2(-across.Y, across.X);
        renderer.FillRotatedRect(center - down * height / 2f, width, 5f, color, tilt);
        renderer.FillRotatedRect(center + down * height / 2f, width, 5f, color, tilt);
        renderer.FillRotatedRect(center - across * width / 2f, 5f, height, color, tilt);
        renderer.FillRotatedRect(center + across * width / 2f, 5f, height, color, tilt);
        renderer.DrawRotatedText(renderer.TitleFont, text, center, color, scale, tilt);
    }

    /// <summary>Ink of a stamp.</summary>
    private static Color StampColor(Decision decision) => decision switch
    {
        Decision.Approve => PaperColors.Approve,
        Decision.Confiscate => PaperColors.Confiscate,
        _ => PaperColors.Return,
    };

    /// <summary>The rules on the wall. The newest one is highlighted.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="area">The board.</param>
    private void DrawProtocol(Renderer renderer, Rectangle area)
    {
        var theme = renderer.Theme;
        var font = renderer.SmallFont;
        renderer.FillRect(area, theme.Panel);
        DrawPanelTitle(renderer, area, Text.Get("protocol.title"), theme.Accent);
        renderer.FillRect(area.X + Pad, area.Y + 52f, area.Width - Pad * 2f, 2f, theme.Accent * 0.5f);

        var rules = _shift.Protocol.Rules;

        // A long rulebook in a wordy language gets smaller print; bureaucracy has always worked this way.
        var textWidth = RuleWidth(area.Width);
        var scale = ProtocolHeight(renderer, area.Width) > area.Height ? TextLayout.ProtocolSmallScale : 1f;
        var y = area.Y + 62f;
        for (var i = 0; i < rules.Count; i++)
        {
            var newest = _setup.IsCareer && i == rules.Count - 1;
            var color = newest ? theme.Accent : theme.Text;
            renderer.FillRect(area.X + Pad, y + 7f * scale, 6f, 6f, color);
            y += renderer.DrawParagraph(font, ShiftText.Rule(Text, rules[i], _shift.Protocol), new Vector2(area.X + Pad + 14f, y), textWidth, color, scale);
            y += TextLayout.ProtocolRuleGap;
        }

        // The answer to "so which stamp?" is always at the bottom of the panel.
        var guide = area.Bottom - 78f;
        renderer.FillRect(area.X, guide - 8f, area.Width, 86f, Color.Black * 0.3f);
        foreach (var decision in new[] { Decision.Confiscate, Decision.Return, Decision.Approve })
        {
            renderer.FillRect(area.X + Pad, guide + 5f, 10f, 10f, Color.Lerp(StampColor(decision), Color.White, 0.25f));
            renderer.DrawFittedLeft(font, Text.Get($"protocol.guide.{decision}"), new Vector2(area.X + Pad + 18f, guide), TextLayout.ProtocolGuide.Width, theme.Text);
            guide += 23f;
        }
    }

    /// <summary>Room for the text of a rule: all but the margins and the bullet.</summary>
    private static float RuleWidth(float boardWidth) => boardWidth - ProtocolSides;

    /// <summary>Height that a board needs for its title, the rules in normal print and the guide.</summary>
    private float ProtocolHeight(Renderer renderer, float boardWidth)
    {
        var font = renderer.SmallFont;
        var rules = _shift.Protocol.Rules;
        var lines = rules.Sum(rule => Renderer.WrapLines(font, ShiftText.Rule(Text, rule, _shift.Protocol), RuleWidth(boardWidth)).Count);
        return lines * font.LineSpacing + rules.Count * TextLayout.ProtocolRuleGap + ProtocolFrame;
    }

    /// <summary>A pink slip explaining the mistake.</summary>
    private void DrawCitation(Renderer renderer)
    {
        var entry = _shift.Log[^1];
        var slide = HasMotion ? 1f - Math.Clamp(_shift.PhaseSeconds / 0.2f, 0f, 1f) : 0f;
        var slip = new Rectangle(300, 200 - (int)(slide * 60f), 680, 260);
        renderer.FillRect(0f, DeskLayout.TopBar.Bottom, renderer.Width, renderer.Height, Color.Black * 0.45f);
        renderer.FillRect(slip.X + 6f, slip.Y + 8f, slip.Width, slip.Height, Color.Black * 0.5f);
        renderer.FillRect(slip, new Color(250, 206, 206));
        renderer.FillRect(slip.X, slip.Y, slip.Width, 8f, PaperColors.Confiscate);

        renderer.DrawFitted(TextLayout.CitationTitle, Text.Get("citation.title"), new Vector2(slip.Center.X, slip.Y + 38f), PaperColors.Confiscate);
        renderer.DrawWrapped(TextLayout.Citation, ShiftText.Citation(Text, entry), slip.Center.X, slip.Y + 72f, PaperColors.Ink);
        var expected = Text.Format("citation.expected", Text.Get($"stamp.{entry.Verdict.Decision}"));
        renderer.DrawFitted(TextLayout.CitationExpected, expected, new Vector2(slip.Center.X, slip.Y + 182f), StampColor(entry.Verdict.Decision));
        renderer.DrawFitted(TextLayout.CitationFooter, _services.Hint("citation.continue"), new Vector2(slip.Center.X, slip.Bottom - 28f), PaperColors.Label);
    }

    /// <summary>Messages, incidents and report questions share one big panel with different paint.</summary>
    private void DrawModal(Renderer renderer, float time)
    {
        var area = DeskLayout.Modal;
        var theme = renderer.Theme;
        var font = renderer.SmallFont;

        if (_shift.CurrentTransmission is { } message)
        {
            var green = new Color(140, 255, 170);
            renderer.FillRect(area, new Color(6, 26, 16));
            for (var line = area.Y; line < area.Bottom; line += 5)
            {
                renderer.FillRect(area.X, line, area.Width, 1f, Color.Black * 0.35f);
            }

            renderer.DrawRectOutline(area, green * 0.7f, 3);
            renderer.DrawFitted(TextLayout.ModalTitle, Text.Get("transmission.title"), new Vector2(area.Center.X, area.Y + 40f), green);

            // The fake waveform is decoration: position decides its height, time moves it.
            for (var i = 0; i < 60; i++)
            {
                var amplitude = 4f + 14f * MathF.Abs(MathF.Sin(i * 0.7f + (HasMotion ? time * 5f : 0f)) * MathF.Sin(i * 0.23f));
                renderer.FillRect(area.X + 150f + i * 10f, area.Y + 92f - amplitude, 5f, amplitude * 2f, green * 0.6f);
            }

            renderer.DrawWrapped(TextLayout.Message, $"\"{Text.Get(message.TextKey)}\"", area.Center.X, area.Y + 136f, green);
            var y = area.Bottom - 92f;
            foreach (var level in Enum.GetValues<ThreatLevel>())
            {
                renderer.DrawFitted(TextLayout.ThreatHelp, Text.Get($"threat.{level}.help"), new Vector2(area.Center.X, y + 10f), green * 0.75f);
                y += 26f;
            }
        }
        else if (_shift.CurrentIncident is { } incident)
        {
            var blink = !HasMotion || time % 1f < 0.5f;
            renderer.FillRect(area, theme.Panel);
            renderer.DrawRectOutline(area, blink ? theme.Bad : theme.Bad * 0.4f, 4);
            renderer.DrawFitted(TextLayout.ModalTitle, Text.Get("incident.title"), new Vector2(area.Center.X, area.Y + 46f), theme.Bad);
            renderer.DrawWrapped(TextLayout.IncidentText, Text.Get($"incident.{incident.Kind}"), area.Center.X, area.Y + 110f, theme.Text);
        }
        else if (_shift.CurrentQuestion is { } question)
        {
            renderer.FillRect(area, PaperColors.Paper);
            renderer.DrawFitted(TextLayout.ModalTitle, Text.Get("report.title"), new Vector2(area.Center.X, area.Y + 46f), PaperColors.Ink);
            renderer.FillRect(area.X + 40f, area.Y + 76f, area.Width - 80f, 2f, PaperColors.Ink);
            renderer.DrawText(font, Text.Format("report.progress", _shift.QuestionNumber, _shift.QuestionCount), new Vector2(area.Center.X, area.Y + 90f), PaperColors.Label, TextAlign.Center);
            var ask = Text.Format($"report.{question.Topic}", question.Ship);
            renderer.DrawWrapped(TextLayout.ReportQuestion, ask, area.Center.X, area.Y + 150f, PaperColors.Ink);
        }
    }

    /// <summary>The desk buttons. Their meaning depends on the phase, their keys never change.</summary>
    private void DrawButtons(Renderer renderer)
    {
        var buttons = DeskLayout.Buttons(_shift.Phase, _shift.Rules.HasScanner);
        for (var i = 0; i < buttons.Count; i++)
        {
            switch (_shift.Phase)
            {
                case ShiftPhase.Transmission:
                    DrawButton(renderer, buttons[i], i, Text.Get($"threat.{(ThreatLevel)i}"), string.Empty, renderer.Theme.Panel, true);
                    break;

                case ShiftPhase.Incident:
                    var choice = _shift.CurrentIncident!.Choices[i];
                    DrawButton(renderer, buttons[i], i, Text.Get($"incident.{_shift.CurrentIncident.Kind}.{i}"), ShiftText.Effects(Text, choice), renderer.Theme.Panel, _shift.CanChoose(i));
                    break;

                case ShiftPhase.Report:
                    var option = _shift.CurrentQuestion!.Options[i];
                    DrawButton(renderer, buttons[i], i, option.IsKey ? Text.Get(option.Text) : option.Text, string.Empty, renderer.Theme.Panel, true);
                    break;

                default:
                    var ready = _shift.Phase == ShiftPhase.Inspecting;
                    if (i == DeskLayout.ScanButton)
                    {
                        var canScan = ready && _shift.Scan == ScanState.NotScanned && _shift.Energy >= _shift.Rules.ScanCost;
                        DrawButton(renderer, buttons[i], i, Text.Get("desk.scan"), Text.Format("desk.energy", _shift.Energy, _shift.Rules.ScanCost), new Color(20, 96, 110), canScan);
                        DrawBattery(renderer, buttons[i]);
                    }
                    else
                    {
                        DrawButton(renderer, buttons[i], i, Text.Get($"decision.{(Decision)i}"), string.Empty, StampColor((Decision)i), ready);
                    }

                    break;
            }
        }
    }

    /// <summary>One button: key hint, label and an optional second line.</summary>
    private void DrawButton(Renderer renderer, Rectangle area, int index, string label, string detail, Color color, bool enabled)
    {
        var hovered = enabled && index == HoveredButton;
        var fill = hovered ? Color.Lerp(color, Color.White, 0.18f) : enabled ? color : Color.Lerp(color, Color.Black, 0.5f);
        var text = enabled ? Color.White : Color.White * 0.45f;
        renderer.FillRect(area, fill);
        renderer.FillRect(area.X, area.Bottom - 6f, area.Width, 6f, Color.Black * 0.3f);
        renderer.DrawRectOutline(area, hovered ? Color.White : renderer.Theme.Accent * (enabled ? 0.6f : 0.25f), 2);

        // Shows the gamepad letter only while a gamepad is there to press it.
        var key = _services.Input.IsGamePadConnected ? $"{index + 1} / {"AXBY"[index]}" : $"{index + 1}";
        if (!UsingTouch)
        {
            renderer.DrawText(renderer.SmallFont, key, new Vector2(area.X + 10f, area.Y + 6f), text * 0.8f);
        }

        var middle = detail.Length == 0 ? area.Center.Y + 4f : area.Y + 48f;
        renderer.DrawFitted(TextLayout.ButtonLabel(area.Width), label, new Vector2(area.Center.X, middle), text);
        if (detail.Length > 0)
        {
            renderer.DrawFitted(TextLayout.ButtonDetail(area.Width), detail, new Vector2(area.Center.X, area.Y + 82f), text * 0.9f);
        }
    }

    /// <summary>Energy bar along the top of the scanner button.</summary>
    private void DrawBattery(Renderer renderer, Rectangle button)
    {
        var bar = new Rectangle(button.X + 60, button.Y + 11, button.Width - 74, 9);
        renderer.FillRect(bar, Color.Black * 0.5f);
        renderer.FillRect(bar.X, bar.Y, bar.Width * _shift.Energy / (float)_shift.Rules.EnergyCapacity, bar.Height, new Color(110, 230, 240));
    }

    /// <summary>Feedback line that floats above the buttons.</summary>
    private void DrawNotice(Renderer renderer)
    {
        if (Notice.Length == 0 || _shift.Phase == ShiftPhase.Citation)
        {
            return;
        }

        var width = MathF.Min(TextLayout.Notice.Width + 24f, renderer.MeasureWidth(renderer.SmallFont, Notice, TextLayout.Notice.Scale) + 40f);
        var x = (renderer.Width - width) / 2f;
        renderer.FillRect(x, 560f, width, 36f, Color.Black * 0.85f);
        renderer.FillRect(x, 560f, 5f, 36f, NoticeIsGood ? renderer.Theme.Good : renderer.Theme.Bad);
        renderer.DrawFitted(TextLayout.Notice, Notice, new Vector2(renderer.Width / 2f, 578f), NoticeIsGood ? renderer.Theme.Good : renderer.Theme.Bad);
    }
}

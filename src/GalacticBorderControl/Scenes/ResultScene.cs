using Microsoft.Xna.Framework;
using GalacticBorderControl.Core;
using GalacticBorderControl.Rendering;
using GalacticBorderControl.UI;

namespace GalacticBorderControl.Scenes;

/// <summary>The form that closes a shift: outcome, grade and numbers.</summary>
public sealed class ResultScene : Scene
{
    private readonly ShiftSetup _setup;
    private readonly ShiftResult _result;
    private readonly bool _isRecord;
    private readonly Menu _menu;

    /// <summary>Creates the screen. The progress was already saved by <see cref="ShiftScene"/>.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="setup">The shift that was played.</param>
    /// <param name="result">How it went.</param>
    /// <param name="isRecord">True for a new free duty record.</param>
    public ResultScene(GameServices services, ShiftSetup setup, ShiftResult result, bool isRecord)
        : base(services)
    {
        _setup = setup;
        _result = result;
        _isRecord = isRecord;

        _menu = new Menu { Top = 590f, Width = TextLayout.ResultMenu.Width, RowHeight = 52f, TextScale = TextLayout.ResultMenu.Scale, OnBack = Continue }
            .Add(new ButtonItem(() => Text.Get(_setup.IsCareer ? "result.continue" : "result.again"), _setup.IsCareer ? Continue : PlayAgain))
            .Add(new ButtonItem(() => Text.Get("result.menu"), _setup.IsCareer ? () => Services.Scenes.Switch(new MainMenuScene(Services)) : Continue));
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        Services.Backdrop.Update(deltaSeconds);
        _menu.Update(Input, Services.Audio);
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        Services.Backdrop.Draw(renderer);
        var completed = _result.Outcome == ShiftOutcome.Completed;
        var ink = completed ? PaperColors.Approve : PaperColors.Confiscate;
        var paper = new Rectangle(300, 40, 680, 530);
        renderer.FillRect(paper, PaperColors.Paper);

        var center = paper.Center.X;
        renderer.DrawFitted(TextLayout.ResultTitle, Text.Get($"result.{_result.Outcome}"), new Vector2(center, 86f), ink);
        renderer.DrawWrapped(TextLayout.ResultText, Text.Get($"result.{_result.Outcome}.text"), center, 126f, PaperColors.Ink);

        var y = 214f;
        y = DrawRow(renderer, paper, y, "result.correct", $"{_result.Correct}");
        y = DrawRow(renderer, paper, y, "result.wrong", $"{_result.Wrong}");
        y = DrawRow(renderer, paper, y, "result.leaks", $"{_result.Leaks}");
        y = DrawRow(renderer, paper, y, "result.unattended", $"{_result.Unattended}");
        if (_setup.IsCareer)
        {
            y = DrawRow(renderer, paper, y, "meter.trust", $"{_setup.State.Trust} > {_result.State.Trust}");
            y = DrawRow(renderer, paper, y, "meter.contamination", $"{_setup.State.Contamination} > {_result.State.Contamination}");

            // A failed shift is not paid, no matter what the desk said a minute ago.
            y = DrawRow(renderer, paper, y, "result.credits", completed ? $"{_result.CreditsEarned:+0;-0;0}" : "0");
        }
        else
        {
            y = DrawRow(renderer, paper, y, "result.score", $"{_result.Score}");
            y = DrawRow(renderer, paper, y, "result.seed", $"{_setup.Seed}");
        }

        var footer = _isRecord ? "result.record" : $"grade.{_result.Grade}";
        renderer.DrawFitted(TextLayout.ResultFooter, Text.Get(footer), new Vector2(center, 532f), ink);
        _menu.Draw(renderer);
    }

    /// <summary>One line of the form. Returns the Y of the next one.</summary>
    private float DrawRow(Renderer renderer, Rectangle paper, float y, string labelKey, string value)
    {
        renderer.DrawText(renderer.SmallFont, Text.Get(labelKey), new Vector2(paper.X + 60f, y), PaperColors.Label, TextAlign.Left, TextLayout.ResultLabel.Scale);
        renderer.DrawText(renderer.SmallFont, value, new Vector2(paper.Right - 60f, y), PaperColors.Ink, TextAlign.Right, TextLayout.ResultLabel.Scale);
        renderer.FillRect(paper.X + 60f, y + 29f, paper.Width - 120f, 1f, PaperColors.Line);
        return y + 40f;
    }

    /// <summary>Back to the career (or its ending), or to the free duty options.</summary>
    private void Continue()
    {
        if (!_setup.IsCareer)
        {
            Services.Scenes.Switch(new FreeDutyScene(Services));
            return;
        }

        var justEnded = Services.Career.IsFinished && _result.Outcome == ShiftOutcome.Completed;
        Services.Scenes.Switch(justEnded ? new EndingScene(Services) : new CareerScene(Services));
    }

    /// <summary>Another shift with the same options.</summary>
    private void PlayAgain() => Services.Scenes.Switch(new ShiftScene(Services, ShiftSetup.ForFreeDuty(Services)));
}

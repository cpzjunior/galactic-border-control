using System;
using Microsoft.Xna.Framework;
using GalacticBorderControl.Core;
using GalacticBorderControl.Core.Career;
using GalacticBorderControl.Rendering;
using GalacticBorderControl.UI;

namespace GalacticBorderControl.Scenes;

/// <summary>Career hub: the state of the officer, the next shift, the equipment and a fresh start.</summary>
public sealed class CareerScene : Scene
{
    private readonly Menu _menu;
    private bool _confirmingReset;

    /// <summary>Builds the hub.</summary>
    /// <param name="services">Shared game services.</param>
    public CareerScene(GameServices services)
        : base(services)
    {
        _menu = new Menu { Top = 430f, Width = 640f, RowHeight = 54f, OnBack = GoBack }
            .Add(new ButtonItem(NextLabel, PlayNext))
            .Add(new ButtonItem(() => Text.Get("career.equipment"), () => Services.Scenes.Switch(new UpgradeScene(Services)), enabled: () => CanShop))
            .Add(new ButtonItem(() => Text.Get(_confirmingReset ? "career.resetConfirm" : "career.reset"), Reset, enabled: () => Career.HasStarted))
            .Add(new ButtonItem(() => Text.Get("options.back"), GoBack));
    }

    private CareerProgress Career => Services.Career;

    /// <summary>The shop makes no sense before the first shift or after the last one.</summary>
    private bool CanShop => Career.HasStarted && !Career.IsFinished && Career.NextShift > 1;

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        Services.Backdrop.Update(deltaSeconds);
        _menu.Update(Input, Services.Audio);

        // Moving away from the row cancels the reset.
        if (_menu.SelectedIndex != 2)
        {
            _confirmingReset = false;
        }
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        Services.Backdrop.Draw(renderer);
        ScreenDrawing.DrawTitle(renderer, Text.Get("career.title"), 34f);

        if (Career.HasStarted)
        {
            DrawProgress(renderer);
        }
        else
        {
            renderer.DrawWrapped(renderer.UiFont, Text.Get("career.intro"), 640f, 160f, 960f, renderer.Theme.Text, 0.8f);
        }

        _menu.Draw(renderer);
        ScreenDrawing.DrawFooter(renderer, Text.Get("menu.hint"));
    }

    /// <summary>Ten boxes, one per shift, and the meters.</summary>
    private void DrawProgress(Renderer renderer)
    {
        var theme = renderer.Theme;
        const float size = 84f;
        const float gap = 14f;
        var left = 640f - (ShiftCatalog.Count * (size + gap) - gap) / 2f;

        for (var number = 1; number <= ShiftCatalog.Count; number++)
        {
            var x = left + (number - 1) * (size + gap);
            var box = new Rectangle((int)x, 150, (int)size, (int)size);
            var done = number < Career.NextShift;
            var current = number == Career.NextShift;
            renderer.FillRect(box, theme.Panel * 0.95f);
            renderer.DrawRectOutline(box, current ? theme.Accent : theme.TextDim * 0.5f, current ? 4 : 2);
            renderer.DrawTextCentered(renderer.UiFont, $"{number}", new Vector2(box.Center.X, box.Y + 32f), done || current ? theme.Text : theme.TextDim * 0.6f);

            if (done && number <= Career.Grades.Count)
            {
                // One to four pips: the grade without a word that would not fit in the box.
                var pips = 4 - (int)Career.Grades[number - 1];
                for (var i = 0; i < pips; i++)
                {
                    renderer.FillCircle(new Vector2(box.Center.X + (i - (pips - 1) / 2f) * 15f, box.Bottom - 18f), 5f, theme.Good);
                }
            }
        }

        var panel = new Rectangle(240, 254, 800, 152);
        renderer.FillRect(panel, theme.Panel * 0.95f);
        if (Career.IsFinished)
        {
            renderer.DrawFitted(renderer.UiFont, Text.Get($"ending.{Career.Ending}.title"), new Vector2(640f, 294f), panel.Width - 40f, theme.Accent);
        }
        else
        {
            renderer.DrawFitted(renderer.SmallFont, Text.Get($"chapter.{ShiftCatalog.ChapterOf(Career.NextShift)}"), new Vector2(640f, 274f), panel.Width - 40f, theme.TextDim, 1.1f);
            renderer.DrawFitted(renderer.UiFont, Text.Get($"shift.{Career.NextShift}.title"), new Vector2(640f, 308f), panel.Width - 40f, theme.Accent);
        }

        var state = Career.State;
        renderer.DrawFitted(
            renderer.SmallFont,
            $"{Text.Format("meter.credits", state.Credits)}    {Text.Get("meter.trust")} {state.Trust}    {Text.Get("meter.contamination")} {state.Contamination}",
            new Vector2(640f, 366f), panel.Width - 40f, theme.Text, 1.2f);
    }

    /// <summary>Label of the first row.</summary>
    private string NextLabel()
    {
        if (!Career.HasStarted)
        {
            return Text.Get("career.start");
        }

        return Career.IsFinished ? Text.Get("career.ending") : Text.Format("career.continue", Career.NextShift);
    }

    /// <summary>Starts the career if needed and opens the next memo (or the ending).</summary>
    private void PlayNext()
    {
        if (!Career.HasStarted)
        {
            Career.Start(GameServices.NewSeed());
            Services.SaveCareer();
        }

        Services.Scenes.Switch(Career.IsFinished ? new EndingScene(Services) : new BriefingScene(Services));
    }

    /// <summary>First press asks, second press erases.</summary>
    private void Reset()
    {
        if (!_confirmingReset)
        {
            _confirmingReset = true;
            return;
        }

        _confirmingReset = false;
        Career.Reset();
        Services.SaveCareer();
        _menu.Select(0);
    }

    private void GoBack() => Services.Scenes.Switch(new MainMenuScene(Services));
}

using System;
using System.Linq;
using Microsoft.Xna.Framework;
using GalacticBorderControl.Core;
using GalacticBorderControl.Rendering;
using GalacticBorderControl.Settings;
using GalacticBorderControl.UI;

namespace GalacticBorderControl.Scenes;

/// <summary>Options of a single customizable shift, with a record per protocol level.</summary>
public sealed class FreeDutyScene : Scene
{
    private readonly Menu _menu;
    private readonly MenuItem _levelItem;
    private readonly TextInputItem _seedItem;
    private float _time;

    /// <summary>Builds the menu from the last choices.</summary>
    /// <param name="services">Shared game services.</param>
    public FreeDutyScene(GameServices services)
        : base(services)
    {
        var duty = services.Settings.FreeDuty;
        _levelItem = new ChoiceItem<int>(
            () => Text.Get("free.level"), Enumerable.Range(1, Protocol.MaxLevel).ToArray(), () => duty.Level, value => duty.Level = value, value => $"{value}");
        _seedItem = new TextInputItem(() => Text.Get("free.seed"), duty.Seed, DutySettings.MaxSeedDigits, char.IsAsciiDigit);

        _menu = new Menu { Top = 170f, Width = TextLayout.FreeDutyMenu.Width, RowHeight = 54f, OnBack = GoBack }
            .Add(new ButtonItem(() => Text.Get("free.start"), StartShift))
            .Add(_levelItem)
            .Add(new ChoiceItem<int>(() => Text.Get("free.ships"), DutySettings.ShipOptions, () => duty.Ships, value => duty.Ships = value, value => $"{value}"))
            .Add(new ChoiceItem<DutyClock>(() => Text.Get("free.clock"), Enum.GetValues<DutyClock>(), () => duty.Clock, value => duty.Clock = value, value => Text.Get($"dutyClock.{value}")))
            .Add(_seedItem)
            .Add(new ButtonItem(() => Text.Get("options.back"), GoBack));
    }

    /// <inheritdoc />
    public override void Exit() => Save();

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        _time += deltaSeconds;
        _seedItem.ShowCursor = _menu.Selected == _seedItem && _time % 1f < 0.5f;
        Services.Backdrop.Update(deltaSeconds);
        _menu.Update(Input, Services.Audio);
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        Services.Backdrop.Draw(renderer);
        ScreenDrawing.DrawTitle(renderer, Text.Get("menu.freeDuty"), 50f);
        _menu.Draw(renderer);

        var level = Services.Settings.FreeDuty.Level;
        var best = Services.Records.BestOf(level);
        ScreenDrawing.DrawShadowedText(
            renderer, renderer.UiFont,
            best > 0 ? Text.Format("free.best", level, best) : Text.Format("free.noBest", level),
            new Vector2(640f, 520f), renderer.Theme.Accent, 0.85f);

        ScreenDrawing.DrawHelp(renderer, Help(level), 576f);
        ScreenDrawing.DrawFooter(renderer, Text.Get("menu.hint"));
    }

    /// <summary>Explains the highlighted row; for the level, names the rule it adds.</summary>
    private string Help(int level)
    {
        if (_menu.Selected == _levelItem)
        {
            return Text.Format("free.level.help", Text.Get($"shift.{level}.title"));
        }

        return Text.Get(_menu.Selected == _seedItem ? "free.seed.help" : "free.help");
    }

    private void StartShift()
    {
        Save();
        Services.Scenes.Switch(new ShiftScene(Services, ShiftSetup.ForFreeDuty(Services)));
    }

    /// <summary>Keeps the choices for the next time.</summary>
    private void Save()
    {
        Services.Settings.FreeDuty.Seed = _seedItem.Text;
        Services.SaveSettings();
    }

    private void GoBack() => Services.Scenes.Switch(new MainMenuScene(Services));
}

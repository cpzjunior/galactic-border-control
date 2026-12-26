using System.Linq;
using Microsoft.Xna.Framework;
using GalacticBorderControl.Audio;
using GalacticBorderControl.Core.Career;
using GalacticBorderControl.Rendering;
using GalacticBorderControl.UI;

namespace GalacticBorderControl.Scenes;

/// <summary>The equipment shop between shifts.</summary>
public sealed class UpgradeScene : Scene
{
    private readonly Menu _menu;

    /// <summary>One row per upgrade.</summary>
    /// <param name="services">Shared game services.</param>
    public UpgradeScene(GameServices services)
        : base(services)
    {
        _menu = new Menu { Top = 190f, Width = TextLayout.UpgradeMenu.Width, RowHeight = 54f, TextScale = TextLayout.UpgradeMenu.Scale, OnBack = GoBack };
        foreach (var upgrade in UpgradeCatalog.All)
        {
            _menu.Add(new ButtonItem(
                () => Label(upgrade),
                () => Buy(upgrade),
                () => Status(upgrade),
                () => services.Career.NextPrice(upgrade) is { } price && price <= services.Career.Credits));
        }

        _menu.Add(new ButtonItem(() => Text.Get("options.back"), GoBack));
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
        ScreenDrawing.DrawTitle(renderer, Text.Get("career.equipment"), 34f);
        ScreenDrawing.DrawShadowedText(renderer, renderer.UiFont, Text.Format("meter.credits", Services.Career.Credits), new Vector2(640f, 124f), renderer.Theme.Accent, 1f);
        _menu.Draw(renderer);

        var selected = UpgradeCatalog.All.ElementAtOrDefault(_menu.SelectedIndex);
        if (selected is not null)
        {
            ScreenDrawing.DrawHelp(renderer, Text.Get($"upgrade.{selected.Kind}.help"), 592f);
        }

        ScreenDrawing.DrawFooter(renderer, Services.Hint("menu.hint"));
    }

    /// <summary>Name and, for upgrades with levels, the owned level.</summary>
    private string Label(Upgrade upgrade)
    {
        var name = Text.Get($"upgrade.{upgrade.Kind}");
        return upgrade.MaxLevel > 1 ? $"{name}  {Services.Career.LevelOf(upgrade.Kind)}/{upgrade.MaxLevel}" : name;
    }

    /// <summary>Price, "owned" or when it goes on sale.</summary>
    private string Status(Upgrade upgrade)
    {
        if (Services.Career.LevelOf(upgrade.Kind) >= upgrade.MaxLevel)
        {
            return Text.Get("upgrade.owned");
        }

        return Services.Career.NextPrice(upgrade) is { } price
            ? Text.Format("meter.credits", price)
            : Text.Format("upgrade.locked", upgrade.AvailableFrom);
    }

    /// <summary>Buys and saves.</summary>
    private void Buy(Upgrade upgrade)
    {
        if (Services.Career.Buy(upgrade))
        {
            Services.SaveCareer();
            Services.Audio.Play(SoundCue.Purchase);
        }
    }

    private void GoBack() => Services.Scenes.Switch(new CareerScene(Services));
}

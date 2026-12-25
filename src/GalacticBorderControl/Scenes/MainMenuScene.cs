using Microsoft.Xna.Framework;
using GalacticBorderControl.Rendering;
using GalacticBorderControl.UI;

namespace GalacticBorderControl.Scenes;

/// <summary>Title screen: career, free duty, options and quit.</summary>
public sealed class MainMenuScene : Scene
{
    private readonly Menu _menu;

    /// <summary>Builds the menu.</summary>
    /// <param name="services">Shared game services.</param>
    public MainMenuScene(GameServices services)
        : base(services)
    {
        _menu = new Menu { Top = 380f }
            .Add(new ButtonItem(() => Text.Get("menu.career"), () => Services.Scenes.Switch(new CareerScene(Services))))
            .Add(new ButtonItem(() => Text.Get("menu.freeDuty"), () => Services.Scenes.Switch(new FreeDutyScene(Services))))
            .Add(new ButtonItem(() => Text.Get("menu.options"), () => Services.Scenes.Switch(new OptionsScene(Services, this))))
            .Add(new ButtonItem(() => Text.Get("menu.quit"), Services.Quit));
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
        ScreenDrawing.DrawShadowedText(renderer, renderer.TitleFont, GameInfo.Title, new Vector2(640f, 110f), renderer.Theme.Text, 0.95f);
        ScreenDrawing.DrawShadowedText(renderer, renderer.UiFont, Text.Get("menu.subtitle"), new Vector2(640f, 196f), renderer.Theme.Accent, 1f);
        renderer.DrawWrapped(renderer.SmallFont, Text.Get("menu.motto"), 640f, 256f, 760f, renderer.Theme.TextDim, 1.1f);

        _menu.Draw(renderer);
        ScreenDrawing.DrawFooter(renderer, Text.Get("menu.hint"));
        renderer.DrawText(renderer.SmallFont, GameInfo.Version, new Vector2(1264f, 692f), renderer.Theme.TextDim, TextAlign.Right);
    }
}

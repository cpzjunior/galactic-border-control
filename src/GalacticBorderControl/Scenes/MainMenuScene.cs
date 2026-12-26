using Microsoft.Xna.Framework;
using GalacticBorderControl.Rendering;
using GalacticBorderControl.UI;

namespace GalacticBorderControl.Scenes;

/// <summary>Title screen: career, free duty, options and quit.</summary>
public sealed class MainMenuScene : Scene
{
    private readonly Menu _menu;
    private readonly Menu _quitMenu;
    private bool _askingToQuit;

    /// <summary>Builds the menu.</summary>
    /// <param name="services">Shared game services.</param>
    public MainMenuScene(GameServices services)
        : base(services)
    {
        // The "back" of a phone asks to quit too; elsewhere it does nothing here.
        _menu = new Menu { Top = 380f, OnBack = services.Platform.AsksBeforeQuitting ? Quit : null }
            .Add(new ButtonItem(() => Text.Get("menu.career"), () => Services.Scenes.Switch(new CareerScene(Services))))
            .Add(new ButtonItem(() => Text.Get("menu.freeDuty"), () => Services.Scenes.Switch(new FreeDutyScene(Services))))
            .Add(new ButtonItem(() => Text.Get("menu.options"), () => Services.Scenes.Switch(new OptionsScene(Services, this))));

        if (services.Platform.CanQuit)
        {
            _menu.Add(new ButtonItem(() => Text.Get("menu.quit"), Quit));
        }

        // "Cancel" comes first, so it is the one selected.
        _quitMenu = new Menu { Top = 350f, Width = 520f, OnBack = CancelQuit }
            .Add(new ButtonItem(() => Text.Get("quit.no"), CancelQuit))
            .Add(new ButtonItem(() => Text.Get("quit.yes"), Services.Quit));
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        Services.Backdrop.Update(deltaSeconds);
        (_askingToQuit ? _quitMenu : _menu).Update(Input, Services.Audio);
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        Services.Backdrop.Draw(renderer);
        ScreenDrawing.DrawShadowedText(renderer, renderer.TitleFont, GameInfo.Title, new Vector2(640f, 110f), renderer.Theme.Text, 0.95f);
        ScreenDrawing.DrawShadowedText(renderer, renderer.UiFont, Text.Get("menu.subtitle"), new Vector2(640f, 196f), renderer.Theme.Accent, 1f);
        renderer.DrawWrapped(TextLayout.Motto, Text.Get("menu.motto"), 640f, 256f, renderer.Theme.TextDim);

        _menu.Draw(renderer);
        ScreenDrawing.DrawFooter(renderer, Services.Hint("menu.hint"));
        renderer.DrawText(renderer.SmallFont, GameInfo.Version, new Vector2(1264f, 692f), renderer.Theme.TextDim, TextAlign.Right);

        if (_askingToQuit)
        {
            ScreenDrawing.Dim(renderer, 0.7f);
            renderer.FillRect(300f, 260f, 680f, 230f, renderer.Theme.Panel);
            renderer.DrawText(renderer.UiFont, Text.Get("quit.confirm"), new Vector2(640f, 285f), renderer.Theme.Accent, TextAlign.Center);
            _quitMenu.Draw(renderer);
        }
    }

    /// <summary>Closes the game, after a question on systems that need it.</summary>
    private void Quit()
    {
        if (!Services.Platform.AsksBeforeQuitting)
        {
            Services.Quit();
            return;
        }

        _quitMenu.Select(0);
        _askingToQuit = true;
    }

    /// <summary>Closes the question and goes back to the menu.</summary>
    private void CancelQuit() => _askingToQuit = false;
}

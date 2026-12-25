using Microsoft.Xna.Framework;
using GalacticBorderControl.Rendering;
using GalacticBorderControl.UI;

namespace GalacticBorderControl.Scenes;

/// <summary>The epilogue of the career, chosen by the final trust and contamination.</summary>
public sealed class EndingScene : Scene
{
    private readonly Menu _menu;

    /// <summary>Prepares the epilogue.</summary>
    /// <param name="services">Shared game services.</param>
    public EndingScene(GameServices services)
        : base(services)
    {
        _menu = new Menu { Top = 610f, OnBack = Leave }
            .Add(new ButtonItem(() => Text.Get("options.back"), Leave));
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
        var career = Services.Career;
        var paper = new Rectangle(190, 70, 900, 510);
        renderer.FillRect(paper, PaperColors.Paper);
        renderer.DrawFitted(renderer.TitleFont, Text.Get($"ending.{career.Ending}.title"), new Vector2(640f, 132f), paper.Width - 80f, PaperColors.Ink, 0.7f);
        renderer.FillRect(paper.X + 40f, 176f, paper.Width - 80f, 2f, PaperColors.Ink);
        renderer.DrawWrapped(renderer.UiFont, Text.Get($"ending.{career.Ending}.text"), 640f, 200f, paper.Width - 90f, PaperColors.Ink, 0.85f);
        renderer.DrawFitted(
            renderer.SmallFont,
            $"{Text.Get("meter.trust")} {career.Trust}    {Text.Get("meter.contamination")} {career.Contamination}",
            new Vector2(640f, 548f), paper.Width - 60f, PaperColors.Label, 1.2f);
        _menu.Draw(renderer);
    }

    private void Leave() => Services.Scenes.Switch(new CareerScene(Services));
}

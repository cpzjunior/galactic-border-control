using Microsoft.Xna.Framework;
using GalacticBorderControl.Core;
using GalacticBorderControl.Core.Career;
using GalacticBorderControl.Rendering;
using GalacticBorderControl.UI;

namespace GalacticBorderControl.Scenes;

/// <summary>The memo before a career shift: a bit of story and the one new rule of the day.</summary>
public sealed class BriefingScene : Scene
{
    private readonly ShiftSetup _setup;
    private readonly Menu _menu;

    /// <summary>Prepares the memo of the next shift.</summary>
    /// <param name="services">Shared game services.</param>
    public BriefingScene(GameServices services)
        : base(services)
    {
        _setup = ShiftSetup.ForCareer(services);
        _menu = new Menu { Top = 590f, Width = 560f, RowHeight = 52f, TextScale = 0.9f, OnBack = GoBack }
            .Add(new ButtonItem(() => Text.Get("briefing.start"), () => Services.Scenes.Switch(new ShiftScene(Services, _setup))))
            .Add(new ButtonItem(() => Text.Get("options.back"), GoBack));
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
        var number = _setup.CareerShift;
        var paper = new Rectangle(190, 36, 900, 536);
        renderer.FillRect(paper, PaperColors.Paper);

        var heading = $"{Text.Get($"chapter.{ShiftCatalog.ChapterOf(number)}")}  ·  {Text.Format("desk.shift", number)}";
        renderer.DrawFitted(renderer.SmallFont, heading, new Vector2(640f, 66f), paper.Width - 60f, PaperColors.Label, 1.1f);
        renderer.DrawFitted(renderer.TitleFont, Text.Get($"shift.{number}.title"), new Vector2(640f, 112f), paper.Width - 80f, PaperColors.Ink, 0.62f);
        renderer.FillRect(paper.X + 40f, 148f, paper.Width - 80f, 2f, PaperColors.Ink);
        renderer.DrawWrapped(renderer.SmallFont, Text.Get($"shift.{number}.memo"), 640f, 164f, paper.Width - 90f, PaperColors.Ink, 1.2f);

        var box = new Rectangle(paper.X + 40, 368, paper.Width - 80, 184);
        renderer.FillRect(box, new Color(222, 210, 178));
        renderer.DrawRectOutline(box, PaperColors.Confiscate, 2);
        var newest = (ProtocolRule)(number - 1);
        renderer.DrawFitted(renderer.UiFont, Text.Get("briefing.newRule"), new Vector2(640f, box.Y + 26f), box.Width - 40f, PaperColors.Confiscate, 0.9f);

        // The port and the item of the day stay a surprise until the desk opens.
        renderer.DrawWrapped(renderer.SmallFont, Text.Get($"briefing.{newest}"), 640f, box.Y + 56f, box.Width - 40f, PaperColors.Ink, 1.2f);
        _menu.Draw(renderer);
    }

    private void GoBack() => Services.Scenes.Switch(new CareerScene(Services));
}

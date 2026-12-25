using System;
using Microsoft.Xna.Framework;
using GalacticBorderControl.Core;

namespace GalacticBorderControl.Rendering;

/// <summary>
/// Draws every item with rectangles, ellipses and lines. Each drawing fits in a box of about
/// 120 x 100 units centered on the given point, so any item can lie in any crate.
/// </summary>
public static class ItemArt
{
    /// <summary>Draws an item.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="kind">Which item.</param>
    /// <param name="center">Center of the drawing.</param>
    /// <param name="time">Running time, for things that glow or float.</param>
    /// <param name="scale">Size multiplier.</param>
    public static void Draw(Renderer renderer, ItemKind kind, Vector2 center, float time, float scale = 1f)
    {
        var pen = new Pen(renderer, center, scale);
        switch (kind)
        {
            case ItemKind.NebulaTea: NebulaTea(pen, time); break;
            case ItemKind.MoonCheese: MoonCheese(pen); break;
            case ItemKind.SingingMoss: SingingMoss(pen, time); break;
            case ItemKind.EightSocks: EightSocks(pen); break;
            case ItemKind.MeteorSoap: MeteorSoap(pen); break;
            case ItemKind.CosmicPickles: CosmicPickles(pen); break;
            case ItemKind.PocketBlackHole: PocketBlackHole(pen, time); break;
            case ItemKind.AntigravityBoots: AntigravityBoots(pen, time); break;
            case ItemKind.PlasmaToothbrush: PlasmaToothbrush(pen, time); break;
            case ItemKind.TelepathicToaster: TelepathicToaster(pen, time); break;
            case ItemKind.WeatherRemote: WeatherRemote(pen, time); break;
            case ItemKind.CloningLunchbox: CloningLunchbox(pen, time); break;
            case ItemKind.RubberDuck: RubberDuck(pen); break;
            case ItemKind.GardenGnome: GardenGnome(pen); break;
            case ItemKind.WoolScarf: WoolScarf(pen); break;
            case ItemKind.PottedFern: PottedFern(pen); break;
            case ItemKind.Accordion: Accordion(pen); break;
            case ItemKind.CannedBeans: CannedBeans(pen); break;
            case ItemKind.ActionMovies: ActionMovies(pen); break;
            case ItemKind.WarEncyclopedia: WarEncyclopedia(pen); break;
            case ItemKind.ToySoldiers: ToySoldiers(pen); break;
            case ItemKind.CommentSection: CommentSection(pen); break;
            case ItemKind.BoxingGloves: BoxingGloves(pen); break;
            case ItemKind.BoardGame: BoardGame(pen); break;
        }
    }

    /// <summary>Drawing calls relative to the center of the item, already scaled.</summary>
    private readonly record struct Pen(Renderer Renderer, Vector2 Center, float Scale)
    {
        private Vector2 At(float x, float y) => Center + new Vector2(x, y) * Scale;

        /// <summary>A rectangle centered at (x, y).</summary>
        public void Box(float x, float y, float width, float height, Color color, float rotation = 0f) =>
            Renderer.FillRotatedRect(At(x, y), width * Scale, height * Scale, color, rotation);

        /// <summary>An ellipse centered at (x, y).</summary>
        public void Oval(float x, float y, float radiusX, float radiusY, Color color, float rotation = 0f) =>
            Renderer.FillEllipse(At(x, y), radiusX * Scale, radiusY * Scale, color, rotation);

        /// <summary>The upper half of an ellipse standing on (x, y).</summary>
        public void Dome(float x, float y, float radiusX, float height, Color color) =>
            Renderer.FillDome(At(x, y), radiusX * Scale, height * Scale, color);

        /// <summary>A line.</summary>
        public void Line(float x1, float y1, float x2, float y2, Color color, float thickness = 3f) =>
            Renderer.DrawLine(At(x1, y1), At(x2, y2), color, thickness * Scale);
    }

    private static Color Rgb(int r, int g, int b) => new(r, g, b);

    /// <summary>0 to 1 and back, for glows.</summary>
    private static float Pulse(float time, float speed = 3f) => 0.5f + 0.5f * MathF.Sin(time * speed);

    private static void NebulaTea(Pen pen, float time)
    {
        pen.Oval(34, 8, 16, 16, Rgb(150, 110, 200));
        pen.Oval(34, 8, 9, 9, Rgb(70, 50, 70));
        pen.Box(0, 10, 62, 50, Rgb(170, 128, 220));
        pen.Oval(0, 34, 31, 9, Rgb(170, 128, 220));
        pen.Oval(0, -15, 31, 9, Rgb(120, 80, 180));
        pen.Oval(0, -15, 25, 6, Rgb(240, 150, 210));
        for (var i = 0; i < 3; i++)
        {
            var sway = MathF.Sin(time * 2f + i) * 4f;
            pen.Oval(-14 + i * 14 + sway, -32 - i % 2 * 8, 4, 8, Rgb(250, 200, 240) * 0.6f);
        }
    }

    private static void MoonCheese(Pen pen)
    {
        pen.Oval(0, 0, 42, 42, Rgb(224, 214, 160));
        pen.Oval(-14, -14, 10, 9, Rgb(190, 178, 120));
        pen.Oval(14, 4, 13, 11, Rgb(190, 178, 120));
        pen.Oval(-10, 20, 7, 6, Rgb(190, 178, 120));
        pen.Oval(14, -22, 5, 5, Rgb(190, 178, 120));
    }

    private static void SingingMoss(Pen pen, float time)
    {
        pen.Oval(0, 26, 48, 14, Rgb(110, 96, 84));
        for (var i = 0; i < 7; i++)
        {
            pen.Oval(-36 + i * 12, 14 - i % 3 * 7, 13, 14, i % 2 == 0 ? Rgb(84, 170, 110) : Rgb(60, 140, 96));
        }

        // Music notes float up: a dot and a stem each.
        for (var i = 0; i < 2; i++)
        {
            var rise = (time * 14f + i * 18f) % 36f;
            pen.Oval(-14 + i * 26, -10 - rise, 5, 4, Color.White * (1f - rise / 36f));
            pen.Box(-10 + i * 26, -18 - rise, 2, 16, Color.White * (1f - rise / 36f));
        }
    }

    private static void EightSocks(Pen pen)
    {
        var colors = new[] { Rgb(230, 90, 100), Rgb(240, 190, 80), Rgb(90, 180, 200), Rgb(150, 110, 210) };
        for (var i = 0; i < 8; i++)
        {
            var x = -42 + i % 4 * 26;
            var y = i < 4 ? -22 : 18;
            var color = colors[(i + i / 4) % 4];
            pen.Box(x, y, 12, 26, color);
            pen.Oval(x + 6, y + 14, 12, 7, color);
            pen.Box(x, y - 11, 14, 5, Color.White);
        }
    }

    private static void MeteorSoap(Pen pen)
    {
        pen.Box(0, 10, 78, 36, Rgb(120, 200, 190));
        pen.Oval(-39, 10, 10, 18, Rgb(120, 200, 190));
        pen.Oval(39, 10, 10, 18, Rgb(120, 200, 190));
        pen.Oval(-10, 8, 10, 7, Rgb(80, 150, 146));
        pen.Oval(18, 14, 7, 5, Rgb(80, 150, 146));
        pen.Oval(-26, -20, 11, 11, Color.White * 0.55f);
        pen.Oval(0, -28, 15, 15, Color.White * 0.45f);
        pen.Oval(26, -18, 8, 8, Color.White * 0.6f);
    }

    private static void CosmicPickles(Pen pen)
    {
        pen.Box(0, 8, 60, 66, Rgb(180, 220, 210) * 0.7f);
        pen.Box(0, -32, 64, 14, Rgb(200, 90, 70));
        pen.Oval(-14, 8, 9, 24, Rgb(100, 150, 60));
        pen.Oval(6, 12, 9, 22, Rgb(120, 170, 70), 0.2f);
        pen.Oval(20, 6, 7, 20, Rgb(90, 140, 60), -0.15f);
        pen.Oval(6, 4, 4, 4, Color.White);
        pen.Oval(6, 4, 2, 2, Color.Black);
    }

    private static void PocketBlackHole(Pen pen, float time)
    {
        pen.Oval(0, 0, 50, 16, Rgb(255, 170, 70) * (0.6f + 0.4f * Pulse(time)), 0.3f);
        pen.Oval(0, 0, 40, 11, Rgb(255, 230, 170), 0.3f);
        pen.Oval(0, 0, 26, 26, Rgb(80, 40, 130));
        pen.Oval(0, 0, 22, 22, Color.Black);
        for (var i = 0; i < 3; i++)
        {
            var angle = time * 2f + i * 2.1f;
            pen.Oval(MathF.Cos(angle) * 40, MathF.Sin(angle) * 34, 3, 3, Color.White);
        }
    }

    private static void AntigravityBoots(Pen pen, float time)
    {
        var lift = -4f + MathF.Sin(time * 2.5f) * 5f;
        foreach (var x in new[] { -26f, 22f })
        {
            pen.Box(x, lift - 8, 22, 40, Rgb(90, 100, 130));
            pen.Box(x + 9, lift + 16, 40, 16, Rgb(110, 122, 156));
            pen.Box(x, lift - 22, 26, 7, Rgb(200, 210, 230));
            pen.Oval(x + 9, 36, 18, 5, Rgb(90, 230, 255) * (0.4f + 0.5f * Pulse(time, 6f)));
        }
    }

    private static void PlasmaToothbrush(Pen pen, float time)
    {
        pen.Box(-14, 14, 72, 12, Rgb(220, 226, 240), -0.45f);
        pen.Box(-28, 21, 20, 14, Rgb(90, 110, 160), -0.45f);
        pen.Box(33, -10, 34, 8, Rgb(220, 226, 240), -0.45f);
        var glow = Rgb(255, 80, 220) * (0.55f + 0.45f * Pulse(time, 9f));
        pen.Box(28, -24, 32, 20, glow, -0.45f);
        pen.Box(28, -24, 26, 10, Color.White * 0.8f, -0.45f);
    }

    private static void TelepathicToaster(Pen pen, float time)
    {
        pen.Box(-14, -22, 20, 26, Rgb(214, 160, 90));
        pen.Box(14, -22, 20, 26, Rgb(214, 160, 90));
        pen.Box(0, 10, 78, 50, Rgb(170, 180, 200));
        pen.Dome(0, -14, 39, 6, Rgb(170, 180, 200));
        pen.Oval(0, 8, 16, 11, Color.White);
        pen.Oval(MathF.Sin(time) * 6, 8, 7, 7, Rgb(120, 40, 170));
        for (var i = 1; i <= 2; i++)
        {
            pen.Oval(44 + i * 5, -26 - i * 7, 3 + i, 3 + i, Rgb(210, 150, 255) * Pulse(time + i, 4f));
        }
    }

    private static void WeatherRemote(Pen pen, float time)
    {
        pen.Box(-14, 6, 34, 74, Rgb(50, 56, 78));
        pen.Oval(-14, -18, 9, 9, Rgb(255, 80, 80));
        for (var i = 0; i < 6; i++)
        {
            pen.Oval(-22 + i % 2 * 16, 2 + i / 2 * 13, 5, 5, Rgb(120, 220, 230));
        }

        var cloud = Rgb(210, 220, 235);
        pen.Oval(26, -20, 14, 10, cloud);
        pen.Oval(40, -18, 11, 8, cloud);
        pen.Oval(32, -28, 11, 9, cloud);
        if (Pulse(time, 5f) > 0.4f)
        {
            pen.Line(34, -8, 26, 6, Rgb(255, 230, 90), 4);
            pen.Line(26, 6, 38, 6, Rgb(255, 230, 90), 4);
            pen.Line(38, 6, 28, 24, Rgb(255, 230, 90), 4);
        }
    }

    private static void CloningLunchbox(Pen pen, float time)
    {
        // Two ghost copies slide out of the original.
        var offset = 8f + 6f * Pulse(time, 2f);
        for (var i = 2; i >= 0; i--)
        {
            var x = i * offset - offset;
            var y = -i * offset * 0.5f + 8;
            var alpha = i == 0 ? 1f : 0.45f / i;
            pen.Box(x, y - 24, 26, 5, Rgb(230, 240, 250) * alpha);
            pen.Box(x, y, 66, 42, Rgb(80, 200, 150) * alpha);
            pen.Box(x, y - 4, 66, 4, Rgb(40, 130, 100) * alpha);
            pen.Box(x, y - 2, 10, 10, Rgb(255, 220, 100) * alpha);
        }
    }

    private static void RubberDuck(Pen pen)
    {
        pen.Oval(-4, 16, 40, 22, Rgb(255, 212, 60));
        pen.Oval(-36, 4, 12, 9, Rgb(255, 212, 60), 0.6f);
        pen.Oval(20, -14, 20, 20, Rgb(255, 212, 60));
        pen.Oval(42, -10, 11, 6, Rgb(255, 140, 50));
        pen.Oval(26, -20, 4, 5, Color.Black);
        pen.Oval(-8, 14, 18, 10, Rgb(238, 186, 40), -0.2f);
    }

    private static void GardenGnome(Pen pen)
    {
        pen.Box(0, 26, 44, 30, Rgb(60, 100, 180));
        pen.Oval(-12, 42, 12, 6, Rgb(80, 56, 40));
        pen.Oval(12, 42, 12, 6, Rgb(80, 56, 40));
        pen.Oval(0, 0, 17, 15, Rgb(240, 200, 170));
        pen.Oval(0, 14, 18, 17, Rgb(240, 240, 240));
        pen.Dome(0, -6, 20, 40, Rgb(200, 40, 50));
        pen.Oval(-6, -1, 2, 3, Color.Black);
        pen.Oval(6, -1, 2, 3, Color.Black);
        pen.Oval(0, 4, 5, 4, Rgb(230, 150, 130));
    }

    private static void WoolScarf(Pen pen)
    {
        pen.Oval(0, -8, 40, 20, Rgb(190, 60, 70));
        pen.Oval(0, -12, 26, 10, Rgb(120, 30, 40));
        pen.Box(22, 20, 22, 48, Rgb(190, 60, 70), -0.15f);
        for (var i = 0; i < 3; i++)
        {
            pen.Box(20 + i * 2.3f, 6 + i * 14, 22, 6, Rgb(245, 225, 200), -0.15f);
        }

        pen.Box(-26, -4, 6, 20, Rgb(245, 225, 200), 0.5f);
    }

    private static void PottedFern(Pen pen)
    {
        for (var i = 0; i < 7; i++)
        {
            var angle = -MathF.PI / 2f + (i - 3) * 0.42f;
            pen.Oval(MathF.Cos(angle) * 26, 2 + MathF.Sin(angle) * 28, 24, 6, i % 2 == 0 ? Rgb(70, 160, 80) : Rgb(100, 190, 90), angle);
        }

        pen.Box(0, 28, 38, 30, Rgb(190, 100, 60));
        pen.Box(0, 14, 46, 9, Rgb(210, 120, 76));
    }

    private static void Accordion(Pen pen)
    {
        pen.Box(-36, 0, 22, 62, Rgb(170, 40, 50));
        pen.Box(36, 0, 22, 62, Rgb(170, 40, 50));
        for (var i = 0; i < 7; i++)
        {
            pen.Box(-22 + i * 7.3f, 0, 7, 54, i % 2 == 0 ? Rgb(40, 40, 50) : Rgb(90, 90, 104));
        }

        for (var i = 0; i < 5; i++)
        {
            pen.Box(-40, -22 + i * 11, 10, 7, Color.White);
            pen.Oval(38, -22 + i * 11, 3, 3, Rgb(255, 220, 120));
        }
    }

    private static void CannedBeans(Pen pen)
    {
        foreach (var (x, y) in new[] { (-24f, 16f), (24f, 16f), (0f, -20f) })
        {
            pen.Box(x, y, 40, 34, Rgb(180, 190, 200));
            pen.Oval(x, y - 17, 20, 5, Rgb(214, 222, 230));
            pen.Box(x, y + 2, 40, 20, Rgb(60, 140, 190));
            pen.Oval(x - 6, y + 2, 6, 4, Rgb(214, 120, 70), 0.4f);
            pen.Oval(x + 7, y + 3, 6, 4, Rgb(214, 120, 70), -0.4f);
        }
    }

    private static void ActionMovies(Pen pen)
    {
        for (var i = 0; i < 3; i++)
        {
            pen.Box(-22 + i * 24, 6 - i * 4, 40, 58, i == 1 ? Rgb(40, 40, 56) : Rgb(70, 34, 40), (i - 1) * 0.12f);
        }

        // An explosion on the front cover, as the genre requires.
        pen.Oval(4, 4, 15, 15, Rgb(255, 120, 40));
        for (var i = 0; i < 8; i++)
        {
            var angle = i * MathF.PI / 4f;
            pen.Box(4 + MathF.Cos(angle) * 15, 4 + MathF.Sin(angle) * 15, 14, 5, Rgb(255, 170, 50), angle);
        }

        pen.Oval(4, 4, 8, 8, Rgb(255, 240, 170));
    }

    private static void WarEncyclopedia(Pen pen)
    {
        var colors = new[] { Rgb(110, 30, 34), Rgb(60, 70, 50), Rgb(110, 30, 34), Rgb(60, 70, 50) };
        for (var i = 0; i < 4; i++)
        {
            var x = -39 + i * 26;
            pen.Box(x, 2, 24, 76, colors[i]);
            pen.Box(x, -22, 24, 4, Rgb(220, 180, 80));
            pen.Box(x, 28, 24, 4, Rgb(220, 180, 80));

            // Crossed swords on every spine.
            pen.Line(x - 7, -8, x + 7, 12, Rgb(230, 230, 236), 2.5f);
            pen.Line(x + 7, -8, x - 7, 12, Rgb(230, 230, 236), 2.5f);
        }
    }

    private static void ToySoldiers(Pen pen)
    {
        var green = Rgb(80, 124, 60);
        var dark = Rgb(56, 92, 42);
        for (var i = 0; i < 3; i++)
        {
            var x = -36 + i * 36;
            pen.Oval(x, 38, 16, 5, dark);
            pen.Box(x - 5, 26, 7, 24, green);
            pen.Box(x + 6, 26, 7, 24, green);
            pen.Box(x, 4, 20, 26, green);
            pen.Oval(x, -14, 8, 8, green);
            pen.Dome(x, -14, 11, 11, dark);
            pen.Line(x - 14, 10, x + 16, -4, dark, 4);
        }
    }

    private static void CommentSection(Pen pen)
    {
        for (var i = 0; i < 5; i++)
        {
            pen.Box(i % 2 * 5 - 2, 36 - i * 8, 84, 9, i % 2 == 0 ? Rgb(236, 236, 230) : Rgb(208, 208, 200));
        }

        pen.Oval(0, -20, 34, 18, Rgb(255, 96, 84));
        pen.Box(-16, -4, 12, 12, Rgb(255, 96, 84), 0.78f);
        for (var i = 0; i < 3; i++)
        {
            pen.Box(-14 + i * 14, -25, 5, 14, Color.White);
            pen.Oval(-14 + i * 14, -11, 3, 3, Color.White);
        }
    }

    private static void BoxingGloves(Pen pen)
    {
        foreach (var x in new[] { -26f, 26f })
        {
            pen.Box(x, 26, 28, 22, Rgb(240, 236, 230));
            pen.Oval(x, -4, 25, 27, Rgb(210, 40, 44));
            pen.Oval(x - MathF.Sign(x) * 20, 4, 10, 15, Rgb(180, 28, 34));
            pen.Oval(x + MathF.Sign(x) * 6, -14, 8, 6, Rgb(240, 110, 110));
        }
    }

    private static void BoardGame(Pen pen)
    {
        pen.Box(0, 8, 92, 60, Rgb(60, 120, 90));
        pen.Box(0, 8, 72, 40, Rgb(230, 236, 214));
        for (var i = 0; i < 6; i++)
        {
            var color = i % 3 == 0 ? Rgb(220, 70, 70) : i % 3 == 1 ? Rgb(80, 120, 220) : Rgb(240, 190, 70);
            pen.Box(-38 + i * 15.2f, -16, 13, 10, color);
            pen.Box(-38 + i * 15.2f, 32, 13, 10, color);
        }

        // Two pawns that used to be friends.
        pen.Dome(-14, 20, 9, 22, Rgb(200, 40, 60));
        pen.Oval(-14, -2, 6, 6, Rgb(200, 40, 60));
        pen.Dome(14, 20, 9, 22, Rgb(40, 70, 190));
        pen.Oval(14, -2, 6, 6, Rgb(40, 70, 190));
        pen.Line(-3, -2, 3, 12, Rgb(60, 60, 70), 3);
    }
}

using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using GalacticBorderControl.Rendering;
using GalacticBorderControl.UI;

namespace GalacticBorderControl.Scenes;

/// <summary>
/// The view behind the menus: stars, Earth inside its fence and a queue of ships waiting for
/// their turn. It is shared by every menu screen, so it never restarts between them.
/// </summary>
public sealed class Backdrop
{
    private const int ShipCount = 4;

    private float _time;

    /// <summary>Creates the backdrop for a screen size.</summary>
    /// <param name="width">Virtual screen width.</param>
    /// <param name="height">Virtual screen height.</param>
    public Backdrop(int width, int height)
    {
        Width = width;
        Height = height;
    }

    /// <summary>Virtual screen width.</summary>
    public int Width { get; }

    /// <summary>Virtual screen height.</summary>
    public int Height { get; }

    /// <summary>Moves the ships.</summary>
    /// <param name="deltaSeconds">Frame duration.</param>
    public void Update(float deltaSeconds) => _time += deltaSeconds;

    /// <summary>Draws everything. Positions are pure functions of time, so there is no state to keep.</summary>
    /// <param name="renderer">Where to draw.</param>
    public void Draw(Renderer renderer)
    {
        var theme = renderer.Theme;
        StationArt.DrawSpace(renderer, new Rectangle(0, 0, Width, Height), theme.Background, theme.BackgroundLow, 170, _time);
        StationArt.DrawEarth(renderer, new Vector2(1190f, 640f), 150f, _time);

        for (var i = 0; i < ShipCount; i++)
        {
            var lap = Width + 400f;
            var travelled = _time * (22f + i * 7f) + i * 430f;
            var x = travelled % lap - 200f;
            var y = 330f + i * 95f + MathF.Sin(_time * 0.7f + i * 2f) * 8f;

            // Each lap brings a different ship.
            var seed = i * 97 + (int)(travelled / lap) * 13 + 5;
            StationArt.DrawShip(renderer, new Vector2(x, y), 0.55f + i * 0.12f, seed, 1, _time);
        }
    }
}

/// <summary>Drawing helpers shared by every screen.</summary>
public static class ScreenDrawing
{
    /// <summary>Darkens everything drawn so far, for overlays and pause screens.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="amount">0 (no change) to 1 (black).</param>
    public static void Dim(Renderer renderer, float amount = 0.65f) =>
        renderer.FillRect(0f, 0f, renderer.Width, renderer.Height, Color.Black * amount);

    /// <summary>Screen title in the standard position.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="title">Text of the title.</param>
    /// <param name="y">Top of the title.</param>
    public static void DrawTitle(Renderer renderer, string title, float y = 60f) =>
        DrawShadowedText(renderer, renderer.TitleFont, title, new Vector2(renderer.Width / 2f, y), renderer.Theme.Text, TextLayout.ScreenTitle.Scale);

    /// <summary>
    /// Centered text with a soft dark shadow, so big words stay readable over the
    /// backdrop in every theme.
    /// </summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="font">Font to use.</param>
    /// <param name="text">Text to draw.</param>
    /// <param name="position">Top center of the text.</param>
    /// <param name="color">Text color.</param>
    /// <param name="scale">Size multiplier.</param>
    public static void DrawShadowedText(Renderer renderer, SpriteFont font, string text, Vector2 position, Color color, float scale)
    {
        renderer.DrawText(font, text, position + new Vector2(3f, 3f), Color.Black * 0.35f, TextAlign.Center, scale);
        renderer.DrawText(font, text, position, color, TextAlign.Center, scale);
    }

    /// <summary>Small dim text centered near the bottom of the screen (hints, help).</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="text">Text to draw.</param>
    /// <param name="y">Top of the text.</param>
    public static void DrawFooter(Renderer renderer, string text, float y = 665f)
    {
        if (text.Length == 0)
        {
            return;
        }

        var scale = TextLayout.Footer.Scale;
        DrawPlate(renderer, y, renderer.MeasureWidth(renderer.UiFont, text, scale), renderer.UiFont.LineSpacing * scale);
        renderer.DrawText(renderer.UiFont, text, new Vector2(renderer.Width / 2f, y), renderer.Theme.TextDim, TextAlign.Center, scale);
    }

    /// <summary>Help about the highlighted menu row: small, wrapped and on a plate.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="text">Text to draw.</param>
    /// <param name="y">Top of the text.</param>
    public static void DrawHelp(Renderer renderer, string text, float y)
    {
        var box = TextLayout.Help;
        var font = renderer.FontOf(box.Font);
        var lines = Renderer.WrapLines(font, text, box.Width, box.Scale).Count;
        DrawPlate(renderer, y, box.Width, lines * font.LineSpacing * box.Scale);
        renderer.DrawWrapped(box, text, renderer.Width / 2f, y, renderer.Theme.Text);
    }

    /// <summary>A translucent plate, so texts stay readable when Earth or a ship is behind them.</summary>
    private static void DrawPlate(Renderer renderer, float y, float width, float height) =>
        renderer.FillRect((renderer.Width - width) / 2f - 14f, y - 4f, width + 28f, height + 8f, renderer.Theme.Panel * 0.8f);
}

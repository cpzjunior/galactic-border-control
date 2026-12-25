using System;
using Microsoft.Xna.Framework;
using GalacticBorderControl.Core;

namespace GalacticBorderControl.Rendering;

/// <summary>Draws space, Earth, ships, captains and crates with primitive shapes.</summary>
public static class StationArt
{
    /// <summary>A cheap, stable pseudo-random number for decoration: same input, same star.</summary>
    /// <param name="value">Any number.</param>
    public static int Hash(int value)
    {
        unchecked
        {
            var hash = (uint)value * 2654435761u;
            hash ^= hash >> 15;
            hash *= 2246822519u;
            hash ^= hash >> 13;
            return (int)(hash & 0x7FFFFFFF);
        }
    }

    /// <summary>Fills an area with space and slowly twinkling stars.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="area">Area to fill.</param>
    /// <param name="top">Color at the top.</param>
    /// <param name="bottom">Color at the bottom.</param>
    /// <param name="stars">Number of stars.</param>
    /// <param name="time">Running time.</param>
    public static void DrawSpace(Renderer renderer, Rectangle area, Color top, Color bottom, int stars, float time)
    {
        renderer.FillVerticalGradient(area, top, bottom);
        for (var i = 0; i < stars; i++)
        {
            var x = area.X + 3 + Hash(i * 3 + 1) % (area.Width - 6);
            var y = area.Y + 3 + Hash(i * 3 + 2) % (area.Height - 6);
            var twinkle = 0.45f + 0.35f * MathF.Sin(time * (0.6f + i % 5 * 0.3f) + i);
            var size = i % 7 == 0 ? 3f : 2f;
            renderer.FillRect(x, y, size, size, Color.White * twinkle);
        }
    }

    /// <summary>Draws Earth, under strict quarantine: oceans, a few continents and a dashed orbit fence.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="center">Center of the planet.</param>
    /// <param name="radius">Radius.</param>
    /// <param name="time">Running time: the fence rotates.</param>
    public static void DrawEarth(Renderer renderer, Vector2 center, float radius, float time)
    {
        renderer.FillCircle(center, radius * 1.06f, new Color(120, 190, 255) * 0.25f);
        renderer.FillCircle(center, radius, new Color(44, 104, 186));
        var land = new Color(74, 150, 84);
        renderer.FillEllipse(center + new Vector2(-0.38f, -0.32f) * radius, radius * 0.34f, radius * 0.24f, land, 0.5f);
        renderer.FillEllipse(center + new Vector2(-0.22f, 0.28f) * radius, radius * 0.17f, radius * 0.32f, land, 0.2f);
        renderer.FillEllipse(center + new Vector2(0.34f, -0.18f) * radius, radius * 0.24f, radius * 0.36f, land, -0.4f);
        renderer.FillEllipse(center + new Vector2(0.5f, 0.42f) * radius, radius * 0.16f, radius * 0.1f, land, 0.2f);
        renderer.FillEllipse(center + new Vector2(0f, -0.86f) * radius, radius * 0.34f, radius * 0.09f, new Color(236, 244, 250));
        renderer.FillEllipse(center + new Vector2(0.05f, 0.06f) * radius, radius * 0.5f, radius * 0.05f, Color.White * 0.4f, -0.2f);

        const int dashes = 28;
        for (var i = 0; i < dashes; i++)
        {
            var angle = i * MathF.Tau / dashes + time * 0.05f;
            var position = center + new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * radius * 1.22f;
            renderer.FillRotatedRect(position, radius * 0.13f, MathF.Max(2f, radius * 0.025f), new Color(255, 196, 60) * 0.8f, angle + MathF.PI / 2f);
        }
    }

    /// <summary>Draws a cargo ship. The seed picks its colors and shape.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="center">Center of the ship.</param>
    /// <param name="scale">Size multiplier.</param>
    /// <param name="seed">Any number; the same ship always looks the same.</param>
    /// <param name="facing">1 to face right, -1 to face left.</param>
    /// <param name="time">Running time, for the engine.</param>
    public static void DrawShip(Renderer renderer, Vector2 center, float scale, int seed, int facing, float time)
    {
        var hull = Hue(Hash(seed) % 360, 0.35f, 0.72f);
        var dark = Color.Lerp(hull, Color.Black, 0.35f);
        Vector2 At(float x, float y) => center + new Vector2(x * facing, y) * scale;

        var flame = 14f + 5f * MathF.Sin(time * 24f + seed % 7);
        renderer.FillEllipse(At(-76f - flame / 2f, 4f), (flame + 6f) * scale, 8f * scale, new Color(255, 160, 60) * 0.8f);
        renderer.FillEllipse(At(-72f - flame / 3f, 4f), flame * 0.6f * scale, 4f * scale, new Color(255, 240, 180));

        renderer.FillRotatedRect(At(-66f, 4f), 18f * scale, 30f * scale, dark, 0f);
        switch (Hash(seed + 1) % 3)
        {
            case 0: // A saucer.
                renderer.FillDome(At(6f, -8f), 34f * scale, 30f * scale, new Color(170, 230, 250) * 0.8f);
                renderer.FillEllipse(At(0f, 4f), 72f * scale, 22f * scale, hull);
                renderer.FillEllipse(At(0f, 10f), 60f * scale, 12f * scale, dark);
                break;
            case 1: // A freighter with containers.
                renderer.FillRotatedRect(At(-10f, 8f), 104f * scale, 26f * scale, hull, 0f);
                renderer.FillEllipse(At(48f, 4f), 30f * scale, 22f * scale, hull);
                renderer.FillEllipse(At(56f, -4f), 14f * scale, 9f * scale, new Color(170, 230, 250));
                for (var i = 0; i < 3; i++)
                {
                    renderer.FillRotatedRect(At(-46f + i * 28f, -14f), 24f * scale, 18f * scale, Hue(Hash(seed + 5 + i) % 360, 0.4f, 0.6f), 0f);
                }

                break;
            default: // A flying brick with fins.
                renderer.FillRotatedRect(At(-34f, -20f), 30f * scale, 10f * scale, dark, 0.5f * facing);
                renderer.FillRotatedRect(At(-34f, 26f), 30f * scale, 10f * scale, dark, -0.5f * facing);
                renderer.FillEllipse(At(0f, 4f), 68f * scale, 26f * scale, hull);
                renderer.FillEllipse(At(34f, -4f), 18f * scale, 10f * scale, new Color(170, 230, 250));
                break;
        }

        for (var i = 0; i < 3; i++)
        {
            renderer.FillCircle(At(-34f + i * 18f, 6f), 4f * scale, new Color(255, 230, 150));
        }
    }

    /// <summary>
    /// Draws the captain on the intercom. Aliens vary in color, eyes and antennae; captains
    /// leaving Earth are humans with a cap.
    /// </summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="area">The intercom screen.</param>
    /// <param name="cargo">Whose captain.</param>
    /// <param name="time">Running time, for blinking and talking.</param>
    public static void DrawCaptain(Renderer renderer, Rectangle area, Cargo cargo, float time)
    {
        var look = cargo.CaptainLook;
        renderer.FillRect(area, new Color(18, 40, 48));
        var center = new Vector2(area.Center.X, area.Y + area.Height * 0.56f);
        var unit = area.Height / 100f;
        var blinking = (time + look % 5) % 3.4f < 0.14f;
        var talk = 2f + 3f * MathF.Abs(MathF.Sin(time * 9f));

        if (cargo.Direction == CargoDirection.FromEarth)
        {
            var skin = new[] { new Color(246, 208, 178), new Color(214, 160, 120), new Color(150, 100, 70), new Color(100, 66, 48) }[Hash(look) % 4];
            var uniform = Hue(Hash(look + 1) % 360, 0.45f, 0.5f);
            renderer.FillDome(new Vector2(center.X, area.Bottom), 36f * unit, 22f * unit, uniform);
            renderer.FillEllipse(center, 23f * unit, 28f * unit, skin);
            renderer.FillDome(center + new Vector2(0f, -10f) * unit, 25f * unit, 24f * unit, uniform);
            renderer.FillRect(center.X - 28f * unit, center.Y - 11f * unit, 56f * unit, 5f * unit, Color.Lerp(uniform, Color.Black, 0.4f));
            DrawEye(renderer, center + new Vector2(-9f, 0f) * unit, 4.5f * unit, blinking, skin);
            DrawEye(renderer, center + new Vector2(9f, 0f) * unit, 4.5f * unit, blinking, skin);
            renderer.FillEllipse(center + new Vector2(0f, 15f) * unit, 7f * unit, talk * unit * 0.7f, new Color(120, 40, 44));
        }
        else
        {
            var skin = Hue(Hash(look) % 360, 0.5f, 0.75f);
            var shade = Color.Lerp(skin, Color.Black, 0.25f);
            var eyes = 1 + Hash(look + 1) % 3;
            var wide = 26f + Hash(look + 2) % 12;

            for (var side = -1; side <= 1; side += 2)
            {
                var tip = center + new Vector2(side * 22f, -42f + 2f * MathF.Sin(time * 3f + side)) * unit;
                renderer.DrawLine(center + new Vector2(side * 10f, -20f) * unit, tip, shade, 3f * unit);
                renderer.FillCircle(tip, 4.5f * unit, skin);
            }

            renderer.FillDome(new Vector2(center.X, area.Bottom), 30f * unit, 20f * unit, shade);
            renderer.FillEllipse(center, wide * unit, 28f * unit, skin);
            for (var i = 0; i < eyes; i++)
            {
                var x = (i - (eyes - 1) / 2f) * 16f;
                DrawEye(renderer, center + new Vector2(x, -6f) * unit, (eyes == 1 ? 11f : 7f) * unit, blinking, shade);
            }

            renderer.FillEllipse(center + new Vector2(0f, 14f) * unit, 9f * unit, talk * unit * 0.8f, new Color(60, 20, 50));
        }

        // Scan lines sell the "bad intercom" look and hide how simple the drawing is.
        for (var y = area.Y; y < area.Bottom; y += 4)
        {
            renderer.FillRect(area.X, y, area.Width, 1f, Color.Black * 0.25f);
        }
    }

    /// <summary>Draws an open crate with an item in it.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="center">Center of the crate opening.</param>
    /// <param name="cargo">The cargo.</param>
    /// <param name="found">True to open the false bottom and show the hidden item.</param>
    /// <param name="time">Running time.</param>
    public static void DrawCrate(Renderer renderer, Vector2 center, Cargo cargo, bool found, float time)
    {
        var wood = new Color(140, 104, 66);
        var dark = new Color(100, 72, 44);
        var x = center.X;
        var y = center.Y;

        renderer.FillRect(x - 86f, y - 62f, 172f, 124f, dark);
        renderer.FillRect(x - 78f, y - 54f, 156f, 108f, new Color(48, 36, 28));
        ItemArt.Draw(renderer, cargo.VisibleItem, center, time);

        renderer.FillRect(x - 92f, y + 54f, 184f, 34f, wood);
        renderer.FillRect(x - 92f, y + 70f, 184f, 2f, dark);
        renderer.FillRect(x - 92f, y - 66f, 10f, 154f, wood);
        renderer.FillRect(x + 82f, y - 66f, 10f, 154f, wood);

        if (found && cargo.HiddenItem is { } hidden)
        {
            // The false bottom slides open like a drawer.
            renderer.FillRect(x - 60f, y + 48f, 120f, 62f, new Color(30, 16, 24));
            renderer.DrawRectOutline(new Rectangle((int)x - 60, (int)y + 48, 120, 62), new Color(255, 90, 90), 3);
            ItemArt.Draw(renderer, hidden, new Vector2(x, y + 79f), time, 0.55f);
        }
    }

    /// <summary>Creates a color from hue (0-359), saturation and value (0-1).</summary>
    /// <param name="hue">Hue in degrees.</param>
    /// <param name="saturation">0 is gray, 1 is vivid.</param>
    /// <param name="value">0 is black, 1 is bright.</param>
    public static Color Hue(int hue, float saturation, float value)
    {
        float Channel(float n)
        {
            var k = (n + hue / 60f) % 6f;
            return value - value * saturation * MathF.Max(0f, MathF.Min(MathF.Min(k, 4f - k), 1f));
        }

        return new Color(Channel(5f), Channel(3f), Channel(1f));
    }

    /// <summary>One eye; closed eyes are a line of the lid color.</summary>
    private static void DrawEye(Renderer renderer, Vector2 center, float radius, bool closed, Color lid)
    {
        if (closed)
        {
            renderer.FillRect(center.X - radius, center.Y, radius * 2f, 2f, Color.Lerp(lid, Color.Black, 0.5f));
            return;
        }

        renderer.FillCircle(center, radius, Color.White);
        renderer.FillCircle(center + new Vector2(0f, radius * 0.15f), radius * 0.5f, new Color(20, 20, 30));
    }
}

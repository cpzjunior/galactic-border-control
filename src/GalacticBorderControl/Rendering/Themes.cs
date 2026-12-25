using Microsoft.Xna.Framework;
using GalacticBorderControl.Settings;

namespace GalacticBorderControl.Rendering;

/// <summary>
/// Colors of the station. Scenes ask the <see cref="Renderer"/> for its current theme instead
/// of hard-coding colors, so switching themes is instant. Paper is the exception: documents
/// look the same everywhere, as bureaucracy demands (<see cref="PaperColors"/>).
/// </summary>
/// <param name="Background">Screen background (top of the space backdrop).</param>
/// <param name="BackgroundLow">Bottom of the backdrop.</param>
/// <param name="Panel">Boxes and consoles.</param>
/// <param name="Text">Main text.</param>
/// <param name="TextDim">Secondary text (hints, disabled items).</param>
/// <param name="Accent">Highlights: selected row, titles, the clock.</param>
/// <param name="Good">Good news: right stamps, trust.</param>
/// <param name="Bad">Bad news: citations, contamination.</param>
public sealed record Theme(
    Color Background,
    Color BackgroundLow,
    Color Panel,
    Color Text,
    Color TextDim,
    Color Accent,
    Color Good,
    Color Bad);

/// <summary>Colors of manifests, citations and reports, readable on every theme.</summary>
public static class PaperColors
{
    /// <summary>The paper.</summary>
    public static Color Paper { get; } = new(236, 228, 206);

    /// <summary>Lines and boxes printed on the paper.</summary>
    public static Color Line { get; } = new(186, 172, 140);

    /// <summary>Written text.</summary>
    public static Color Ink { get; } = new(40, 38, 52);

    /// <summary>Printed labels.</summary>
    public static Color Label { get; } = new(112, 98, 72);

    /// <summary>Ink of the approval stamp.</summary>
    public static Color Approve { get; } = new(26, 122, 62);

    /// <summary>Ink of the confiscation stamp.</summary>
    public static Color Confiscate { get; } = new(178, 32, 38);

    /// <summary>Ink of the return stamp.</summary>
    public static Color Return { get; } = new(30, 84, 158);
}

/// <summary>The available themes, indexed by <see cref="ThemeId"/>.</summary>
public static class ThemeCatalog
{
    /// <summary>Returns the colors of a theme.</summary>
    /// <param name="id">Which theme.</param>
    public static Theme Get(ThemeId id) => id switch
    {
        ThemeId.Amber => new Theme(
            new Color(20, 12, 6), new Color(48, 28, 12), new Color(38, 24, 14), new Color(255, 224, 170),
            new Color(186, 144, 92), new Color(255, 184, 64), new Color(170, 220, 110), new Color(255, 104, 72)),
        ThemeId.Phosphor => new Theme(
            new Color(4, 14, 8), new Color(10, 34, 18), new Color(12, 30, 18), new Color(180, 255, 180),
            new Color(104, 168, 114), new Color(222, 255, 120), new Color(110, 240, 130), new Color(255, 124, 92)),
        ThemeId.Nebula => new Theme(
            new Color(24, 10, 40), new Color(74, 26, 84), new Color(44, 22, 62), new Color(250, 232, 255),
            new Color(188, 154, 204), new Color(255, 160, 210), new Color(140, 232, 180), new Color(255, 98, 110)),
        _ => new Theme(
            new Color(8, 12, 26), new Color(22, 34, 62), new Color(22, 30, 50), new Color(228, 238, 248),
            new Color(140, 158, 188), new Color(96, 222, 214), new Color(118, 220, 138), new Color(255, 100, 96)),
    };
}

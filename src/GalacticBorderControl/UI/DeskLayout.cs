using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using GalacticBorderControl.Core;

namespace GalacticBorderControl.UI;

/// <summary>The panels that a finger can enlarge.</summary>
public enum DeskPanel
{
    /// <summary>The crate and its readouts.</summary>
    Crate,

    /// <summary>The captain's paperwork.</summary>
    Manifest,

    /// <summary>Rules of the day.</summary>
    Protocol,
}

/// <summary>
/// Where everything is on the desk. The HUD draws with these rectangles and the mouse clicks
/// on them: one source, so a button can never be drawn in one place and pressed in another.
/// </summary>
public static class DeskLayout
{
    /// <summary>Index of the scanner button, after the three choices.</summary>
    public const int ScanButton = 3;

    /// <summary>Status bar.</summary>
    public static Rectangle TopBar { get; } = new(0, 0, 1280, 52);

    /// <summary>Window to space, with the ship and the captain.</summary>
    public static Rectangle Window { get; } = new(16, 62, 484, 236);

    /// <summary>Inspection belt, with the crate and its readouts.</summary>
    public static Rectangle Belt { get; } = new(16, 306, 484, 288);

    /// <summary>The captain's paperwork.</summary>
    public static Rectangle Manifest { get; } = new(512, 62, 356, 532);

    /// <summary>Rules of the day.</summary>
    public static Rectangle Protocol { get; } = new(880, 62, 384, 532);

    /// <summary>Panel for messages, incidents and the report, above the buttons.</summary>
    public static Rectangle Modal { get; } = new(190, 130, 900, 400);

    /// <summary>Room for an enlarged panel: all but the bar, because the clock keeps running.</summary>
    public static Rectangle Lens { get; } = new(16, 60, 1248, 650);

    /// <summary>The panel at a point, or null.</summary>
    /// <param name="point">Position on the virtual screen.</param>
    public static DeskPanel? PanelAt(Vector2 point) =>
        Belt.Contains(point.ToPoint()) ? DeskPanel.Crate
        : Manifest.Contains(point.ToPoint()) ? DeskPanel.Manifest
        : Protocol.Contains(point.ToPoint()) ? DeskPanel.Protocol
        : null;

    private const int ButtonTop = 606;
    private const int ButtonHeight = 102;
    private const int Margin = 16;
    private const int Gap = 14;

    /// <summary>The buttons available in a phase, left to right.</summary>
    /// <param name="phase">What is on the desk.</param>
    /// <param name="hasScanner">True if the scanner exists.</param>
    public static IReadOnlyList<Rectangle> Buttons(ShiftPhase phase, bool hasScanner) => phase switch
    {
        ShiftPhase.Incident => Row(2),
        ShiftPhase.Transmission or ShiftPhase.Report => Row(3),
        ShiftPhase.Finished => Array.Empty<Rectangle>(),
        _ => Row(hasScanner ? 4 : 3),
    };

    /// <summary>Splits the bottom of the desk into equal buttons.</summary>
    private static Rectangle[] Row(int count)
    {
        var width = (1280 - Margin * 2 - Gap * (count - 1)) / count;
        var buttons = new Rectangle[count];
        for (var i = 0; i < count; i++)
        {
            buttons[i] = new Rectangle(Margin + i * (width + Gap), ButtonTop, width, ButtonHeight);
        }

        return buttons;
    }
}

using System.Collections.Generic;

namespace GalacticBorderControl.Core;

/// <summary>Which way a ship is going. The quarantine works in both directions.</summary>
public enum CargoDirection
{
    /// <summary>Towards Earth: watch out for alien technology.</summary>
    ToEarth,

    /// <summary>Away from Earth: watch out for violent culture.</summary>
    FromEarth,
}

/// <summary>What the captain wrote on the paperwork. Captains are optimists at best.</summary>
/// <param name="Item">Declared item.</param>
/// <param name="Port">Declared port of origin.</param>
/// <param name="WeightKg">Declared weight.</param>
/// <param name="Seal">Declared seal number.</param>
/// <param name="Diplomatic">True for diplomatic cargo.</param>
public sealed record Manifest(ItemKind Item, string Port, int WeightKg, string Seal, bool Diplomatic);

/// <summary>
/// One ship to inspect: the claims (<see cref="Declared"/>) next to the facts (everything
/// else). The whole game is comparing both.
/// </summary>
/// <param name="Ship">Name of the ship, unique within a shift.</param>
/// <param name="Direction">Where it is going.</param>
/// <param name="Declared">The paperwork.</param>
/// <param name="VisibleItem">What actually lies in the open crate.</param>
/// <param name="CratePort">Port printed on the crate.</param>
/// <param name="ScaleKg">Weight measured by the scale.</param>
/// <param name="CrateSeal">Seal number printed on the crate.</param>
/// <param name="HiddenItem">Contraband under a false bottom, or null. Only the scanner shows it.</param>
/// <param name="CaptainLook">Seed for drawing the captain.</param>
/// <param name="CaptainLine">Which excuse the captain mumbles.</param>
public sealed record Cargo(
    string Ship,
    CargoDirection Direction,
    Manifest Declared,
    ItemKind VisibleItem,
    string CratePort,
    int ScaleKg,
    string CrateSeal,
    ItemKind? HiddenItem,
    int CaptainLook,
    int CaptainLine)
{
    /// <summary>Number of different captain lines (<c>captain.0</c>, <c>captain.1</c>... in the texts).</summary>
    public const int CaptainLines = 12;

    /// <summary>True if the scale shows more than the paperwork: the clue of a false bottom.</summary>
    public bool IsOverweight => ScaleKg > Declared.WeightKg;
}

/// <summary>Proper names, the same in every language.</summary>
public static class Names
{
    /// <summary>Ports outside Earth.</summary>
    public static IReadOnlyList<string> AlienPorts { get; } =
        new[] { "Zorblax Prime", "Glorp Minor", "Vega Nine", "Oort Bazaar", "Kepler Dock", "New Blorb" };

    /// <summary>Space elevators on Earth, the only official exits.</summary>
    public static IReadOnlyList<string> EarthPorts { get; } =
        new[] { "Terra Alpha", "Terra Beta", "Terra Gamma", "Terra Delta" };

    /// <summary>Ship names. There must be more names than ships in the longest shift.</summary>
    public static IReadOnlyList<string> Ships { get; } = new[]
    {
        "Paperweight", "Second Opinion", "Mild Regret", "Tax Haven", "Lost Luggage", "Plan B",
        "Minor Setback", "Old Receipt", "Loophole", "Cold Coffee", "Wrong Turn", "Good Enough",
        "Hold Music", "Small Print", "Late Again", "Spare Button", "Beige Comet", "Quiet Tuesday",
        "Lunch Break", "Fine Print", "No Refunds", "Soft Landing", "Mostly Legal", "Unread Memo",
        "Wet Sock", "Left Shoe", "Odd Noise", "Best Before",
    };
}

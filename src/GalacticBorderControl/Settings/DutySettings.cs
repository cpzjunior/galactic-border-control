using System;
using System.Collections.Generic;
using System.Linq;
using GalacticBorderControl.Core;
using GalacticBorderControl.Core.Career;

namespace GalacticBorderControl.Settings;

/// <summary>Pace of a free duty shift.</summary>
public enum DutyClock
{
    /// <summary>No clock at all.</summary>
    Off,

    /// <summary>Time for a coffee between ships.</summary>
    Relaxed,

    /// <summary>The pace of the career.</summary>
    Normal,

    /// <summary>Somebody upstairs is watching.</summary>
    Rushed,
}

/// <summary>
/// Choices of the free duty screen. They only affect free duty: career shifts have fixed
/// rules, otherwise the career could be trivialized.
/// </summary>
public sealed class DutySettings
{
    /// <summary>Most digits a seed may have (always fits an <see cref="int"/>).</summary>
    public const int MaxSeedDigits = 9;

    /// <summary>Shift lengths offered on the menu, in ships.</summary>
    public static IReadOnlyList<int> ShipOptions { get; } = new[] { 8, 12, 16, 20 };

    /// <summary>How many protocol rules are in force (1 to 10).</summary>
    public int Level { get; set; } = 3;

    /// <summary>Number of ships.</summary>
    public int Ships { get; set; } = 12;

    /// <summary>Pace.</summary>
    public DutyClock Clock { get; set; } = DutyClock.Normal;

    /// <summary>Digits of a fixed seed, or empty for a new shift every time.</summary>
    public string Seed { get; set; } = string.Empty;

    /// <summary>Turns the menu choices into the numbers the shift understands.</summary>
    public ShiftRules ToRules()
    {
        var career = ShiftCatalog.Get(Level);
        var secondsPerShip = Clock switch
        {
            DutyClock.Off => 0f,
            DutyClock.Relaxed => 30f,
            DutyClock.Rushed => 13f,
            _ => 20f,
        };

        return career with
        {
            ShipCount = Ships,
            ClockSeconds = secondsPerShip * Ships,
        };
    }

    /// <summary>The fixed seed, or null when the player left it empty.</summary>
    public int? FixedSeed() => int.TryParse(Seed, out var seed) ? seed : null;

    /// <summary>Brings every value back into its valid range.</summary>
    public void Sanitize()
    {
        Level = Math.Clamp(Level, 1, Protocol.MaxLevel);
        Ships = ShipOptions.Contains(Ships) ? Ships : 12;
        Clock = Enum.IsDefined(Clock) ? Clock : DutyClock.Normal;
        Seed = new string((Seed ?? string.Empty).Where(char.IsAsciiDigit).Take(MaxSeedDigits).ToArray());
    }
}

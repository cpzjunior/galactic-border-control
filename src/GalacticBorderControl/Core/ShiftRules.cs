using System.Collections.Generic;

namespace GalacticBorderControl.Core;

/// <summary>
/// Every number of a shift. Career shifts, free duty options and upgrades are all just
/// different values, created with <c>with</c>; the <see cref="Shift"/> never asks which one it is.
/// </summary>
public sealed record ShiftRules
{
    /// <summary>Rules in force.</summary>
    public IReadOnlyList<ProtocolRule> Protocol { get; init; } = Core.Protocol.RulesUpTo(1);

    /// <summary>Number of ships.</summary>
    public int ShipCount { get; init; } = 8;

    /// <summary>Length of the shift in seconds, or 0 for no clock.</summary>
    public float ClockSeconds { get; init; } = 240f;

    /// <summary>Chance that a ship has a problem.</summary>
    public float FaultChance { get; init; } = 0.5f;

    /// <summary>Human messages to classify.</summary>
    public int Transmissions { get; init; }

    /// <summary>Incidents to solve.</summary>
    public int Incidents { get; init; }

    /// <summary>Questions on the final report.</summary>
    public int ReportQuestions { get; init; }

    /// <summary>Scanner battery at the start of the shift (also its maximum).</summary>
    public int EnergyCapacity { get; init; } = 100;

    /// <summary>Energy used by one scan.</summary>
    public int ScanCost { get; init; } = 25;

    /// <summary>Energy recovered after each ship, so a careless start does not ruin the whole shift.</summary>
    public int EnergyPerShip { get; init; } = 8;

    /// <summary>Trust lost with a wrong stamp.</summary>
    public int TrustPenalty { get; init; } = 7;

    /// <summary>Trust earned with a right stamp.</summary>
    public int TrustReward { get; init; } = 2;

    /// <summary>Trust lost for each ship nobody inspected.</summary>
    public int UnattendedPenalty { get; init; } = 4;

    /// <summary>Contamination added when contraband gets through.</summary>
    public int LeakContamination { get; init; } = 14;

    /// <summary>Contamination removed by each right confiscation.</summary>
    public int ConfiscationRelief { get; init; } = 2;

    /// <summary>Credits paid for a right stamp.</summary>
    public int CreditsPerShip { get; init; } = 8;

    /// <summary>True if the scale shows weight differences in red (an upgrade).</summary>
    public bool HighlightsWeight { get; init; }

    /// <summary>True if the desk lamp shows seal differences in red (an upgrade).</summary>
    public bool HighlightsSeal { get; init; }

    /// <summary>True if the scanner exists.</summary>
    public bool HasScanner => ((IList<ProtocolRule>)Protocol).Contains(ProtocolRule.HiddenContraband);

    /// <summary>True if the shift has a clock.</summary>
    public bool HasClock => ClockSeconds > 0f;
}

/// <summary>The three meters that follow the player through the career.</summary>
/// <param name="Credits">Money, never negative.</param>
/// <param name="Trust">Trust of the Command, 0 to 100. At 0 the player is dismissed.</param>
/// <param name="Contamination">0 to 100. At 100 the quarantine has failed.</param>
public sealed record OfficerState(int Credits, int Trust, int Contamination)
{
    /// <summary>Upper limit of trust and contamination.</summary>
    public const int Max = 100;

    /// <summary>How a new officer starts.</summary>
    public static OfficerState Rookie { get; } = new(Credits: 40, Trust: 60, Contamination: 0);

    /// <summary>Adds effects and keeps every meter within its limits.</summary>
    /// <param name="credits">Credits to add.</param>
    /// <param name="trust">Trust to add.</param>
    /// <param name="contamination">Contamination to add.</param>
    public OfficerState Add(int credits = 0, int trust = 0, int contamination = 0) => new(
        System.Math.Max(0, Credits + credits),
        System.Math.Clamp(Trust + trust, 0, Max),
        System.Math.Clamp(Contamination + contamination, 0, Max));
}

/// <summary>How a shift ended.</summary>
public enum ShiftOutcome
{
    /// <summary>The player is still employed.</summary>
    Completed,

    /// <summary>Contamination reached 100.</summary>
    QuarantineLost,

    /// <summary>Trust reached 0.</summary>
    Dismissed,
}

/// <summary>Bureaucratic praise, from best to worst.</summary>
public enum ShiftGrade
{
    /// <summary>Practically no mistakes.</summary>
    Commendation,

    /// <summary>Good work.</summary>
    Satisfactory,

    /// <summary>Good enough, which is the galactic standard.</summary>
    Tolerated,

    /// <summary>Somebody will hear about this.</summary>
    UnderReview,
}

/// <summary>Summary of a finished shift.</summary>
/// <param name="Outcome">How it ended.</param>
/// <param name="State">Meters at the end.</param>
/// <param name="Correct">Right stamps.</param>
/// <param name="Wrong">Wrong stamps.</param>
/// <param name="Unattended">Ships nobody inspected.</param>
/// <param name="Leaks">Contraband that got through.</param>
/// <param name="CreditsEarned">Difference in credits (may be negative).</param>
/// <param name="Score">Points, for the free duty records.</param>
public sealed record ShiftResult(
    ShiftOutcome Outcome,
    OfficerState State,
    int Correct,
    int Wrong,
    int Unattended,
    int Leaks,
    int CreditsEarned,
    int Score)
{
    /// <summary>Right stamps divided by every ship that showed up, from 0 to 1.</summary>
    public float Accuracy => Correct + Wrong + Unattended == 0 ? 0f : Correct / (float)(Correct + Wrong + Unattended);

    /// <summary>The grade. A failed shift is always under review.</summary>
    public ShiftGrade Grade => Outcome != ShiftOutcome.Completed ? ShiftGrade.UnderReview : Accuracy switch
    {
        >= 0.95f => ShiftGrade.Commendation,
        >= 0.8f => ShiftGrade.Satisfactory,
        >= 0.6f => ShiftGrade.Tolerated,
        _ => ShiftGrade.UnderReview,
    };
}

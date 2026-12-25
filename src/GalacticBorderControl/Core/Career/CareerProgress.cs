using System;
using System.Collections.Generic;
using System.Linq;

namespace GalacticBorderControl.Core.Career;

/// <summary>How the career ends.</summary>
public enum CareerEnding
{
    /// <summary>High trust and low contamination.</summary>
    Exemplary,

    /// <summary>Nobody noticed, which is a success.</summary>
    Adequate,

    /// <summary>The quarantine barely survived.</summary>
    Suspicious,
}

/// <summary>
/// The saved career. It stores the start of the current shift, not its middle: seed plus
/// progress is enough to rebuild everything. Plain settable properties, because it is JSON.
/// </summary>
public sealed class CareerProgress
{
    /// <summary>Trust at the start of a shift never falls below this, so one bad day cannot doom the next.</summary>
    public const int MinStartingTrust = 45;

    /// <summary>Seed of the whole career; 0 means "not started".</summary>
    public int Seed { get; set; }

    /// <summary>Shift to play next: 1 to <see cref="ShiftCatalog.Count"/>, or one more when the career is over.</summary>
    public int NextShift { get; set; } = 1;

    /// <summary>Failed tries of the current shift. It changes the seed: a retry is a new day, not a memory test.</summary>
    public int Attempt { get; set; }

    /// <summary>Credits.</summary>
    public int Credits { get; set; } = OfficerState.Rookie.Credits;

    /// <summary>Trust.</summary>
    public int Trust { get; set; } = OfficerState.Rookie.Trust;

    /// <summary>Contamination.</summary>
    public int Contamination { get; set; }

    /// <summary>Owned level of each upgrade.</summary>
    public Dictionary<UpgradeKind, int> Upgrades { get; set; } = new();

    /// <summary>Grade of each completed shift.</summary>
    public List<ShiftGrade> Grades { get; set; } = new();

    /// <summary>True once a career exists.</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public bool HasStarted => Seed != 0;

    /// <summary>True after the last shift.</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public bool IsFinished => NextShift > ShiftCatalog.Count;

    /// <summary>The meters at the start of the next shift.</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public OfficerState State => new(Credits, Trust, Contamination);

    /// <summary>The ending that matches the current meters.</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public CareerEnding Ending => (Trust, Contamination) switch
    {
        ( >= 80, <= 20) => CareerEnding.Exemplary,
        ( >= 50, <= 50) => CareerEnding.Adequate,
        _ => CareerEnding.Suspicious,
    };

    /// <summary>Starts a new career and forgets the old one.</summary>
    /// <param name="seed">Seed; 0 is replaced because it means "not started".</param>
    public void Start(int seed)
    {
        Seed = seed == 0 ? 1 : seed;
        NextShift = 1;
        Attempt = 0;
        Credits = OfficerState.Rookie.Credits;
        Trust = OfficerState.Rookie.Trust;
        Contamination = OfficerState.Rookie.Contamination;
        Upgrades.Clear();
        Grades.Clear();
    }

    /// <summary>Back to "not started".</summary>
    public void Reset()
    {
        Start(1);
        Seed = 0;
    }

    /// <summary>Owned level of an upgrade.</summary>
    /// <param name="kind">Which one.</param>
    public int LevelOf(UpgradeKind kind) => Upgrades.GetValueOrDefault(kind);

    /// <summary>Price of the next level, or null if there is none or it is not for sale yet.</summary>
    /// <param name="upgrade">Which one.</param>
    public int? NextPrice(Upgrade upgrade) =>
        NextShift >= upgrade.AvailableFrom && LevelOf(upgrade.Kind) < upgrade.MaxLevel
            ? upgrade.Prices[LevelOf(upgrade.Kind)]
            : null;

    /// <summary>Buys the next level of an upgrade.</summary>
    /// <param name="upgrade">Which one.</param>
    /// <returns>False if it is not for sale or too expensive.</returns>
    public bool Buy(Upgrade upgrade)
    {
        if (NextPrice(upgrade) is not { } price || price > Credits)
        {
            return false;
        }

        Credits -= price;
        Upgrades[upgrade.Kind] = LevelOf(upgrade.Kind) + 1;
        return true;
    }

    /// <summary>Numbers of the next shift, upgrades included.</summary>
    public ShiftRules NextRules() => UpgradeCatalog.Apply(ShiftCatalog.Get(NextShift), LevelOf);

    /// <summary>Seed of the next shift. Primes keep shifts and attempts from sharing seeds.</summary>
    public int NextSeed() => unchecked(Seed * 31 + NextShift * 7919 + Attempt * 104729);

    /// <summary>Records the end of the current shift.</summary>
    /// <param name="result">How it went.</param>
    public void Finish(ShiftResult result)
    {
        if (result.Outcome != ShiftOutcome.Completed)
        {
            // Nothing else changes: the shift starts again with the same meters.
            Attempt++;
            return;
        }

        Credits = result.State.Credits;
        Trust = result.State.Trust;
        Contamination = result.State.Contamination;
        Grades.Add(result.Grade);
        NextShift++;
        Attempt = 0;

        if (!IsFinished)
        {
            // A night of rest: the cleaning crew halves the contamination and memories fade.
            Trust = Math.Max(Trust, MinStartingTrust);
            Contamination /= 2;
        }
    }

    /// <summary>Fixes values that may have been hand-edited or saved by another version.</summary>
    public void Sanitize()
    {
        NextShift = Math.Clamp(NextShift, 1, ShiftCatalog.Count + 1);
        Attempt = Math.Max(0, Attempt);
        Credits = Math.Clamp(Credits, 0, 99999);
        Trust = Math.Clamp(Trust, IsFinished ? 1 : MinStartingTrust, OfficerState.Max);
        Contamination = Math.Clamp(Contamination, 0, OfficerState.Max - 1);

        Upgrades = (Upgrades ?? new Dictionary<UpgradeKind, int>())
            .Where(pair => Enum.IsDefined(pair.Key) && pair.Value > 0)
            .ToDictionary(pair => pair.Key, pair => Math.Min(pair.Value, UpgradeCatalog.Get(pair.Key).MaxLevel));
        Grades = (Grades ?? new List<ShiftGrade>()).Where(Enum.IsDefined).Take(NextShift - 1).ToList();
    }
}

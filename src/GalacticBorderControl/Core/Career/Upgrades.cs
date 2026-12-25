using System;
using System.Collections.Generic;
using System.Linq;

namespace GalacticBorderControl.Core.Career;

/// <summary>Equipment the officer pays for out of pocket, as usual.</summary>
public enum UpgradeKind
{
    /// <summary>More scanner energy.</summary>
    Battery,

    /// <summary>Cheaper scans.</summary>
    Lens,

    /// <summary>The scale marks weight differences.</summary>
    SmartScale,

    /// <summary>The lamp marks seal differences.</summary>
    SealLamp,

    /// <summary>A longer shift.</summary>
    Coffee,

    /// <summary>Mistakes cost less trust.</summary>
    Lawyer,
}

/// <summary>An upgrade for sale.</summary>
/// <param name="Kind">Which one; also the translation key.</param>
/// <param name="Prices">Price of each level; the length is the number of levels.</param>
/// <param name="AvailableFrom">First career shift in which it is useful, and therefore for sale.</param>
public sealed record Upgrade(UpgradeKind Kind, IReadOnlyList<int> Prices, int AvailableFrom)
{
    /// <summary>Number of levels.</summary>
    public int MaxLevel => Prices.Count;
}

/// <summary>The upgrade table and what each level does.</summary>
public static class UpgradeCatalog
{
    /// <summary>Every upgrade, in shop order.</summary>
    public static IReadOnlyList<Upgrade> All { get; } = new[]
    {
        new Upgrade(UpgradeKind.Coffee, new[] { 60, 110 }, AvailableFrom: 2),
        new Upgrade(UpgradeKind.Lawyer, new[] { 90, 150 }, AvailableFrom: 2),
        new Upgrade(UpgradeKind.SmartScale, new[] { 120 }, AvailableFrom: 4),
        new Upgrade(UpgradeKind.Battery, new[] { 70, 120 }, AvailableFrom: 5),
        new Upgrade(UpgradeKind.Lens, new[] { 80, 130 }, AvailableFrom: 5),
        new Upgrade(UpgradeKind.SealLamp, new[] { 140 }, AvailableFrom: 6),
    };

    /// <summary>Finds an upgrade.</summary>
    /// <param name="kind">Which one.</param>
    public static Upgrade Get(UpgradeKind kind) => All.Single(upgrade => upgrade.Kind == kind);

    /// <summary>Applies the owned levels to the numbers of a shift.</summary>
    /// <param name="rules">Rules before upgrades.</param>
    /// <param name="levelOf">Owned level of each upgrade (0 = not owned).</param>
    public static ShiftRules Apply(ShiftRules rules, Func<UpgradeKind, int> levelOf) => rules with
    {
        EnergyCapacity = rules.EnergyCapacity + 25 * levelOf(UpgradeKind.Battery),
        ScanCost = rules.ScanCost - 5 * levelOf(UpgradeKind.Lens),
        HighlightsWeight = levelOf(UpgradeKind.SmartScale) > 0,
        HighlightsSeal = levelOf(UpgradeKind.SealLamp) > 0,
        ClockSeconds = rules.HasClock ? rules.ClockSeconds + 20f * levelOf(UpgradeKind.Coffee) : 0f,
        TrustPenalty = rules.TrustPenalty - levelOf(UpgradeKind.Lawyer),
    };
}

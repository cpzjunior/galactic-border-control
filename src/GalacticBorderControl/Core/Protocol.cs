using System;
using System.Collections.Generic;
using System.Linq;

namespace GalacticBorderControl.Core;

/// <summary>
/// The quarantine rules. Each career shift adds the next one, so the enum order is also the
/// order in which the player learns them.
/// </summary>
public enum ProtocolRule
{
    /// <summary>Alien technology going to Earth is confiscated.</summary>
    AlienTech,

    /// <summary>The item in the crate must be the declared one.</summary>
    ItemMatches,

    /// <summary>Violent culture leaving Earth is confiscated.</summary>
    ViolentCulture,

    /// <summary>The scale must show the declared weight.</summary>
    WeightMatches,

    /// <summary>Contraband may hide under a false bottom; overweight crates deserve a scan.</summary>
    HiddenContraband,

    /// <summary>The seal on the crate must be the declared one.</summary>
    SealMatches,

    /// <summary>Nothing from the port of the day gets through.</summary>
    Embargo,

    /// <summary>The port printed on the crate must be the declared one.</summary>
    PortMatches,

    /// <summary>Diplomatic cargo is stopped only for contraband.</summary>
    DiplomaticPouch,

    /// <summary>One harmless item of the day is suddenly not welcome.</summary>
    BannedItem,
}

/// <summary>The three stamps on the desk.</summary>
public enum Decision
{
    /// <summary>Everything is in order: let it through.</summary>
    Approve,

    /// <summary>Contraband: take it.</summary>
    Confiscate,

    /// <summary>No contraband, but the paperwork or the rules of the day say no: send it back.</summary>
    Return,
}

/// <summary>The rules in force during a shift.</summary>
/// <param name="Rules">Active rules.</param>
/// <param name="EmbargoedPort">Port of the day, when <see cref="ProtocolRule.Embargo"/> is active.</param>
/// <param name="BannedItem">Item of the day, when <see cref="ProtocolRule.BannedItem"/> is active.</param>
public sealed record Protocol(IReadOnlyList<ProtocolRule> Rules, string? EmbargoedPort, ItemKind? BannedItem)
{
    /// <summary>The first <paramref name="level"/> rules, which is what career shift number <paramref name="level"/> uses.</summary>
    /// <param name="level">1 to <see cref="MaxLevel"/>.</param>
    public static IReadOnlyList<ProtocolRule> RulesUpTo(int level) =>
        Enum.GetValues<ProtocolRule>().Take(Math.Clamp(level, 1, MaxLevel)).ToArray();

    /// <summary>Number of rules, and therefore of career shifts.</summary>
    public static int MaxLevel { get; } = Enum.GetValues<ProtocolRule>().Length;

    /// <summary>True if a rule is in force.</summary>
    /// <param name="rule">Which rule.</param>
    public bool Has(ProtocolRule rule) => Rules.Contains(rule);
}

/// <summary>The right answer for a cargo, and the rule that explains it.</summary>
/// <param name="Decision">The stamp the Command expects.</param>
/// <param name="Reason">The rule that decides, or null when nothing was wrong at all.</param>
public sealed record Verdict(Decision Decision, ProtocolRule? Reason);

/// <summary>
/// The rulebook as a pure function: the same cargo and protocol always give the same verdict.
/// The shift, the citations, the simulated officers and the tests all ask this one place.
/// </summary>
public static class Inspector
{
    // Paperwork problems in the order in which they are reported when a cargo has several.
    private static readonly ProtocolRule[] ReturnRules =
    {
        ProtocolRule.BannedItem, ProtocolRule.Embargo, ProtocolRule.ItemMatches,
        ProtocolRule.PortMatches, ProtocolRule.WeightMatches, ProtocolRule.SealMatches,
    };

    /// <summary>Decides what should happen to a cargo.</summary>
    /// <param name="cargo">The cargo, including what only a scan reveals.</param>
    /// <param name="protocol">Rules in force.</param>
    public static Verdict Judge(Cargo cargo, Protocol protocol)
    {
        // 1. Contraband beats everything, even a diplomatic pouch.
        if (ContrabandRule(cargo.VisibleItem, cargo.Direction, protocol) is { } visible)
        {
            return new Verdict(Decision.Confiscate, visible);
        }

        if (cargo.HiddenItem is not null && protocol.Has(ProtocolRule.HiddenContraband))
        {
            return new Verdict(Decision.Confiscate, ProtocolRule.HiddenContraband);
        }

        // 2. Paperwork problems send the ship back, unless a diplomat signed them.
        ProtocolRule? problem = null;
        foreach (var rule in ReturnRules)
        {
            if (Breaks(cargo, rule, protocol))
            {
                problem = rule;
                break;
            }
        }

        if (problem is null)
        {
            return new Verdict(Decision.Approve, null);
        }

        return cargo.Declared.Diplomatic && protocol.Has(ProtocolRule.DiplomaticPouch)
            ? new Verdict(Decision.Approve, ProtocolRule.DiplomaticPouch)
            : new Verdict(Decision.Return, problem);
    }

    /// <summary>The rule that makes an item contraband in a direction, or null if it may travel.</summary>
    /// <param name="item">The item.</param>
    /// <param name="direction">Where it is going.</param>
    /// <param name="protocol">Rules in force.</param>
    public static ProtocolRule? ContrabandRule(ItemKind item, CargoDirection direction, Protocol protocol) =>
        (ItemCatalog.Get(item).Class, direction) switch
        {
            (ItemClass.AlienTech, CargoDirection.ToEarth) when protocol.Has(ProtocolRule.AlienTech) => ProtocolRule.AlienTech,
            (ItemClass.ViolentCulture, CargoDirection.FromEarth) when protocol.Has(ProtocolRule.ViolentCulture) => ProtocolRule.ViolentCulture,
            _ => null,
        };

    /// <summary>True if a cargo breaks one of the "send it back" rules. Rules not in force are never broken.</summary>
    /// <param name="cargo">The cargo.</param>
    /// <param name="rule">Which rule.</param>
    /// <param name="protocol">Rules in force.</param>
    public static bool Breaks(Cargo cargo, ProtocolRule rule, Protocol protocol) => protocol.Has(rule) && rule switch
    {
        ProtocolRule.ItemMatches => cargo.VisibleItem != cargo.Declared.Item,
        ProtocolRule.WeightMatches => cargo.ScaleKg != cargo.Declared.WeightKg,
        ProtocolRule.SealMatches => cargo.CrateSeal != cargo.Declared.Seal,
        ProtocolRule.PortMatches => cargo.CratePort != cargo.Declared.Port,
        ProtocolRule.Embargo => cargo.CratePort == protocol.EmbargoedPort || cargo.Declared.Port == protocol.EmbargoedPort,
        ProtocolRule.BannedItem => cargo.VisibleItem == protocol.BannedItem,
        _ => false,
    };
}

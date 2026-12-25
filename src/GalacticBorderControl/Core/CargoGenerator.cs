using System;
using System.Collections.Generic;
using System.Linq;

namespace GalacticBorderControl.Core;

/// <summary>
/// Builds the ships of a shift from a seed. Each cargo starts perfectly clean and then gets at
/// most one planned fault, so the generator always knows the right answer, and a test can check
/// that <see cref="Inspector"/> agrees for thousands of seeds.
/// </summary>
public sealed class CargoGenerator
{
    /// <summary>Smallest difference of a wrong weight, in kg: visible at a glance, never a rounding doubt.</summary>
    public const int MinWeightGapKg = 3;

    private readonly Random _random;
    private readonly Protocol _protocol;
    private readonly Queue<string> _ships;

    /// <summary>Creates a generator.</summary>
    /// <param name="random">Seeded source of randomness, shared with the rest of the shift.</param>
    /// <param name="protocol">Rules in force.</param>
    public CargoGenerator(Random random, Protocol protocol)
    {
        _random = random;
        _protocol = protocol;
        _ships = new Queue<string>(Names.Ships.OrderBy(_ => _random.Next()));
    }

    /// <summary>Picks the port and the item of the day for a set of rules.</summary>
    /// <param name="random">Seeded source of randomness.</param>
    /// <param name="rules">Active rules.</param>
    public static Protocol CreateProtocol(Random random, IReadOnlyList<ProtocolRule> rules)
    {
        var harmless = ItemCatalog.OfClass(ItemClass.AlienGoods).Concat(ItemCatalog.OfClass(ItemClass.HumanGoods)).ToArray();
        return new Protocol(
            rules,
            rules.Contains(ProtocolRule.Embargo) ? Pick(random, Names.AlienPorts) : null,
            rules.Contains(ProtocolRule.BannedItem) ? Pick(random, harmless) : null);
    }

    /// <summary>
    /// Plans the faults of a whole shift before any ship exists. The newest rule always shows up
    /// at least twice, once early: a rule the player just read about must be practiced.
    /// </summary>
    /// <param name="count">Number of ships.</param>
    /// <param name="faultChance">Chance of a fault on every other ship.</param>
    /// <returns>One entry per ship: the rule that decides it, or null for a clean ship.</returns>
    public IReadOnlyList<ProtocolRule?> PlanFaults(int count, float faultChance)
    {
        var plan = new ProtocolRule?[count];
        for (var i = 0; i < count; i++)
        {
            plan[i] = _random.NextDouble() < faultChance ? PickFault() : null;
        }

        var newest = _protocol.Rules[^1];
        if (count >= 4)
        {
            plan[0] = null;
            plan[_random.Next(1, 3)] = newest;
            plan[_random.Next(count / 2 + 1, count)] = newest;
        }

        return plan;
    }

    /// <summary>Builds one ship.</summary>
    /// <param name="fault">The rule that must decide this cargo, or null for a clean one.</param>
    public Cargo Create(ProtocolRule? fault)
    {
        var cargo = Clean(DirectionFor(fault));
        return fault switch
        {
            null => cargo,
            ProtocolRule.AlienTech => WithVisibleContraband(cargo, ItemClass.AlienTech),
            ProtocolRule.ViolentCulture => WithVisibleContraband(cargo, ItemClass.ViolentCulture),
            ProtocolRule.HiddenContraband => WithHiddenContraband(cargo),
            ProtocolRule.DiplomaticPouch => WithForgivenPaperwork(cargo),
            _ => WithPaperworkFault(Undiplomatic(cargo), fault.Value),
        };
    }

    /// <summary>Contraband is picked twice as often as each paperwork problem: it is the point of the job.</summary>
    private ProtocolRule PickFault()
    {
        var weighted = _protocol.Rules
            .SelectMany(rule => Enumerable.Repeat(rule, IsContraband(rule) ? 2 : 1))
            .ToArray();
        return Pick(_random, weighted);
    }

    /// <summary>True for the rules that end in a confiscation.</summary>
    private static bool IsContraband(ProtocolRule rule) =>
        rule is ProtocolRule.AlienTech or ProtocolRule.ViolentCulture or ProtocolRule.HiddenContraband;

    /// <summary>Some faults only make sense in one direction; the rest use any direction in force.</summary>
    private CargoDirection DirectionFor(ProtocolRule? fault)
    {
        switch (fault)
        {
            case ProtocolRule.AlienTech:
            case ProtocolRule.Embargo:
                return CargoDirection.ToEarth;
            case ProtocolRule.ViolentCulture:
                return CargoDirection.FromEarth;
            case ProtocolRule.BannedItem:
                return ItemCatalog.Get(_protocol.BannedItem!.Value).Class == ItemClass.AlienGoods
                    ? CargoDirection.ToEarth
                    : CargoDirection.FromEarth;
            default:
                // Ships leave Earth only after the player knows what to look for on them.
                return _protocol.Has(ProtocolRule.ViolentCulture) && _random.Next(2) == 0
                    ? CargoDirection.FromEarth
                    : CargoDirection.ToEarth;
        }
    }

    /// <summary>A ship on which every claim equals the facts.</summary>
    private Cargo Clean(CargoDirection direction)
    {
        var item = PickHarmless(direction, except: null);
        var port = PickPort(direction, except: null);
        var spec = ItemCatalog.Get(item);
        var weight = _random.Next(spec.MinKg, spec.MaxKg + 1);
        var seal = NewSeal();
        var diplomatic = _protocol.Has(ProtocolRule.DiplomaticPouch) && _random.Next(8) == 0;

        return new Cargo(
            _ships.Dequeue(), direction, new Manifest(item, port, weight, seal, diplomatic),
            item, port, weight, seal, HiddenItem: null,
            CaptainLook: _random.Next(), CaptainLine: _random.Next(Cargo.CaptainLines));
    }

    /// <summary>Puts contraband in plain sight. Some captains declare it honestly, bless them.</summary>
    private Cargo WithVisibleContraband(Cargo cargo, ItemClass itemClass)
    {
        var item = Pick(_random, ItemCatalog.OfClass(itemClass));

        // A lie on the manifest would confuse the player before the rule about lies exists.
        var honest = !_protocol.Has(ProtocolRule.ItemMatches) || _random.Next(3) == 0;
        if (!honest)
        {
            return cargo with { VisibleItem = item };
        }

        var spec = ItemCatalog.Get(item);
        var weight = _random.Next(spec.MinKg, spec.MaxKg + 1);
        return cargo with
        {
            VisibleItem = item,
            ScaleKg = weight,
            Declared = cargo.Declared with { Item = item, WeightKg = weight },
        };
    }

    /// <summary>Hides contraband under harmless goods. The extra weight is always there as a clue.</summary>
    private Cargo WithHiddenContraband(Cargo cargo)
    {
        var itemClass = cargo.Direction == CargoDirection.ToEarth ? ItemClass.AlienTech : ItemClass.ViolentCulture;
        return cargo with
        {
            HiddenItem = Pick(_random, ItemCatalog.OfClass(itemClass)),
            ScaleKg = cargo.ScaleKg + WeightGap(cargo.ScaleKg),
        };
    }

    /// <summary>A diplomat with sloppy paperwork: the trap is stamping "return".</summary>
    private Cargo WithForgivenPaperwork(Cargo cargo)
    {
        var faults = new[] { ProtocolRule.ItemMatches, ProtocolRule.WeightMatches, ProtocolRule.SealMatches, ProtocolRule.PortMatches }
            .Where(_protocol.Has)
            .ToArray();
        var diplomatic = cargo with { Declared = cargo.Declared with { Diplomatic = true } };
        return WithPaperworkFault(diplomatic, Pick(_random, faults));
    }

    /// <summary>Applies one "send it back" problem.</summary>
    private Cargo WithPaperworkFault(Cargo cargo, ProtocolRule fault)
    {
        switch (fault)
        {
            case ProtocolRule.ItemMatches:
                return cargo with { VisibleItem = PickHarmless(cargo.Direction, cargo.Declared.Item) };

            case ProtocolRule.WeightMatches:
                var gap = WeightGap(cargo.ScaleKg);
                return cargo with { ScaleKg = _random.Next(5) < 3 ? cargo.ScaleKg + gap : cargo.ScaleKg - gap };

            case ProtocolRule.SealMatches:
                return cargo with { CrateSeal = Tamper(cargo.CrateSeal) };

            case ProtocolRule.PortMatches:
                return cargo with { CratePort = PickPort(cargo.Direction, cargo.CratePort) };

            case ProtocolRule.Embargo:
                var port = _protocol.EmbargoedPort!;
                return cargo with { CratePort = port, Declared = cargo.Declared with { Port = port } };

            case ProtocolRule.BannedItem:
                var item = _protocol.BannedItem!.Value;
                return cargo with { VisibleItem = item, Declared = cargo.Declared with { Item = item } };

            default:
                throw new ArgumentOutOfRangeException(nameof(fault), fault, "Not a paperwork rule.");
        }
    }

    /// <summary>Removes the diplomatic mark, which would forgive the fault about to be added.</summary>
    private static Cargo Undiplomatic(Cargo cargo) =>
        cargo with { Declared = cargo.Declared with { Diplomatic = false } };

    /// <summary>A difference of 20% to 45% of the weight, at least <see cref="MinWeightGapKg"/>.</summary>
    private int WeightGap(int weight) =>
        Math.Max(MinWeightGapKg, (int)MathF.Round(weight * (0.2f + 0.25f * (float)_random.NextDouble())));

    /// <summary>A harmless item that may travel in a direction and is not banned today.</summary>
    private ItemKind PickHarmless(CargoDirection direction, ItemKind? except)
    {
        var goods = direction == CargoDirection.ToEarth ? ItemClass.AlienGoods : ItemClass.HumanGoods;
        return Pick(_random, ItemCatalog.OfClass(goods).Where(item => item != except && item != _protocol.BannedItem).ToArray());
    }

    /// <summary>A port on the right side of the quarantine that is not under embargo.</summary>
    private string PickPort(CargoDirection direction, string? except)
    {
        var ports = direction == CargoDirection.ToEarth ? Names.AlienPorts : Names.EarthPorts;
        return Pick(_random, ports.Where(port => port != except && port != _protocol.EmbargoedPort).ToArray());
    }

    /// <summary>
    /// A seal such as "KX-4827". Letters and digits that look alike in small print (I, O, S, B,
    /// 0, 1, 5, 8) are left out: the game tests attention, not eyesight.
    /// </summary>
    private string NewSeal()
    {
        const string letters = "ACEFHJKLMNPRTUVXYZ";
        const string digits = "234679";
        return string.Concat(
            letters[_random.Next(letters.Length)], letters[_random.Next(letters.Length)], "-",
            digits[_random.Next(digits.Length)], digits[_random.Next(digits.Length)])
            + digits[_random.Next(digits.Length)] + digits[_random.Next(digits.Length)];
    }

    /// <summary>Changes one digit of a seal.</summary>
    private string Tamper(string seal)
    {
        const string digits = "234679";
        var characters = seal.ToCharArray();
        var index = _random.Next(3, characters.Length);
        var options = digits.Where(digit => digit != characters[index]).ToArray();
        characters[index] = options[_random.Next(options.Length)];
        return new string(characters);
    }

    /// <summary>A random element.</summary>
    private static T Pick<T>(Random random, IReadOnlyList<T> options) => options[random.Next(options.Count)];
}

using System;
using System.Linq;
using GalacticBorderControl.Core;
using Xunit;

namespace GalacticBorderControl.Tests;

public class InspectorTests
{
    private static readonly Protocol Everything =
        new(Protocol.RulesUpTo(Protocol.MaxLevel), EmbargoedPort: "Glorp Minor", BannedItem: ItemKind.RubberDuck);

    /// <summary>A cargo with nothing wrong; each test breaks exactly what it wants to check.</summary>
    private static readonly Cargo Clean = new(
        "Paperweight", CargoDirection.ToEarth,
        new Manifest(ItemKind.NebulaTea, "Vega Nine", 20, "KX-2346", Diplomatic: false),
        ItemKind.NebulaTea, "Vega Nine", 20, "KX-2346", HiddenItem: null, CaptainLook: 1, CaptainLine: 0);

    private static Cargo Diplomatic(Cargo cargo) => cargo with { Declared = cargo.Declared with { Diplomatic = true } };

    [Fact]
    public void Clean_cargo_is_approved_without_a_reason()
    {
        Assert.Equal(new Verdict(Decision.Approve, null), Inspector.Judge(Clean, Everything));
    }

    [Fact]
    public void Technology_is_contraband_only_towards_earth()
    {
        var tech = Clean with { VisibleItem = ItemKind.PocketBlackHole };

        Assert.Equal(new Verdict(Decision.Confiscate, ProtocolRule.AlienTech), Inspector.Judge(tech, Everything));
        Assert.NotEqual(Decision.Confiscate, Inspector.Judge(tech with { Direction = CargoDirection.FromEarth }, Everything).Decision);
    }

    [Fact]
    public void Violent_culture_is_contraband_only_away_from_earth()
    {
        var culture = Clean with { VisibleItem = ItemKind.BoardGame, Direction = CargoDirection.FromEarth };

        Assert.Equal(new Verdict(Decision.Confiscate, ProtocolRule.ViolentCulture), Inspector.Judge(culture, Everything));
        Assert.NotEqual(Decision.Confiscate, Inspector.Judge(culture with { Direction = CargoDirection.ToEarth }, Everything).Decision);
    }

    [Fact]
    public void Each_paperwork_problem_sends_the_ship_back_with_its_own_reason()
    {
        var cases = new (Cargo Cargo, ProtocolRule Reason)[]
        {
            (Clean with { VisibleItem = ItemKind.MoonCheese }, ProtocolRule.ItemMatches),
            (Clean with { ScaleKg = 25 }, ProtocolRule.WeightMatches),
            (Clean with { ScaleKg = 15 }, ProtocolRule.WeightMatches),
            (Clean with { CrateSeal = "KX-2347" }, ProtocolRule.SealMatches),
            (Clean with { CratePort = "New Blorb" }, ProtocolRule.PortMatches),
            (Clean with { CratePort = "Glorp Minor", Declared = Clean.Declared with { Port = "Glorp Minor" } }, ProtocolRule.Embargo),
            (Clean with { VisibleItem = ItemKind.RubberDuck, Declared = Clean.Declared with { Item = ItemKind.RubberDuck } }, ProtocolRule.BannedItem),
        };

        foreach (var (cargo, reason) in cases)
        {
            Assert.Equal(new Verdict(Decision.Return, reason), Inspector.Judge(cargo, Everything));
        }
    }

    [Fact]
    public void Diplomats_are_forgiven_everything_except_contraband()
    {
        var sloppy = Diplomatic(Clean with { ScaleKg = 30, CrateSeal = "KX-9999", CratePort = "New Blorb" });

        Assert.Equal(new Verdict(Decision.Approve, ProtocolRule.DiplomaticPouch), Inspector.Judge(sloppy, Everything));
        Assert.Equal(Decision.Confiscate, Inspector.Judge(sloppy with { HiddenItem = ItemKind.WeatherRemote }, Everything).Decision);
        Assert.Equal(Decision.Confiscate, Inspector.Judge(sloppy with { VisibleItem = ItemKind.WeatherRemote }, Everything).Decision);
    }

    [Fact]
    public void Contraband_beats_paperwork()
    {
        var both = Clean with { HiddenItem = ItemKind.CloningLunchbox, ScaleKg = 40, CrateSeal = "KX-9999" };

        Assert.Equal(new Verdict(Decision.Confiscate, ProtocolRule.HiddenContraband), Inspector.Judge(both, Everything));
    }

    [Fact]
    public void Rules_that_are_not_in_force_are_never_broken()
    {
        var firstDay = new Protocol(Protocol.RulesUpTo(1), null, null);
        var messy = Clean with { ScaleKg = 99, CrateSeal = "?", CratePort = "?", VisibleItem = ItemKind.MoonCheese };

        Assert.Equal(new Verdict(Decision.Approve, null), Inspector.Judge(messy, firstDay));
    }

    [Fact]
    public void Every_item_has_facts_and_every_class_has_variety()
    {
        foreach (var kind in Enum.GetValues<ItemKind>())
        {
            Assert.Equal(kind, ItemCatalog.Get(kind).Kind);
        }

        // Report questions need three different items of the same class.
        Assert.All(Enum.GetValues<ItemClass>(), itemClass => Assert.True(ItemCatalog.OfClass(itemClass).Count >= 3));
    }
}

public class CargoGeneratorTests
{
    [Fact]
    public void The_planned_fault_is_always_the_one_the_inspector_finds()
    {
        // The heart of the game: a cargo without a clear right answer would be unfair.
        for (var level = 1; level <= Protocol.MaxLevel; level++)
        {
            for (var seed = 0; seed < 300; seed++)
            {
                var random = new Random(seed);
                var protocol = CargoGenerator.CreateProtocol(random, Protocol.RulesUpTo(level));
                var generator = new CargoGenerator(random, protocol);

                foreach (var fault in generator.PlanFaults(20, 0.6f))
                {
                    var cargo = generator.Create(fault);
                    var verdict = Inspector.Judge(cargo, protocol);
                    Assert.True(verdict.Reason == fault, $"level {level}, seed {seed}: planned {fault}, got {verdict}, {cargo}");
                }
            }
        }
    }

    [Fact]
    public void Hidden_contraband_always_leaves_a_clue_on_the_scale()
    {
        var random = new Random(5);
        var protocol = CargoGenerator.CreateProtocol(random, Protocol.RulesUpTo(Protocol.MaxLevel));
        var generator = new CargoGenerator(random, protocol);

        for (var i = 0; i < 28; i++)
        {
            var cargo = generator.Create(ProtocolRule.HiddenContraband);
            Assert.True(cargo.ScaleKg >= cargo.Declared.WeightKg + CargoGenerator.MinWeightGapKg);
        }
    }

    [Fact]
    public void The_newest_rule_shows_up_at_least_twice_and_the_first_ship_is_clean()
    {
        for (var level = 1; level <= Protocol.MaxLevel; level++)
        {
            for (var seed = 0; seed < 100; seed++)
            {
                var protocol = CargoGenerator.CreateProtocol(new Random(seed), Protocol.RulesUpTo(level));
                var plan = new CargoGenerator(new Random(seed), protocol).PlanFaults(8, 0f);

                Assert.Null(plan[0]);
                Assert.Equal(2, plan.Count(fault => fault == protocol.Rules[^1]));
                Assert.Contains(protocol.Rules[^1], plan.Take(3).Where(fault => fault is not null).Select(fault => fault!.Value));
            }
        }
    }

    [Fact]
    public void Ship_names_do_not_repeat_even_in_the_longest_shift()
    {
        var longest = Settings.DutySettings.ShipOptions.Max();
        Assert.True(Names.Ships.Distinct().Count() == Names.Ships.Count && Names.Ships.Count >= longest);
    }
}

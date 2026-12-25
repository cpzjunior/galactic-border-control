using System;
using System.Collections.Generic;
using System.Linq;

namespace GalacticBorderControl.Core;

/// <summary>What the Intergalactic Command thinks of an item. The class, not the item, decides the rules.</summary>
public enum ItemClass
{
    /// <summary>Harmless goods made by aliens. They may travel to Earth.</summary>
    AlienGoods,

    /// <summary>Alien technology. Humans would turn it into a weapon before lunch.</summary>
    AlienTech,

    /// <summary>Harmless goods made by humans. They may leave Earth.</summary>
    HumanGoods,

    /// <summary>Violent human culture. It must never reach the galaxy.</summary>
    ViolentCulture,
}

/// <summary>Everything that can be inside a crate.</summary>
public enum ItemKind
{
    /// <summary>Alien goods: tea brewed in a nebula.</summary>
    NebulaTea,

    /// <summary>Alien goods: cheese from a moon (not that one).</summary>
    MoonCheese,

    /// <summary>Alien goods: moss that hums.</summary>
    SingingMoss,

    /// <summary>Alien goods: a set of eight socks.</summary>
    EightSocks,

    /// <summary>Alien goods: soap made of meteorite.</summary>
    MeteorSoap,

    /// <summary>Alien goods: pickles in a jar.</summary>
    CosmicPickles,

    /// <summary>Alien technology: a black hole that fits in a pocket.</summary>
    PocketBlackHole,

    /// <summary>Alien technology: boots that ignore gravity.</summary>
    AntigravityBoots,

    /// <summary>Alien technology: a toothbrush with a plasma blade.</summary>
    PlasmaToothbrush,

    /// <summary>Alien technology: a toaster that reads minds.</summary>
    TelepathicToaster,

    /// <summary>Alien technology: a remote control for the weather.</summary>
    WeatherRemote,

    /// <summary>Alien technology: a lunchbox that clones its content.</summary>
    CloningLunchbox,

    /// <summary>Human goods: a rubber duck.</summary>
    RubberDuck,

    /// <summary>Human goods: a garden gnome.</summary>
    GardenGnome,

    /// <summary>Human goods: a wool scarf.</summary>
    WoolScarf,

    /// <summary>Human goods: a fern in a pot.</summary>
    PottedFern,

    /// <summary>Human goods: an accordion. Unpleasant, but legal.</summary>
    Accordion,

    /// <summary>Human goods: canned beans.</summary>
    CannedBeans,

    /// <summary>Violent culture: a box of action movies.</summary>
    ActionMovies,

    /// <summary>Violent culture: an encyclopedia of wars.</summary>
    WarEncyclopedia,

    /// <summary>Violent culture: toy soldiers.</summary>
    ToySoldiers,

    /// <summary>Violent culture: a printed comment section.</summary>
    CommentSection,

    /// <summary>Violent culture: boxing gloves.</summary>
    BoxingGloves,

    /// <summary>Violent culture: a board game that ends friendships.</summary>
    BoardGame,
}

/// <summary>The fixed facts about an item.</summary>
/// <param name="Kind">Which item.</param>
/// <param name="Class">How the Command classifies it.</param>
/// <param name="MinKg">Lightest crate of this item.</param>
/// <param name="MaxKg">Heaviest crate of this item.</param>
public sealed record ItemSpec(ItemKind Kind, ItemClass Class, int MinKg, int MaxKg);

/// <summary>
/// The item table. Rules never mention a single item: they ask for its class, so a new item
/// is one more row here (plus its art and its name in every language).
/// </summary>
public static class ItemCatalog
{
    private static readonly Dictionary<ItemKind, ItemSpec> Specs = new[]
    {
        new ItemSpec(ItemKind.NebulaTea, ItemClass.AlienGoods, 12, 30),
        new ItemSpec(ItemKind.MoonCheese, ItemClass.AlienGoods, 20, 60),
        new ItemSpec(ItemKind.SingingMoss, ItemClass.AlienGoods, 12, 28),
        new ItemSpec(ItemKind.EightSocks, ItemClass.AlienGoods, 12, 24),
        new ItemSpec(ItemKind.MeteorSoap, ItemClass.AlienGoods, 24, 70),
        new ItemSpec(ItemKind.CosmicPickles, ItemClass.AlienGoods, 20, 50),
        new ItemSpec(ItemKind.PocketBlackHole, ItemClass.AlienTech, 30, 90),
        new ItemSpec(ItemKind.AntigravityBoots, ItemClass.AlienTech, 12, 20),
        new ItemSpec(ItemKind.PlasmaToothbrush, ItemClass.AlienTech, 12, 22),
        new ItemSpec(ItemKind.TelepathicToaster, ItemClass.AlienTech, 16, 36),
        new ItemSpec(ItemKind.WeatherRemote, ItemClass.AlienTech, 12, 20),
        new ItemSpec(ItemKind.CloningLunchbox, ItemClass.AlienTech, 14, 30),
        new ItemSpec(ItemKind.RubberDuck, ItemClass.HumanGoods, 12, 20),
        new ItemSpec(ItemKind.GardenGnome, ItemClass.HumanGoods, 20, 50),
        new ItemSpec(ItemKind.WoolScarf, ItemClass.HumanGoods, 12, 24),
        new ItemSpec(ItemKind.PottedFern, ItemClass.HumanGoods, 16, 40),
        new ItemSpec(ItemKind.Accordion, ItemClass.HumanGoods, 18, 36),
        new ItemSpec(ItemKind.CannedBeans, ItemClass.HumanGoods, 24, 70),
        new ItemSpec(ItemKind.ActionMovies, ItemClass.ViolentCulture, 14, 36),
        new ItemSpec(ItemKind.WarEncyclopedia, ItemClass.ViolentCulture, 40, 90),
        new ItemSpec(ItemKind.ToySoldiers, ItemClass.ViolentCulture, 12, 26),
        new ItemSpec(ItemKind.CommentSection, ItemClass.ViolentCulture, 50, 99),
        new ItemSpec(ItemKind.BoxingGloves, ItemClass.ViolentCulture, 12, 28),
        new ItemSpec(ItemKind.BoardGame, ItemClass.ViolentCulture, 12, 30),
    }.ToDictionary(spec => spec.Kind);

    /// <summary>The facts about an item.</summary>
    /// <param name="kind">Which item.</param>
    public static ItemSpec Get(ItemKind kind) => Specs[kind];

    /// <summary>Every item of a class, in declaration order (so seeded picks are stable).</summary>
    /// <param name="itemClass">Which class.</param>
    public static IReadOnlyList<ItemKind> OfClass(ItemClass itemClass) =>
        Enum.GetValues<ItemKind>().Where(kind => Specs[kind].Class == itemClass).ToArray();
}

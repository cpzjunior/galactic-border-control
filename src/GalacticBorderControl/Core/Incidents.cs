using System;
using System.Collections.Generic;
using System.Linq;

namespace GalacticBorderControl.Core;

/// <summary>The unlikely situations of the job.</summary>
public enum IncidentKind
{
    /// <summary>The coffee machine broke. A real emergency.</summary>
    CoffeeMachine,

    /// <summary>Protesters block the dock.</summary>
    Protest,

    /// <summary>A solar flare is about to hit the station.</summary>
    SolarFlare,

    /// <summary>An inspector inspects the inspection.</summary>
    SurpriseVisit,

    /// <summary>A crate ran away.</summary>
    EscapedCrate,

    /// <summary>The station ran out of forms.</summary>
    FormShortage,

    /// <summary>A human pointed a telescope at the station.</summary>
    Telescope,

    /// <summary>A captain offers a bribe.</summary>
    Bribe,
}

/// <summary>What a choice changes. Negative numbers are costs.</summary>
/// <param name="Credits">Money.</param>
/// <param name="Energy">Scanner energy.</param>
/// <param name="Trust">Trust of the Command.</param>
/// <param name="Contamination">Contamination (positive is bad).</param>
/// <param name="Seconds">Time left on the shift clock.</param>
public sealed record Effects(int Credits = 0, int Energy = 0, int Trust = 0, int Contamination = 0, int Seconds = 0)
{
    /// <summary>
    /// The same effects for a shift without a clock: time becomes money, otherwise the slow
    /// choice would be free.
    /// </summary>
    public Effects WithoutClock() => this with { Credits = Credits + Seconds, Seconds = 0 };
}

/// <summary>An incident with two ways out. Effects are shown before choosing: it is management, not a lottery.</summary>
/// <param name="Kind">Which incident; also the translation key.</param>
/// <param name="First">Effects of the first choice.</param>
/// <param name="Second">Effects of the second choice.</param>
public sealed record Incident(IncidentKind Kind, Effects First, Effects Second)
{
    /// <summary>Both choices, in screen order.</summary>
    public IReadOnlyList<Effects> Choices => new[] { First, Second };
}

/// <summary>The incident table.</summary>
public static class IncidentCatalog
{
    /// <summary>Every incident with its effects.</summary>
    public static IReadOnlyList<Incident> All { get; } = new[]
    {
        new Incident(IncidentKind.CoffeeMachine, new Effects(Credits: -20), new Effects(Seconds: -20)),
        new Incident(IncidentKind.Protest, new Effects(Seconds: -20), new Effects(Trust: -5)),
        new Incident(IncidentKind.SolarFlare, new Effects(Energy: -30), new Effects(Contamination: 6)),
        new Incident(IncidentKind.SurpriseVisit, new Effects(Credits: -25, Trust: 4), new Effects(Trust: -4)),
        new Incident(IncidentKind.EscapedCrate, new Effects(Seconds: -15), new Effects(Contamination: 6)),
        new Incident(IncidentKind.FormShortage, new Effects(Credits: -15), new Effects(Seconds: -20)),
        new Incident(IncidentKind.Telescope, new Effects(Energy: -25), new Effects(Contamination: 5)),
        new Incident(IncidentKind.Bribe, new Effects(Credits: 40, Trust: -8), new Effects(Trust: 3, Seconds: -10)),
    };

    /// <summary>The incidents that make sense in a shift, shuffled.</summary>
    /// <param name="random">Seeded source of randomness.</param>
    /// <param name="hasScanner">False before the scanner arrives: energy costs would be free.</param>
    /// <param name="hasClock">False for shifts without a clock.</param>
    public static IEnumerable<Incident> Shuffled(Random random, bool hasScanner, bool hasClock) =>
        All.Where(incident => hasScanner || incident.Choices.All(choice => choice.Energy == 0))
            .Select(incident => hasClock
                ? incident
                : incident with { First = incident.First.WithoutClock(), Second = incident.Second.WithoutClock() })
            .OrderBy(_ => random.Next())
            .ToArray();
}

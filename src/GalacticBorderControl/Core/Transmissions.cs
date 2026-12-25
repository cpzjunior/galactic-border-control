using System;
using System.Collections.Generic;
using System.Linq;

namespace GalacticBorderControl.Core;

/// <summary>How dangerous a human conversation is for the galaxy.</summary>
public enum ThreatLevel
{
    /// <summary>Humans busy with other humans.</summary>
    Harmless,

    /// <summary>Humans who noticed something in the sky.</summary>
    Suspicious,

    /// <summary>Humans who own alien technology or plan to leave Earth.</summary>
    Threat,
}

/// <summary>An intercepted human message. Its text is the key <c>transmission.{Level}.{Index}</c>.</summary>
/// <param name="Level">The right classification.</param>
/// <param name="Index">Which message of that level.</param>
public sealed record Transmission(ThreatLevel Level, int Index)
{
    /// <summary>Number of messages written for each level.</summary>
    public const int PerLevel = 6;

    /// <summary>Translation key of the message.</summary>
    public string TextKey => $"transmission.{Level}.{Index}";

    /// <summary>Every message, shuffled.</summary>
    /// <param name="random">Seeded source of randomness.</param>
    public static IEnumerable<Transmission> Shuffled(Random random) =>
        Enum.GetValues<ThreatLevel>()
            .SelectMany(level => Enumerable.Range(0, PerLevel).Select(index => new Transmission(level, index)))
            .OrderBy(_ => random.Next())
            .ToArray();
}

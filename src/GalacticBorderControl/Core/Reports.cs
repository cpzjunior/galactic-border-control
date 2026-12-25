using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace GalacticBorderControl.Core;

/// <summary>What the end-of-shift form asks.</summary>
public enum ReportTopic
{
    /// <summary>How many crates were confiscated.</summary>
    ConfiscatedCount,

    /// <summary>How many ships were sent back.</summary>
    ReturnedCount,

    /// <summary>Which ship came first.</summary>
    FirstShip,

    /// <summary>What a given ship declared.</summary>
    DeclaredItem,

    /// <summary>Which stamp a given ship got.</summary>
    StampOfShip,
}

/// <summary>One answer of a report question.</summary>
/// <param name="Text">Text, or translation key.</param>
/// <param name="IsKey">True if <paramref name="Text"/> must be translated.</param>
public sealed record ReportOption(string Text, bool IsKey);

/// <summary>A multiple-choice question about the shift that just ended.</summary>
/// <param name="Topic">What is asked; also the translation key.</param>
/// <param name="Ship">The ship the question is about, or an empty text.</param>
/// <param name="Options">Always three answers, all different.</param>
/// <param name="CorrectIndex">Index of the right answer.</param>
public sealed record ReportQuestion(ReportTopic Topic, string Ship, IReadOnlyList<ReportOption> Options, int CorrectIndex);

/// <summary>A ship already processed, as remembered by the shift.</summary>
/// <param name="Cargo">The cargo.</param>
/// <param name="Stamp">What the player decided.</param>
/// <param name="Verdict">What the Command expected.</param>
public sealed record LogEntry(Cargo Cargo, Decision Stamp, Verdict Verdict)
{
    /// <summary>True if the player was right.</summary>
    public bool IsCorrect => Stamp == Verdict.Decision;
}

/// <summary>
/// Writes the end-of-shift report. It asks what the player <em>did</em>, not what was right:
/// bureaucracy cares about consistency.
/// </summary>
public static class ReportWriter
{
    /// <summary>Answers per question, one for each stamp button.</summary>
    public const int OptionsPerQuestion = 3;

    /// <summary>Creates questions with different topics.</summary>
    /// <param name="random">Seeded source of randomness.</param>
    /// <param name="log">Ships processed during the shift.</param>
    /// <param name="count">How many questions.</param>
    public static IReadOnlyList<ReportQuestion> Write(Random random, IReadOnlyList<LogEntry> log, int count)
    {
        if (log.Count == 0)
        {
            return Array.Empty<ReportQuestion>();
        }

        return Enum.GetValues<ReportTopic>()
            .OrderBy(_ => random.Next())
            .Take(count)
            .Select(topic => Create(random, log, topic))
            .ToArray();
    }

    /// <summary>Creates one question.</summary>
    private static ReportQuestion Create(Random random, IReadOnlyList<LogEntry> log, ReportTopic topic)
    {
        // Asking about a recent ship is fair; asking about the third of fourteen is cruelty.
        var recent = log[random.Next(Math.Max(0, log.Count - 3), log.Count)];

        switch (topic)
        {
            case ReportTopic.ConfiscatedCount:
                return CountQuestion(random, topic, log.Count(entry => entry.Stamp == Decision.Confiscate));

            case ReportTopic.ReturnedCount:
                return CountQuestion(random, topic, log.Count(entry => entry.Stamp == Decision.Return));

            case ReportTopic.FirstShip:
                var first = log[0].Cargo.Ship;
                var others = Names.Ships.Where(ship => ship != first).OrderBy(_ => random.Next()).Take(2);
                return Shuffle(random, topic, string.Empty, new[] { first }.Concat(others).Select(ship => new ReportOption(ship, false)));

            case ReportTopic.DeclaredItem:
                var declared = recent.Cargo.Declared.Item;
                var sameClass = ItemCatalog.OfClass(ItemCatalog.Get(declared).Class).Where(item => item != declared).OrderBy(_ => random.Next()).Take(2);
                return Shuffle(random, topic, recent.Cargo.Ship, new[] { declared }.Concat(sameClass).Select(item => new ReportOption($"item.{item}", true)));

            default:
                // The three stamps keep their usual order, the same as the buttons.
                var stamps = Enum.GetValues<Decision>().Select(stamp => new ReportOption($"decision.{stamp}", true)).ToArray();
                return new ReportQuestion(topic, recent.Cargo.Ship, stamps, (int)recent.Stamp);
        }
    }

    /// <summary>Three consecutive numbers that include the right one and never go below zero.</summary>
    private static ReportQuestion CountQuestion(Random random, ReportTopic topic, int correct)
    {
        var lowest = Math.Max(0, correct - random.Next(OptionsPerQuestion));
        var options = Enumerable.Range(lowest, OptionsPerQuestion)
            .Select(number => new ReportOption(number.ToString(CultureInfo.InvariantCulture), false))
            .ToArray();
        return new ReportQuestion(topic, string.Empty, options, correct - lowest);
    }

    /// <summary>Shuffles options whose first element is the right one.</summary>
    private static ReportQuestion Shuffle(Random random, ReportTopic topic, string ship, IEnumerable<ReportOption> correctFirst)
    {
        var options = correctFirst.ToArray();
        var correct = options[0];
        var shuffled = options.OrderBy(_ => random.Next()).ToArray();
        return new ReportQuestion(topic, ship, shuffled, Array.IndexOf(shuffled, correct));
    }
}

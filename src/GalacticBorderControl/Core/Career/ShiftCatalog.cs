using System;
using System.Collections.Generic;

namespace GalacticBorderControl.Core.Career;

/// <summary>
/// The ten shifts of the career, as data. Shift number N uses the first N protocol rules, so a
/// new rule in <see cref="ProtocolRule"/> is a new shift.
/// </summary>
public static class ShiftCatalog
{
    /// <summary>Number of shifts.</summary>
    public static int Count => Protocol.MaxLevel;

    /// <summary>Shifts per chapter.</summary>
    public const int ShiftsPerChapter = 2;

    // One row per shift. Ships, fault chance, messages, incidents, questions, trust penalty, contamination per leak.
    private static readonly IReadOnlyList<(int Ships, float Faults, int Messages, int Incidents, int Questions, int Penalty, int Leak)> Rows =
        new[]
        {
            (7, 0.40f, 0, 0, 0, 5, 12),
            (8, 0.45f, 0, 0, 2, 7, 18),
            (9, 0.50f, 2, 0, 2, 9, 22),
            (10, 0.50f, 2, 1, 2, 11, 26),
            (11, 0.50f, 2, 1, 3, 13, 30),
            (12, 0.55f, 3, 1, 3, 14, 33),
            (12, 0.55f, 3, 2, 3, 15, 36),
            (13, 0.60f, 3, 2, 3, 17, 40),
            (13, 0.60f, 3, 2, 3, 18, 44),
            (14, 0.65f, 3, 2, 3, 20, 48),
        };

    /// <summary>Numbers of a career shift, before upgrades.</summary>
    /// <param name="number">1 to <see cref="Count"/>.</param>
    public static ShiftRules Get(int number)
    {
        var row = Rows[Math.Clamp(number, 1, Count) - 1];
        return new ShiftRules
        {
            Protocol = Protocol.RulesUpTo(number),
            ShipCount = row.Ships,
            FaultChance = row.Faults,
            Transmissions = row.Messages,
            Incidents = row.Incidents,
            ReportQuestions = row.Questions,
            TrustPenalty = row.Penalty,
            LeakContamination = row.Leak,

            // A queue nobody serves is almost as embarrassing as a mistake.
            UnattendedPenalty = row.Penalty / 2,
        };
    }

    /// <summary>Chapter of a shift: 1 to 5.</summary>
    /// <param name="number">Shift number.</param>
    public static int ChapterOf(int number) => (number - 1) / ShiftsPerChapter + 1;
}

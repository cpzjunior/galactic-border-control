using System;
using System.Collections.Generic;
using System.Linq;

namespace GalacticBorderControl.Core;

/// <summary>Best free duty score of each protocol level. Saved as JSON.</summary>
public sealed class DutyRecords
{
    /// <summary>Protocol level → best score.</summary>
    public Dictionary<int, int> Best { get; set; } = new();

    /// <summary>Best score of a level, or 0.</summary>
    /// <param name="level">Protocol level.</param>
    public int BestOf(int level) => Best.GetValueOrDefault(level);

    /// <summary>Stores a score if it beats the record.</summary>
    /// <param name="level">Protocol level.</param>
    /// <param name="score">Score of the shift.</param>
    /// <returns>True if it is a new record.</returns>
    public bool Submit(int level, int score)
    {
        if (score <= BestOf(level))
        {
            return false;
        }

        Best[level] = score;
        return true;
    }

    /// <summary>Fixes values that may have been hand-edited.</summary>
    public void Sanitize() =>
        Best = (Best ?? new Dictionary<int, int>())
            .Where(pair => pair.Key >= 1 && pair.Key <= Protocol.MaxLevel)
            .ToDictionary(pair => pair.Key, pair => Math.Max(0, pair.Value));
}

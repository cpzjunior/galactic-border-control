using System.Collections.Generic;
using GalacticBorderControl.Core;
using GalacticBorderControl.Localization;

namespace GalacticBorderControl.Scenes;

/// <summary>Turns rules, verdicts and effects into translated sentences.</summary>
public static class ShiftText
{
    /// <summary>A protocol rule as written on the wall, with the port or item of the day.</summary>
    /// <param name="text">Translations.</param>
    /// <param name="rule">Which rule.</param>
    /// <param name="protocol">Rules in force.</param>
    public static string Rule(Localizer text, ProtocolRule rule, Protocol protocol) => rule switch
    {
        ProtocolRule.Embargo => text.Format("rule.Embargo", protocol.EmbargoedPort ?? "?"),
        ProtocolRule.BannedItem => text.Format("rule.BannedItem", protocol.BannedItem is { } item ? Item(text, item) : "?"),
        _ => text.Get($"rule.{rule}"),
    };

    /// <summary>Name of an item.</summary>
    /// <param name="text">Translations.</param>
    /// <param name="item">Which item.</param>
    public static string Item(Localizer text, ItemKind item) => text.Get($"item.{item}");

    /// <summary>Why a stamp was wrong.</summary>
    /// <param name="text">Translations.</param>
    /// <param name="entry">The wrong decision.</param>
    public static string Citation(Localizer text, LogEntry entry) => entry.Verdict.Reason switch
    {
        null => text.Get("citation.fine"),
        ProtocolRule.AlienTech or ProtocolRule.ViolentCulture or ProtocolRule.BannedItem =>
            text.Format($"citation.{entry.Verdict.Reason}", Item(text, entry.Cargo.VisibleItem)),
        ProtocolRule.HiddenContraband => text.Format("citation.HiddenContraband", Item(text, entry.Cargo.HiddenItem!.Value)),
        _ => text.Get($"citation.{entry.Verdict.Reason}"),
    };

    /// <summary>Effects of a choice, such as "-20 credits  +4 trust".</summary>
    /// <param name="text">Translations.</param>
    /// <param name="effects">The effects.</param>
    public static string Effects(Localizer text, Effects effects)
    {
        var parts = new List<string>();
        Add("effect.credits", effects.Credits);
        Add("effect.energy", effects.Energy);
        Add("effect.trust", effects.Trust);
        Add("effect.contamination", effects.Contamination);
        Add("effect.seconds", effects.Seconds);
        return string.Join("   ", parts);

        void Add(string key, int amount)
        {
            if (amount != 0)
            {
                parts.Add(text.Format(key, amount > 0 ? $"+{amount}" : $"{amount}"));
            }
        }
    }

    /// <summary>Time as minutes and seconds.</summary>
    /// <param name="seconds">Seconds left.</param>
    public static string Clock(float seconds)
    {
        var whole = (int)System.MathF.Ceiling(seconds);
        return $"{whole / 60}:{whole % 60:00}";
    }
}

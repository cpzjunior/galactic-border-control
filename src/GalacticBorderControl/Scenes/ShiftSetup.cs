using GalacticBorderControl.Core;

namespace GalacticBorderControl.Scenes;

/// <summary>Everything needed to play a shift again, exactly the same way.</summary>
/// <param name="Rules">Numbers of the shift.</param>
/// <param name="State">Meters at the start.</param>
/// <param name="Seed">Seed of the shift.</param>
/// <param name="CareerShift">Number of the career shift, or 0 for free duty.</param>
public sealed record ShiftSetup(ShiftRules Rules, OfficerState State, int Seed, int CareerShift)
{
    /// <summary>True for career shifts.</summary>
    public bool IsCareer => CareerShift > 0;

    /// <summary>The next career shift, with upgrades and the player's clock preference.</summary>
    /// <param name="services">Shared game services.</param>
    public static ShiftSetup ForCareer(GameServices services)
    {
        var rules = services.Career.NextRules();
        if (!services.Settings.CareerClock)
        {
            rules = rules with { ClockSeconds = 0f };
        }

        return new ShiftSetup(rules, services.Career.State, services.Career.NextSeed(), services.Career.NextShift);
    }

    /// <summary>A free duty shift with the choices of the menu.</summary>
    /// <param name="services">Shared game services.</param>
    public static ShiftSetup ForFreeDuty(GameServices services)
    {
        var duty = services.Settings.FreeDuty;
        return new ShiftSetup(duty.ToRules(), OfficerState.Rookie, duty.FixedSeed() ?? GameServices.NewSeed(), CareerShift: 0);
    }
}

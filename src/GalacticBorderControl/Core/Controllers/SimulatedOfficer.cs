using System;
using System.Linq;

namespace GalacticBorderControl.Core.Controllers;

/// <summary>How well a simulated officer works.</summary>
/// <param name="SecondsPerShip">Time to look at any ship.</param>
/// <param name="SecondsPerRule">Extra time for each rule in force: more rules, more to check.</param>
/// <param name="MissChance">Chance of not noticing one particular problem with a single rule in force.</param>
/// <param name="PaperworkErrorChance">Chance of a wrong answer to messages and reports.</param>
public sealed record OfficerProfile(float SecondsPerShip, float SecondsPerRule, float MissChance, float PaperworkErrorChance)
{
    /// <summary>First day at work: slow and easily distracted.</summary>
    public static OfficerProfile Weak { get; } = new(8f, 1.2f, 0.25f, 0.35f);

    /// <summary>An average player.</summary>
    public static OfficerProfile Medium { get; } = new(6f, 0.9f, 0.12f, 0.2f);

    /// <summary>Reads the fine print for fun.</summary>
    public static OfficerProfile Strong { get; } = new(4f, 0.6f, 0.04f, 0.08f);
}

/// <summary>
/// Plays shifts without a screen, to balance the career with hundreds of simulated days. It
/// uses the same <see cref="Inspector"/> as the game, but overlooks each problem with some
/// probability, which is exactly how people fail at this job.
/// </summary>
public sealed class SimulatedOfficer : IOfficerController
{
    private readonly OfficerProfile _profile;
    private readonly Random _random;
    private ShiftPhase _phase = ShiftPhase.Finished;
    private int _ship;
    private float _thinking;
    private bool _wantsScan;
    private float _missChance;

    /// <summary>Creates an officer.</summary>
    /// <param name="profile">Speed and attention.</param>
    /// <param name="seed">Same seed, same mistakes.</param>
    public SimulatedOfficer(OfficerProfile profile, int seed)
    {
        _profile = profile;
        _random = new Random(seed);
    }

    /// <inheritdoc />
    public OfficerCommand Decide(Shift shift, float deltaSeconds)
    {
        if (shift.Phase != _phase || shift.ShipNumber != _ship)
        {
            _phase = shift.Phase;
            _ship = shift.ShipNumber;
            _thinking = ThinkingTime(shift);
            _wantsScan = false;
        }

        _thinking -= deltaSeconds;
        if (_thinking > 0f)
        {
            return OfficerCommand.None;
        }

        switch (shift.Phase)
        {
            case ShiftPhase.Inspecting:
                return Inspect(shift);

            case ShiftPhase.Citation:
                return new OfficerCommand(-1, Confirm: true);

            case ShiftPhase.Transmission:
                _thinking = ThinkingTime(shift);
                return new OfficerCommand(MaybeWrong((int)shift.CurrentTransmission!.Level));

            case ShiftPhase.Incident:
                // Prefers whatever does not cost trust or contamination, like a sensible person.
                var incident = shift.CurrentIncident!;
                var first = Danger(incident.First) <= Danger(incident.Second) ? 0 : 1;
                _thinking = ThinkingTime(shift);
                return new OfficerCommand(shift.CanChoose(first) ? first : 1 - first);

            case ShiftPhase.Report:
                return new OfficerCommand(MaybeWrong(shift.CurrentQuestion!.CorrectIndex));

            default:
                return OfficerCommand.None;
        }
    }

    /// <summary>Plays a whole shift and returns its result.</summary>
    /// <param name="rules">Numbers of the shift.</param>
    /// <param name="state">Meters at the start.</param>
    /// <param name="seed">Seed of the shift and of the officer.</param>
    /// <param name="profile">Who plays.</param>
    public static ShiftResult Play(ShiftRules rules, OfficerState state, int seed, OfficerProfile profile)
    {
        const float step = 0.1f;
        var shift = new Shift(rules, state, seed, new Events.EventBus());
        var officer = new SimulatedOfficer(profile, seed ^ 0x5EED);
        while (shift.Result is null)
        {
            shift.Update(step, officer.Decide(shift, step));
        }

        return shift.Result;
    }

    /// <summary>Forms an opinion about the cargo, forgetting each problem with <see cref="OfficerProfile.MissChance"/>.</summary>
    private OfficerCommand Inspect(Shift shift)
    {
        // A longer rulebook is harder to keep in mind: 6% more misses for each extra rule.
        _missChance = _profile.MissChance * (1f + 0.06f * (shift.Rules.Protocol.Count - 1));

        var cargo = shift.CurrentCargo!;
        var protocol = shift.Protocol;

        if (_wantsScan)
        {
            // The scan answered the question; without energy it is an educated guess.
            return new OfficerCommand((int)(shift.Scan == ScanState.Found ? Decision.Confiscate : PaperworkOpinion(cargo, protocol)));
        }

        if (Inspector.ContrabandRule(cargo.VisibleItem, cargo.Direction, protocol) is not null && Notices())
        {
            return new OfficerCommand((int)Decision.Confiscate);
        }

        if (shift.Rules.HasScanner && cargo.IsOverweight && Notices())
        {
            _wantsScan = true;
            if (shift.Energy >= shift.Rules.ScanCost)
            {
                _thinking = 1f;
                return new OfficerCommand(-1, Scan: true);
            }
        }

        return new OfficerCommand((int)PaperworkOpinion(cargo, protocol));
    }

    /// <summary>"Return" if at least one paperwork problem is noticed and no diplomat excuses it.</summary>
    private Decision PaperworkOpinion(Cargo cargo, Protocol protocol)
    {
        // An overweight crate that made the officer scan is a problem already noticed.
        var noticed = _wantsScan
            || protocol.Rules.Any(rule => Inspector.Breaks(cargo, rule, protocol) && Notices());
        var excused = cargo.Declared.Diplomatic && protocol.Has(ProtocolRule.DiplomaticPouch) && Notices();
        return noticed && !excused ? Decision.Return : Decision.Approve;
    }

    /// <summary>True if attention wins this time.</summary>
    private bool Notices() => _random.NextDouble() >= _missChance;

    /// <summary>The right answer, or sometimes one of the other two.</summary>
    private int MaybeWrong(int correct) =>
        _random.NextDouble() < _profile.PaperworkErrorChance ? (correct + _random.Next(1, 3)) % 3 : correct;

    /// <summary>How long this officer looks at the desk before acting (±30%).</summary>
    private float ThinkingTime(Shift shift)
    {
        var seconds = shift.Phase == ShiftPhase.Inspecting
            ? _profile.SecondsPerShip + _profile.SecondsPerRule * shift.Rules.Protocol.Count
            : _profile.SecondsPerShip;
        return seconds * (0.7f + 0.6f * (float)_random.NextDouble());
    }

    /// <summary>How much a choice hurts the meters that can end the shift.</summary>
    private static int Danger(Effects effects) => effects.Contamination - effects.Trust;
}

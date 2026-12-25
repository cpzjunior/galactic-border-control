using System;
using System.Collections.Generic;
using System.Linq;
using GalacticBorderControl.Core.Controllers;
using GalacticBorderControl.Core.Events;

namespace GalacticBorderControl.Core;

/// <summary>What is on the desk right now.</summary>
public enum ShiftPhase
{
    /// <summary>A ship is docking. The clock waits.</summary>
    Arriving,

    /// <summary>The player compares papers and crate. The clock runs.</summary>
    Inspecting,

    /// <summary>The stamp was right: a short pause.</summary>
    Approved,

    /// <summary>The stamp was wrong: a citation explains why, until the player confirms. The clock waits.</summary>
    Citation,

    /// <summary>A human message waits for a classification. The clock runs.</summary>
    Transmission,

    /// <summary>An incident waits for a choice. The clock runs.</summary>
    Incident,

    /// <summary>A question of the final report. The clock is over.</summary>
    Report,

    /// <summary>Nothing else to do.</summary>
    Finished,
}

/// <summary>What the scanner says about the current ship.</summary>
public enum ScanState
{
    /// <summary>Not scanned yet.</summary>
    NotScanned,

    /// <summary>Scanned: nothing hidden.</summary>
    Clear,

    /// <summary>Scanned: contraband under a false bottom.</summary>
    Found,
}

/// <summary>
/// One working day: a state machine that shows ships, messages, incidents and the report one
/// after the other, applies the consequences and publishes events. It knows nothing about
/// screens or devices: it only receives <see cref="OfficerCommand"/>s.
/// </summary>
public sealed class Shift
{
    /// <summary>Time a ship takes to dock.</summary>
    public const float ArrivalSeconds = 0.7f;

    /// <summary>Pause after a right stamp.</summary>
    public const float ApprovalSeconds = 0.9f;

    /// <summary>The last seconds of the clock are announced one by one.</summary>
    public const int WarningSeconds = 10;

    /// <summary>Credits for a well classified message or a right report answer.</summary>
    public const int PaperworkCredits = 6;

    private const int PointsPerShip = 100;
    private const int PointsPerPaperwork = 40;
    private const int PointsLostPerMistake = 50;

    private readonly IEventBus _events;
    private readonly Random _random;
    private readonly Queue<Step> _steps = new();
    private readonly List<LogEntry> _log = new();
    private readonly OfficerState _initialState;
    private IReadOnlyList<ReportQuestion> _report = Array.Empty<ReportQuestion>();
    private int _reportIndex;
    private int _points;
    private int _leaks;
    private int _unattended;
    private int _lastWarning = WarningSeconds + 1;

    /// <summary>Something waiting for its turn on the desk: exactly one of the three is set.</summary>
    private sealed record Step(Cargo? Cargo = null, Transmission? Transmission = null, Incident? Incident = null);

    /// <summary>Prepares a shift. Everything random is decided here or drawn from the same seed.</summary>
    /// <param name="rules">Numbers of the shift.</param>
    /// <param name="state">Meters at the start.</param>
    /// <param name="seed">Same seed, same shift.</param>
    /// <param name="events">Where the shift announces what happens.</param>
    public Shift(ShiftRules rules, OfficerState state, int seed, IEventBus events)
    {
        Rules = rules;
        State = state;
        _initialState = state;
        _events = events;
        _random = new Random(seed);

        Protocol = CargoGenerator.CreateProtocol(_random, rules.Protocol);
        ClockLeft = rules.ClockSeconds;
        Energy = rules.EnergyCapacity;
        PlanSteps();
        NextStep();
    }

    /// <summary>Numbers of the shift.</summary>
    public ShiftRules Rules { get; }

    /// <summary>Rules in force, with the port and the item of the day.</summary>
    public Protocol Protocol { get; }

    /// <summary>What is on the desk.</summary>
    public ShiftPhase Phase { get; private set; }

    /// <summary>Seconds since the current phase started, for animations.</summary>
    public float PhaseSeconds { get; private set; }

    /// <summary>The meters.</summary>
    public OfficerState State { get; private set; }

    /// <summary>Scanner energy left.</summary>
    public int Energy { get; private set; }

    /// <summary>Seconds left on the clock.</summary>
    public float ClockLeft { get; private set; }

    /// <summary>The last ship that docked, or null before the first one.</summary>
    public Cargo? CurrentCargo { get; private set; }

    /// <summary>What the scanner says about <see cref="CurrentCargo"/>.</summary>
    public ScanState Scan { get; private set; }

    /// <summary>The message on the desk, during <see cref="ShiftPhase.Transmission"/>.</summary>
    public Transmission? CurrentTransmission { get; private set; }

    /// <summary>The incident on the desk, during <see cref="ShiftPhase.Incident"/>.</summary>
    public Incident? CurrentIncident { get; private set; }

    /// <summary>The question on the desk, during <see cref="ShiftPhase.Report"/>.</summary>
    public ReportQuestion? CurrentQuestion => Phase == ShiftPhase.Report ? _report[_reportIndex] : null;

    /// <summary>Number of the current report question, starting at 1.</summary>
    public int QuestionNumber => _reportIndex + 1;

    /// <summary>How many questions the report has.</summary>
    public int QuestionCount => _report.Count;

    /// <summary>Ships already stamped, oldest first.</summary>
    public IReadOnlyList<LogEntry> Log => _log;

    /// <summary>Number of the ship on the desk, starting at 1.</summary>
    public int ShipNumber { get; private set; }

    /// <summary>The summary, once <see cref="Phase"/> is <see cref="ShiftPhase.Finished"/>.</summary>
    public ShiftResult? Result { get; private set; }

    /// <summary>True while the player is thinking, which is when the clock runs.</summary>
    public bool IsClockRunning =>
        Rules.HasClock && Phase is (ShiftPhase.Inspecting or ShiftPhase.Transmission or ShiftPhase.Incident);

    /// <summary>Advances the shift by one step.</summary>
    /// <param name="deltaSeconds">Step duration.</param>
    /// <param name="command">What the officer wants to do.</param>
    public void Update(float deltaSeconds, OfficerCommand command)
    {
        if (Phase == ShiftPhase.Finished)
        {
            return;
        }

        PhaseSeconds += deltaSeconds;
        if (IsClockRunning && !AdvanceClock(deltaSeconds))
        {
            return;
        }

        switch (Phase)
        {
            case ShiftPhase.Arriving when PhaseSeconds >= ArrivalSeconds:
                ChangePhase(ShiftPhase.Inspecting);
                break;

            case ShiftPhase.Inspecting when command.Scan:
                RunScanner();
                break;

            case ShiftPhase.Inspecting when command.Choice is >= 0 and <= 2:
                Stamp((Decision)command.Choice);
                break;

            case ShiftPhase.Approved when PhaseSeconds >= ApprovalSeconds:
            case ShiftPhase.Citation when command.Confirm:
                NextStep();
                break;

            case ShiftPhase.Transmission when command.Choice is >= 0 and <= 2:
                Classify((ThreatLevel)command.Choice);
                break;

            case ShiftPhase.Incident when command.Choice is 0 or 1:
                Resolve(command.Choice);
                break;

            case ShiftPhase.Report when command.Choice is >= 0 and < ReportWriter.OptionsPerQuestion:
                Answer(command.Choice);
                break;
        }
    }

    /// <summary>
    /// True if the player can pay for a choice of the current incident. When neither can be
    /// paid, both are allowed (the meters stop at zero): the shift must never get stuck.
    /// </summary>
    /// <param name="choice">0 or 1.</param>
    public bool CanChoose(int choice)
    {
        if (CurrentIncident is null)
        {
            return false;
        }

        return IsAffordable(CurrentIncident.Choices[choice]) || !CurrentIncident.Choices.Any(IsAffordable);
    }

    /// <summary>Debug only: ends the shift at once, through the same path as a normal ending.</summary>
    /// <param name="outcome">How it ends.</param>
    public void ForceEnd(ShiftOutcome outcome)
    {
        if (Phase != ShiftPhase.Finished)
        {
            Finish(outcome);
        }
    }

    /// <summary>Lines up ships, with messages and incidents spread between them.</summary>
    private void PlanSteps()
    {
        var generator = new CargoGenerator(_random, Protocol);
        var ships = generator.PlanFaults(Rules.ShipCount, Rules.FaultChance).Select(generator.Create).ToArray();
        var extras = Transmission.Shuffled(_random).Take(Rules.Transmissions).Select(message => new Step(Transmission: message))
            .Concat(IncidentCatalog.Shuffled(_random, Rules.HasScanner, Rules.HasClock).Take(Rules.Incidents).Select(incident => new Step(Incident: incident)))
            .OrderBy(_ => _random.Next())
            .ToArray();

        var placed = 0;
        for (var i = 0; i < ships.Length; i++)
        {
            _steps.Enqueue(new Step(Cargo: ships[i]));

            // Extra number e appears after its share of the ships, never after the last one.
            while (placed < extras.Length && (i + 1) * (extras.Length + 1) >= (placed + 1) * ships.Length)
            {
                _steps.Enqueue(extras[placed]);
                placed++;
            }
        }
    }

    /// <summary>Puts the next thing on the desk, or starts the report when nothing is left.</summary>
    private void NextStep()
    {
        CurrentTransmission = null;
        CurrentIncident = null;

        if (!_steps.TryDequeue(out var step))
        {
            StartReport();
            return;
        }

        if (step.Cargo is not null)
        {
            CurrentCargo = step.Cargo;
            Scan = ScanState.NotScanned;
            ShipNumber++;
            ChangePhase(ShiftPhase.Arriving);
            _events.Publish(new ShipArrived(step.Cargo));
        }
        else if (step.Transmission is not null)
        {
            CurrentTransmission = step.Transmission;
            ChangePhase(ShiftPhase.Transmission);
            _events.Publish(new TransmissionReceived(step.Transmission));
        }
        else
        {
            CurrentIncident = step.Incident!;
            ChangePhase(ShiftPhase.Incident);
            _events.Publish(new IncidentStarted(CurrentIncident));
        }
    }

    /// <summary>Runs the clock. Returns false if it expired and the desk changed.</summary>
    private bool AdvanceClock(float deltaSeconds)
    {
        ClockLeft = MathF.Max(0f, ClockLeft - deltaSeconds);
        var whole = (int)MathF.Ceiling(ClockLeft);
        if (whole < _lastWarning && whole > 0)
        {
            _lastWarning = whole;
            _events.Publish(new ClockWarning(whole));
        }

        if (ClockLeft > 0f)
        {
            return true;
        }

        // The ship on the desk counts as unattended too, unless it was already stamped.
        _unattended = _steps.Count(step => step.Cargo is not null) + (Phase == ShiftPhase.Inspecting ? 1 : 0);
        _steps.Clear();
        _events.Publish(new ClockExpired(_unattended));
        Apply(trust: -_unattended * Rules.UnattendedPenalty);
        if (!EndIfFailed())
        {
            NextStep();
        }

        return false;
    }

    /// <summary>Compares the stamp with the verdict and applies the consequences.</summary>
    private void Stamp(Decision decision)
    {
        var cargo = CurrentCargo!;
        var entry = new LogEntry(cargo, decision, Inspector.Judge(cargo, Protocol));
        _log.Add(entry);
        Energy = Math.Min(Rules.EnergyCapacity, Energy + Rules.EnergyPerShip);

        if (entry.IsCorrect)
        {
            _points += PointsPerShip;
            Apply(Rules.CreditsPerShip, Rules.TrustReward, decision == Decision.Confiscate ? -Rules.ConfiscationRelief : 0);
        }
        else
        {
            // Sending contraband back is wrong but harmless; letting it through is a leak.
            var leaked = decision == Decision.Approve && entry.Verdict.Decision == Decision.Confiscate;
            _leaks += leaked ? 1 : 0;
            _points -= PointsLostPerMistake;
            Apply(trust: -Rules.TrustPenalty, contamination: leaked ? Rules.LeakContamination : 0);
        }

        ChangePhase(entry.IsCorrect ? ShiftPhase.Approved : ShiftPhase.Citation);
        _events.Publish(new CargoStamped(entry));
        EndIfFailed();
    }

    /// <summary>Spends energy to look under the false bottom.</summary>
    private void RunScanner()
    {
        if (!Rules.HasScanner || Scan != ScanState.NotScanned || Energy < Rules.ScanCost)
        {
            _events.Publish(new ScanDenied());
            return;
        }

        Energy -= Rules.ScanCost;
        Scan = CurrentCargo!.HiddenItem is null ? ScanState.Clear : ScanState.Found;
        _events.Publish(new ScanPerformed(CurrentCargo.HiddenItem));
    }

    /// <summary>Classifies a human message. Calling a threat harmless is what really hurts.</summary>
    private void Classify(ThreatLevel answer)
    {
        var message = CurrentTransmission!;
        var correct = answer == message.Level;
        if (correct)
        {
            _points += PointsPerPaperwork;
            Apply(PaperworkCredits, trust: 1);
        }
        else
        {
            Apply(trust: -3, contamination: message.Level > answer ? 4 * (message.Level - answer) : 0);
        }

        _events.Publish(new TransmissionClassified(message, answer, correct));
        if (!EndIfFailed())
        {
            NextStep();
        }
    }

    /// <summary>Applies the chosen way out of an incident.</summary>
    private void Resolve(int choice)
    {
        if (!CanChoose(choice))
        {
            _events.Publish(new ChoiceDenied());
            return;
        }

        var incident = CurrentIncident!;
        var effects = incident.Choices[choice];
        Apply(effects.Credits, effects.Trust, effects.Contamination);
        Energy = Math.Clamp(Energy + effects.Energy, 0, Rules.EnergyCapacity);
        if (Rules.HasClock)
        {
            // Never below one second: an incident may hurt, but the clock ends the shift, not the choice.
            ClockLeft = MathF.Max(1f, ClockLeft + effects.Seconds);
        }

        _events.Publish(new IncidentResolved(incident, choice));
        if (!EndIfFailed())
        {
            NextStep();
        }
    }

    /// <summary>True if credits and energy cover the costs of a choice.</summary>
    private bool IsAffordable(Effects effects) =>
        State.Credits + effects.Credits >= 0 && Energy + effects.Energy >= 0;

    /// <summary>Writes the report, or finishes if there is nothing to ask.</summary>
    private void StartReport()
    {
        _report = ReportWriter.Write(_random, _log, Rules.ReportQuestions);
        if (_report.Count == 0)
        {
            Finish(ShiftOutcome.Completed);
            return;
        }

        ChangePhase(ShiftPhase.Report);
    }

    /// <summary>Checks one answer and shows the next question.</summary>
    private void Answer(int choice)
    {
        var correct = choice == CurrentQuestion!.CorrectIndex;
        if (correct)
        {
            _points += PointsPerPaperwork;
        }

        Apply(correct ? PaperworkCredits : 0, correct ? 1 : -2);
        _events.Publish(new ReportAnswered(correct));
        if (EndIfFailed())
        {
            return;
        }

        if (_reportIndex + 1 < _report.Count)
        {
            _reportIndex++;
            ChangePhase(ShiftPhase.Report);
        }
        else
        {
            Finish(ShiftOutcome.Completed);
        }
    }

    /// <summary>Changes the meters.</summary>
    private void Apply(int credits = 0, int trust = 0, int contamination = 0) =>
        State = State.Add(credits, trust, contamination);

    /// <summary>Ends the shift if a meter hit its limit. Contamination is checked first: it is the bigger scandal.</summary>
    private bool EndIfFailed()
    {
        if (State.Contamination >= OfficerState.Max)
        {
            Finish(ShiftOutcome.QuarantineLost);
            return true;
        }

        if (State.Trust <= 0)
        {
            Finish(ShiftOutcome.Dismissed);
            return true;
        }

        return false;
    }

    /// <summary>Closes the shift and announces the result.</summary>
    private void Finish(ShiftOutcome outcome)
    {
        var correct = _log.Count(entry => entry.IsCorrect);

        // Time only gives points when the work was done, otherwise stamping blindly would pay.
        var timeBonus = outcome == ShiftOutcome.Completed && _unattended == 0 && correct == _log.Count ? (int)ClockLeft : 0;
        Result = new ShiftResult(
            outcome, State, correct, _log.Count - correct, _unattended, _leaks,
            State.Credits - _initialState.Credits, Math.Max(0, _points + timeBonus));
        ChangePhase(ShiftPhase.Finished);
        _events.Publish(new ShiftFinished(Result));
    }

    /// <summary>Changes the phase and restarts its timer.</summary>
    private void ChangePhase(ShiftPhase phase)
    {
        Phase = phase;
        PhaseSeconds = 0f;
    }
}

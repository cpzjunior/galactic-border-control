using System;
using System.Collections.Generic;
using System.Linq;
using GalacticBorderControl.Core;
using GalacticBorderControl.Core.Controllers;
using GalacticBorderControl.Core.Events;
using Xunit;

namespace GalacticBorderControl.Tests;

public class ShiftTests
{
    private const float Step = 1f / 60f;

    private static readonly ShiftRules Simple = new() { Protocol = Protocol.RulesUpTo(1), ShipCount = 6 };

    private static Shift Start(ShiftRules rules, OfficerState? state = null, int seed = 1, EventBus? events = null) =>
        new(rules, state ?? OfficerState.Rookie, seed, events ?? new EventBus());

    /// <summary>Waits until the player has something to decide.</summary>
    private static void Settle(Shift shift)
    {
        while (shift.Phase is ShiftPhase.Arriving or ShiftPhase.Approved or ShiftPhase.Citation)
        {
            shift.Update(Step, new OfficerCommand(-1, Confirm: true));
        }
    }

    private static Decision RightStamp(Shift shift) => Inspector.Judge(shift.CurrentCargo!, shift.Protocol).Decision;

    private static Decision WrongStamp(Shift shift) => RightStamp(shift) == Decision.Approve ? Decision.Return : Decision.Approve;

    private static void Stamp(Shift shift, Decision decision) => shift.Update(Step, new OfficerCommand((int)decision));

    /// <summary>Plays to the end with the right answer to everything.</summary>
    private static ShiftResult PlayPerfectly(Shift shift)
    {
        while (shift.Result is null)
        {
            Settle(shift);
            var choice = shift.Phase switch
            {
                ShiftPhase.Inspecting => (int)RightStamp(shift),
                ShiftPhase.Transmission => (int)shift.CurrentTransmission!.Level,
                ShiftPhase.Report => shift.CurrentQuestion!.CorrectIndex,
                _ => shift.CanChoose(0) ? 0 : 1,
            };
            shift.Update(Step, new OfficerCommand(choice));
        }

        return shift.Result;
    }

    [Fact]
    public void A_right_stamp_pays_and_a_wrong_one_costs_trust_and_waits_for_confirmation()
    {
        var shift = Start(Simple);
        Settle(shift);
        Stamp(shift, RightStamp(shift));
        Assert.Equal(ShiftPhase.Approved, shift.Phase);
        Assert.Equal(OfficerState.Rookie.Credits + Simple.CreditsPerShip, shift.State.Credits);

        Settle(shift);
        var trust = shift.State.Trust;
        Stamp(shift, WrongStamp(shift));
        Assert.Equal(ShiftPhase.Citation, shift.Phase);
        Assert.Equal(trust - Simple.TrustPenalty, shift.State.Trust);

        for (var i = 0; i < 600; i++)
        {
            shift.Update(Step, OfficerCommand.None);
        }

        Assert.Equal(ShiftPhase.Citation, shift.Phase);
    }

    [Fact]
    public void Approved_contraband_contaminates_but_returned_contraband_does_not()
    {
        foreach (var (stamp, expected) in new[] { (Decision.Approve, Simple.LeakContamination), (Decision.Return, 0) })
        {
            var shift = Start(Simple);
            Settle(shift);
            while (RightStamp(shift) != Decision.Confiscate)
            {
                Stamp(shift, RightStamp(shift));
                Settle(shift);
            }

            Stamp(shift, stamp);
            Assert.Equal(expected, shift.State.Contamination);
        }
    }

    [Fact]
    public void The_clock_waits_while_ships_dock_and_citations_are_read()
    {
        var shift = Start(Simple);
        shift.Update(0.3f, OfficerCommand.None);
        Assert.Equal(Simple.ClockSeconds, shift.ClockLeft);

        Settle(shift);
        shift.Update(1f, OfficerCommand.None);
        Assert.Equal(Simple.ClockSeconds - 1f, shift.ClockLeft, 2);

        Stamp(shift, WrongStamp(shift));
        var left = shift.ClockLeft;
        shift.Update(5f, OfficerCommand.None);
        Assert.Equal(left, shift.ClockLeft);
    }

    [Fact]
    public void Ships_left_when_the_clock_expires_cost_trust_and_the_report_still_comes()
    {
        var rules = Simple with { ClockSeconds = 5f, ReportQuestions = 2 };
        var shift = Start(rules);
        Settle(shift);
        Stamp(shift, RightStamp(shift));
        Settle(shift);
        var trust = shift.State.Trust;

        while (shift.Phase == ShiftPhase.Inspecting)
        {
            shift.Update(Step, OfficerCommand.None);
        }

        Assert.Equal(ShiftPhase.Report, shift.Phase);
        Assert.Equal(trust - 5 * rules.UnattendedPenalty, shift.State.Trust);
        Assert.Equal(5, PlayPerfectly(shift).Unattended);
    }

    [Fact]
    public void Without_a_clock_time_never_runs_out()
    {
        var shift = Start(Simple with { ClockSeconds = 0f });
        Settle(shift);

        shift.Update(100_000f, OfficerCommand.None);

        Assert.Equal(ShiftPhase.Inspecting, shift.Phase);
        Assert.False(shift.IsClockRunning);
    }

    [Fact]
    public void Scanning_costs_energy_works_once_per_ship_and_needs_the_scanner()
    {
        var denied = 0;
        var events = new EventBus();
        events.Subscribe<ScanDenied>(_ => denied++);
        var scan = new OfficerCommand(-1, Scan: true);

        var withScanner = Start(Simple with { Protocol = Protocol.RulesUpTo(5) }, events: events);
        Settle(withScanner);
        withScanner.Update(Step, scan);
        Assert.Equal(75, withScanner.Energy);
        Assert.NotEqual(ScanState.NotScanned, withScanner.Scan);
        withScanner.Update(Step, scan);
        Assert.Equal(75, withScanner.Energy);
        Assert.Equal(1, denied);

        var without = Start(Simple, events: events);
        Settle(without);
        without.Update(Step, scan);
        Assert.Equal(2, denied);
    }

    [Fact]
    public void Too_much_contamination_ends_the_shift_before_lack_of_trust()
    {
        var state = new OfficerState(0, Trust: 1, Contamination: 99);
        var shift = Start(Simple, state);
        while (shift.Result is null)
        {
            Settle(shift);
            if (shift.Phase == ShiftPhase.Inspecting)
            {
                Stamp(shift, RightStamp(shift) == Decision.Confiscate ? Decision.Approve : RightStamp(shift));
            }
        }

        Assert.Equal(ShiftOutcome.QuarantineLost, shift.Result.Outcome);
    }

    [Fact]
    public void No_trust_means_dismissal()
    {
        var shift = Start(Simple, new OfficerState(0, Trust: 1, Contamination: 0));
        Settle(shift);
        Stamp(shift, RightStamp(shift) == Decision.Confiscate ? Decision.Return : WrongStamp(shift));

        Assert.Equal(ShiftOutcome.Dismissed, shift.Result!.Outcome);
    }

    [Fact]
    public void A_perfect_shift_has_the_best_grade_on_every_level()
    {
        for (var level = 1; level <= Protocol.MaxLevel; level++)
        {
            var result = PlayPerfectly(Start(Core.Career.ShiftCatalog.Get(level), seed: level));

            Assert.Equal(ShiftOutcome.Completed, result.Outcome);
            Assert.Equal(1f, result.Accuracy);
            Assert.Equal(ShiftGrade.Commendation, result.Grade);
        }
    }

    [Fact]
    public void Same_seed_same_shift()
    {
        List<Cargo> Ships(int seed)
        {
            var ships = new List<Cargo>();
            var events = new EventBus();
            var shift = Start(Core.Career.ShiftCatalog.Get(10), seed: seed, events: events);
            events.Subscribe<ShipArrived>(arrived => ships.Add(arrived.Cargo));
            PlayPerfectly(shift);
            return ships;
        }

        Assert.Equal(Ships(42), Ships(42));
        Assert.NotEqual(Ships(42), Ships(43));
    }

    [Fact]
    public void Messages_incidents_and_questions_all_happen()
    {
        var rules = Core.Career.ShiftCatalog.Get(10);
        var counts = new int[3];
        var events = new EventBus();
        events.Subscribe<TransmissionReceived>(_ => counts[0]++);
        events.Subscribe<IncidentStarted>(_ => counts[1]++);
        events.Subscribe<ReportAnswered>(_ => counts[2]++);

        PlayPerfectly(Start(rules, events: events));

        Assert.Equal(new[] { rules.Transmissions, rules.Incidents, rules.ReportQuestions }, counts);
    }

    [Fact]
    public void An_incident_never_gets_stuck_even_without_money_and_energy()
    {
        for (var seed = 0; seed < 60; seed++)
        {
            foreach (var clock in new[] { 0f, 240f })
            {
                var rules = Simple with { Protocol = Protocol.RulesUpTo(5), Incidents = 4, EnergyCapacity = 0, EnergyPerShip = 0, CreditsPerShip = 0, ClockSeconds = clock };
                Assert.NotNull(PlayPerfectly(Start(rules, new OfficerState(0, 100, 0), seed)));
            }
        }
    }

    [Fact]
    public void Without_a_clock_no_incident_choice_is_priced_in_seconds()
    {
        var incidents = IncidentCatalog.Shuffled(new Random(1), hasScanner: true, hasClock: false).ToArray();

        Assert.Equal(IncidentCatalog.All.Count, incidents.Length);
        Assert.All(incidents.SelectMany(incident => incident.Choices), effects => Assert.Equal(0, effects.Seconds));
    }

    [Fact]
    public void Energy_incidents_wait_for_the_scanner()
    {
        var early = IncidentCatalog.Shuffled(new Random(1), hasScanner: false, hasClock: true);

        Assert.All(early.SelectMany(incident => incident.Choices), effects => Assert.Equal(0, effects.Energy));
    }
}

public class ReportWriterTests
{
    [Fact]
    public void Options_are_three_different_answers_and_the_right_one_matches_the_log()
    {
        for (var seed = 0; seed < 300; seed++)
        {
            var random = new Random(seed);
            var protocol = CargoGenerator.CreateProtocol(random, Protocol.RulesUpTo(3));
            var generator = new CargoGenerator(random, protocol);
            var log = Enumerable.Range(0, 1 + seed % 9)
                .Select(_ => generator.Create(null))
                .Select(cargo => new LogEntry(cargo, (Decision)random.Next(3), Inspector.Judge(cargo, protocol)))
                .ToArray();

            foreach (var question in ReportWriter.Write(random, log, 5))
            {
                Assert.Equal(3, question.Options.Select(option => option.Text).Distinct().Count());
                var asked = log.LastOrDefault(entry => entry.Cargo.Ship == question.Ship);
                var expected = question.Topic switch
                {
                    ReportTopic.ConfiscatedCount => $"{log.Count(entry => entry.Stamp == Decision.Confiscate)}",
                    ReportTopic.ReturnedCount => $"{log.Count(entry => entry.Stamp == Decision.Return)}",
                    ReportTopic.FirstShip => log[0].Cargo.Ship,
                    ReportTopic.DeclaredItem => $"item.{asked!.Cargo.Declared.Item}",
                    _ => $"decision.{asked!.Stamp}",
                };
                Assert.Equal(expected, question.Options[question.CorrectIndex].Text);
            }
        }
    }

    [Fact]
    public void An_empty_shift_has_no_report()
    {
        Assert.Empty(ReportWriter.Write(new Random(1), Array.Empty<LogEntry>(), 3));
    }
}

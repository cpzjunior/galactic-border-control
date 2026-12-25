using System;
using System.Linq;
using GalacticBorderControl.Core;
using GalacticBorderControl.Core.Career;
using GalacticBorderControl.Core.Controllers;
using Xunit;

namespace GalacticBorderControl.Tests;

public class CareerProgressTests
{
    private static ShiftResult Result(ShiftOutcome outcome, OfficerState state) => new(outcome, state, 10, 0, 0, 0, 0, 0);

    [Fact]
    public void A_completed_shift_moves_on_and_a_night_halves_contamination()
    {
        var career = new CareerProgress();
        career.Start(7);

        career.Finish(Result(ShiftOutcome.Completed, new OfficerState(100, 20, 40)));

        Assert.Equal(2, career.NextShift);
        Assert.Equal(100, career.Credits);
        Assert.Equal(CareerProgress.MinStartingTrust, career.Trust);
        Assert.Equal(20, career.Contamination);
        Assert.Equal(new[] { ShiftGrade.Commendation }, career.Grades);
    }

    [Fact]
    public void A_failed_shift_changes_only_the_seed()
    {
        var career = new CareerProgress();
        career.Start(7);
        var before = (career.NextShift, career.State);
        var seed = career.NextSeed();

        career.Finish(Result(ShiftOutcome.Dismissed, new OfficerState(0, 0, 90)));

        Assert.Equal(before, (career.NextShift, career.State));
        Assert.NotEqual(seed, career.NextSeed());
        Assert.Empty(career.Grades);
    }

    [Theory]
    [InlineData(90, 10, CareerEnding.Exemplary)]
    [InlineData(90, 40, CareerEnding.Adequate)]
    [InlineData(60, 10, CareerEnding.Adequate)]
    [InlineData(30, 10, CareerEnding.Suspicious)]
    [InlineData(90, 70, CareerEnding.Suspicious)]
    public void The_ending_depends_on_the_meters_of_the_last_shift(int trust, int contamination, CareerEnding expected)
    {
        var career = new CareerProgress();
        career.Start(7);
        career.NextShift = ShiftCatalog.Count;

        career.Finish(Result(ShiftOutcome.Completed, new OfficerState(0, trust, contamination)));

        Assert.True(career.IsFinished);
        Assert.Equal(expected, career.Ending);
    }

    [Fact]
    public void Upgrades_cost_credits_have_levels_and_a_first_day_of_sale()
    {
        var career = new CareerProgress();
        career.Start(7);
        career.Credits = 1000;
        var coffee = UpgradeCatalog.Get(UpgradeKind.Coffee);

        Assert.False(career.Buy(coffee));
        career.NextShift = 2;
        Assert.True(career.Buy(coffee));
        Assert.True(career.Buy(coffee));
        Assert.False(career.Buy(coffee));
        Assert.Equal(1000 - coffee.Prices.Sum(), career.Credits);
        Assert.Equal(280f, career.NextRules().ClockSeconds);

        career.Credits = 10;
        Assert.False(career.Buy(UpgradeCatalog.Get(UpgradeKind.Lawyer)));
        Assert.Equal(10, career.Credits);
    }

    [Fact]
    public void Every_upgrade_changes_the_rules()
    {
        var rules = ShiftCatalog.Get(10);
        foreach (var upgrade in UpgradeCatalog.All)
        {
            Assert.NotEqual(rules, UpgradeCatalog.Apply(rules, kind => kind == upgrade.Kind ? 1 : 0));
        }
    }

    [Fact]
    public void Coffee_does_not_bring_back_a_clock_that_is_off()
    {
        var rules = UpgradeCatalog.Apply(ShiftCatalog.Get(3) with { ClockSeconds = 0f }, _ => 1);

        Assert.False(rules.HasClock);
    }

    [Fact]
    public void Each_shift_adds_exactly_one_rule()
    {
        for (var number = 1; number <= ShiftCatalog.Count; number++)
        {
            Assert.Equal(number, ShiftCatalog.Get(number).Protocol.Count);
        }

        Assert.Equal(5, ShiftCatalog.ChapterOf(ShiftCatalog.Count));
    }

    [Fact]
    public void Broken_saves_are_repaired()
    {
        var career = new CareerProgress { NextShift = 99, Credits = -5, Trust = 900, Contamination = 500, Upgrades = null!, Grades = null! };

        career.Sanitize();

        Assert.True(career.IsFinished);
        Assert.Equal(0, career.Credits);
        Assert.InRange(career.Trust, 1, 100);
        Assert.InRange(career.Contamination, 0, 99);
        Assert.Empty(career.Grades);
    }
}

public class DutyRecordsTests
{
    [Fact]
    public void Only_better_scores_are_records()
    {
        var records = new DutyRecords();

        Assert.True(records.Submit(3, 500));
        Assert.False(records.Submit(3, 500));
        Assert.False(records.Submit(3, 100));
        Assert.True(records.Submit(4, 100));
        Assert.Equal(500, records.BestOf(3));
    }
}

/// <summary>
/// Balance by simulation. The limits are wide on purpose: they catch a change that breaks the
/// difficulty curve, not a change of a few points (see docs/04-career).
/// </summary>
public class BalanceTests
{
    private const int Shifts = 200;

    private static float WinRate(int number, OfficerProfile profile)
    {
        var state = new OfficerState(60, 60, 15);
        var wins = Enumerable.Range(0, Shifts)
            .Count(i => SimulatedOfficer.Play(ShiftCatalog.Get(number), state, i * 17 + number, profile).Outcome == ShiftOutcome.Completed);
        return wins / (float)Shifts;
    }

    [Fact]
    public void The_first_shift_is_easy_even_for_a_weak_officer()
    {
        Assert.InRange(WinRate(1, OfficerProfile.Weak), 0.97f, 1f);
    }

    [Fact]
    public void The_last_shift_is_hard_for_the_weak_and_fair_for_the_strong()
    {
        Assert.InRange(WinRate(10, OfficerProfile.Weak), 0.1f, 0.5f);
        Assert.InRange(WinRate(10, OfficerProfile.Medium), 0.75f, 0.98f);
        Assert.InRange(WinRate(10, OfficerProfile.Strong), 0.95f, 1f);
    }

    [Fact]
    public void The_curve_goes_down_and_skill_makes_a_difference_from_the_middle_on()
    {
        var weak = Enumerable.Range(5, 6).Select(number => WinRate(number, OfficerProfile.Weak)).ToArray();

        // Small steps up are noise; a real one means that a shift is out of place.
        for (var i = 1; i < weak.Length; i++)
        {
            Assert.True(weak[i] <= weak[i - 1] + 0.03f, $"shift {i + 5}: {weak[i]:P0} after {weak[i - 1]:P0}");
        }

        for (var number = 6; number <= 10; number++)
        {
            var gap = WinRate(number, OfficerProfile.Medium) - WinRate(number, OfficerProfile.Weak);
            Assert.True(gap >= 0.07f, $"shift {number}: the medium officer is only {gap:P0} better than the weak one");
        }
    }

    [Fact]
    public void Penalties_never_get_softer_during_the_career()
    {
        for (var number = 2; number <= ShiftCatalog.Count; number++)
        {
            Assert.True(ShiftCatalog.Get(number).TrustPenalty >= ShiftCatalog.Get(number - 1).TrustPenalty);
            Assert.True(ShiftCatalog.Get(number).LeakContamination >= ShiftCatalog.Get(number - 1).LeakContamination);
        }
    }

    [Fact]
    public void Stamping_approve_on_everything_does_not_pay()
    {
        // A lazy strategy must stop working soon after the first day.
        var wins = 0;
        for (var seed = 0; seed < 100; seed++)
        {
            var shift = new Shift(ShiftCatalog.Get(5), new OfficerState(60, 60, 15), seed, new Core.Events.EventBus());
            while (shift.Result is null)
            {
                shift.Update(0.1f, new OfficerCommand(0, Confirm: true));
            }

            wins += shift.Result.Outcome == ShiftOutcome.Completed ? 1 : 0;
        }

        Assert.InRange(wins, 0, 25);
    }

    [Fact]
    public void A_simulated_officer_repeats_itself()
    {
        ShiftResult Play() => SimulatedOfficer.Play(ShiftCatalog.Get(6), OfficerState.Rookie, 99, OfficerProfile.Medium);

        Assert.Equal(Play(), Play());
    }
}

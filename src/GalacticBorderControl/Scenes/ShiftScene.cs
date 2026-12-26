using System;
using System.Collections.Generic;
using System.Linq;
using GalacticBorderControl.Audio;
using GalacticBorderControl.Core;
using GalacticBorderControl.Core.Events;
using GalacticBorderControl.Input;
using GalacticBorderControl.Rendering;
using GalacticBorderControl.UI;

namespace GalacticBorderControl.Scenes;

/// <summary>
/// The desk. It passes the player's commands to the <see cref="Shift"/> and turns its events
/// into sounds and short messages; <see cref="ShiftHud"/> does the drawing.
/// </summary>
public sealed class ShiftScene : Scene
{
    private const float NoticeSeconds = 2.2f;

    private readonly ShiftSetup _setup;
    private readonly EventBus _events = new();
    private readonly List<IDisposable> _subscriptions = new();
    private readonly Shift _shift;
    private readonly DeskController _controller;
    private readonly ShiftHud _hud;
    private readonly Menu _pauseMenu;
    private bool _paused;
    private float _time;
    private float _noticeLeft;

    /// <summary>Prepares a shift.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="setup">What to play.</param>
    public ShiftScene(GameServices services, ShiftSetup setup)
        : base(services)
    {
        _setup = setup;
        _shift = new Shift(setup.Rules, setup.State, setup.Seed, _events);
        _controller = new DeskController(services.Input);
        _hud = new ShiftHud(_shift, setup, services);
        _pauseMenu = new Menu { Top = 300f, OnBack = () => _paused = false }
            .Add(new ButtonItem(() => Text.Get("pause.resume"), () => _paused = false))
            .Add(new ButtonItem(() => Text.Get("menu.options"), () => Services.Scenes.Switch(new OptionsScene(Services, this))))
            .Add(new ButtonItem(() => Text.Get("pause.leave"), Leave));
    }

    /// <inheritdoc />
    public override bool PlaysMenuMusic => false;

    /// <inheritdoc />
    public override void Enter()
    {
        Listen<ShipArrived>(_ => Play(SoundCue.Dock));
        Listen<CargoStamped>(OnStamped);
        Listen<ScanPerformed>(OnScanned);
        Listen<ScanDenied>(_ => Play(SoundCue.Denied));
        Listen<ChoiceDenied>(_ => Play(SoundCue.Denied));
        Listen<TransmissionReceived>(_ => Play(SoundCue.Message));
        Listen<TransmissionClassified>(OnClassified);
        Listen<IncidentStarted>(_ => Play(SoundCue.Alarm));
        Listen<IncidentResolved>(_ => Play(SoundCue.Stamp));
        Listen<ReportAnswered>(OnReportAnswered);
        Listen<ClockWarning>(_ => Play(SoundCue.Tick));
        Listen<ClockExpired>(OnClockExpired);
        Listen<ShiftFinished>(OnFinished);
    }

    /// <inheritdoc />
    public override void Exit()
    {
        foreach (var subscription in _subscriptions)
        {
            subscription.Dispose();
        }

        _subscriptions.Clear();
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        if (_paused)
        {
            _pauseMenu.Update(Input, Services.Audio);
            return;
        }

        if (Input.Pause || Input.Touches.Any(touch => touch.Started && TouchLayout.IsOnPause(touch.Position)))
        {
            Pause();
            return;
        }

        if (GameInfo.IsDebugBuild && (Input.DebugForceWin || Input.DebugForceLoss))
        {
            _shift.ForceEnd(Input.DebugForceWin ? ShiftOutcome.Completed : ShiftOutcome.Dismissed);
            return;
        }

        _time += deltaSeconds;
        _noticeLeft -= deltaSeconds;
        if (_noticeLeft <= 0f)
        {
            _hud.Notice = string.Empty;
        }

        _shift.Update(deltaSeconds, _controller.Decide(_shift, deltaSeconds));
        _hud.HoveredButton = _controller.HoveredButton;
        _hud.EnlargedPanel = _controller.Lens.Panel;
    }

    /// <summary>Opens the pause menu, unless it is already open.</summary>
    public void Pause()
    {
        if (_paused)
        {
            return;
        }

        _paused = true;
        _pauseMenu.Select(0);
        Play(SoundCue.MenuBack);
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        _hud.Draw(renderer, _time);
        if (_paused)
        {
            // Almost opaque: pausing must not become free inspection time.
            ScreenDrawing.Dim(renderer, 0.94f);
            ScreenDrawing.DrawTitle(renderer, Text.Get("pause.title"), 160f);
            _pauseMenu.Draw(renderer);
        }
    }

    /// <summary>Subscribes and remembers to unsubscribe in <see cref="Exit"/>.</summary>
    private void Listen<TEvent>(Action<TEvent> handler) => _subscriptions.Add(_events.Subscribe(handler));

    private void Play(SoundCue cue) => Services.Audio.Play(cue);

    /// <summary>Shows a short message.</summary>
    private void Notify(string text, bool good)
    {
        _hud.Notice = text;
        _hud.NoticeIsGood = good;
        _noticeLeft = NoticeSeconds;
    }

    private void OnStamped(CargoStamped stamped)
    {
        Play(SoundCue.Stamp);
        Play(stamped.Entry.IsCorrect ? SoundCue.Correct : SoundCue.Citation);
        if (stamped.Entry.IsCorrect)
        {
            Notify(Text.Format("notice.correct", _setup.Rules.CreditsPerShip), good: true);
        }
    }

    private void OnScanned(ScanPerformed scan)
    {
        Play(SoundCue.Scan);
        if (scan.Found is not null)
        {
            Play(SoundCue.ScanFound);
        }
    }

    private void OnClassified(TransmissionClassified classified)
    {
        Play(classified.IsCorrect ? SoundCue.Correct : SoundCue.Citation);
        Notify(
            classified.IsCorrect
                ? Text.Format("notice.correct", Shift.PaperworkCredits)
                : Text.Format("notice.wrongThreat", Text.Get($"threat.{classified.Transmission.Level}")),
            classified.IsCorrect);
    }

    private void OnReportAnswered(ReportAnswered answered)
    {
        Play(answered.IsCorrect ? SoundCue.Correct : SoundCue.Citation);
        Notify(answered.IsCorrect ? Text.Format("notice.correct", Shift.PaperworkCredits) : Text.Get("notice.wrongReport"), answered.IsCorrect);
    }

    private void OnClockExpired(ClockExpired expired)
    {
        Play(SoundCue.TimeUp);
        Notify(Text.Format("notice.timeUp", expired.Unattended), good: false);
    }

    /// <summary>Saves the progress at once, so closing the window on the next screen loses nothing.</summary>
    private void OnFinished(ShiftFinished finished)
    {
        var result = finished.Result;
        var isRecord = false;
        if (_setup.IsCareer)
        {
            Services.Career.Finish(result);
            Services.SaveCareer();
        }
        else if (result.Outcome == ShiftOutcome.Completed)
        {
            isRecord = Services.Records.Submit(_setup.Rules.Protocol.Count, result.Score);
            Services.SaveRecords();
        }

        Play(result.Outcome == ShiftOutcome.Completed ? SoundCue.Success : SoundCue.Failure);
        Services.Scenes.Switch(new ResultScene(Services, _setup, result, isRecord));
    }

    /// <summary>Gives up. The shift simply starts again next time: nothing was saved.</summary>
    private void Leave() => Services.Scenes.Switch(_setup.IsCareer ? new CareerScene(Services) : new FreeDutyScene(Services));
}

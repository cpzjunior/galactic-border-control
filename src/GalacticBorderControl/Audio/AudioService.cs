using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Audio;
using GalacticBorderControl.Settings;

namespace GalacticBorderControl.Audio;

/// <summary>Every sound effect of the game.</summary>
public enum SoundCue
{
    /// <summary>A ship docks: a low hum and a clunk.</summary>
    Dock,

    /// <summary>A stamp hits the desk.</summary>
    Stamp,

    /// <summary>The stamp was right.</summary>
    Correct,

    /// <summary>The stamp was wrong: the citation printer.</summary>
    Citation,

    /// <summary>The scanner sweeps the crate.</summary>
    Scan,

    /// <summary>The scanner found something.</summary>
    ScanFound,

    /// <summary>Not possible: no energy, or too expensive.</summary>
    Denied,

    /// <summary>A human message comes in.</summary>
    Message,

    /// <summary>An incident starts.</summary>
    Alarm,

    /// <summary>One of the last seconds of the clock.</summary>
    Tick,

    /// <summary>The clock ran out.</summary>
    TimeUp,

    /// <summary>The shift was completed, or a new record was set.</summary>
    Success,

    /// <summary>The shift was failed.</summary>
    Failure,

    /// <summary>Credits are spent on an upgrade.</summary>
    Purchase,

    /// <summary>Menu selection moved or value changed.</summary>
    MenuMove,

    /// <summary>Menu item activated.</summary>
    MenuConfirm,

    /// <summary>Going back, or a disabled item.</summary>
    MenuBack,
}

/// <summary>
/// Plays the synthesized sound effects. Master volume goes to MonoGame's global
/// <c>SoundEffect.MasterVolume</c> (shared with the music); the effects volume is applied per sound.
/// </summary>
public sealed class AudioService : IDisposable
{
    private readonly Dictionary<SoundCue, SoundEffect> _effects = new();
    private float _sfxVolume = 1f;

    /// <summary>Synthesizes every effect. On machines without audio, the service stays silent.</summary>
    public AudioService()
    {
        try
        {
            // Noise at a low rate rumbles like a hull against a dock.
            Add(SoundCue.Dock, ToneGenerator.Generate(300f, 90f, 0.35f, Waveform.Noise, 0.22f));

            // A stamp is mostly a thump: very low noise, very short.
            Add(SoundCue.Stamp, ToneGenerator.Generate(260f, 60f, 0.12f, Waveform.Noise, 0.6f));
            Add(SoundCue.Correct, ToneGenerator.Generate(660f, 990f, 0.16f, Waveform.Triangle, 0.3f));
            Add(SoundCue.Citation, ToneGenerator.Generate(220f, 150f, 0.4f, Waveform.Square, 0.14f));

            // The scanner glides up and down with the light bar.
            Add(SoundCue.Scan, ToneGenerator.Generate(300f, 1100f, 0.45f, Waveform.Triangle, 0.22f));
            Add(SoundCue.ScanFound, ToneGenerator.Generate(1046f, 784f, 0.35f, Waveform.Square, 0.14f));
            Add(SoundCue.Denied, ToneGenerator.Generate(160f, 140f, 0.12f, Waveform.Square, 0.12f));
            Add(SoundCue.Message, ToneGenerator.Generate(880f, 660f, 0.2f, Waveform.Triangle, 0.28f));
            Add(SoundCue.Alarm, ToneGenerator.Generate(440f, 620f, 0.5f, Waveform.Square, 0.13f));
            Add(SoundCue.Tick, ToneGenerator.Generate(740f, 740f, 0.05f, Waveform.Triangle, 0.3f));
            Add(SoundCue.TimeUp, ToneGenerator.Generate(392f, 196f, 0.7f, Waveform.Triangle, 0.35f));
            Add(SoundCue.Success, ToneGenerator.Generate(392f, 1175f, 0.6f));
            Add(SoundCue.Failure, ToneGenerator.Generate(330f, 82f, 0.8f, Waveform.Triangle, 0.4f));
            Add(SoundCue.Purchase, ToneGenerator.Generate(988f, 1319f, 0.16f, Waveform.Triangle, 0.35f));
            Add(SoundCue.MenuMove, ToneGenerator.Generate(520f, 520f, 0.03f, Waveform.Triangle, 0.35f));
            Add(SoundCue.MenuConfirm, ToneGenerator.Generate(660f, 990f, 0.09f, Waveform.Triangle, 0.35f));
            Add(SoundCue.MenuBack, ToneGenerator.Generate(440f, 300f, 0.08f, Waveform.Triangle, 0.35f));
        }
        catch (Exception)
        {
            // No audio device (e.g. OpenAL missing): run silently instead of crashing.
            Dispose();
        }
    }

    /// <summary>Applies the volumes chosen in the options.</summary>
    /// <param name="settings">Current settings.</param>
    public void ApplySettings(GameSettings settings)
    {
        if (_effects.Count == 0)
        {
            return;
        }

        SoundEffect.MasterVolume = settings.MasterVolume / (float)GameSettings.MaxVolume;
        _sfxVolume = settings.SfxVolume / (float)GameSettings.MaxVolume;
    }

    /// <summary>Plays an effect.</summary>
    /// <param name="cue">Which effect.</param>
    /// <param name="pitch">-1 (one octave down) to 1 (one octave up).</param>
    /// <param name="pan">-1 (left speaker) to 1 (right speaker).</param>
    /// <param name="volume">Extra volume factor (0 to 1).</param>
    public void Play(SoundCue cue, float pitch = 0f, float pan = 0f, float volume = 1f)
    {
        if (_sfxVolume <= 0f || !_effects.TryGetValue(cue, out var effect))
        {
            return;
        }

        effect.Play(_sfxVolume * Math.Clamp(volume, 0f, 1f), Math.Clamp(pitch, -1f, 1f), Math.Clamp(pan, -1f, 1f));
    }

    /// <summary>Releases the sound buffers.</summary>
    public void Dispose()
    {
        foreach (var effect in _effects.Values)
        {
            effect.Dispose();
        }

        _effects.Clear();
    }

    /// <summary>Wraps PCM bytes into a MonoGame sound.</summary>
    private void Add(SoundCue cue, byte[] pcm) =>
        _effects[cue] = new SoundEffect(pcm, ToneGenerator.SampleRate, AudioChannels.Mono);
}

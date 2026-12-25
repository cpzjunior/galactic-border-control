| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 5. Audio

The game ships **no audio files**. Sounds and music are synthesized when it starts.

## Effects from oscillators

`ToneGenerator.Generate` builds a sound in four steps:

1. an **oscillator** produces a wave whose pitch slides from a start to an end frequency;
2. an **envelope** shapes the volume: a 4 ms attack (no clicks) and a linear fade-out;
3. the samples are multiplied by the amplitude;
4. they become **16-bit mono PCM**, the format `SoundEffect` expects.

| Waveform | Sound | Used for |
|---|---|---|
| Square | Bright and buzzy | Citations, alarms, "not possible" |
| Triangle | Soft and round | Right stamps, scanner, messages, menus |
| Noise | Random values, each held for one cycle | Docking and stamps |

| Cue | Recipe |
|---|---|
| `Dock` | 350 ms of noise from 300 to 90 Hz: a hull against a dock |
| `Stamp` | 120 ms of noise from 260 to 60 Hz: a thump |
| `Correct` | Triangle rising from 660 to 990 Hz |
| `Citation` | Square falling from 220 to 150 Hz: a grumpy printer |
| `Scan` | Triangle gliding from 300 to 1100 Hz |
| `Alarm` | Square rising from 440 to 620 Hz |
| `Tick` | 50 ms at 740 Hz, once per second in the last ten |

A stamp plays two sounds at once: the thump is the action, the second one is the verdict.

## The music

`Audio/Music/` describes songs as data (`Song`, `Note`) and renders them with `SongRenderer`:
lead, arpeggio, bass and a soft kick, then a low-pass filter and a safe peak level.

`MenuTheme` is an original 16-bar loop at **92 BPM in A minor**, waiting-room music for a space
station:

- **Chords:** Am - F - C - G, with a quieter middle section without drums.
- **Bass:** short notes with silences between them. It tiptoes.
- **Melody:** only the A minor pentatonic scale (A C D E G), so no note clashes, and nothing above
  G5 (784 Hz), so nothing is piercing.

`MusicTests` check the scale, the pitch limit, the length of the loop and the peak level.
`MusicService` plays it on menus and fades it out during shifts, where reading needs silence.

Back to the [README](../../README.md)

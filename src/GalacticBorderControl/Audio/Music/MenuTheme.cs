using System.Collections.Generic;

namespace GalacticBorderControl.Audio.Music;

/// <summary>
/// The menu music: an original 16-bar loop composed for this game, waiting-room music for a
/// space station where nobody has called your number yet.
/// </summary>
/// <remarks>
/// Choices that keep it pleasant for hours:
/// <list type="bullet">
/// <item>An unhurried tempo (92 BPM) in A minor: Am - F - C - G, melancholic but never sad.</item>
/// <item>Melody only on the A minor pentatonic scale (A C D E G): no clashing notes.</item>
/// <item>Nothing above G5 (784 Hz): no piercing highs.</item>
/// <item>A bass that tiptoes (short notes with silences between them) sounds like someone
/// sneaking past the reception; a middle section without drums gives the ear a break.</item>
/// </list>
/// </remarks>
public static class MenuTheme
{
    /// <summary>Highest MIDI note any instrument may use (G5).</summary>
    public const int HighestNote = 79;

    /// <summary>Pitch classes of the A minor pentatonic scale (C=0, D=2, E=4, G=7, A=9).</summary>
    public static readonly int[] MelodyScale = { 0, 2, 4, 7, 9 };

    private const int BeatsPerBar = 4;

    // Chords as (bass root, arpeggio notes); MIDI numbers.
    private static readonly (int Bass, int[] Arp) Am = (45, new[] { 57, 60, 64, 69 });
    private static readonly (int Bass, int[] Arp) F = (41, new[] { 53, 57, 60, 65 });
    private static readonly (int Bass, int[] Arp) C = (48, new[] { 55, 60, 64, 67 });
    private static readonly (int Bass, int[] Arp) G = (43, new[] { 55, 59, 62, 67 });
    private static readonly (int Bass, int[] Arp) Dm = (50, new[] { 57, 62, 65, 69 });
    private static readonly (int Bass, int[] Arp) Em = (40, new[] { 55, 59, 64, 67 });

    /// <summary>Builds the song.</summary>
    public static Song Create()
    {
        var chords = new[]
        {
            Am, F, C, G, // A
            Am, F, C, G, // A'
            Dm, Am, Dm, Em, // B: contrast, no kick drum
            Am, F, G, Am, // A'': comes home
        };

        // Melody per bar: (MIDI note or 0 for a rest, length in beats). Each bar sums to 4 beats.
        var melody = new (int Midi, float Beats)[][]
        {
            new[] { (0, 0.5f), (69, 0.5f), (72, 0.5f), (69, 0.5f), (76, 1.5f), (74, 0.5f) },
            new[] { (72, 1f), (69, 1f), (0, 2f) },
            new[] { (0, 0.5f), (67, 0.5f), (72, 0.5f), (67, 0.5f), (76, 1f), (74, 1f) },
            new[] { (74, 1f), (67, 1f), (0, 2f) },

            new[] { (0, 0.5f), (69, 0.5f), (72, 0.5f), (69, 0.5f), (76, 1f), (79, 1f) },
            new[] { (76, 0.5f), (74, 0.5f), (72, 1f), (69, 2f) },
            new[] { (67, 0.5f), (69, 0.5f), (72, 1f), (74, 0.5f), (72, 0.5f), (67, 1f) },
            new[] { (67, 3f), (0, 1f) },

            new[] { (0, 1f), (69, 1f), (74, 2f) },
            new[] { (72, 1f), (69, 1f), (64, 2f) },
            new[] { (0, 1f), (69, 1f), (74, 1f), (76, 1f) },
            new[] { (76, 3f), (0, 1f) },

            new[] { (0, 0.5f), (69, 0.5f), (72, 0.5f), (69, 0.5f), (76, 1.5f), (74, 0.5f) },
            new[] { (72, 1f), (69, 1f), (72, 1f), (74, 1f) },
            new[] { (74, 0.5f), (72, 0.5f), (67, 1f), (67, 1f), (64, 1f) },
            new[] { (69, 3f), (0, 1f) },
        };

        var notes = new List<Note>();
        for (var bar = 0; bar < chords.Length; bar++)
        {
            var start = bar * BeatsPerBar;
            var chord = chords[bar];
            var isContrastSection = bar is >= 8 and < 12;

            AddBass(notes, chord.Bass, start);
            AddArpeggio(notes, chord.Arp, start);
            if (!isContrastSection)
            {
                notes.Add(new Note(Instrument.Kick, 0, start, 0.5f));
                notes.Add(new Note(Instrument.Kick, 0, start + 2.5f, 0.5f));
            }

            var beat = (float)start;
            foreach (var (midi, length) in melody[bar])
            {
                if (midi > 0)
                {
                    notes.Add(new Note(Instrument.Lead, midi, beat, length));
                }

                beat += length;
            }
        }

        return new Song(92f, chords.Length * BeatsPerBar, notes);
    }

    /// <summary>A tiptoeing bass: root, silence, fifth, octave. Short notes leave air between them.</summary>
    private static void AddBass(List<Note> notes, int root, int barStart)
    {
        notes.Add(new Note(Instrument.Bass, root, barStart, 0.45f));
        notes.Add(new Note(Instrument.Bass, root + 7, barStart + 1.5f, 0.35f));
        notes.Add(new Note(Instrument.Bass, root + 12, barStart + 2f, 0.45f));
        notes.Add(new Note(Instrument.Bass, root + 7, barStart + 3f, 0.6f));
    }

    /// <summary>Off-beat eighth notes climbing the chord, like blinking lights on a console.</summary>
    private static void AddArpeggio(List<Note> notes, int[] chord, int barStart)
    {
        for (var i = 0; i < chord.Length; i++)
        {
            notes.Add(new Note(Instrument.Arpeggio, chord[i], barStart + i + 0.5f, 0.45f));
        }
    }
}

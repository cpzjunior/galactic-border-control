using System;
using System.Collections.Generic;
using System.Linq;

namespace GalacticBorderControl.Settings;

/// <summary>Colors of the menus and the station. The actual colors live in <c>Rendering/Themes.cs</c>.</summary>
public enum ThemeId
{
    /// <summary>Dark blue with a teal glow (default).</summary>
    Station,

    /// <summary>Amber on brown, like an old terminal.</summary>
    Amber,

    /// <summary>Green phosphor.</summary>
    Phosphor,

    /// <summary>Purple and pink.</summary>
    Nebula,
}

/// <summary>
/// Player preferences persisted between sessions. Plain settable properties, because the
/// object is saved and loaded as JSON.
/// </summary>
public sealed class GameSettings
{
    /// <summary>Highest value of every volume.</summary>
    public const int MaxVolume = 100;

    /// <summary>Null until the player picks a language on first launch.</summary>
    public string? Language { get; set; }

    /// <summary>Overall volume (0-100), applied on top of music and effects.</summary>
    public int MasterVolume { get; set; } = 80;

    /// <summary>Menu music volume (0-100).</summary>
    public int MusicVolume { get; set; } = 60;

    /// <summary>Sound effects volume (0-100).</summary>
    public int SfxVolume { get; set; } = 80;

    /// <summary>
    /// False to play the career without a clock. Reading speed is not the skill this game
    /// tests, least of all in a second language.
    /// </summary>
    public bool CareerClock { get; set; } = true;

    /// <summary>Borderless fullscreen instead of a window.</summary>
    public bool Fullscreen { get; set; }

    /// <summary>Colors of the station.</summary>
    public ThemeId Theme { get; set; } = ThemeId.Station;

    /// <summary>Flashes and moving ships. Some players find motion effects uncomfortable.</summary>
    public bool VisualEffects { get; set; } = true;

    /// <summary>Last choices made on the free duty screen.</summary>
    public DutySettings FreeDuty { get; set; } = new();

    /// <summary>Fixes values that may have been hand-edited or saved by an older version.</summary>
    /// <param name="supportedLanguages">Language codes the game knows.</param>
    public void Sanitize(IEnumerable<string> supportedLanguages)
    {
        MasterVolume = Math.Clamp(MasterVolume, 0, MaxVolume);
        MusicVolume = Math.Clamp(MusicVolume, 0, MaxVolume);
        SfxVolume = Math.Clamp(SfxVolume, 0, MaxVolume);
        Theme = Enum.IsDefined(Theme) ? Theme : ThemeId.Station;

        if (Language is not null && !supportedLanguages.Contains(Language))
        {
            Language = null;
        }

        FreeDuty ??= new DutySettings();
        FreeDuty.Sanitize();
    }
}

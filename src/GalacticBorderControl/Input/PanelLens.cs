using System.Collections.Generic;
using System.Linq;
using GalacticBorderControl.Core;
using GalacticBorderControl.UI;

namespace GalacticBorderControl.Input;

/// <summary>
/// Enlarges a panel while a finger holds it: the documents are small on a phone. The finger may
/// slide away to uncover the text; only lifting it closes the panel. Apart from the devices, so
/// it can be unit tested.
/// </summary>
public sealed class PanelLens
{
    private int _finger;

    /// <summary>The enlarged panel, or null.</summary>
    public DeskPanel? Panel { get; private set; }

    /// <summary>Reads the fingers of this frame.</summary>
    /// <param name="touches">Fingers currently on the screen.</param>
    /// <param name="phase">What is on the desk: there is only something to enlarge during an inspection.</param>
    public void Update(IReadOnlyList<TouchPoint> touches, ShiftPhase phase)
    {
        if (phase != ShiftPhase.Inspecting || !touches.Any(touch => touch.Id == _finger && !touch.Started))
        {
            Panel = null;
        }

        if (Panel is not null || phase != ShiftPhase.Inspecting)
        {
            return;
        }

        foreach (var touch in touches)
        {
            if (touch.Started && DeskLayout.PanelAt(touch.Position) is { } panel)
            {
                Panel = panel;
                _finger = touch.Id;
                return;
            }
        }
    }
}

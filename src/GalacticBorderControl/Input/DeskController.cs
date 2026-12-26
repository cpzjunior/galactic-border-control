using Microsoft.Xna.Framework;
using GalacticBorderControl.Core;
using GalacticBorderControl.Core.Controllers;
using GalacticBorderControl.UI;

namespace GalacticBorderControl.Input;

/// <summary>
/// The human officer. Mouse, keyboard, gamepad and fingers all work at the same time and end up as the
/// same <see cref="OfficerCommand"/>, so the shift cannot tell them apart.
/// </summary>
public sealed class DeskController : IOfficerController
{
    /// <summary>
    /// Input is ignored for a moment after the desk changes, so a second click meant for the
    /// previous screen does not answer a question nobody has read yet.
    /// </summary>
    private const float SettleSeconds = 0.25f;

    private readonly InputState _input;

    /// <summary>Creates the controller.</summary>
    /// <param name="input">Input snapshot.</param>
    public DeskController(InputState input)
    {
        _input = input;
    }

    /// <summary>Button under the mouse, or -1. The HUD highlights it.</summary>
    public int HoveredButton { get; private set; } = -1;

    /// <summary>Enlarges a panel while a finger holds it.</summary>
    public PanelLens Lens { get; } = new();

    /// <inheritdoc />
    public OfficerCommand Decide(Shift shift, float deltaSeconds)
    {
        HoveredButton = FindHovered(shift);
        Lens.Update(_input.Touches, shift.Phase);

        // An enlarged panel hides the buttons, and a stamp cannot be taken back.
        if (Lens.Panel is not null || shift.PhaseSeconds < SettleSeconds)
        {
            return OfficerCommand.None;
        }

        if (shift.Phase == ShiftPhase.Citation)
        {
            return new OfficerCommand(-1, Confirm: _input.Confirm || _input.LeftClicked);
        }

        var clicked = _input.LeftClicked ? HoveredButton : -1;
        if (clicked == DeskLayout.ScanButton || _input.Scan)
        {
            return new OfficerCommand(-1, Scan: true);
        }

        return new OfficerCommand(clicked >= 0 ? clicked : _input.DeskChoice);
    }

    /// <summary>Index of the button under the mouse.</summary>
    private int FindHovered(Shift shift)
    {
        // A finger that left the screen is not over anything.
        if (_input.UsingTouch && _input.Touches.Count == 0)
        {
            return -1;
        }

        var buttons = DeskLayout.Buttons(shift.Phase, shift.Rules.HasScanner);
        var mouse = new Point((int)_input.MousePosition.X, (int)_input.MousePosition.Y);
        for (var i = 0; i < buttons.Count; i++)
        {
            if (buttons[i].Contains(mouse))
            {
                return i;
            }
        }

        return -1;
    }
}

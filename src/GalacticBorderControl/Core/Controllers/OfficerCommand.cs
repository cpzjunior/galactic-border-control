namespace GalacticBorderControl.Core.Controllers;

/// <summary>
/// What an officer wants to do this frame. The three buttons of the desk always mean "choice
/// 0, 1 or 2"; the shift decides what a choice is right now (a stamp, a threat level, a
/// decision, an answer). One small command covers mouse, keyboard, gamepad and simulations.
/// </summary>
/// <param name="Choice">0, 1 or 2, or -1 for none.</param>
/// <param name="Scan">True to run the scanner.</param>
/// <param name="Confirm">True to put away a citation.</param>
public readonly record struct OfficerCommand(int Choice, bool Scan = false, bool Confirm = false)
{
    /// <summary>Do nothing.</summary>
    public static OfficerCommand None { get; } = new(-1);
}

/// <summary>Someone, or something, sitting at the desk (Strategy pattern).</summary>
public interface IOfficerController
{
    /// <summary>Decides what to do in this step.</summary>
    /// <param name="shift">The shift, read only by convention.</param>
    /// <param name="deltaSeconds">Step duration.</param>
    OfficerCommand Decide(Shift shift, float deltaSeconds);
}

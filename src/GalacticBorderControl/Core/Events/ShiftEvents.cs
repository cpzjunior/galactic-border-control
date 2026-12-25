namespace GalacticBorderControl.Core.Events;

/// <summary>A new ship docked.</summary>
/// <param name="Cargo">Its cargo.</param>
public sealed record ShipArrived(Cargo Cargo);

/// <summary>A ship was stamped.</summary>
/// <param name="Entry">Cargo, stamp and expected verdict.</param>
public sealed record CargoStamped(LogEntry Entry);

/// <summary>The scanner ran.</summary>
/// <param name="Found">The hidden item, or null if there was nothing.</param>
public sealed record ScanPerformed(ItemKind? Found);

/// <summary>The player asked for a scan that is not possible (no energy, or already scanned).</summary>
public sealed record ScanDenied;

/// <summary>A human message was intercepted.</summary>
/// <param name="Transmission">The message.</param>
public sealed record TransmissionReceived(Transmission Transmission);

/// <summary>A human message was classified.</summary>
/// <param name="Transmission">The message.</param>
/// <param name="Answer">What the player said.</param>
/// <param name="IsCorrect">True if it was right.</param>
public sealed record TransmissionClassified(Transmission Transmission, ThreatLevel Answer, bool IsCorrect);

/// <summary>Something unlikely happened.</summary>
/// <param name="Incident">What.</param>
public sealed record IncidentStarted(Incident Incident);

/// <summary>The player dealt with an incident.</summary>
/// <param name="Incident">Which one.</param>
/// <param name="Choice">0 or 1.</param>
public sealed record IncidentResolved(Incident Incident, int Choice);

/// <summary>A choice was not possible (too expensive).</summary>
public sealed record ChoiceDenied;

/// <summary>A report question was answered.</summary>
/// <param name="IsCorrect">True if it was right.</param>
public sealed record ReportAnswered(bool IsCorrect);

/// <summary>One of the last seconds of the shift clock.</summary>
/// <param name="SecondsLeft">Whole seconds left.</param>
public sealed record ClockWarning(int SecondsLeft);

/// <summary>The clock ran out with ships still waiting.</summary>
/// <param name="Unattended">How many ships nobody inspected.</param>
public sealed record ClockExpired(int Unattended);

/// <summary>The shift is over.</summary>
/// <param name="Result">How it went.</param>
public sealed record ShiftFinished(ShiftResult Result);

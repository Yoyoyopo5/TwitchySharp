namespace TwitchySharp.EventSub.Notifications;

/// <summary>
/// Contains information about a specific Automod hold, including the Automod settings that triggered the hold.
/// </summary>
public record AutomodHold
{
    /// <summary>
    /// The Automod category that triggered the hold.
    /// </summary>
    public required AutomodMessageCategory Category { get; init; }
    /// <summary>
    /// The level of severity of the held message, where 1 is the most severe.
    /// </summary>
    public required AutomodCaughtMessageSeverity Level { get; init; }
    /// <summary>
    /// The bounds of the text that caused the message to be caught.
    /// </summary>
    public required AutomodHoldBoundary[] Boundaries { get; init; }
}

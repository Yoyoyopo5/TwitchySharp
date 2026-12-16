using Yoyoyopo5.ValueWrapper;

namespace TwitchySharp.EventSub.Notifications;

/// <summary>
/// Contains static definitions for possible reasons Automod holds a message.
/// </summary>
/// <param name="Value"></param>
[Wrapper<string>]
public readonly partial record struct AutomodHoldReason(string Value)
{
    /// <summary>
    /// The Automod held the message due to its configuration.
    /// </summary>
    public static AutomodHoldReason Automod { get; } = new("automod");
    /// <summary>
    /// The Automod held the message due to a manually blocked term appearing in it.
    /// </summary>
    public static AutomodHoldReason BlockedTerm { get; } = new("blocked_term");
    /// <summary>
    /// The Automod held the message due to it containing a link.
    /// </summary>
    /// <remarks>
    /// This hold reason can occur when the "Hold Hyperlinks for Review" Automod setting is enabled.
    /// </remarks>
    public static AutomodHoldReason BlockedLink { get; } = new("blocked_link");
    /// <summary>
    /// The Automod held the message for a reason that is not otherwise categorized.
    /// </summary>
    public static AutomodHoldReason Unknown { get; } = new("unknown");
}

namespace TwitchySharp.EventSub.Notifications;

/// <summary>
/// Contains information about the message that was caught by Automod.
/// </summary>
public record AutomodCaughtChatMessage
{
    /// <summary>
    /// The full text of the message.
    /// </summary>
    public required string Text { get; init; }
    /// <summary>
    /// The message that triggered the AutoMod, split into text, emote and Cheermote fragments, in order.
    /// </summary>
    /// <remarks>
    /// Together, the fragments make up the whole message, not only the parts that caused the hold.
    /// </remarks>
    public required AutomodCaughtMessageFragment[] Fragments { get; init; }
}

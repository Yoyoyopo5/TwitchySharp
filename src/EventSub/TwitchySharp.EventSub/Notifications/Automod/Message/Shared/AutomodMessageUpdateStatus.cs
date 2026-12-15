using Yoyoyopo5.ValueWrapper;

namespace TwitchySharp.EventSub.Notifications;

/// <summary>
/// Represents the status of an updated automod message.
/// </summary>
[Wrapper<string>]
public readonly partial record struct AutomodMessageUpdateStatus(string Value)
{
    /// <summary>
    /// The message was approved by a moderator.
    /// </summary>
    public static AutomodMessageUpdateStatus Approved { get; } = new("approved");
    /// <summary>
    /// The message was denied by a moderator.
    /// </summary>
    public static AutomodMessageUpdateStatus Denied { get; } = new("denied");
}

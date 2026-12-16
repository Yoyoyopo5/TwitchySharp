using Yoyoyopo5.ValueWrapper;

namespace TwitchySharp.EventSub.Notifications;

/// <summary>
/// Contains static definitions for possible suspicious user statuses.
/// </summary>
/// <param name="Value">The string value of the suspicious user status.</param>
[Wrapper<string>]
public readonly partial record struct SuspiciousUserStatus(string Value)
{
    /// <summary>
    /// The user is being monitored. Their messages appear in chat.
    /// </summary>
    public static SuspiciousUserStatus ActiveMonitoring { get; } = new("active_monitoring");
    /// <summary>
    /// The user is restricted. Their messages are withheld from chat.
    /// </summary>
    public static SuspiciousUserStatus Restricted { get; } = new("restricted");
    /// <summary>
    /// The user's suspicious user status was removed.
    /// </summary>
    public static SuspiciousUserStatus NoTreatment { get; } = new("no_treatment");
}

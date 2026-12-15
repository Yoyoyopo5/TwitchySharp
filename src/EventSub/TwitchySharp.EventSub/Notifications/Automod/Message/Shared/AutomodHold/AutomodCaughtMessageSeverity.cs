using Yoyoyopo5.ValueWrapper;

namespace TwitchySharp.EventSub.Notifications;

/// <summary>
/// The level of severity for a message caught by AutoMod.
/// </summary>
/// <remarks>
/// Ranges from 1 to 4, where 1 is the most severe.
/// AutoMod holds a message when its level is at or below the channel's AutoMod level for that category.
/// Is 0 if AutoMod couldn't determine the category or the message was held for another reason, such as a blocked term.
/// </remarks>
/// <param name="Value">The integer value of the severity level.</param>
[Wrapper<int>]
public readonly partial record struct AutomodCaughtMessageSeverity(int Value)
{
    public static bool operator >(AutomodCaughtMessageSeverity a, AutomodCaughtMessageSeverity b)
        => a.Value > b.Value;

    public static bool operator <(AutomodCaughtMessageSeverity a, AutomodCaughtMessageSeverity b)
        => a.Value < b.Value;
}

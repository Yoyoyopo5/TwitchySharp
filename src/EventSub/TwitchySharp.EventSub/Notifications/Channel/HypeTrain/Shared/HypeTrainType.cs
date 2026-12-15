using Yoyoyopo5.ValueWrapper;

namespace TwitchySharp.EventSub.Notifications;

/// <summary>
/// Contains static definitions for possible Hype Train types.
/// </summary>
/// <param name="Value">The string value of the Hype Train type.</param>
[Wrapper<string>]
public readonly partial record struct HypeTrainType(string Value)
{
    /// <summary>
    /// A hype train type that unlocks subscription discounts.
    /// </summary>
    /// <remarks>
    /// For more information, see <see href="https://help.twitch.tv/s/article/hype-train-guide#special">Special Hype Trains</see>.
    /// </remarks>
    public static HypeTrainType Treasure { get; } = new("treasure");
    /// <summary>
    /// A hype train type that gives contributors the Golden Kappa emote.
    /// </summary>
    /// <remarks>
    /// <inheritdoc cref="Treasure"/>
    /// </remarks>
    public static HypeTrainType GoldenKappa { get; } = new("golden_kappa");
    /// <summary>
    /// An ultra-rare specialty Hype Train that gives contributors one of three golden emotes.
    /// </summary>
    /// <remarks>
    /// <inheritdoc cref="Treasure"/>
    /// </remarks>
    public static HypeTrainType Mythic { get; } = new("mythic");
    /// <summary>
    /// A normal Hype Train.
    /// </summary>
    public static HypeTrainType Regular { get; } = new("regular");
}

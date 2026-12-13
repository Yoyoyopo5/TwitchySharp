using Yoyoyopo5.ValueWrapper;

namespace TwitchySharp.Api.Helix.Chat;

/// <summary>
/// A reason why a chat message could not be sent.
/// </summary>
/// <remarks>
/// Contains static definitions for potential drop reasons.
/// </remarks>
/// <param name="Value">The <see langword="string"/> value of the drop reason.</param>
[Wrapper<string>]
public readonly partial record struct MessageDropReasonCode(string Value)
{
    /// <summary>
    /// The message is identical to the previous message the sender sent less than 30 seconds ago.
    /// </summary>
    public static MessageDropReasonCode MessageDuplicate { get; } = new("msg_duplicate");
    /// <summary>
    /// The sender is permanently banned from the chat room.
    /// </summary>
    public static MessageDropReasonCode UserBanned { get; } = new("user_banned");
    /// <summary>
    /// The sender has a warning they must acknowledge before they can chat.
    /// </summary>
    public static MessageDropReasonCode UserWarned { get; } = new("user_warned");
    /// <summary>
    /// The sender is timed out in the chat room.
    /// </summary>
    public static MessageDropReasonCode UserTimedOut { get; } = new("user_timed_out");
    /// <summary>
    /// The chat room is in emote-only mode.
    /// </summary>
    public static MessageDropReasonCode EmoteOnlyMode { get; } = new("emote_only_mode");
    /// <summary>
    /// The chat room is in slow mode and the sender is sending messages too quickly.
    /// </summary>
    public static MessageDropReasonCode SlowMode { get; } = new("slow_mode");
    /// <summary>
    /// The chat room is in followers-only mode.
    /// </summary>
    public static MessageDropReasonCode FollowersOnlyMode { get; } = new("followers_only_mode");
    /// <summary>
    /// The chat room is in subscribers-only mode.
    /// </summary>
    public static MessageDropReasonCode SubscribersOnlyMode { get; } = new("subs_only_mode");
    /// <summary>
    /// The chat room is in unique-chat mode and the message is not unique.
    /// </summary>
    public static MessageDropReasonCode UniqueMode { get; } = new("unique_mode");
    /// <summary>
    /// The chat room requires a verified account to chat.
    /// </summary>
    public static MessageDropReasonCode VerifiedAccount { get; } = new("verified_account");
    /// <summary>
    /// The message conflicts with the channel's moderation settings.
    /// </summary>
    public static MessageDropReasonCode ChannelSettings { get; } = new("channel_settings");
    /// <summary>
    /// AutoMod is holding the message for review.
    /// </summary>
    public static MessageDropReasonCode AutoModHeld { get; } = new("automod_held");
    /// <summary>
    /// The message could not be sent. See <c>message</c> for details.
    /// </summary>
    public static MessageDropReasonCode MessageRejected { get; } = new("msg_rejected");
    /// <summary>
    /// The message contains too many characters that cannot be processed.
    /// </summary>
    public static MessageDropReasonCode MessageBadCharacters { get; } = new("msg_bad_characters");
    /// <summary>
    /// The sender's email address is banned from the channel.
    /// </summary>
    public static MessageDropReasonCode BannedEmailAlias { get; } = new("banned_email_alias");
    /// <summary>
    /// The sender's phone number is banned from the channel.
    /// </summary>
    public static MessageDropReasonCode BannedPhoneAlias { get; } = new("banned_phone_alias");
    /// <summary>
    /// The chat room requires a verified phone number to chat.
    /// </summary>
    public static MessageDropReasonCode VerifiedPhoneNumber { get; } = new("verified_phone_number");
    /// <summary>
    /// The channel does not exist or is suspended.
    /// </summary>
    public static MessageDropReasonCode ChannelSuspended { get; } = new("channel_suspended");
}

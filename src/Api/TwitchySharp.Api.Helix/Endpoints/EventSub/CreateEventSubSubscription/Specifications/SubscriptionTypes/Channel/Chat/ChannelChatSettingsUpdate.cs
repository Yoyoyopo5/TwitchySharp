using System.Collections.Immutable;
using TwitchySharp.Infrastructure.Functional;

namespace TwitchySharp.Api.Helix.EventSub.Subscriptions;
/// <summary>
/// Sends a notification for when a broadcaster's chat settings are updated.
/// </summary>
/// <remarks>
/// <para>
/// This includes changes to emote-only mode, followers-only mode or how long users must have followed,
/// slow mode or its wait time, subscriber-only mode, unique chat mode.
/// </para>
/// <para>
/// You receive one notification for each of these settings that changes, so an update that changes several of them at once sends several notifications.
/// Each notification contains the current values of all of these settings, not only the setting that changed.
/// </para>
/// <para>
/// Notifications are not sent when <i>only</i> the non-moderator chat delay was changed,
/// or when an update is performed that sets a setting to the value it already had.
/// </para>
/// <para>
/// <b>Note:</b> if the <see cref="UserId"/> isn't already joined to the chat room,
/// this subscription counts toward that user's <see href="https://dev.twitch.tv/docs/chat/#concurrent-join-limits">chat join limits</see>.
/// </para>
/// <para>
/// <b>Note:</b> the <see cref="UserId"/> must be able to join the broadcaster's chat room.
/// If that user is banned from the channel, or either account is suspended, the subscription request fails with 403 Forbidden, and an existing subscription is revoked.
/// </para>
/// <para>
/// Requires a user access token that includes <see cref="Scope.UserReadChat"/>, or
/// an app access token where the <paramref name="UserId"/> has created a user access token with <see cref="Scope.UserBot"/> and <see cref="Scope.ChannelBot"/> (from broadcaster or moderator status).
/// The user who created the access token must be the same user as the <paramref name="UserId"/>.
/// </para>
/// See <see href="https://dev.twitch.tv/docs/eventsub/reference/chat#channel-chat-settings-update">Channel Chat Settings Update</see> for more information.
/// </remarks>
/// <param name="BroadcasterUserId">The user id of the broadcaster (channel) to receive chat settings update events for.</param>
/// <param name="UserId">The user id of the user to read chat as.</param>
public sealed record ChannelChatSettingsUpdate(UserId BroadcasterUserId, UserId UserId)
    : EventSubSubscriptionTypeSpecification, IConditionConstructable<ChannelChatSettingsUpdate>
{
    /// <inheritdoc/>
    public override EventSubSubscriptionType Type => EventSubSubscriptionType.ChannelChatSettingsUpdate;
    /// <inheritdoc/>
    public static EventSubSubscriptionType SubscriptionType => EventSubSubscriptionType.ChannelChatSettingsUpdate;
    /// <inheritdoc/>
    public override EventSubSubscriptionAuthenticationContext.UserAuthorized AuthenticationContext
        => new()
        {
            Identity = new TwitchIdentity.User(UserId),
            ValidScopes = ImmutableHashSet.Create(Scope.UserReadChat)
        };
    /// <inheritdoc/>
    public override IReadOnlyDictionary<ConditionKey, object> Condition { get; }
        = new EventSubSubscriptionCondition()
            .Set(new("broadcaster_user_id"), BroadcasterUserId)
            .Set(new("user_id"), UserId);
    /// <inheritdoc/>
    public static Result<ChannelChatSettingsUpdate> FromCondition(IReadOnlyDictionary<ConditionKey, string> condition)
        => condition
            .GetRequiredValue(new("broadcaster_user_id"), out UserId BroadcasterUserId, value => new(value))
            .GetRequiredValue(new("user_id"), out UserId UserId, value => new(value))
            .Map(_ => new ChannelChatSettingsUpdate(BroadcasterUserId, UserId));
}

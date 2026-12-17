using System.Collections.Immutable;
using TwitchySharp.Infrastructure.Functional;

namespace TwitchySharp.Api.Helix.EventSub.Subscriptions;
/// <summary>
/// Sends a notification when any user sends a message to a channel's chat room.
/// </summary>
/// <remarks>
/// <para id="user-already-joined-note">
/// <b>Note:</b> if the authorizing user isn't already joined to the chat room,
/// this subscription counts toward that user's <see href="https://dev.twitch.tv/docs/chat/#concurrent-join-limits">chat join limits</see>.
/// </para>
/// <para id="banned-user-note">
/// <b>Note:</b> the authorizing user must be able to join the broadcaster's chat room.
/// If that user is banned from the channel, or either account is suspended, the subscription request fails with 403 Forbidden, and an existing subscription is revoked.
/// </para>
/// <para>
/// Requires a user access token that includes <see cref="Scope.UserReadChat"/>, or
/// an app access token where the <paramref name="UserId"/> has created a user access token with <see cref="Scope.UserBot"/> and <see cref="Scope.ChannelBot"/> (from broadcaster or moderator status).
/// The user who created the access token must be the same user as the <paramref name="UserId"/>.
/// </para>
/// See <see href="https://dev.twitch.tv/docs/eventsub/reference/chat#channel-chat-message">Channel Chat Message</see> for more information.
/// </remarks>
/// <param name="BroadcasterUserId">The User ID of the channel to receive chat message events for.</param>
/// <param name="UserId">The User ID to read chat as.</param>
public sealed record ChannelChatMessage(UserId BroadcasterUserId, UserId UserId)
    : EventSubSubscriptionTypeSpecification, IConditionConstructable<ChannelChatMessage>
{
    /// <inheritdoc/>
    public override EventSubSubscriptionType Type => EventSubSubscriptionType.ChannelChatMessage;
    /// <inheritdoc/>
    public static EventSubSubscriptionType SubscriptionType => EventSubSubscriptionType.ChannelChatMessage;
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
            .Set(new ConditionKey("broadcaster_user_id"), BroadcasterUserId)
            .Set(new ConditionKey("user_id"), UserId);
    /// <inheritdoc/>
    public static Result<ChannelChatMessage> FromCondition(IReadOnlyDictionary<ConditionKey, string> condition)
        => condition
            .GetRequiredValue(new("broadcaster_user_id"), out UserId BroadcasterUserId, value => new(value))
            .GetRequiredValue(new("user_id"), out UserId UserId, value => new(value))
            .Map(_ => new ChannelChatMessage(BroadcasterUserId, UserId));
}

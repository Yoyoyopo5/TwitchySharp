using System.Collections.Immutable;
using TwitchySharp.Infrastructure.Functional;

namespace TwitchySharp.Api.Helix.EventSub.Subscriptions;
/// <summary>
/// Sends a notification when a moderator or bot has cleared all messages from the chat room.
/// </summary>
/// <remarks>
/// <inheritdoc cref="ChannelChatMessage" path="/remarks/para[@id = 'user-already-joined-note']"/>
/// <inheritdoc cref="ChannelChatMessage" path="/remarks/para[@id = 'banned-user-note']"/>
/// <para>
/// With an app access token (i.e. webhook or conduit),
/// if the broadcaster hasn't granted <see cref="Scope.ChannelBot"/> and the <see cref="UserId"/> is no longer one of the broadcaster's moderators, Twitch doesn't revoke the subscription right away.
/// The next time the broadcaster's chat is cleared, Twitch revokes the subscription with status <c>authorization_revoked</c> (not <c>moderator_removed</c>) instead of sending the notification.
/// </para>
/// <para>
/// Requires a user access token that includes <see cref="Scope.UserReadChat"/>, or
/// an app access token where the <paramref name="UserId"/> has created a user access token with <see cref="Scope.UserBot"/> and <see cref="Scope.ChannelBot"/> (from broadcaster or moderator status).
/// The user who created the access token must be the same user as the <paramref name="UserId"/>.
/// </para>
/// See <see href="https://dev.twitch.tv/docs/eventsub/reference/chat#channel-chat-clear">Channel Chat Clear</see> for more information.
/// </remarks>
/// <param name="BroadcasterUserId">The user id of the broadcaster (channel) to receive chat clear events for.</param>
/// <param name="UserId">The user id of the user to read chat as.</param>
public sealed record ChannelChatClear(UserId BroadcasterUserId, UserId UserId)
    : EventSubSubscriptionTypeSpecification, IConditionConstructable<ChannelChatClear>
{
    /// <inheritdoc/>
    public override EventSubSubscriptionType Type => EventSubSubscriptionType.ChannelChatClear;
    /// <inheritdoc/>
    public static EventSubSubscriptionType SubscriptionType => EventSubSubscriptionType.ChannelChatClear;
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
    public static Result<ChannelChatClear> FromCondition(IReadOnlyDictionary<ConditionKey, string> condition)
        => condition
            .GetRequiredValue(new("broadcaster_user_id"), out UserId BroadcasterUserId, value => new(value))
            .GetRequiredValue(new("user_id"), out UserId UserId, value => new(value))
            .Map(_ => new ChannelChatClear(BroadcasterUserId, UserId));
}

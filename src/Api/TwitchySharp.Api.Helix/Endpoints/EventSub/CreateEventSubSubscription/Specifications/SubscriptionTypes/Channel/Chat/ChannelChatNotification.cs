using System.Collections.Immutable;
using TwitchySharp.Infrastructure.Functional;

namespace TwitchySharp.Api.Helix.EventSub.Subscriptions;
/// <summary>
/// Sends a notification when an event that appears in chat occurs, such as someone subscribing to the channel or a subscription is gifted.
/// </summary>
/// <remarks>
/// <inheritdoc cref="ChannelChatMessage" path="/remarks/para[@id = 'user-already-joined-note']"/>
/// <inheritdoc cref="ChannelChatMessage" path="/remarks/para[@id = 'banned-user-note']"/>
/// <para>
/// Requires a user access token that includes <see cref="Scope.UserReadChat"/>, or
/// an app access token where the <paramref name="UserId"/> has created a user access token with <see cref="Scope.UserBot"/> and <see cref="Scope.ChannelBot"/> (from broadcaster or moderator status).
/// The user who created the access token must be the same user as the <paramref name="UserId"/>.
/// </para>
/// See <see href="https://dev.twitch.tv/docs/eventsub/reference/chat#channel-chat-notification">Channel Chat Notification</see> for more information.
/// </remarks>
/// <param name="BroadcasterUserId">The user id of the broadcaster (channel) to receive chat notification events for.</param>
/// <param name="UserId">The user id of the user to read chat as.</param>
public sealed record ChannelChatNotification(UserId BroadcasterUserId, UserId UserId)
    : EventSubSubscriptionTypeSpecification, IConditionConstructable<ChannelChatNotification>
{
    /// <inheritdoc/>
    public override EventSubSubscriptionType Type => EventSubSubscriptionType.ChannelChatNotification;
    /// <inheritdoc/>
    public static EventSubSubscriptionType SubscriptionType => EventSubSubscriptionType.ChannelChatNotification;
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
    public static Result<ChannelChatNotification> FromCondition(IReadOnlyDictionary<ConditionKey, string> condition)
        => condition
            .GetRequiredValue(new("broadcaster_user_id"), out UserId BroadcasterUserId, value => new(value))
            .GetRequiredValue(new("user_id"), out UserId UserId, value => new(value))
            .Map(_ => new ChannelChatNotification(BroadcasterUserId, UserId));
}

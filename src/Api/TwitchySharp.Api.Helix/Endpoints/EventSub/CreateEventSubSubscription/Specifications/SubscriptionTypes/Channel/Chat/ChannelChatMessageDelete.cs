using System.Collections.Immutable;
using TwitchySharp.Infrastructure.Functional;

namespace TwitchySharp.Api.Helix.EventSub.Subscriptions;
/// <summary>
/// Sends a notification when the broadcaster or a moderator removes a specific message from the chat room.
/// </summary>
/// <remarks>
/// <inheritdoc cref="ChannelChatMessage" path="/remarks/para[@id = 'user-already-joined-note']"/>
/// <inheritdoc cref="ChannelChatMessage" path="/remarks/para[@id = 'banned-user-note']"/>
/// <para>
/// <b>Note:</b> In a shared chat session, removing a message from the chat it was sent in also removes its copies from the other participating channels' chats.
/// Each of those channels receives its own notification, with its own <c>broadcaster_user_id</c>, <c>broadcaster_user_name</c> and <c>broadcaster_user_login</c>, and the <c>message_id</c> of the copy in its chat.
/// Removing a copy removes only that copy.
/// </para>
/// <para>
/// Requires a user access token that includes <see cref="Scope.UserReadChat"/>, or
/// an app access token where the <paramref name="UserId"/> has created a user access token with <see cref="Scope.UserBot"/> and <see cref="Scope.ChannelBot"/> (from broadcaster or moderator status).
/// The user who created the access token must be the same user as the <paramref name="UserId"/>.
/// </para>
/// See <see href="https://dev.twitch.tv/docs/eventsub/reference/chat#channel-chat-message-delete">Channel Chat Message Delete</see> for more information.
/// </remarks>
/// <param name="BroadcasterUserId">User id of the broadcaster (channel) to receive chat message delete events for.</param>
/// <param name="UserId">The user id of the user to read chat as.</param>
public sealed record ChannelChatMessageDelete(UserId BroadcasterUserId, UserId UserId)
    : EventSubSubscriptionTypeSpecification, IConditionConstructable<ChannelChatMessageDelete>
{
    /// <inheritdoc/>
    public override EventSubSubscriptionType Type => EventSubSubscriptionType.ChannelChatMessageDelete;
    /// <inheritdoc/>
    public static EventSubSubscriptionType SubscriptionType => EventSubSubscriptionType.ChannelChatMessageDelete;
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
    public static Result<ChannelChatMessageDelete> FromCondition(IReadOnlyDictionary<ConditionKey, string> condition)
        => condition
            .GetRequiredValue(new("broadcaster_user_id"), out UserId BroadcasterUserId, value => new(value))
            .GetRequiredValue(new("user_id"), out UserId UserId, value => new(value))
            .Map(_ => new ChannelChatMessageDelete(BroadcasterUserId, UserId));
}

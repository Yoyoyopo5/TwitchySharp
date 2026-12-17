using System.Collections.Immutable;
using TwitchySharp.Infrastructure.Functional;

namespace TwitchySharp.Api.Helix.EventSub.Subscriptions;
/// <summary>
/// Sends a notification when a user is banned or put in a timeout, which clears all of that user's messages from chat.
/// </summary>
/// <remarks>
/// <inheritdoc cref="ChannelChatMessage" path="/remarks/para[@id = 'user-already-joined-note']"/>
/// <inheritdoc cref="ChannelChatMessage" path="/remarks/para[@id = 'banned-user-note']"/>
/// <para>
/// <b>Note:</b> During a shared chat session, a ban or timeout in any channel in the session sends this notification for every channel in the session.
/// In each notification, <see cref="BroadcasterUserId"/> is the channel the subscription is for,
/// which may not be the channel where the user in <c>target_user_id</c> was banned or put in a timeout.
/// The payload doesn't identify that channel.
/// </para>
/// <para>
/// Requires a user access token that includes <see cref="Scope.UserReadChat"/>, or
/// an app access token where the <paramref name="UserId"/> has created a user access token with <see cref="Scope.UserBot"/> and <see cref="Scope.ChannelBot"/> (from broadcaster or moderator status).
/// The user who created the access token must be the same user as the <paramref name="UserId"/>.
/// </para>
/// See <see href="https://dev.twitch.tv/docs/eventsub/reference/chat#channel-chat-clear-user-messages">Channel Chat Clear User Messages</see> for more information.
/// </remarks>
/// <param name="BroadcasterUserId">User ID of the channel to receive chat clear user messages events for.</param>
/// <param name="UserId">The user ID to read chat as.</param>
public sealed record ChannelChatClearUserMessages(UserId BroadcasterUserId, UserId UserId)
    : EventSubSubscriptionTypeSpecification, IConditionConstructable<ChannelChatClearUserMessages>
{
    /// <inheritdoc/>
    public override EventSubSubscriptionType Type => EventSubSubscriptionType.ChannelChatClearUserMessages;
    /// <inheritdoc/>
    public static EventSubSubscriptionType SubscriptionType => EventSubSubscriptionType.ChannelChatClearUserMessages;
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
    public static Result<ChannelChatClearUserMessages> FromCondition(IReadOnlyDictionary<ConditionKey, string> condition)
        => condition
            .GetRequiredValue(new("broadcaster_user_id"), out UserId BroadcasterUserId, value => new(value))
            .GetRequiredValue(new("user_id"), out UserId UserId, value => new(value))
            .Map(_ => new ChannelChatClearUserMessages(BroadcasterUserId, UserId));
}

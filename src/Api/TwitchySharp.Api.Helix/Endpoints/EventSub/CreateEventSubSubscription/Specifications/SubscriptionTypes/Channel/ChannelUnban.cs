using System.Collections.Immutable;
using TwitchySharp.Infrastructure.Functional;

namespace TwitchySharp.Api.Helix.EventSub.Subscriptions;
/// <summary>
/// Sends a notification when a viewer is unbanned from the specified channel,
/// or when a viewer's timeout is removed before it ends.
/// </summary>
/// <remarks>
/// <para>
/// A timeout that ends on its own doesn't send a notification.
/// The event doesn't say whether a ban or a timeout was removed.
/// To tell them apart, use <see cref="ChannelModerate"/> or <see cref="ChannelModerateV2"/>, whose action is unban or untimeout.
/// </para>
/// <para>
/// Requires a user access token that includes <see cref="Scope.ChannelModerate"/>
/// </para>
/// See <see href="https://dev.twitch.tv/docs/eventsub/reference/channel-moderation#channel-unban">Channel Unban</see> for more information.
/// </remarks>
/// <param name="BroadcasterUserId">
/// The user id of the broadcaster (channel) you want to get unban notifications for.
/// This must have created a user access token including <see cref="Scope.ChannelModerate"/> for this application.
/// </param>
public sealed record ChannelUnban(UserId BroadcasterUserId)
    : EventSubSubscriptionTypeSpecification, IConditionConstructable<ChannelUnban>
{
    /// <inheritdoc/>
    public override EventSubSubscriptionType Type => EventSubSubscriptionType.ChannelUnban;
    /// <inheritdoc/>
    public static EventSubSubscriptionType SubscriptionType => EventSubSubscriptionType.ChannelUnban;
    /// <inheritdoc/>
    public static ConditionKey AuthorizingUserConditionKey { get; } = new ConditionKey("broadcaster_user_id");
    /// <inheritdoc/>
    public override EventSubSubscriptionAuthenticationContext.UserAuthorized AuthenticationContext
        => new()
        {
            Identity = new TwitchIdentity.User(BroadcasterUserId),
            ValidScopes = ImmutableHashSet.Create(Scope.ChannelModerate)
        };
    /// <inheritdoc/>
    public override IReadOnlyDictionary<ConditionKey, object> Condition { get; }
        = new EventSubSubscriptionCondition()
            .Set(new ConditionKey("broadcaster_user_id"), BroadcasterUserId);
    /// <inheritdoc/>
    public static Result<ChannelUnban> FromCondition(IReadOnlyDictionary<ConditionKey, string> condition)
        => condition
            .GetRequiredValue(new("broadcaster_user_id"), out UserId BroadcasterUserId, value => new(value))
            .Map(_ => new ChannelUnban(BroadcasterUserId));
}

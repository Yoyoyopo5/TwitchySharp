using System.Collections.Immutable;
using TwitchySharp.Infrastructure.Functional;

namespace TwitchySharp.Api.Helix.EventSub.Subscriptions;
/// <summary>
/// A user is notified if a message is caught by automod for review.
/// Only public blocked terms trigger notifications, not private ones.
/// </summary>
/// <remarks>
/// <para>
/// Messages that match any of the channel's private blocked terms or blocked links don't trigger a notification, even if they also match public ones.
/// </para>
/// <para>
/// Requires a user access token that includes <see cref="Scope.ModeratorManageAutomod"/> for <paramref name="ModeratorUserId"/>.
/// </para>
/// <para>
/// See <see href="https://dev.twitch.tv/docs/eventsub/reference/automod#automod-message-hold-v2">AutoMod Message Hold V2</see> for more information.
/// </para>
/// </remarks>
/// <param name="BroadcasterUserId">User id of the broadcaster (channel).</param>
/// <param name="ModeratorUserId">User id of a moderator in the broadcaster's chat. This can also be the broadcaster.</param>
public sealed record AutomodMessageHoldV2(UserId BroadcasterUserId, UserId ModeratorUserId)
    : EventSubSubscriptionTypeSpecification, IConditionConstructable<AutomodMessageHoldV2>
{
    /// <inheritdoc/>
    public override EventSubSubscriptionType Type => EventSubSubscriptionType.AutomodMessageHoldV2;
    /// <inheritdoc/>
    public static EventSubSubscriptionType SubscriptionType => EventSubSubscriptionType.AutomodMessageHoldV2;
    /// <inheritdoc/>
    public override EventSubSubscriptionAuthenticationContext.UserAuthorized AuthenticationContext
        => new()
        {
            Identity = new TwitchIdentity.User(ModeratorUserId),
            ValidScopes = ImmutableHashSet.Create(Scope.ModeratorManageAutomod)
        };
    /// <inheritdoc/>
    public override IReadOnlyDictionary<ConditionKey, object> Condition { get; }
        = new EventSubSubscriptionCondition()
            .Set(new ConditionKey("broadcaster_user_id"), BroadcasterUserId)
            .Set(new ConditionKey("moderator_user_id"), ModeratorUserId);
    /// <inheritdoc/>
    public static Result<AutomodMessageHoldV2> FromCondition(IReadOnlyDictionary<ConditionKey, string> condition)
        => condition
            .GetRequiredValue(new("broadcaster_user_id"), out UserId BroadcasterUserId, value => new(value))
            .GetRequiredValue(new("moderator_user_id"), out UserId ModeratorUserId, value => new(value))
            .Map(_ => new AutomodMessageHoldV2(BroadcasterUserId, ModeratorUserId));
}

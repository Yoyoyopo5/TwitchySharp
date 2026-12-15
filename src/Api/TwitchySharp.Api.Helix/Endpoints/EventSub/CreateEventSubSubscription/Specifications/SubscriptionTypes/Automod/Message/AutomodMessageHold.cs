using System.Collections.Immutable;
using TwitchySharp.Infrastructure.Functional;

namespace TwitchySharp.Api.Helix.EventSub.Subscriptions;

/// <summary>
/// A user is notified if a message is caught by automod for review.
/// </summary>
/// <remarks>
/// <para>
/// This includes messages held by AutoMod and messages held for other reasons, such as containing one of the channel's public blocked terms.
/// Messages that match any of the channel's private blocked terms or blocked links don't trigger a notification, even if they also match public ones.
/// </para>
/// <para>
/// Requires a user access token that includes <see cref="Scope.ModeratorManageAutomod"/> for <paramref name="ModeratorUserId"/>.
/// </para>
/// <para>
/// See <see href="https://dev.twitch.tv/docs/eventsub/reference/automod#automod-message-hold">AutoMod Message Hold</see> for more information.
/// </para>
/// </remarks>
/// <param name="BroadcasterUserId">User id of the broadcaster (channel).</param>
/// <param name="ModeratorUserId">User id of a moderator in the broadcaster's chat. This can also be the broadcaster.</param>
public sealed record AutomodMessageHold(UserId BroadcasterUserId, UserId ModeratorUserId)
    : EventSubSubscriptionTypeSpecification, IConditionConstructable<AutomodMessageHold>
{
    /// <inheritdoc/>
    public override EventSubSubscriptionType Type => EventSubSubscriptionType.AutomodMessageHold;
    /// <inheritdoc/>
    public static EventSubSubscriptionType SubscriptionType => EventSubSubscriptionType.AutomodMessageHold;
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
            .Set(new("broadcaster_user_id"), BroadcasterUserId)
            .Set(new("moderator_user_id"), ModeratorUserId);
    /// <inheritdoc/>
    public static Result<AutomodMessageHold> FromCondition(IReadOnlyDictionary<ConditionKey, string> condition)
        => condition
            .GetRequiredValue(new("broadcaster_user_id"), out UserId broadcasterUserId, value => new(value))
            .GetRequiredValue(new("moderator_user_id"), out UserId moderatorUserId, value => new(value))
            .Map(_ => new AutomodMessageHold(broadcasterUserId, moderatorUserId));
}

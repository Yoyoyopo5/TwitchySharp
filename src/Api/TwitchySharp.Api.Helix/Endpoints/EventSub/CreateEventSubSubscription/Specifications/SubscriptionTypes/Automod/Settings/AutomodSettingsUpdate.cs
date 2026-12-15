using System.Collections.Immutable;
using TwitchySharp.Infrastructure.Functional;

namespace TwitchySharp.Api.Helix.EventSub.Subscriptions;
/// <summary>
/// Send a notification when a broadcaster's AutoMod settings are saved, even if no level changed.
/// </summary>
/// <remarks>
/// <para>
/// This includes the changes that Shield Mode makes when it's turned on or off, and default settings that Twitch applies automatically.
/// The notification contains all of the channel's current levels, not only the ones that changed.
/// </para>
/// <para>
/// Requires a user access token that includes <see cref="Scope.ModeratorReadAutomodSettings"/> for <paramref name="ModeratorUserId"/>.
/// </para>
/// See <see href="https://dev.twitch.tv/docs/eventsub/reference/automod#automod-settings-update">AutoMod Settings Update</see> for more information.
/// </remarks>
/// <param name="BroadcasterUserId">User id of the broadcaster (channel).</param>
/// <param name="ModeratorUserId">User id of a moderator in the broadcaster's chat. This can also be the broadcaster.</param>
public sealed record AutomodSettingsUpdate(UserId BroadcasterUserId, UserId ModeratorUserId)
    : EventSubSubscriptionTypeSpecification, IConditionConstructable<AutomodSettingsUpdate>
{
    /// <inheritdoc/>
    public override EventSubSubscriptionType Type => EventSubSubscriptionType.AutomodSettingsUpdate;
    /// <inheritdoc/>
    public static EventSubSubscriptionType SubscriptionType => EventSubSubscriptionType.AutomodSettingsUpdate;
    /// <inheritdoc/>
    public override EventSubSubscriptionAuthenticationContext.UserAuthorized AuthenticationContext
        => new()
        {
            Identity = new TwitchIdentity.User(ModeratorUserId),
            ValidScopes = ImmutableHashSet.Create(Scope.ModeratorReadAutomodSettings)
        };
    /// <inheritdoc/>
    public override IReadOnlyDictionary<ConditionKey, object> Condition { get; }
        = new EventSubSubscriptionCondition()
            .Set(new ConditionKey("broadcaster_user_id"), BroadcasterUserId)
            .Set(new ConditionKey("moderator_user_id"), ModeratorUserId);
    /// <inheritdoc/>
    public static Result<AutomodSettingsUpdate> FromCondition(IReadOnlyDictionary<ConditionKey, string> condition)
        => condition
            .GetRequiredValue(new("broadcaster_user_id"), out UserId BroadcasterUserId, value => new(value))
            .GetRequiredValue(new("moderator_user_id"), out UserId ModeratorUserId, value => new(value))
            .Map(_ => new AutomodSettingsUpdate(BroadcasterUserId, ModeratorUserId));
}

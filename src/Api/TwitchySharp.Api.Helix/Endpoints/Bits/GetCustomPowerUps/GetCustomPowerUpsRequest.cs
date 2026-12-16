using System.Collections.Immutable;

namespace TwitchySharp.Api.Helix.Bits;

/// <summary>
/// Gets a list of custom Power-ups that the specified broadcaster created.
/// </summary>
/// <remarks>
/// <para>
/// <b>NOTE:</b> A channel may offer a maximum of 50 custom Power-ups,
/// which includes both enabled and disabled Power-ups.
/// </para>
/// <para>
/// Requires a user access token that includes <see cref="Scope.BitsRead"/> or <see cref="Scope.ChannelManagePowerUps"/>, or
/// an app access token where the application, through a prior authorization, has one of those scopes for the <see cref="BroadcasterId"/>.
/// </para>
/// <para>
/// See <see href="https://dev.twitch.tv/docs/api/reference#get-custom-power-up">Get Custom Power-Up</see> for more information.
/// </para>
/// </remarks>
public record GetCustomPowerUpsRequest
    : TwitchHelixRequest<GetCustomPowerUpsResponseContent>,
    IAuthenticatedTwitchRequest<UserSupportingPriorAuthorizationAuthenticationContext>
{
    public override HttpMethod Method => HttpMethod.Get;
    protected override string Path => "/bits/custom_power_ups";
    protected override HttpQueryParameters? QueryParameters =>
        new HttpQueryParameters()
            .Add("broadcaster_id", BroadcasterId)
            .Add("id", PowerUpIds?.Select(x => x.ToString()))
            .Add("only_manageable_rewards", OnlyManageablePowerUps?.ToString().ToLowerInvariant());

    public UserSupportingPriorAuthorizationAuthenticationContext AuthenticationContext
    {
        get => field ?? new UserSupportingPriorAuthorizationAuthenticationContext()
        {
            Identity = new TwitchIdentity.User(BroadcasterId),
            ValidScopes = ImmutableHashSet.Create(Scope.BitsRead, Scope.ChannelManagePowerUps)
        };
        init;
    }

    /// <summary>
    /// The user id of the boradcaster (channel) to get custom Bits power-ups for.
    /// </summary>
    /// <remarks>
    /// This is the authorizing user.
    /// </remarks>
    public required UserId BroadcasterId { get; init; }

    /// <summary>
    /// The id(s) of the power-ups to get.
    /// </summary>
    /// <remarks>
    /// There can be a maximum of 50 unique ids.
    /// Duplicate ids are ignored.
    /// </remarks>
    public IEnumerable<CustomBitsPowerUpId>? PowerUpIds { get; init; }

    /// <summary>
    /// Determines whether the response contains only the custom power-ups that the app may manage.
    /// </summary>
    /// <remarks>
    /// Set to <see langword="true"/> to get only the custom power-ups that the app may manage
    /// (the app is identified by the client id of the request).
    /// The default is <see langword="false"/>.
    /// </remarks>
    public bool? OnlyManageablePowerUps { get; init; }
}

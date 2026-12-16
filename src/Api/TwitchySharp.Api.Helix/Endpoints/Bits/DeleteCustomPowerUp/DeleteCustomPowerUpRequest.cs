using System.Collections.Immutable;
using TwitchySharp.Infrastructure.Functional;

namespace TwitchySharp.Api.Helix.Bits;

/// <summary>
/// Deletes a custom Power-up that the broadcaster created.
/// </summary>
/// <remarks>
/// <para>
/// The app used to create the custom Power-up is the only app that may delete it.
/// If the custom Power-up is currently available on the channel, it is removed.
/// </para>
/// <para>
/// Requires a user access token that includes <see cref="Scope.ChannelManagePowerUps"/>, or
/// an app access token where the application, through a prior authorization, has <see cref="Scope.ChannelManagePowerUps"/> for the <see cref="BroadcasterId"/>.
/// </para>
/// <para>
/// See <see href="https://dev.twitch.tv/docs/api/reference#delete-custom-power-up">Delete Custom Power-up</see> for more information.
/// </para>
/// </remarks>
public record DeleteCustomPowerUpRequest
    : TwitchHelixRequest<DeleteCustomPowerUpResponseContent>,
    IAuthenticatedTwitchRequest<UserSupportingPriorAuthorizationAuthenticationContext>
{
    /// <inheritdoc/>
    protected override string Path => "/bits/custom_power_ups";
    /// <inheritdoc/>
    public override HttpMethod Method => HttpMethod.Delete;
    private UserSupportingPriorAuthorizationAuthenticationContext DefaultAuthenticationContext => new()
    {
        Identity = new TwitchIdentity.User(BroadcasterId),
        ValidScopes = ImmutableHashSet.Create(Scope.ChannelManagePowerUps)
    };
    /// <inheritdoc/>
    public UserSupportingPriorAuthorizationAuthenticationContext AuthenticationContext
    {
        get => field ?? DefaultAuthenticationContext;
        init;
    }
    /// <inheritdoc/>
    protected override HttpQueryParameters QueryParameters
        => new HttpQueryParameters()
            .Add("broadcaster_id", BroadcasterId)
            .Add("id", PowerUpId);

    /// <summary>
    /// The user id of the broadcaster that created the custom power-up.
    /// </summary>
    /// <remarks>
    /// If using a user access token, this must be the user that created the token.
    /// </remarks>
    public required UserId BroadcasterId { get; init; }

    /// <summary>
    /// The id of the custom power-up to delete.
    /// </summary>
    public required CustomBitsPowerUpId PowerUpId { get; init; }

    /// <inheritdoc/>
    public override ValueTask<TwitchResponse<DeleteCustomPowerUpResponseContent>> CreateResponse(HttpResponseMessage response, CancellationToken ct)
        => EmptyResponse.Create<DeleteCustomPowerUpResponseContent>(response, ct);
}

using System.Collections.Immutable;

namespace TwitchySharp.Api.Helix.GuestStar;
/// <summary>
/// <b>BETA</b> Creates a Guest Star session on behalf of the broadcaster.
/// </summary>
/// <remarks>
/// Requires the broadcaster to be present in the call interface, or the call will be ended automatically.
/// <br/>
/// Requires a user access token that includes <see cref="Scope.ChannelManageGuestStar"/>.
/// <br/>
/// See <see href="https://dev.twitch.tv/docs/api/reference/#create-guest-star-session">Create Guest Star Session</see> for more information.
/// </remarks>
public record CreateGuestStarSessionRequest
    : TwitchHelixRequest<CreateGuestStarSessionResponseContent>,
    IAuthenticatedTwitchRequest<UserWithScopesAuthenticationContext>
{
    /// <inheritdoc/>
    protected override string Path => "/guest_star/session";
    /// <inheritdoc/>
    public override HttpMethod Method => HttpMethod.Post;
    private UserWithScopesAuthenticationContext DefaultAuthenticationContext => new()
    {
        Identity = new TwitchIdentity.User(BroadcasterId),
        ValidScopes = ImmutableHashSet.Create(Scope.ChannelManageGuestStar)
    };
    /// <inheritdoc/>
    public UserWithScopesAuthenticationContext AuthenticationContext
    {
        get => field ?? DefaultAuthenticationContext;
        init;
    }
    /// <inheritdoc/>
    protected override HttpQueryParameters QueryParameters
        => new HttpQueryParameters()
            .Add("broadcaster_id", BroadcasterId);

    /// <summary>
    /// The user id of the broadcaster to create a Guest Star session for.
    /// </summary>
    /// <remarks>
    /// This must be the same user who created the access token used in the request.
    /// </remarks>
    public required UserId BroadcasterId { get; init; }
}

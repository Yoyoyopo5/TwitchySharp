using System.Collections.Immutable;

namespace TwitchySharp.Api.Helix.Chat;
/// <summary>
/// Retrieves emotes available to the user across all channels.
/// </summary>
/// <remarks>
/// Requires a user access token with <see cref="Scope.UserReadEmotes"/> and the access token must belong to the user you are requesting emotes for.
/// <br/>
/// See <see href="https://dev.twitch.tv/docs/api/reference/#get-user-emotes">Get User Emotes</see> for more information.
/// </remarks>
public record GetUserEmotesRequest
    : TwitchHelixRequest<GetUserEmotesResponseContent>, IForwardPageableRequest,
    IAuthenticatedTwitchRequest<UserWithScopesAuthenticationContext>
{
    /// <inheritdoc/>
    protected override string Path => "/chat/emotes/user";
    /// <inheritdoc/>
    public override HttpMethod Method => HttpMethod.Get;
    private UserWithScopesAuthenticationContext DefaultAuthenticationContext => new()
    {
        Identity = new TwitchIdentity.User(UserId),
        ValidScopes = ImmutableHashSet.Create(Scope.UserReadEmotes)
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
            .Add("user_id", UserId)
            .Add("broadcaster_id", BroadcasterId)
            .Add("after", After?.Value);

    /// <summary>
    /// The user id of the user you want to get emotes for.
    /// </summary>
    /// <remarks>
    /// This must be the same user that created the access token used in the request.
    /// Requires <see cref="Scope.UserReadEmotes"/>.
    /// </remarks>
    public required UserId UserId { get; init; }

    /// <summary>
    /// The user id of a broadcaster you wish to get follower emotes of.
    /// </summary>
    /// <remarks>
    /// Using this query parameter adds the broadcaster's follower emotes to the first page of results, if the user has access to them, for example, because the user follows the broadcaster.
    /// <b>Note:</b> The response includes a broadcaster's follower emotes only if you specify that broadcaster in this parameter. Subscribing to the broadcaster doesn't add them.
    /// </remarks>
    public UserId? BroadcasterId { get; init; }

    /// <inheritdoc/>
    public PaginationCursor? After { get; init; }

    /// <summary>
    /// Not supported by this endpoint. Present only to satisfy <see cref="IForwardPageableRequest"/>.
    /// </summary>
    public PaginationAmount? First { get; init; }
}

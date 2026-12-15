namespace TwitchySharp.Api.Helix.Conduits;
/// <summary>
/// Gets a lists of all configured shards for a conduit.
/// </summary>
/// <remarks>
/// <para>
/// Newly created unconfigured shards are not returned by this endpoint.
/// <see cref="ConduitShardId"/> is a zero-based index per conduit.
/// </para>
/// Requires an app access token.
/// <br/>
/// See <see href="https://dev.twitch.tv/docs/api/reference/#get-conduit-shards">Get Conduit Shards</see> for more information.
/// </remarks>
public record GetConduitShardsRequest
    : TwitchHelixRequest<GetConduitShardsResponseContent>, IForwardPageableRequest,
    IAuthenticatedTwitchRequest<TwitchRequestAuthenticationContext<TwitchIdentity.Client>>
{
    /// <inheritdoc/>
    protected override string Path => "/eventsub/conduits/shards";
    /// <inheritdoc/>
    public override HttpMethod Method => HttpMethod.Get;
    /// <inheritdoc/>
    protected override HttpQueryParameters QueryParameters
        => new HttpQueryParameters()
            .Add("conduit_id", ConduitId)
            .Add("status", Status?.Value)
            .Add("after", After?.ToString());
    /// <inheritdoc/>
    public TwitchRequestAuthenticationContext<TwitchIdentity.Client> AuthenticationContext { get; init; }
        = TwitchRequestAuthenticationContext.Default;

    /// <summary>
    /// The conduit id of the conduit you want to get shards for.
    /// </summary>
    public required ConduitId ConduitId { get; init; }

    /// <summary>
    /// Status to filter returned shards by.
    /// </summary>
    public ConduitShardStatus? Status { get; init; }

    /// <inheritdoc/>
    public PaginationCursor? After { get; init; }

    /// <summary>
    /// Unused for this request type.
    /// </summary>
    public PaginationAmount? First { get; init; }
}

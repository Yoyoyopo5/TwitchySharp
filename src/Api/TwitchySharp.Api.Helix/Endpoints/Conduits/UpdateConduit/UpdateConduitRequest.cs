namespace TwitchySharp.Api.Helix.Conduits;
/// <summary>
/// Updates a conduit's shard count.
/// </summary>
/// <remarks>
/// <para>
/// To delete shards, update the count to a lower number, and the shards above the count will be deleted.
/// For example, if the existing shard count is 100, by resetting shard count to 50, shards 50-99 are disabled.
/// </para>
/// <para>
/// Requires an app access token.
/// </para>
/// See <see href="https://dev.twitch.tv/docs/api/reference/#update-conduits">Update Conduits</see> for more information.
/// </remarks>
public record UpdateConduitRequest
    : TwitchHelixRequest<UpdateConduitResponseContent>,
    IAuthenticatedTwitchRequest<TwitchRequestAuthenticationContext<TwitchIdentity.Client>>
{
    /// <inheritdoc/>
    protected override string Path => "/eventsub/conduits";
    /// <inheritdoc/>
    public override HttpMethod Method => HttpMethod.Patch;
    /// <inheritdoc/>
    public TwitchRequestAuthenticationContext<TwitchIdentity.Client> AuthenticationContext { get; init; }
        = TwitchRequestAuthenticationContext.Default;
    /// <inheritdoc/>
    public override object? ContentObject => ConduitData;

    /// <summary>
    /// Data used to update the conduit.
    /// </summary>
    public required UpdateConduitRequestData ConduitData { get; init; }
}

/// <summary>
/// Contains data used to update an existing conduit.
/// </summary>
public record UpdateConduitRequestData
{
    /// <summary>
    /// The conduit id of the conduit you want to update.
    /// </summary>
    public required ConduitId Id { get; init; }
    /// <summary>
    /// The new number of shards to assign to this conduit.
    /// </summary>
    /// <remarks>
    /// The minimum is 1 and the maximum is 20,000.
    /// </remarks>
    public required int ShardCount { get; init; }
}

namespace TwitchySharp.Api.Helix.Search;
/// <summary>
/// Gets the channels that match the specified query.
/// </summary>
/// <remarks>
/// <para>
/// Requires an app or user access token.
/// </para>
/// See <see href="https://dev.twitch.tv/docs/api/reference/#search-channels">Search Channels</see> for more information.
/// </remarks>
public record SearchChannelsRequest
    : TwitchHelixRequest<SearchChannelsResponseContent>, IForwardPageableRequest,
    IAuthenticatedTwitchRequest<ITwitchRequestAuthenticationContext<TwitchIdentity>>
{
    /// <inheritdoc/>
    protected override string Path => "/search/channels";
    /// <inheritdoc/>
    public override HttpMethod Method => HttpMethod.Get;
    /// <inheritdoc/>
    protected override HttpQueryParameters QueryParameters
        => new HttpQueryParameters()
            .Add("query", Query)
            .Add("live_only", LiveOnly?.ToString())
            .Add("first", First?.ToString())
            .Add("after", After?.Value);
    /// <inheritdoc/>
    public ITwitchRequestAuthenticationContext<TwitchIdentity> AuthenticationContext { get; init; }
        = TwitchRequestAuthenticationContext.Default;

    /// <summary>
    /// The query string to search channels with.
    /// </summary>
    /// <remarks>
    /// The comparison is case insensitive, and close misspellings can also match.
    /// For example, the query string <c>"angel of death"</c> can match names that begin with <c>angelofdeath</c> or <c>angel_of_death</c>.
    /// </remarks>
    public required string Query { get; init; }

    /// <summary>
    /// Determines whether the response includes only channels that are currently streaming live.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The comparison depends on the value of this parameter.
    /// If it is <see langword="false"/>, the <see cref="Query"/> matches on the beginning of the broadcaster's login (username) and display name.
    /// However, if it is <see langword="true"/>, the <see cref="Query"/> matches on the broadcaster's login, display name, and category name.
    /// </para>
    /// Defaults to <see langword="false"/>.
    /// </remarks>
    public bool? LiveOnly { get; init; }

    /// <summary>
    /// <inheritdoc cref="PaginationAmount"/>
    /// </summary>
    /// <remarks>
    /// The minimum page size is 1 item per page and the maximum is 100 items per page.
    /// The default is 20.
    /// </remarks>
    public PaginationAmount? First { get; init; }

    /// <inheritdoc/>
    public PaginationCursor? After { get; init; }
}

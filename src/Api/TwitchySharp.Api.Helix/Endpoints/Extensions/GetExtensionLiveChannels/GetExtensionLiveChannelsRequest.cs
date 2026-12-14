using System.Net;

namespace TwitchySharp.Api.Helix.Extensions;
/// <summary>
/// Gets a list of broadcasters that are streaming live and have installed or activated the extension.
/// </summary>
/// <remarks>
/// It may take a few minutes for the list to include or remove broadcasters that have recently gone live or stopped broadcasting.
/// <br/>
/// Requires an app or user access token.
/// <br/>
/// See <see href="https://dev.twitch.tv/docs/api/reference/#get-extension-live-channels">Get Extension Live Channels</see> for more information.
/// </remarks>
public record GetExtensionLiveChannelsRequest
    : TwitchHelixRequest<GetExtensionLiveChannelsResponseContent>, IForwardPageableRequest,
    IAuthenticatedTwitchRequest<ITwitchRequestAuthenticationContext<TwitchIdentity>>
{
    /// <inheritdoc/>
    protected override string Path => "/extensions/live";
    /// <inheritdoc/>
    public override HttpMethod Method => HttpMethod.Get;
    /// <inheritdoc/>
    protected override HttpQueryParameters QueryParameters
        => new HttpQueryParameters()
            .Add("extension_id", ExtensionId)
            .Add("first", First?.ToString())
            .Add("after", After?.ToString());
    /// <inheritdoc/>
    public ITwitchRequestAuthenticationContext<TwitchIdentity> AuthenticationContext { get; init; }
        = TwitchRequestAuthenticationContext.Default;

    /// <summary>
    /// The id of the extension to get.
    /// </summary>
    /// <remarks>
    /// The response will contain the list of broadcasters that are live and that have installed or activated this extension.
    /// </remarks>
    public required ExtensionId ExtensionId { get; init; }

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

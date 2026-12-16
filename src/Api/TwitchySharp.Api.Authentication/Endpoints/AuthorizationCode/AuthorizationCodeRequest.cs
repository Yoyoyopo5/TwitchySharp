namespace TwitchySharp.Api.Authentication;
/// <summary>
/// Used to get a user access token and refresh token.
/// </summary>
/// <remarks>
/// This flow is meant for apps that use a server, can securely store a client secret, and can make server-to-server requests to the Twitch API.
/// Requires a code obtained when a user authorizes your application via an <see cref="AuthorizationCodeGrantUrl"/>.
/// <br/>
/// See <see href="https://dev.twitch.tv/docs/authentication/getting-tokens-oauth/#authorization-code-grant-flow">Authorization Code Grant Flow</see> for more information.
/// </remarks>
public record AuthorizationCodeRequest
    : TwitchAuthenticationRequest<AuthorizationCodeResponseContent>
{
    /// <inheritdoc/>
    protected override string Path => "/token";
    /// <inheritdoc/>
    public override HttpMethod Method => HttpMethod.Post;
    /// <inheritdoc/>
    public override HttpContent? Content
    {
        get
        {
            Dictionary<string, string> form = new()
            {
                { "client_id", ClientId },
                { "code", Code },
                { "grant_type", "authorization_code" },
                { "redirect_uri", RedirectUri.Value }
            };
            if (ClientSecret is { } confidential)
                form.Add("client_secret", confidential);
            if (CodeVerifier is not null)
                form.Add("code_verifier", CodeVerifier);
            return new FormUrlEncodedContent(form);
        }
    }

    /// <summary>
    /// The client id of the application.
    /// </summary>
    public required ClientId ClientId { get; init; }
    /// <summary>
    /// The client secret of the application.
    /// </summary>
    /// <remarks>
    /// Required for confidential clients. Leave <see langword="null"/> for public clients using PKCE (see <see cref="CodeVerifier"/>).
    /// </remarks>
    public ClientSecret? ClientSecret { get; init; }
    /// <summary>
    /// The <see href="https://datatracker.ietf.org/doc/html/rfc7636">PKCE</see> code verifier whose challenge was sent in the <see cref="AuthorizationCodeGrantUrl"/>.
    /// </summary>
    /// <remarks>
    /// Optional. Required when a <see cref="AuthorizationCodeGrantUrl.CodeChallenge"/> was used.
    /// </remarks>
    public string? CodeVerifier { get; init; }
    /// <summary>
    /// The code query parameter obtained from the redirect of an <see cref="AuthorizationCodeGrantUrl"/>.
    /// </summary>
    public required string Code { get; init; }
    /// <summary>
    /// The redirect URI of the application (this is registered via the Twitch developer console).
    /// This should be the URI that the <see cref="AuthorizationCodeGrantUrl"/> redirected to.
    /// </summary>
    public required RedirectUri RedirectUri { get; init; }
}

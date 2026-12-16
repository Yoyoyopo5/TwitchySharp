using System.Collections.Immutable;

namespace TwitchySharp.Api.Authentication;
/// <summary>
/// Encodes a url used to authenticate a user via the <see href="https://dev.twitch.tv/docs/authentication/getting-tokens-oauth/#authorization-code-grant-flow">authorization code grant flow</see>.
/// </summary>
/// <remarks>
/// This is the reccomended way to authorize users for apps that use a server.
/// A <c>code</c> query parameter will be sent to the <see cref="AuthorizationUrl.RedirectUri"/> when the user authorizes via this URI that can be used in an <see cref="AuthorizationCodeRequest"/> to obtain a <see cref="UserAccessToken"/> for that user.
/// </remarks>
public record AuthorizationCodeGrantUrl
    : AuthorizationUrl
{
    /// <summary>
    /// Sets the response type to <see cref="TwitchAuthorizationResponseType.Code"/>.
    /// </summary>
    protected override ImmutableHashSet<TwitchAuthorizationResponseType> ResponseTypes { get; init; } = [TwitchAuthorizationResponseType.Code];

    /// <summary>
    /// The <see href="https://datatracker.ietf.org/doc/html/rfc7636">PKCE</see> code challenge (base64url-encoded SHA-256 hash of the code verifier).
    /// </summary>
    /// <remarks>
    /// Optional. Set this to use the <see href="https://dev.twitch.tv/docs/authentication/getting-tokens-oauth/#pkce-enhanced-authorization-code-grant-flow">PKCE-enhanced authorization code grant flow</see>,
    /// which is intended for apps (public clients) that cannot securely store a client secret.
    /// When set, <c>code_challenge_method=S256</c> is also sent.
    /// Use <see cref="PkceCodePair.Generate"/> to create a verifier and challenge, and pass the verifier to <see cref="AuthorizationCodeRequest.CodeVerifier"/>.
    /// </remarks>
    public string? CodeChallenge { get; init; }

    /// <inheritdoc/>
    protected override void AddAdditionalParameters(HttpQueryParameters query)
    {
        if (CodeChallenge is null)
            return;
        query.Add("code_challenge", CodeChallenge)
            .Add("code_challenge_method", PkceCodePair.ChallengeMethod);
    }
}

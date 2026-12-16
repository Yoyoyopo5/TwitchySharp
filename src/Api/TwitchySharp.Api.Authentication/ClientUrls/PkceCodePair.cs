using System.Security.Cryptography;
using System.Text;

namespace TwitchySharp.Api.Authentication;
/// <summary>
/// A <see href="https://datatracker.ietf.org/doc/html/rfc7636">PKCE</see> code verifier and its matching <c>S256</c> code challenge.
/// </summary>
/// <remarks>
/// Create a new pair for each authorization request and keep the <see cref="Verifier"/> until the user returns to your redirect URI.
/// Send the <see cref="Challenge"/> via <see cref="AuthorizationCodeGrantUrl.CodeChallenge"/> and the <see cref="Verifier"/> via <see cref="AuthorizationCodeRequest.CodeVerifier"/>.
/// <br/>
/// See <see href="https://dev.twitch.tv/docs/authentication/getting-tokens-oauth/#pkce-enhanced-authorization-code-grant-flow">PKCE-enhanced Authorization Code Grant Flow</see>.
/// </remarks>
/// <param name="Verifier">The code verifier: 43 to 128 characters of <c>A-Z a-z 0-9 - . _ ~</c>.</param>
/// <param name="Challenge">The base64url (unpadded) SHA-256 hash of the <paramref name="Verifier"/>.</param>
public readonly record struct PkceCodePair(string Verifier, string Challenge)
{
    /// <summary>
    /// The only code challenge method supported by Twitch.
    /// </summary>
    public const string ChallengeMethod = "S256";

    private const int MinVerifierLength = 43;
    private const int MaxVerifierLength = 128;
    private const string VerifierAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-._~";

    /// <summary>
    /// Generates a cryptographically random verifier and its challenge.
    /// </summary>
    /// <param name="verifierLength">The verifier length, from 43 to 128. Defaults to 64.</param>
    /// <returns>A new <see cref="PkceCodePair"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="verifierLength"/> is outside 43 to 128.</exception>
    public static PkceCodePair Generate(int verifierLength = 64)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(verifierLength, MinVerifierLength);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(verifierLength, MaxVerifierLength);
        string verifier = RandomNumberGenerator.GetString(VerifierAlphabet, verifierLength);
        return FromVerifier(verifier);
    }

    /// <summary>
    /// Creates a pair from an existing verifier by computing its <c>S256</c> challenge.
    /// </summary>
    /// <param name="verifier">The code verifier: 43 to 128 characters of <c>A-Z a-z 0-9 - . _ ~</c>.</param>
    /// <returns>A <see cref="PkceCodePair"/> for the <paramref name="verifier"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="verifier"/> has an invalid length or characters.</exception>
    public static PkceCodePair FromVerifier(string verifier)
    {
        ArgumentNullException.ThrowIfNull(verifier);
        if (verifier.Length is < MinVerifierLength or > MaxVerifierLength
            || verifier.AsSpan().IndexOfAnyExcept(VerifierAlphabet) >= 0)
            throw new ArgumentException("A PKCE code verifier must be 43 to 128 characters of A-Z, a-z, 0-9, '-', '.', '_' or '~'.", nameof(verifier));
        byte[] hash = SHA256.HashData(Encoding.ASCII.GetBytes(verifier));
        string challenge = Convert.ToBase64String(hash).TrimEnd('=').Replace('+', '-').Replace('/', '_');
        return new PkceCodePair(verifier, challenge);
    }
}

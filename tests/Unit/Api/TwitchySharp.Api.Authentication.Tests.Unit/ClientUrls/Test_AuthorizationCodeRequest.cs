using TwitchySharp.Api.Authentication;

namespace TwitchySharp.Api.Tests.Unit.Authorization;

public class Test_AuthorizationCodeRequest
{
    private static async Task<string> BodyAsync(AuthorizationCodeRequest request)
        => await request.Content!.ReadAsStringAsync(TestContext.Current.CancellationToken);

    private static AuthorizationCodeRequest Create(ClientSecret? confidential, string? verifier) => new()
    {
        ClientId = new ClientId("cid"),
        ClientSecret = confidential,
        Code = "thecode",
        RedirectUri = new RedirectUri("http://localhost:3000/"),
        CodeVerifier = verifier
    };

    [Fact]
    public async Task Content_Confidential_HasClientSecretAndNoVerifier()
    {
        string body = await BodyAsync(Create(new ClientSecret("abc"), null));
        Assert.Contains("client_secret=abc", body);
        Assert.DoesNotContain("code_verifier", body);
    }

    [Fact]
    public async Task Content_PublicPkce_HasVerifierAndNoClientSecret()
    {
        string body = await BodyAsync(Create(null, "verifier123"));
        Assert.Contains("code_verifier=verifier123", body);
        Assert.Contains("grant_type=authorization_code", body);
        Assert.DoesNotContain("client_secret", body);
    }
}

using TwitchySharp.Api.Helix.Entitlements;
using TwitchySharp.Tests.E2E;

namespace TwitchySharp.Api.Tests.E2E.Tests.Helix.Entitlements;

public class Test_DropsEntitlements(TwitchClientFixture fixture)
{
    private readonly TwitchClientFixture _fixture = fixture;
    private static readonly TestName TestName = new("drops-entitlements");

    [Fact]
    public async Task Send_DropsEntitlementRequests_ReturnSuccessResponses()
    {
        _fixture.GetAuthorizingConfigForTestOrSkip<ClientConfiguration>(TestName);

        TestingTwitchClient client = _fixture.GetTwitchApiClient();
        CancellationToken ct = TestContext.Current.CancellationToken;

        GetDropsEntitlementsRequest getRequest = new();
        TwitchResponse<GetDropsEntitlementsResponseContent> getResponse = await client.SendAsync(getRequest, TestName, ct);
        E2ESkip.WhenStatus(
            getResponse.Error,
            E2EPrerequisite.NeedsOrgClient,
            "Twitch rejected the request: Drops entitlements require a client owned by an organization with Drops access.",
            System.Net.HttpStatusCode.Unauthorized,
            System.Net.HttpStatusCode.Forbidden);
        Assert.NotNull(getResponse.Content);

        if (getResponse.Content.Data.FirstOrDefault()?.Id is not DropsEntitlementId id)
        {
            E2ESkip.Skip(E2EPrerequisite.NeedsOrgClient, "There are no drops entitlements associated with the client.");
            return;
        }

        UpdateDropsEntitlementsRequest updateRequest = new()
        {
            Updates = new()
            {
                EntitlementIds = [],
                FulfillmentStatus = DropsEntitlementStatus.Fulfilled
            }
        };

        TwitchResponse<UpdateDropsEntitlementsResponseContent> updateResponse = await client.SendAsync(updateRequest, TestName, ct);

        Assert.Null(updateResponse.Error);
    }
}

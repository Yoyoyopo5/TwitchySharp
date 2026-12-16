using TwitchySharp.Api.Helix.Streams;
using TwitchySharp.Api.Helix.Videos;
using TwitchySharp.Tests.E2E;

namespace TwitchySharp.Api.Tests.E2E.Tests.Helix.Streams;

public class Test_GetStreamMarkers(TwitchClientFixture fixture)
{
    private readonly TwitchClientFixture _fixture = fixture;
    private static readonly TestName TestName = new("get-stream-markers");

    [Fact]
    public async Task Send_GetStreamMarkersRequest_ReturnSuccessResponse()
    {
        UserConfiguration userConfig
            = _fixture.GetAuthorizingConfigForTestOrSkip<UserConfiguration>(TestName);

        TestingTwitchClient client = _fixture.GetTwitchApiClient();
        CancellationToken ct = TestContext.Current.CancellationToken;

        GetVideosRequest getVideosRequest = new() { Query = new VideoUserQuery() { UserId = userConfig.UserId } };
        TwitchResponse<GetVideosResponseContent> getVideosResponse = await client.SendAsync(getVideosRequest, TestName, ct);

        Assert.NotNull(getVideosResponse.Content);

        E2ESkip.When(
            getVideosResponse.Content.Data.Length == 0,
            E2EPrerequisite.NeedsAccountData,
            "Broadcaster has no videos (stream markers require a VOD)."
            );

        GetStreamMarkersRequest request = new()
        {
            Query = new BroadcasterStreamMarkersQuery()
            {
                UserId = userConfig.UserId
            },
            UserId = userConfig.UserId,
        };

        TwitchResponse<GetStreamMarkersResponseContent> response = await client.SendAsync(request, TestName, ct);

        Assert.Null(response.Error);
    }
}

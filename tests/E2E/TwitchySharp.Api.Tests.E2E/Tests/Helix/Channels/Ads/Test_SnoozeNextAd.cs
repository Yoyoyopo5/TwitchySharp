using TwitchySharp.Api.Helix.Ads;
using TwitchySharp.Tests.E2E;

namespace TwitchySharp.Api.Tests.E2E.Tests.Helix.Channels.Ads;

public class Test_SnoozeNextAd(TwitchClientFixture fixture)
{
    private readonly TwitchClientFixture _fixture = fixture;
    private static readonly TestName TestName = new("snooze-next-ad");

    [Fact]
    public async Task Send_SnoozeNextAdRequest_ReturnSuccessResponse()
    {
        UserConfiguration userConfig
            = _fixture.GetAuthorizingConfigForTestOrSkip<UserConfiguration>(TestName);

        TestingTwitchClient client = _fixture.GetTwitchApiClient();
        CancellationToken ct = TestContext.Current.CancellationToken;

        GetAdScheduleRequest adScheduleRequest = new()
        {
            BroadcasterId = userConfig.UserId
        };

        TwitchResponse<GetAdScheduleResponseContent> adScheduleResponse = await client.SendAsync(adScheduleRequest, TestName, ct);
        Assert.NotNull(adScheduleResponse.Content);
        AdSchedule? schedule = adScheduleResponse.Content.Data.SingleOrDefault();

        E2ESkip.When(
            schedule is null,
            E2EPrerequisite.NeedsAccountData,
            "The broadcaster does not have an ad schedule."
            );

        E2ESkip.When(
            schedule.SnoozeCount == 0,
            E2EPrerequisite.NeedsLiveBroadcaster,
            "The broadcaster does not have any ad snoozes remaining (requires a live stream with a configured ad schedule)."
            );

        E2ESkip.When(
            schedule.NextAdAt == DateTimeOffset.MinValue,
            E2EPrerequisite.NeedsLiveBroadcaster,
            "The broadcaster has no upcoming ad scheduled."
            );

        SnoozeNextAdRequest request = new()
        {
            BroadcasterId = userConfig.UserId
        };

        TwitchResponse<SnoozeNextAdResponseContent> response = await client.SendAsync(request, TestName, ct);

        Assert.Null(response.Error);
    }
}

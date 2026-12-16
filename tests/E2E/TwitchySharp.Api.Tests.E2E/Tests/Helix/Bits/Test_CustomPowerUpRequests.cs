using TwitchySharp.Api.Helix.Bits;
using TwitchySharp.Tests.E2E;

namespace TwitchySharp.Api.Tests.E2E.Tests.Helix.Bits;

public class Test_CustomPowerUpRequests(TwitchClientFixture fixture)
{
    private readonly TwitchClientFixture _fixture = fixture;
    private static readonly TestName TestName = new("custom-power-ups");

    [Fact]
    public async Task Send_CreateUpdateDeleteCustomPowerUpRequest_ReturnSuccessResponses()
    {
        TestingTwitchClient client = _fixture.GetTwitchApiClient();
        CancellationToken ct = TestContext.Current.CancellationToken;

        UserConfiguration userConfig
            = _fixture.GetAuthorizingConfigForTestOrSkip<UserConfiguration>(TestName);

        TwitchResponse<CreateCustomPowerUpResponseContent> createResponse = await client.SendAsync(new CreateCustomPowerUpRequest
        {
            BroadcasterId = userConfig.UserId,
            PowerUp = new()
            {
                Title = Guid.NewGuid().ToString()[..6],
                Bits = 10,
                IsEnabled = false,
                BackgroundColor = new RgbColor(20, 255, 20),
                IsUserInputRequired = true,
                Prompt = "Share your thoughts.",
                IsMaxPerStreamEnabled = true,
                MaxPerStream = 5,
                IsMaxPerUserPerStreamEnabled = true,
                MaxPerUserPerStream = 1,
                IsGlobalCooldownEnabled = true,
                GlobalCooldown = TimeSpan.FromSeconds(60)
            }
        }, TestName, ct);
        Assert.NotNull(createResponse.Content);
        CustomPowerUp powerUp = Assert.Single(createResponse.Content.Data);

        try
        {
            await Task.Delay(250, ct);

            TwitchResponse<UpdateCustomPowerUpResponseContent> updateResponse = await client.SendAsync(new UpdateCustomPowerUpRequest
            {
                BroadcasterId = userConfig.UserId,
                PowerUpId = powerUp.Id,
                UpdatedPowerUp = new()
                {
                    Bits = 20,
                    IsPaused = true,
                    IsGlobalCooldownEnabled = false
                }
            }, TestName, ct);
            Assert.Null(updateResponse.Error);

            await Task.Delay(250, ct);

            TwitchResponse<GetCustomPowerUpsResponseContent> getResponse = await client.SendAsync(new GetCustomPowerUpsRequest
            {
                BroadcasterId = userConfig.UserId,
                PowerUpIds = [powerUp.Id],
                OnlyManageablePowerUps = true
            }, TestName, ct);
            Assert.Null(getResponse.Error);
        }
        finally
        {
            TwitchResponse<DeleteCustomPowerUpResponseContent> deleteResponse = await client.SendAsync(new DeleteCustomPowerUpRequest
            {
                BroadcasterId = userConfig.UserId,
                PowerUpId = powerUp.Id
            }, TestName, ct);
            Assert.Null(deleteResponse.Error);
        }
    }
}

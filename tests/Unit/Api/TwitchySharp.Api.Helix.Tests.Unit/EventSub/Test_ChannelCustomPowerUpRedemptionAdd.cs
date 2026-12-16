using TwitchySharp.Api.Helix.EventSub.Subscriptions;

namespace TwitchySharp.Api.Tests.Unit.Helix.EventSub;

public class Test_ChannelCustomPowerUpRedemptionAdd
{
    [Fact]
    public void AuthenticationContext_ValidScopes_AcceptsBitsReadAndChannelManagePowerUps()
    {
        ChannelCustomPowerUpRedemptionAdd subscriptionType = new(new UserId("99999"));

        IReadOnlySet<Scope> scopes = subscriptionType.AuthenticationContext.ValidScopes;

        Assert.Equal(2, scopes.Count);
        Assert.Contains(Scope.BitsRead, scopes);
        Assert.Contains(Scope.ChannelManagePowerUps, scopes);
    }
}

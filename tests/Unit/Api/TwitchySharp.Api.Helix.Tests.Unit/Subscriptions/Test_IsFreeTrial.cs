using System.Text.Json;
using TwitchySharp.Api.Helix.Subscriptions;
using TwitchySharp.Serialization;

namespace TwitchySharp.Api.Tests.Unit.Helix.Subscriptions;

public class Test_IsFreeTrial
{
    private static string BroadcasterSubscriberJson(string extra) => $$"""
        {
            "broadcaster_id": "141981764", "broadcaster_login": "twitchdev", "broadcaster_name": "TwitchDev",
            "gifter_id": "", "gifter_login": "", "gifter_name": "",
            "is_gift": false, "plan_name": "Channel Subscription", "tier": "1000",
            "user_id": "123", "user_name": "Viewer", "user_login": "viewer"{{extra}}
        }
        """;

    [Theory]
    [InlineData(", \"is_free_trial\": true", true)]
    [InlineData(", \"is_free_trial\": false", false)]
    [InlineData("", false)]
    public void Deserialize_BroadcasterSubscriber_ReadsIsFreeTrial(string extra, bool expected)
    {
        BroadcasterSubscriber? result = JsonSerializer.Deserialize<BroadcasterSubscriber>(BroadcasterSubscriberJson(extra), JsonConfig.ApiOptions);

        Assert.NotNull(result);
        Assert.Equal(expected, result.IsFreeTrial);
    }

    [Theory]
    [InlineData(", \"is_free_trial\": true", true)]
    [InlineData(", \"is_free_trial\": false", false)]
    [InlineData("", false)]
    public void Deserialize_UserSubscription_ReadsIsFreeTrial(string extra, bool expected)
    {
        string json = $$"""
            {
                "broadcaster_id": "149747285", "broadcaster_name": "TwitchDev", "broadcaster_login": "twitchdev",
                "is_gift": false, "tier": "1000"{{extra}}
            }
            """;

        UserSubscription? result = JsonSerializer.Deserialize<UserSubscription>(json, JsonConfig.ApiOptions);

        Assert.NotNull(result);
        Assert.Equal(expected, result.IsFreeTrial);
    }
}

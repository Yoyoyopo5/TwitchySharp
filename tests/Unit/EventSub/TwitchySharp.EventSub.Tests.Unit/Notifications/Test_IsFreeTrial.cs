using System.Text.Json;
using TwitchySharp.EventSub.Notifications;
using TwitchySharp.Serialization;

namespace TwitchySharp.EventSub.Tests.Unit.Notifications;

public class Test_IsFreeTrial
{
    private const string USER = "\"user_id\": \"1234\", \"user_login\": \"cool\", \"user_name\": \"Cool\", \"broadcaster_user_id\": \"1337\", \"broadcaster_user_login\": \"b\", \"broadcaster_user_name\": \"B\", \"tier\": \"1000\", \"is_gift\": false";

    [Theory]
    [InlineData(", \"is_free_trial\": true", true)]
    [InlineData(", \"is_free_trial\": false", false)]
    [InlineData("", false)]
    public void Deserialize_ChannelSubscribeEvent_ReadsIsFreeTrial(string extra, bool expected)
    {
        ChannelSubscribeEvent? result = JsonSerializer.Deserialize<ChannelSubscribeEvent>("{" + USER + extra + "}", JsonConfig.ApiOptions);

        Assert.NotNull(result);
        Assert.Equal(expected, result.IsFreeTrial);
    }

    [Theory]
    [InlineData(", \"is_free_trial\": true", true)]
    [InlineData(", \"is_free_trial\": false", false)]
    [InlineData("", false)]
    public void Deserialize_ChannelSubscriptionEndEvent_ReadsIsFreeTrial(string extra, bool expected)
    {
        ChannelSubscriptionEndEvent? result = JsonSerializer.Deserialize<ChannelSubscriptionEndEvent>("{" + USER + extra + "}", JsonConfig.ApiOptions);

        Assert.NotNull(result);
        Assert.Equal(expected, result.IsFreeTrial);
    }

    [Theory]
    [InlineData(", \"is_free_trial\": true", true)]
    [InlineData("", false)]
    public void Deserialize_ChatNotificationSub_ReadsIsFreeTrial(string extra, bool expected)
    {
        string json = "{ \"sub_tier\": \"1000\", \"is_prime\": false, \"duration_months\": 1" + extra + "}";

        ChannelChatNotificationSubscription? result = JsonSerializer.Deserialize<ChannelChatNotificationSubscription>(json, JsonConfig.ApiOptions);

        Assert.NotNull(result);
        Assert.Equal(expected, result.IsFreeTrial);
    }

    [Theory]
    [InlineData(", \"is_free_trial\": true", true)]
    [InlineData("", false)]
    public void Deserialize_ChatNotificationResub_ReadsIsFreeTrial(string extra, bool expected)
    {
        string json = "{ \"cumulative_months\": 1, \"duration_months\": 1, \"streak_months\": 1, \"sub_tier\": \"1000\", \"is_prime\": false, \"is_gift\": false" + extra + "}";

        ChannelChatNotificationResubscription? result = JsonSerializer.Deserialize<ChannelChatNotificationResubscription>(json, JsonConfig.ApiOptions);

        Assert.NotNull(result);
        Assert.Equal(expected, result.IsFreeTrial);
    }
}

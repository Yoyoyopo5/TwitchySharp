using System.Text.Json;
using TwitchySharp.EventSub.Notifications;
using TwitchySharp.Serialization;

namespace TwitchySharp.EventSub.Tests.Unit.Serialization;

public class Test_TwitchUpdate_2026_11_24
{
    [Fact]
    public void HypeTrainType_Mythic_HasExpectedValue()
        => Assert.Equal("mythic", HypeTrainType.Mythic.Value);

    [Fact]
    public void HypeTrainType_Mythic_Deserializes()
        => Assert.Equal(HypeTrainType.Mythic, JsonSerializer.Deserialize<HypeTrainType>("\"mythic\"", JsonConfig.ApiOptions));

    [Fact]
    public void AutomodHoldReason_Unknown_Deserializes()
        => Assert.Equal(AutomodHoldReason.Unknown, JsonSerializer.Deserialize<AutomodHoldReason>("\"unknown\"", JsonConfig.ApiOptions));
}

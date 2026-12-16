using System.Text.Json;
using TwitchySharp.Api.Helix.HypeTrain;
using TwitchySharp.Serialization;

namespace TwitchySharp.Api.Helix.Tests.Unit.HypeTrain;

public class Test_HypeTrainType
{
    [Fact]
    public void Mythic_HasExpectedValue()
        => Assert.Equal("mythic", HypeTrainType.Mythic.Value);

    [Fact]
    public void Mythic_Deserializes()
        => Assert.Equal(HypeTrainType.Mythic, JsonSerializer.Deserialize<HypeTrainType>("\"mythic\"", JsonConfig.ApiOptions));
}

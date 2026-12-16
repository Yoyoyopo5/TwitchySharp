using System.Text.Json;
using System.Text.Json.Nodes;
using TwitchySharp.Api.Helix.Bits;
using TwitchySharp.Serialization;

namespace TwitchySharp.Api.Tests.Unit.Helix.Bits;

public class Test_CustomPowerUpRequests
{
    private const string FAKE_BROADCASTER_ID = "141981764";
    private const string FAKE_POWER_UP_ID = "92af127c-7326-4483-a52b-b0da0be61c02";

    private static readonly JsonSerializerOptions JsonOptions = JsonConfig.ApiOptions;

    private static readonly UserId BroadcasterId = new(FAKE_BROADCASTER_ID);
    private static readonly CustomBitsPowerUpId PowerUpId = new(FAKE_POWER_UP_ID);

    private static void AssertScopesAndPriorAuthorization(
        UserSupportingPriorAuthorizationAuthenticationContext context,
        params Scope[] expectedScopes)
    {
        Assert.Equal(expectedScopes.Length, context.ValidScopes.Count);
        foreach (Scope scope in expectedScopes)
            Assert.Contains(scope, context.ValidScopes);
        Assert.Equal(new TwitchIdentity.User(BroadcasterId), context.Identity);
        Assert.Equal(BearerTokenType.UserAccessToken, context.TokenType);
        Assert.Equal(BearerTokenType.AppAccessToken, (context with { UsePriorAuthorization = true }).TokenType);
    }

    [Fact]
    public void ChannelManagePowerUps_Scope_HasExpectedValue()
    {
        Assert.Equal("channel:manage:power_ups", Scope.ChannelManagePowerUps.ToString());
    }

    [Fact]
    public void GetCustomPowerUps_DefaultAuthentication_AcceptsBitsReadOrManagePowerUpsAndPriorAuthorization()
    {
        GetCustomPowerUpsRequest request = new() { BroadcasterId = BroadcasterId };

        AssertScopesAndPriorAuthorization(request.AuthenticationContext, Scope.BitsRead, Scope.ChannelManagePowerUps);
    }

    [Fact]
    public void GetCustomPowerUps_QueryString_ContainsOnlyBroadcasterIdByDefault()
    {
        GetCustomPowerUpsRequest request = new() { BroadcasterId = BroadcasterId };

        string query = request.RequestUri.Query;

        Assert.Contains($"broadcaster_id={FAKE_BROADCASTER_ID}", query);
        Assert.DoesNotContain("only_manageable_rewards", query);
    }

    [Theory]
    [InlineData(true, "only_manageable_rewards=true")]
    [InlineData(false, "only_manageable_rewards=false")]
    public void GetCustomPowerUps_OnlyManageablePowerUps_AddsQueryParameter(bool value, string expected)
    {
        GetCustomPowerUpsRequest request = new()
        {
            BroadcasterId = BroadcasterId,
            OnlyManageablePowerUps = value
        };

        Assert.Contains(expected, request.RequestUri.Query);
    }

    [Fact]
    public void GetCustomPowerUps_PowerUpIds_AddsRepeatedIdParameters()
    {
        GetCustomPowerUpsRequest request = new()
        {
            BroadcasterId = BroadcasterId,
            PowerUpIds = [PowerUpId, new CustomBitsPowerUpId("abc")]
        };

        string query = request.RequestUri.Query;

        Assert.Contains($"id={FAKE_POWER_UP_ID}", query);
        Assert.Contains("id=abc", query);
    }

    [Fact]
    public void CreateCustomPowerUp_Request_UsesPostAndBroadcasterQuery()
    {
        CreateCustomPowerUpRequest request = new()
        {
            BroadcasterId = BroadcasterId,
            PowerUp = new() { Title = "Hello", Bits = 100 }
        };

        Assert.Equal(HttpMethod.Post, request.Method);
        Assert.Equal("/helix/bits/custom_power_ups", request.RequestUri.AbsolutePath);
        Assert.Contains($"broadcaster_id={FAKE_BROADCASTER_ID}", request.RequestUri.Query);
        AssertScopesAndPriorAuthorization(request.AuthenticationContext, Scope.ChannelManagePowerUps);
    }

    [Fact]
    public void CreateCustomPowerUp_Content_SerializesAllFieldsWithSnakeCaseNames()
    {
        CreateCustomPowerUpRequest request = new()
        {
            BroadcasterId = BroadcasterId,
            PowerUp = new()
            {
                Title = "Alert the Horde",
                Bits = 100,
                Prompt = "Say something",
                IsEnabled = true,
                BackgroundColor = new RgbColor(255, 0, 0),
                IsUserInputRequired = true,
                IsMaxPerStreamEnabled = true,
                MaxPerStream = 5,
                IsMaxPerUserPerStreamEnabled = true,
                MaxPerUserPerStream = 2,
                IsGlobalCooldownEnabled = true,
                GlobalCooldown = TimeSpan.FromSeconds(90)
            }
        };

        JsonNode? json = JsonNode.Parse(JsonSerializer.Serialize(request.ContentObject, JsonOptions));

        Assert.NotNull(json);
        Assert.Equal("Alert the Horde", json["title"]?.GetValue<string>());
        Assert.Equal(100, json["bits"]?.GetValue<int>());
        Assert.Equal("Say something", json["prompt"]?.GetValue<string>());
        Assert.True(json["is_enabled"]?.GetValue<bool>());
        Assert.NotNull(json["background_color"]);
        Assert.True(json["is_user_input_required"]?.GetValue<bool>());
        Assert.True(json["is_max_per_stream_enabled"]?.GetValue<bool>());
        Assert.Equal(5, json["max_per_stream"]?.GetValue<long>());
        Assert.True(json["is_max_per_user_per_stream_enabled"]?.GetValue<bool>());
        Assert.Equal(2, json["max_per_user_per_stream"]?.GetValue<long>());
        Assert.True(json["is_global_cooldown_enabled"]?.GetValue<bool>());
        Assert.Equal(90, json["global_cooldown_seconds"]?.GetValue<long>());
    }

    [Fact]
    public void CreateCustomPowerUp_Content_OmitsUnsetOptionalFields()
    {
        CreateCustomPowerUpRequest request = new()
        {
            BroadcasterId = BroadcasterId,
            PowerUp = new() { Title = "Hello", Bits = 10 }
        };

        JsonObject? json = JsonNode.Parse(JsonSerializer.Serialize(request.ContentObject, JsonOptions))?.AsObject();

        Assert.NotNull(json);
        Assert.Equal(["bits", "title"], json.Select(x => x.Key).Order());
    }

    [Fact]
    public void UpdateCustomPowerUp_Request_UsesPatchAndIdentifiesPowerUp()
    {
        UpdateCustomPowerUpRequest request = new()
        {
            BroadcasterId = BroadcasterId,
            PowerUpId = PowerUpId,
            UpdatedPowerUp = new() { IsPaused = true }
        };

        string query = request.RequestUri.Query;

        Assert.Equal(HttpMethod.Patch, request.Method);
        Assert.Equal("/helix/bits/custom_power_ups", request.RequestUri.AbsolutePath);
        Assert.Contains($"broadcaster_id={FAKE_BROADCASTER_ID}", query);
        Assert.Contains($"id={FAKE_POWER_UP_ID}", query);
        AssertScopesAndPriorAuthorization(request.AuthenticationContext, Scope.ChannelManagePowerUps);
    }

    [Fact]
    public void UpdateCustomPowerUp_Content_SerializesOnlySetFields()
    {
        UpdateCustomPowerUpRequest request = new()
        {
            BroadcasterId = BroadcasterId,
            PowerUpId = PowerUpId,
            UpdatedPowerUp = new()
            {
                IsPaused = true,
                Bits = 250,
                GlobalCooldown = TimeSpan.FromMinutes(2)
            }
        };

        JsonObject? json = JsonNode.Parse(JsonSerializer.Serialize(request.ContentObject, JsonOptions))?.AsObject();

        Assert.NotNull(json);
        Assert.Equal(["bits", "global_cooldown_seconds", "is_paused"], json.Select(x => x.Key).Order());
        Assert.True(json["is_paused"]?.GetValue<bool>());
        Assert.Equal(250, json["bits"]?.GetValue<int>());
        Assert.Equal(120, json["global_cooldown_seconds"]?.GetValue<long>());
    }

    [Fact]
    public void DeleteCustomPowerUp_Request_UsesDeleteAndIdentifiesPowerUp()
    {
        DeleteCustomPowerUpRequest request = new()
        {
            BroadcasterId = BroadcasterId,
            PowerUpId = PowerUpId
        };

        string query = request.RequestUri.Query;

        Assert.Equal(HttpMethod.Delete, request.Method);
        Assert.Equal("/helix/bits/custom_power_ups", request.RequestUri.AbsolutePath);
        Assert.Contains($"broadcaster_id={FAKE_BROADCASTER_ID}", query);
        Assert.Contains($"id={FAKE_POWER_UP_ID}", query);
        Assert.Null(request.ContentObject);
        AssertScopesAndPriorAuthorization(request.AuthenticationContext, Scope.ChannelManagePowerUps);
    }

    private const string POWER_UP_JSON = """
        {
          "data": [
            {
              "broadcaster_name": "TwitchDev",
              "broadcaster_login": "twitchdev",
              "broadcaster_id": "141981764",
              "id": "92af127c-7326-4483-a52b-b0da0be61c02",
              "image": null,
              "background_color": "#00FF00",
              "is_enabled": true,
              "bits": 100,
              "title": "Alert the Horde",
              "prompt": "",
              "is_user_input_required": false,
              "max_per_stream_setting": { "is_enabled": false, "max_per_stream": 0 },
              "max_per_user_per_stream_setting": { "is_enabled": false, "max_per_user_per_stream": 0 },
              "global_cooldown_setting": { "is_enabled": true, "global_cooldown_seconds": 60 },
              "is_paused": false,
              "is_in_stock": true,
              "default_image": {
                "url_1x": "https://static-cdn.jtvnw.net/custom-power-ups/default/1.png",
                "url_2x": "https://static-cdn.jtvnw.net/custom-power-ups/default/2.png",
                "url_4x": "https://static-cdn.jtvnw.net/custom-power-ups/default/4.png"
              },
              "redemptions_redeemed_current_stream": null,
              "cooldown_expires_at": null
            }
          ]
        }
        """;

    [Fact]
    public void Deserialize_CreateResponse_ParsesPowerUp()
    {
        CreateCustomPowerUpResponseContent? content = JsonSerializer.Deserialize<CreateCustomPowerUpResponseContent>(POWER_UP_JSON, JsonOptions);

        Assert.NotNull(content);
        CustomPowerUp powerUp = Assert.Single(content.Data);
        Assert.Equal(PowerUpId, powerUp.Id);
        Assert.Equal("Alert the Horde", powerUp.Title);
        Assert.Equal(100, powerUp.Bits);
        Assert.Null(powerUp.Image);
        Assert.True(powerUp.GlobalCooldownSetting.IsEnabled);
        Assert.Equal(TimeSpan.FromSeconds(60), powerUp.GlobalCooldownSetting.GlobalCooldown);
    }

    [Fact]
    public void Deserialize_UpdateResponse_ParsesPowerUp()
    {
        UpdateCustomPowerUpResponseContent? content = JsonSerializer.Deserialize<UpdateCustomPowerUpResponseContent>(POWER_UP_JSON, JsonOptions);

        Assert.NotNull(content);
        CustomPowerUp powerUp = Assert.Single(content.Data);
        Assert.Equal(PowerUpId, powerUp.Id);
        Assert.True(powerUp.IsInStock);
        Assert.False(powerUp.IsPaused);
    }
}

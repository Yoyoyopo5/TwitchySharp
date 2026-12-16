using System.Collections.Immutable;
using System.Text.Json.Serialization;
using TwitchySharp.Serialization;

namespace TwitchySharp.Api.Helix.Bits;

/// <summary>
/// Creates a custom Power-up in the broadcaster's channel.
/// </summary>
/// <remarks>
/// <para>
/// <b>NOTE:</b> A channel may offer a maximum of 50 custom Power-ups,
/// which includes both enabled and disabled Power-ups.
/// </para>
/// <para>
/// Requires a user access token that includes <see cref="Scope.ChannelManagePowerUps"/>, or
/// an app access token where the application, through a prior authorization, has <see cref="Scope.ChannelManagePowerUps"/> for the <see cref="BroadcasterId"/>.
/// </para>
/// <para>
/// See <see href="https://dev.twitch.tv/docs/api/reference#create-custom-power-up">Create Custom Power-up</see> for more information.
/// </para>
/// </remarks>
public record CreateCustomPowerUpRequest
    : TwitchHelixRequest<CreateCustomPowerUpResponseContent>,
    IAuthenticatedTwitchRequest<UserSupportingPriorAuthorizationAuthenticationContext>
{
    /// <inheritdoc/>
    protected override string Path => "/bits/custom_power_ups";
    /// <inheritdoc/>
    public override HttpMethod Method => HttpMethod.Post;
    private UserSupportingPriorAuthorizationAuthenticationContext DefaultAuthenticationContext => new()
    {
        Identity = new TwitchIdentity.User(BroadcasterId),
        ValidScopes = ImmutableHashSet.Create(Scope.ChannelManagePowerUps)
    };
    /// <inheritdoc/>
    public UserSupportingPriorAuthorizationAuthenticationContext AuthenticationContext
    {
        get => field ?? DefaultAuthenticationContext;
        init;
    }
    /// <inheritdoc/>
    protected override HttpQueryParameters QueryParameters
        => new HttpQueryParameters()
            .Add("broadcaster_id", BroadcasterId);
    /// <inheritdoc/>
    public override object? ContentObject => PowerUp;

    /// <summary>
    /// The user id of the broadcaster (channel) to add the custom power-up to.
    /// </summary>
    /// <remarks>
    /// If using a user access token, this must be the user that created the token.
    /// </remarks>
    public required UserId BroadcasterId { get; init; }

    /// <summary>
    /// The custom power-up to create.
    /// </summary>
    public required CreateCustomPowerUpRequestData PowerUp { get; init; }
}

/// <summary>
/// Contains information used to create a new custom Bits power-up.
/// </summary>
public record CreateCustomPowerUpRequestData
{
    /// <summary>
    /// The custom power-up's title.
    /// The title may contain a maximum of 45 characters and it must be unique (case-insensitive)
    /// amongst all of the broadcaster's custom power-ups.
    /// </summary>
    public required string Title { get; init; }
    /// <summary>
    /// The number of Bits a viewer uses to redeem the custom power-up.
    /// The minimum is 10 and the maximum is 10,000.
    /// </summary>
    public required int Bits { get; init; }
    /// <summary>
    /// The prompt shown to the viewer when they redeem the custom power-up.
    /// Specify a prompt if <see cref="IsUserInputRequired"/> is <see langword="true"/>.
    /// The prompt is limited to a maximum of 200 characters.
    /// </summary>
    public string? Prompt { get; init; }
    /// <summary>
    /// Determines whether the custom power-up is enabled.
    /// Viewers see only enabled power-ups. The default is <see langword="true"/>.
    /// </summary>
    public bool? IsEnabled { get; init; }
    /// <summary>
    /// The background color to use for the custom power-up.
    /// If not specified, a color is chosen at random.
    /// </summary>
    public RgbColor? BackgroundColor { get; init; }
    /// <summary>
    /// Determines whether the user needs to enter information when redeeming the custom power-up.
    /// The default is <see langword="false"/>.
    /// </summary>
    public bool? IsUserInputRequired { get; init; }
    /// <summary>
    /// Determines whether to limit the maximum number of redemptions allowed per live stream
    /// (see <see cref="MaxPerStream"/>). The default is <see langword="false"/>.
    /// </summary>
    public bool? IsMaxPerStreamEnabled { get; init; }
    /// <summary>
    /// The maximum number of redemptions allowed per live stream.
    /// Applied only if <see cref="IsMaxPerStreamEnabled"/> is <see langword="true"/>.
    /// The minimum value is 1.
    /// </summary>
    public long? MaxPerStream { get; init; }
    /// <summary>
    /// Determines whether to limit the maximum number of redemptions allowed per user per live stream
    /// (see <see cref="MaxPerUserPerStream"/>). The default is <see langword="false"/>.
    /// </summary>
    public bool? IsMaxPerUserPerStreamEnabled { get; init; }
    /// <summary>
    /// The maximum number of redemptions allowed per user per live stream.
    /// Applied only if <see cref="IsMaxPerUserPerStreamEnabled"/> is <see langword="true"/>.
    /// The minimum value is 1.
    /// </summary>
    public long? MaxPerUserPerStream { get; init; }
    /// <summary>
    /// Determines whether to apply a cooldown period between redemptions
    /// (see <see cref="GlobalCooldown"/>). The default is <see langword="false"/>.
    /// </summary>
    public bool? IsGlobalCooldownEnabled { get; init; }
    /// <summary>
    /// The cooldown period.
    /// Applied only if <see cref="IsGlobalCooldownEnabled"/> is <see langword="true"/>.
    /// The minimum value is 1 second and the maximum value is 604,800 seconds (7 days).
    /// The Creator Dashboard shows cooldowns in whole minutes.
    /// </summary>
    [JsonConverter(typeof(SecondsTimeSpanJsonConverter))]
    [JsonPropertyName("global_cooldown_seconds")]
    public TimeSpan? GlobalCooldown { get; init; }
}

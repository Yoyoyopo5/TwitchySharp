using System.Collections.Immutable;
using System.Text.Json.Serialization;
using TwitchySharp.Serialization;

namespace TwitchySharp.Api.Helix.Bits;

/// <summary>
/// Updates a custom Power-up.
/// </summary>
/// <remarks>
/// <para>
/// The app used to create the custom Power-up is the only app that may update it.
/// Only the fields set in <see cref="UpdatedPowerUp"/> are changed.
/// </para>
/// <para>
/// Requires a user access token that includes <see cref="Scope.ChannelManagePowerUps"/>, or
/// an app access token where the application, through a prior authorization, has <see cref="Scope.ChannelManagePowerUps"/> for the <see cref="BroadcasterId"/>.
/// </para>
/// <para>
/// See <see href="https://dev.twitch.tv/docs/api/reference#update-custom-power-up">Update Custom Power-up</see> for more information.
/// </para>
/// </remarks>
public record UpdateCustomPowerUpRequest
    : TwitchHelixRequest<UpdateCustomPowerUpResponseContent>,
    IAuthenticatedTwitchRequest<UserSupportingPriorAuthorizationAuthenticationContext>
{
    /// <inheritdoc/>
    protected override string Path => "/bits/custom_power_ups";
    /// <inheritdoc/>
    public override HttpMethod Method => HttpMethod.Patch;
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
            .Add("broadcaster_id", BroadcasterId)
            .Add("id", PowerUpId);
    /// <inheritdoc/>
    public override object? ContentObject => UpdatedPowerUp;

    /// <summary>
    /// The user id of the broadcaster that owns the custom power-up.
    /// </summary>
    /// <remarks>
    /// If using a user access token, this must be the user that created the token.
    /// </remarks>
    public required UserId BroadcasterId { get; init; }

    /// <summary>
    /// The id of the custom power-up to update.
    /// </summary>
    public required CustomBitsPowerUpId PowerUpId { get; init; }

    /// <summary>
    /// The data that the custom power-up should be updated to.
    /// </summary>
    public required UpdateCustomPowerUpRequestData UpdatedPowerUp { get; init; }
}

/// <summary>
/// Contains data used to update a single custom Bits power-up.
/// </summary>
/// <remarks>
/// Only properties that are set are sent.
/// </remarks>
public record UpdateCustomPowerUpRequestData
{
    /// <summary>
    /// Determines whether the custom power-up is paused.
    /// Viewers can't redeem paused power-ups.
    /// </summary>
    public bool? IsPaused { get; init; }
    /// <summary>
    /// The custom power-up's title.
    /// The title may contain a maximum of 45 characters and it must be unique (case-insensitive)
    /// amongst all of the broadcaster's custom power-ups.
    /// </summary>
    public string? Title { get; init; }
    /// <summary>
    /// The number of Bits a viewer uses to redeem the custom power-up.
    /// The minimum is 10 and the maximum is 10,000.
    /// </summary>
    public int? Bits { get; init; }
    /// <summary>
    /// The prompt shown to the viewer when they redeem the custom power-up.
    /// Specify a prompt if <see cref="IsUserInputRequired"/> is <see langword="true"/>.
    /// The prompt is limited to a maximum of 200 characters.
    /// </summary>
    public string? Prompt { get; init; }
    /// <summary>
    /// Determines whether the custom power-up is enabled.
    /// Viewers see only enabled power-ups.
    /// </summary>
    public bool? IsEnabled { get; init; }
    /// <summary>
    /// The background color to use for the custom power-up.
    /// </summary>
    public RgbColor? BackgroundColor { get; init; }
    /// <summary>
    /// Determines whether users must enter information to redeem the custom power-up.
    /// See <see cref="Prompt"/>.
    /// </summary>
    public bool? IsUserInputRequired { get; init; }
    /// <summary>
    /// Determines whether to limit the maximum number of redemptions allowed per live stream
    /// (see <see cref="MaxPerStream"/>).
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
    /// (see <see cref="MaxPerUserPerStream"/>).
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
    /// (see <see cref="GlobalCooldown"/>).
    /// </summary>
    public bool? IsGlobalCooldownEnabled { get; init; }
    /// <summary>
    /// The cooldown period.
    /// Applied only if <see cref="IsGlobalCooldownEnabled"/> is <see langword="true"/>.
    /// The minimum value is 1 second and the maximum value is 604,800 seconds (7 days).
    /// </summary>
    [JsonConverter(typeof(SecondsTimeSpanJsonConverter))]
    [JsonPropertyName("global_cooldown_seconds")]
    public TimeSpan? GlobalCooldown { get; init; }
}

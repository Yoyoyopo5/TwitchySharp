using System.Collections.Immutable;
using System.Text.Json.Serialization;
using TwitchySharp.Serialization;

namespace TwitchySharp.Api.Helix.Chat;
/// <summary>
/// Updates the broadcaster's chat settings.
/// </summary>
/// <remarks>
/// <para>
/// Requires a user access token with <see cref="Scope.ModeratorManageChatSettings"/>, or
/// an app access token where the application, through a prior authorization, has <see cref="Scope.ModeratorManageChatSettings"/> for the <see cref="ModeratorId"/>.
/// </para>
/// See <see href="https://dev.twitch.tv/docs/api/reference/#update-chat-settings">Update Chat Settings</see> for more information.
/// </remarks>
public record UpdateChatSettingsRequest
    : TwitchHelixRequest<UpdateChatSettingsResponseContent>,
    IAuthenticatedTwitchRequest<UserSupportingPriorAuthorizationAuthenticationContext>
{
    /// <inheritdoc/>
    protected override string Path => "/chat/settings";
    /// <inheritdoc/>
    public override HttpMethod Method => HttpMethod.Patch;
    private UserSupportingPriorAuthorizationAuthenticationContext DefaultAuthenticationContext => new()
    {
        Identity = new TwitchIdentity.User(ModeratorId),
        ValidScopes = ImmutableHashSet.Create(Scope.ModeratorManageChatSettings)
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
            .Add("moderator_id", ModeratorId);
    /// <inheritdoc/>
    public override object? ContentObject => NewSettings;

    /// <summary>
    /// The user id of the broadcaster whose chat settings you want to update.
    /// </summary>
    public required UserId BroadcasterId { get; init; }

    /// <summary>
    /// The user id of the broadcaster or a moderator of the broadcaster's channel.
    /// </summary>
    /// <remarks>
    /// This must be the same user that created the access token used in the request.
    /// Requires <see cref="Scope.ModeratorManageChatSettings"/>.
    /// </remarks>
    public required UserId ModeratorId { get; init; }

    /// <summary>
    /// The settings that you want to change.
    /// </summary>
    public required UpdateChatSettingsRequestData NewSettings { get; init; }
}

/// <summary>
/// Contains data used to update a broadcaster's chat settings.
/// </summary>
/// <remarks>
/// All fields are optional. Specify only those fields that you want to update.
/// </remarks>
public record UpdateChatSettingsRequestData
{
    /// <summary>
    /// Determines whether chat messages must contain only emotes.
    /// </summary>
    /// <remarks>
    /// Set to <see langword="true"/> if only emotes are allowed; otherwise, <see langword="false"/>.
    /// The default is <see langword="false"/>.
    /// </remarks>
    public bool? EmoteMode { get; init; }

    /// <summary>
    /// Determines whether the broadcaster restricts the chat room to followers only.
    /// </summary>
    /// <remarks>
    /// Set to <see langword="true"/> if the broadcaster restricts the chat room to followers only; otherwise, <see langword="false"/>. The default is <see langword="false"/>.
    /// To specify how long users must follow the broadcaster before being able to participate in the chat room, see the <see cref="FollowerModeDuration"/> property.
    /// If you don't specify the <see cref="FollowerModeDuration"/> property, it is set to the default of 0.
    /// </remarks>
    public bool? FollowerMode { get; init; }

    /// <summary>
    /// The length of time that users must follow the broadcaster before being able to participate in the chat room.
    /// </summary>
    /// <remarks>
    /// Set only if <see cref="FollowerMode"/> is <see langword="true"/>. Possible values range from 0 (no restriction) to 3 months. The default is 0.
    /// </remarks>
    [JsonConverter(typeof(MinutesTimeSpanJsonConverter))]
    public TimeSpan? FollowerModeDuration { get; init; }

    /// <summary>
    /// Determines whether the broadcaster adds a short delay before chat messages appear in the chat room.
    /// </summary>
    /// <remarks>
    /// This gives chat moderators and bots a chance to remove them before viewers can see the message.
    /// Set to <see langword="true"/> if the broadcaster applies a delay; otherwise, <see langword="false"/>. The default is <see langword="false"/>.
    /// To specify the length of the delay, see the <see cref="NonModeratorChatDelayDuration"/> property.
    /// </remarks>
    public bool? NonModeratorChatDelay { get; init; }

    /// <summary>
    /// The amount of time, in seconds, that messages are delayed before appearing in chat.
    /// </summary>
    /// <remarks>
    /// Set only if <see cref="NonModeratorChatDelay"/> is <see langword="true"/>. Possible values are:
    /// <list type="bullet">
    /// <item><c>2</c> - 2 second delay (recommended)</item>
    /// <item><c>4</c> - 4 second delay</item>
    /// <item><c>6</c> - 6 second delay</item>
    /// </list>
    /// </remarks>
    [JsonConverter(typeof(SecondsTimeSpanJsonConverter))]
    public TimeSpan? NonModeratorChatDelayDuration { get; init; }

    /// <summary>
    /// Determines whether the broadcaster limits how often users in the chat room are allowed to send messages.
    /// </summary>
    /// <remarks>
    /// Set to<see langword="true"/> if the broadcaster applies a wait period between messages; otherwise, <see langword = "false" />.The default is <see langword = "false" />.
    /// To specify the delay, see the <see cref="SlowModeWaitTime"/> property.
    /// </remarks>
    public bool? SlowMode { get; init; }

    /// <summary>
    /// The amount of time, that users must wait between sending messages. Set only if <see cref="SlowMode"/> is <see langword="true"/>.
    /// </summary>
    /// <remarks>
    /// Possible values range from 3 to 120 seconds. The default is 30 seconds.
    /// </remarks>
    [JsonConverter(typeof(SecondsTimeSpanJsonConverter))]
    public TimeSpan? SlowModeWaitTime { get; init; }

    /// <summary>
    /// Determines whether only users that subscribe to the broadcaster's channel may talk in the chat room.
    /// </summary>
    /// <remarks>
    /// Set to <see langword="true"/> if the broadcaster restricts the chat room to subscribers only; otherwise, <see langword="false"/>. The default is <see langword="false"/>.
    /// </remarks>
    public bool? SubscriberMode { get; init; }

    /// <summary>
    /// Determines whether the broadcaster requires users to post only unique messages in the chat room.
    /// </summary>
    /// <remarks>
    /// Set to <see langword="true"/> if the broadcaster allows only unique messages; otherwise, <see langword="false"/>. The default is <see langword="false"/>.
    /// </remarks>
    public bool? UniqueChatMode { get; init; }
}

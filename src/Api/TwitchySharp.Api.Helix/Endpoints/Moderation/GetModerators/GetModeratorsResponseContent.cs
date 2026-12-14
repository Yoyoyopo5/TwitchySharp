namespace TwitchySharp.Api.Helix.Moderation;
/// <summary>
/// Contains a list of a channel's moderators.
/// </summary>
public record GetModeratorsResponseContent
    : IPageableResponse
{
    /// <summary>
    /// The list of moderators for the specified channel.
    /// </summary>
    public required Moderator[] Data { get; init; }
    /// <inheritdoc cref="Api.Pagination"/>
    public required Pagination Pagination { get; init; }
}

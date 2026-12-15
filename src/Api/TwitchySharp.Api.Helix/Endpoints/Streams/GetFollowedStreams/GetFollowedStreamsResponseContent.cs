namespace TwitchySharp.Api.Helix.Streams;
/// <summary>
/// Contains a list of active streams that a specific user follows.
/// </summary>
public record GetFollowedStreamsResponseContent
    : IPageableResponse
{
    /// <summary>
    /// The list of active followed streams.
    /// </summary>
    /// <remarks>
    /// The list is in descending order by the number of viewers watching the stream.
    /// Because viewers come and go during a stream, it's possible to find duplicate or missing streams in the list as you page through the results.
    /// The list is empty if none of the followed broadcasters are streaming live.
    /// If the user follows more than 2,000 broadcasters, the list includes only streams from the first 2,000 broadcasters that the user followed.
    /// </remarks>
    public required TwitchStream[] Data { get; init; }
    /// <inheritdoc cref="Api.Pagination"/>
    public required Pagination Pagination { get; init; }
}

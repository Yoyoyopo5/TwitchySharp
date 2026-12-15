namespace TwitchySharp.Api.Helix.Conduits;
/// <summary>
/// Contains a list of updated shards and shards that failed to update.
/// </summary>
public record UpdateConduitShardsResponseContent
{
    /// <summary>
    /// List of successfully updated shards.
    /// </summary>
    public required ConduitShard[] Data { get; init; }
    /// <summary>
    /// List of unsuccessful updates.
    /// </summary>
    public required ConduitShardUpdateError[] Errors { get; init; }
}

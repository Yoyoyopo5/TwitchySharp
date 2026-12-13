
using Yoyoyopo5.ValueWrapper;

namespace TwitchySharp.Api.Helix.Conduits;

/// <summary>
/// An error code (type) for a failed conduit shard update.
/// </summary>
/// <remarks>
/// Contains static definitions for possible error codes.
/// </remarks>
/// <param name="Value">The <see langword="string"/> value of the error code.</param>
[Wrapper<string>]
public readonly partial record struct ConduitShardUpdateErrorCode(string Value)
{
    /// <summary>
    /// The shard id or transport isn't valid, or the request specifies the shard id more than once.
    /// </summary>
    public static ConduitShardUpdateErrorCode InvalidParameter { get; } = new("invalid_parameter");
    /// <summary>
    /// An internal error occurred. Try again later.
    /// </summary>
    public static ConduitShardUpdateErrorCode InternalError { get; } = new("internal_error");
}

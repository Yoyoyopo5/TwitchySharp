namespace TwitchySharp.Api.Helix.Bits;

/// <summary>
/// Contains the updated custom Bits power-up.
/// </summary>
public record UpdateCustomPowerUpResponseContent
{
    /// <summary>
    /// A list that contains the single custom power-up you updated.
    /// </summary>
    public required CustomPowerUp[] Data { get; init; }
}

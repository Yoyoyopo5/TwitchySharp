namespace TwitchySharp.Api.Helix.Bits;

/// <summary>
/// Contains the created custom Bits power-up.
/// </summary>
public record CreateCustomPowerUpResponseContent
{
    /// <summary>
    /// A list that contains the single custom power-up you created.
    /// </summary>
    public required CustomPowerUp[] Data { get; init; }
}

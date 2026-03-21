namespace TheNewSurvivalGame;

/// <summary>
/// How force direction is computed. Orthogonal to ForceType (push/pull).
/// Directional: along projectile/beam travel. Radial: from/to a center (zones, shockwaves, mines).
/// Tangential: orbit blades — push along spin direction (see tangentialSign).
/// </summary>
public enum ForceApplicationMode
{
    Directional = 0,
    Radial = 1,
    Tangential = 2,
}

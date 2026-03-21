namespace TheNewSurvivalGame;

/// <summary>
/// Type of force applied. Push repels; Pull attracts toward the force origin.
/// Extensible for future types (e.g. Vortex, RadialExplosion).
/// </summary>
public enum ForceType
{
    Push,
    Pull,
}

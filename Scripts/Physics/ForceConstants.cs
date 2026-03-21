namespace TheNewSurvivalGame;

/// <summary>
/// Global constants for the force system. Tune for game feel.
/// Low mass floor prevents infinite velocity; high mass ceiling prevents immovable enemies.
/// </summary>
public static class ForceConstants
{
    /// <summary>
    /// Minimum mass for velocity calculation. Prevents divide-by-zero and extreme speeds.
    /// </summary>
    public const float MinMass = 0.1f;

    /// <summary>
    /// Default mass for standard enemies.
    /// </summary>
    public const float DefaultEnemyMass = 1f;

    /// <summary>
    /// Default force magnitude for basic projectile.
    /// </summary>
    public const float DefaultProjectileForce = 300f;
}

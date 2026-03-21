namespace TheNewSurvivalGame;

/// <summary>
/// How a weapon delivers damage. Modifiers may behave differently per shape.
/// </summary>
public enum WeaponShapeType
{
    /// <summary>Moving Area2D projectile (default).</summary>
    Projectile = 0,
    /// <summary>Instant line sweep along aim direction.</summary>
    Beam = 1,
    /// <summary>Persistent circular zone on the player.</summary>
    Area = 2,
    /// <summary>Expanding radial ring from player.</summary>
    Shockwave = 3,
    /// <summary>Rotating hitboxes orbiting the player.</summary>
    Orbit = 4,
    /// <summary>Placed charge: arms then radial blast (bounce = hop placement).</summary>
    Mine = 5,
}

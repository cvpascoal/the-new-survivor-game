using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Represents an impulse to be applied to a force receiver.
/// Magnitude is the raw force; actual velocity change = Magnitude / Mass.
/// Direction should be normalized. For Push: away from source. For Pull: toward source.
/// </summary>
public readonly struct ForceImpulse
{
    public Vector2 Direction { get; }
    public float Magnitude { get; }
    public ForceType Type { get; }
    public Vector2 SourcePosition { get; }

    public ForceImpulse(Vector2 direction, float magnitude, ForceType type = ForceType.Push, Vector2 sourcePosition = default)
    {
        Direction = direction.LengthSquared() > 0.01f ? direction.Normalized() : Vector2.Right;
        Magnitude = Mathf.Max(0f, magnitude);
        Type = type;
        SourcePosition = sourcePosition;
    }

    /// <summary>
    /// Create a push impulse (e.g. from projectile hit).
    /// </summary>
    public static ForceImpulse Push(Vector2 direction, float magnitude, Vector2 sourcePosition = default)
    {
        return new ForceImpulse(direction, magnitude, ForceType.Push, sourcePosition);
    }

    /// <summary>
    /// Create a pull impulse (direction points toward pull target).
    /// </summary>
    public static ForceImpulse Pull(Vector2 direction, float magnitude, Vector2 sourcePosition = default)
    {
        return new ForceImpulse(direction, magnitude, ForceType.Pull, sourcePosition);
    }

    /// <summary>
    /// Velocity delta for a given mass. Formula: impulse = force / mass.
    /// Exaggerated for game feel - we use magnitude directly scaled by inverse mass.
    /// </summary>
    public Vector2 GetVelocityDelta(float mass)
    {
        if (mass <= 0f) return Vector2.Zero;

        float effectiveForce = Magnitude / Mathf.Max(0.1f, mass);

        return Type switch
        {
            ForceType.Push => Direction * effectiveForce,
            ForceType.Pull => Direction * effectiveForce,
            _ => Direction * effectiveForce
        };
    }
}

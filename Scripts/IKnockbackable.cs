using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Legacy interface. Prefer IForceReceiver for the physics-driven force system.
/// Kept for backward compatibility; implement IForceReceiver for new entities.
/// </summary>
[System.Obsolete("Use IForceReceiver and ForceImpulse instead")]
public interface IKnockbackable
{
    void ApplyKnockback(Vector2 direction, float force);
}

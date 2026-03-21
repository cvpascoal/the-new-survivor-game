using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Interface for entities that receive force impulses (push, pull).
/// Replaces IKnockbackable for the physics-driven force system.
/// Implementers should apply the velocity delta from the impulse.
/// </summary>
public interface IForceReceiver
{
    /// <summary>
    /// Apply a force impulse. The receiver applies velocity based on its mass.
    /// </summary>
    void ApplyForce(ForceImpulse impulse);

    /// <summary>
    /// Mass of the receiver. Lighter = more knockback, heavier = less.
    /// </summary>
    float Mass { get; }
}

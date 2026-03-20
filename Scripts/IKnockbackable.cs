using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Interface for entities that can receive knockback from projectiles.
/// Implement this on any enemy or destructible that should react to hits.
/// </summary>
public interface IKnockbackable
{
    void ApplyKnockback(Vector2 direction, float force);
}

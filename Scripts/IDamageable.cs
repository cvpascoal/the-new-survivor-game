using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Interface for entities that can take damage.
/// </summary>
public interface IDamageable
{
    void TakeDamage(float amount, Vector2 sourcePosition, Node2D source = null);
    bool IsAlive { get; }
}

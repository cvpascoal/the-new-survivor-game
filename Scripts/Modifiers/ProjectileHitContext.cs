using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Context passed to modifiers when a projectile hits something.
/// </summary>
public readonly struct ProjectileHitContext
{
    public Node2D Target { get; }
    public Vector2 Position { get; }
    public Vector2 Direction { get; }
    public float Damage { get; }
    public bool WasKill { get; }

    public ProjectileHitContext(Node2D target, Vector2 position, Vector2 direction, float damage, bool wasKill)
    {
        Target = target;
        Position = position;
        Direction = direction;
        Damage = damage;
        WasKill = wasKill;
    }
}

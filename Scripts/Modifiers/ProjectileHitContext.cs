using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Context passed to modifiers when a projectile hits something.
/// </summary>
public readonly struct ProjectileHitContext
{
    public Node2D Target { get; }
    public ProjectileHitKind Kind { get; }
    public Vector2 Position { get; }
    public Vector2 Direction { get; }
    public Vector2 SurfaceNormal { get; }
    public float Damage { get; }
    public bool WasKill { get; }

    public ProjectileHitContext(Node2D target, ProjectileHitKind kind, Vector2 position, Vector2 direction, Vector2 surfaceNormal, float damage, bool wasKill)
    {
        Target = target;
        Kind = kind;
        Position = position;
        Direction = direction;
        SurfaceNormal = surfaceNormal.LengthSquared() > 0.01f ? surfaceNormal.Normalized() : Vector2.Right;
        Damage = damage;
        WasKill = wasKill;
    }

    public static ProjectileHitContext ForEnemy(Node2D enemy, Vector2 position, Vector2 direction, float damage, bool wasKill)
    {
        Vector2 normal = (enemy.GlobalPosition - position).Normalized();
        if (normal.LengthSquared() < 0.01f) normal = Vector2.Right;
        return new ProjectileHitContext(enemy, ProjectileHitKind.Enemy, position, direction, normal, damage, wasKill);
    }

    public static ProjectileHitContext ForWall(Node2D wall, Vector2 position, Vector2 direction, Vector2 normalIntoArena)
    {
        return new ProjectileHitContext(wall, ProjectileHitKind.Wall, position, direction, normalIntoArena, 0f, false);
    }
}

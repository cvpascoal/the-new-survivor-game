using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Projectile bounces off enemies and arena walls instead of being destroyed.
/// </summary>
public class BounceModifier : IProjectileModifier
{
    public int MaxBounces { get; }
    private int _bouncesUsed;

    public BounceModifier(int maxBounces = 3)
    {
        MaxBounces = maxBounces;
    }

    public bool OnHit(Projectile projectile, ProjectileHitContext context)
    {
        if (_bouncesUsed >= MaxBounces) return false;

        Vector2 incident = context.Direction;

        Vector2 reflected;
        if (context.Kind == ProjectileHitKind.Wall)
        {
            Vector2 outwardNormal = -context.SurfaceNormal;
            if (outwardNormal.LengthSquared() < 0.01f) return false;
            reflected = incident - 2f * incident.Dot(outwardNormal) * outwardNormal;
        }
        else
        {
            Vector2 normal = (context.Target.GlobalPosition - context.Position).Normalized();
            if (normal.LengthSquared() < 0.01f) return false;
            reflected = incident - 2f * incident.Dot(normal) * normal;
        }

        if (reflected.LengthSquared() < 0.01f) return false;

        projectile.GlobalRotation = reflected.Angle();
        projectile.GlobalPosition += reflected * 8f;
        _bouncesUsed++;
        projectile.BounceCount = _bouncesUsed;

        var combatEvents = projectile.GetTree().Root.GetNodeOrNull<CombatEvents>("/root/CombatEvents");
        combatEvents?.EmitBounce(projectile, context.Position, reflected);

        return true;
    }
}

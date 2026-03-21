using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Projectile bounces off enemies and arena walls instead of being destroyed.
/// </summary>
public class BounceModifier : IProjectileModifier
{
    public int MaxBounces { get; }
    /// <summary>Multiply knockback after each bounce (&gt;1 = Ricochet Disk style).</summary>
    public float KnockbackScalePerBounce { get; }
    private int _bouncesUsed;

    public BounceModifier(int maxBounces = 3, float knockbackScalePerBounce = 1f)
    {
        MaxBounces = maxBounces;
        KnockbackScalePerBounce = knockbackScalePerBounce;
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
        if (KnockbackScalePerBounce > 1.001f)
            projectile.KnockbackForce *= KnockbackScalePerBounce;

        var combatEvents = projectile.GetTree().Root.GetNodeOrNull<CombatEvents>("/root/CombatEvents");
        combatEvents?.EmitBounce(projectile, context.Position, reflected);

        return true;
    }
}

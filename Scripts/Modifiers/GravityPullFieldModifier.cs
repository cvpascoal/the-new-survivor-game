using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// On hit (enemy or wall), creates a radial pull field that damages and pulls enemies toward impact.
/// Does not consume hit.
/// </summary>
public class GravityPullFieldModifier : IProjectileModifier
{
    public float Radius { get; }
    public float DamageMultiplier { get; }
    public float PullForceMagnitude { get; }

    public GravityPullFieldModifier(float radius = 70f, float damageMultiplier = 0.4f, float pullForce = 150f)
    {
        Radius = radius;
        DamageMultiplier = damageMultiplier;
        PullForceMagnitude = pullForce;
    }

    public bool OnHit(Projectile projectile, ProjectileHitContext context)
    {
        float splashDamage = projectile.Damage * DamageMultiplier;
        Explosion.Detonate(projectile, Radius, splashDamage, projectile, PullForceMagnitude, ForceType.Pull);
        return false;
    }
}

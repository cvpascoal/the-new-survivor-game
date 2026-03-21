using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Synergy: when the projectile uses its last enemy/wall bounce, detonates an AoE explosion.
/// Pair with BounceModifier using the same max bounce count.
/// </summary>
public class ExplodeOnFinalBounceModifier : IProjectileModifier
{
    private readonly int _maxBounces;
    private readonly float _radius;
    private readonly float _damageMultiplier;

    public ExplodeOnFinalBounceModifier(int maxBounces, float radius = 80f, float damageMultiplier = 0.6f)
    {
        _maxBounces = maxBounces;
        _radius = radius;
        _damageMultiplier = damageMultiplier;
    }

    public bool OnHit(Projectile projectile, ProjectileHitContext context)
    {
        if (projectile.BounceCount != _maxBounces || _maxBounces <= 0) return false;

        float splashDamage = projectile.Damage * _damageMultiplier;
        Explosion.Detonate(projectile, _radius, splashDamage, projectile);

        var gameFeel = projectile.GetTree().Root.GetNodeOrNull<GameFeel>("/root/GameFeel");
        gameFeel?.Shake(6f);

        return false;
    }
}

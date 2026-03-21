using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// On enemy hit, chains to nearest N enemies in radius. Damages each (reduced). Does not consume hit.
/// </summary>
public class ChainLightningModifier : IProjectileModifier
{
    public int MaxChains { get; }
    public float ChainRadius { get; }
    public float DamageMultiplierPerChain { get; }

    public ChainLightningModifier(int maxChains = 3, float chainRadius = 120f, float damageMultiplierPerChain = 0.7f)
    {
        MaxChains = maxChains;
        ChainRadius = chainRadius;
        DamageMultiplierPerChain = damageMultiplierPerChain;
    }

    public bool OnHit(Projectile projectile, ProjectileHitContext context)
    {
        if (context.Kind != ProjectileHitKind.Enemy) return false;

        var exclude = new[] { context.Target };
        ChainLightningUtility.Apply(projectile, context.Position, projectile.Damage, this, exclude);

        return false;
    }
}

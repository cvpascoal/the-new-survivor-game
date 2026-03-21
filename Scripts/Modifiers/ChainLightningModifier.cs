using Godot;
using System.Collections.Generic;
using System.Linq;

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

        var space = projectile.GetWorld2D().DirectSpaceState;
        var shape = new CircleShape2D { Radius = ChainRadius };
        var query = new PhysicsShapeQueryParameters2D
        {
            Shape = shape,
            Transform = new Transform2D(0, context.Position),
            CollisionMask = 2
        };

        var results = space.IntersectShape(query, 32);
        var hitTarget = context.Target;
        var hitPos = context.Position;
        var exclude = new HashSet<Node2D> { hitTarget };
        var chainTargets = new List<(Node2D node, float dist)>();

        foreach (var result in results)
        {
            var collider = result["collider"].As<Node2D>();
            if (collider?.IsInGroup("enemy") != true || exclude.Contains(collider)) continue;
            if (collider is not IDamageable) continue;

            float dist = collider.GlobalPosition.DistanceTo(hitPos);
            chainTargets.Add((collider, dist));
        }

        chainTargets = chainTargets.OrderBy(t => t.dist).Take(MaxChains).ToList();
        float mult = DamageMultiplierPerChain;

        foreach (var (node, _) in chainTargets)
        {
            if (node is IDamageable damageable)
            {
                float chainDamage = projectile.Damage * mult;
                damageable.TakeDamage(chainDamage, hitPos, projectile);
                mult *= DamageMultiplierPerChain;
            }
        }

        return false;
    }
}

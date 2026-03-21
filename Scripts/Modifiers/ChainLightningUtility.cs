using Godot;
using System.Collections.Generic;
using System.Linq;

namespace TheNewSurvivalGame;

/// <summary>
/// Shared chain-lightning resolution: same rules for projectiles and shape router (no per-weapon pairs).
/// </summary>
public static class ChainLightningUtility
{
    public static void Apply(
        Node2D source,
        Vector2 origin,
        float baseDamage,
        ChainLightningModifier mod,
        IReadOnlyCollection<Node2D> exclude)
    {
        var space = source.GetWorld2D().DirectSpaceState;
        var shape = new CircleShape2D { Radius = mod.ChainRadius };
        var query = new PhysicsShapeQueryParameters2D
        {
            Shape = shape,
            Transform = new Transform2D(0, origin),
            CollisionMask = 2
        };

        var results = space.IntersectShape(query, 32);
        var excludeSet = exclude != null ? new HashSet<Node2D>(exclude) : new HashSet<Node2D>();
        var chainTargets = new List<(Node2D node, float dist)>();

        foreach (var result in results)
        {
            var collider = result["collider"].As<Node2D>();
            if (collider?.IsInGroup("enemy") != true || excludeSet.Contains(collider)) continue;
            if (collider is not IDamageable) continue;

            float dist = collider.GlobalPosition.DistanceTo(origin);
            chainTargets.Add((collider, dist));
        }

        chainTargets = chainTargets.OrderBy(t => t.dist).Take(mod.MaxChains).ToList();
        float mult = mod.DamageMultiplierPerChain;

        if (chainTargets.Count >= 2)
            SynergyHelper.Trigger(source, "CHAIN!", 1.35f);

        var boltTargets = new List<Vector2>();
        foreach (var (node, _) in chainTargets)
            boltTargets.Add(node.GlobalPosition);

        if (boltTargets.Count > 0)
            ChainLightningVisual.Spawn(source, origin, boltTargets);

        foreach (var (node, _) in chainTargets)
        {
            if (node is IDamageable damageable)
            {
                float chainDamage = baseDamage * mult;
                damageable.TakeDamage(chainDamage, origin, source);
                mult *= mod.DamageMultiplierPerChain;
            }
        }
    }
}

using Godot;
using System.Collections.Generic;
using System.Linq;

namespace TheNewSurvivalGame;

/// <summary>
/// Routes global modifiers to non-projectile shapes using shape categories (not weapon IDs).
/// </summary>
public static class ModifierShapeRouter
{
    /// <summary>Beam: chain arcs from beam midpoint toward enemies not hit by the sweep.</summary>
    public static void ChainAfterBeam(Node2D source, Vector2 beamMidpoint, float beamBaseDamage,
        IReadOnlyList<IProjectileModifier> modifiers, IReadOnlyCollection<Node2D> enemiesHitByBeam)
    {
        foreach (var c in modifiers.OfType<ChainLightningModifier>())
            ChainLightningUtility.Apply(source, beamMidpoint, beamBaseDamage, c, enemiesHitByBeam);
    }

    /// <summary>Area: each tick, chain from field center to enemies outside the zone (conduction shell).</summary>
    public static void ChainAfterAreaTick(Node2D source, Vector2 center, float tickDamage,
        IReadOnlyList<IProjectileModifier> modifiers, IReadOnlyCollection<Node2D> enemiesInsideZone)
    {
        foreach (var c in modifiers.OfType<ChainLightningModifier>())
            ChainLightningUtility.Apply(source, center, tickDamage, c, enemiesInsideZone);
    }

    /// <summary>Mine detonation: chain from blast center (same as projectile hit point).</summary>
    public static void ChainAfterMineBlast(Node2D source, Vector2 origin, float baseDamage,
        IReadOnlyList<IProjectileModifier> modifiers)
    {
        foreach (var c in modifiers.OfType<ChainLightningModifier>())
            ChainLightningUtility.Apply(source, origin, baseDamage, c, System.Array.Empty<Node2D>());
    }

    /// <summary>Shockwave: chain from impact ring toward targets near the front of the wave.</summary>
    public static void ChainAfterShockwaveHit(Node2D source, Vector2 ringPosition, float damage,
        IReadOnlyList<IProjectileModifier> modifiers, Node2D primaryVictim)
    {
        foreach (var c in modifiers.OfType<ChainLightningModifier>())
            ChainLightningUtility.Apply(source, ringPosition, damage, c, new[] { primaryVictim });
    }

    /// <summary>Orbit: chain from blade contact — exclude victim so arcs jump to nearby targets (not radial from player).</summary>
    public static void ChainAfterOrbitHit(Node2D source, Vector2 bladePosition, float damage,
        IReadOnlyList<IProjectileModifier> modifiers, Node2D struckEnemy)
    {
        foreach (var c in modifiers.OfType<ChainLightningModifier>())
            ChainLightningUtility.Apply(source, bladePosition, damage, c, new[] { struckEnemy });
    }
}

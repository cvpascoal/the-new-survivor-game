using System.Collections.Generic;

namespace TheNewSurvivalGame;

/// <summary>
/// Creates projectile modifiers by ID. Used for modifier talismans and weapon definitions.
/// </summary>
public static class ModifierFactory
{
    public static IProjectileModifier Create(string id)
    {
        return id switch
        {
            "split" => new SplitOnHitModifier(45f, 2),
            "split_wide" => new SplitOnHitModifier(60f, 3),
            "chain" => new ChainLightningModifier(3, 120f, 0.7f),
            "chain_heavy" => new ChainLightningModifier(5, 140f, 0.65f),
            "force_invert" => new ForceInversionModifier(0.5f),
            "gravity_pull" => new GravityPullFieldModifier(70f, 0.4f, 150f),
            "delayed_explosion" => new DelayedExplosionModifier(0.3f, 60f, 0.5f, 100f),
            _ => null
        };
    }
}

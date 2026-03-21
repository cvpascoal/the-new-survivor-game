using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Modifier that alters projectile behavior. Multiple modifiers stack.
/// Called at key events: spawn, hit, bounce, lifetime end.
/// </summary>
public interface IProjectileModifier
{
    /// <summary>
    /// Called when projectile hits an enemy. Return true to consume the hit (projectile continues, no destroy).
    /// </summary>
    bool OnHit(Projectile projectile, ProjectileHitContext context);
}

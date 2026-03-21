using Godot;
using System.Collections.Generic;

namespace TheNewSurvivalGame;

/// <summary>
/// Routes projectile-oriented modifiers to different weapon shapes.
/// Projectile-only modifiers (bounce, split) are ignored for non-projectile shapes.
/// </summary>
public static class WeaponModifierShapeEffects
{
    /// <summary>Area zone: Gravity Well stacks pull per tick; Delayed Burst pulses AoE on interval.</summary>
    public static void ProcessAreaTick(
        Node2D source,
        Vector2 center,
        float dt,
        float baseDamage,
        IEnumerable<IProjectileModifier> modifiers,
        out float gravityPullBonusThisFrame,
        ref float delayedAccumulator)
    {
        gravityPullBonusThisFrame = 0f;
        if (modifiers == null) return;
        foreach (var m in modifiers)
        {
            if (m is GravityPullFieldModifier g)
                gravityPullBonusThisFrame += g.PullForceMagnitude * 0.25f * dt;

            if (m is DelayedExplosionModifier d)
            {
                delayedAccumulator += dt;
                if (delayedAccumulator >= d.DelaySeconds)
                {
                    delayedAccumulator = 0f;
                    float dmg = baseDamage * d.DamageMultiplier;
                    Explosion.Detonate(source, d.Radius, dmg, source, d.ForceMagnitude, ForceType.Push);
                    SynergyHelper.Trigger(source, "CHAIN REACTION!", 1.05f);
                }
            }
        }
    }

    /// <summary>Beam pulse: Delayed Burst → delayed explosions along the beam segment.</summary>
    public static void ProcessBeamFire(
        Node2D source,
        Vector2 start,
        Vector2 end,
        float baseDamage,
        IEnumerable<IProjectileModifier> modifiers)
    {
        if (modifiers == null) return;
        bool triggeredBeamChain = false;
        foreach (var m in modifiers)
        {
            if (m is DelayedExplosionModifier d)
            {
                var tree = source.GetTree();
                var scene = tree.CurrentScene;
                float dmg = baseDamage * d.DamageMultiplier;
                if (!triggeredBeamChain)
                {
                    triggeredBeamChain = true;
                    SynergyHelper.Trigger(source, "CHAIN REACTION!", 1f);
                }
                for (int i = 1; i <= 3; i++)
                {
                    float t = i / 4f;
                    var pos = start.Lerp(end, t);
                    ScheduleExplosionAt(tree, scene, pos, d.DelaySeconds * i * 0.15f, d.Radius, dmg, d.ForceMagnitude);
                }
            }

            if (m is GravityPullFieldModifier g)
            {
                var tree = source.GetTree();
                var scene = tree.CurrentScene;
                var mid = start.Lerp(end, 0.5f);
                var marker = new Node2D();
                marker.GlobalPosition = mid;
                scene.AddChild(marker);
                float splash = baseDamage * g.DamageMultiplier;
                Explosion.Detonate(marker, g.Radius * 0.7f, splash, source, g.PullForceMagnitude * 0.5f, ForceType.Pull);
                marker.QueueFree();
            }
        }
    }

    private static void ScheduleExplosionAt(
        SceneTree tree,
        Node scene,
        Vector2 globalPos,
        float delay,
        float radius,
        float damage,
        float force)
    {
        var marker = new Node2D();
        marker.GlobalPosition = globalPos;
        scene.AddChild(marker);
        var timer = tree.CreateTimer(delay);
        timer.Timeout += () =>
        {
            if (!GodotObject.IsInstanceValid(marker)) return;
            Explosion.Detonate(marker, radius, damage, marker, force, ForceType.Push);
            marker.QueueFree();
        };
    }

    /// <summary>Shockwave: Gravity Well adds inward pull during expansion; Delayed Burst spawns a second delayed ring.</summary>
    public static void ProcessShockwaveRing(
        Node2D source,
        Vector2 center,
        float currentRadius,
        float maxRadius,
        float baseDamage,
        IEnumerable<IProjectileModifier> modifiers,
        bool isFinalRing)
    {
        if (modifiers == null || !isFinalRing) return;
        bool any = false;
        foreach (var m in modifiers)
        {
            if (m is GravityPullFieldModifier g)
            {
                any = true;
                float t = Mathf.Clamp(currentRadius / Mathf.Max(1f, maxRadius), 0f, 1f);
                Explosion.Detonate(source, g.Radius * (1f - t * 0.5f), baseDamage * g.DamageMultiplier * 0.3f, source,
                    g.PullForceMagnitude * 0.4f, ForceType.Pull);
            }

            if (m is DelayedExplosionModifier d)
            {
                any = true;
                var tree = source.GetTree();
                var scene = tree.CurrentScene;
                ScheduleExplosionAt(tree, scene, center, d.DelaySeconds, d.Radius, baseDamage * d.DamageMultiplier, d.ForceMagnitude);
            }
        }
        if (any)
            SynergyHelper.Trigger(source, "SYNERGY!", 1.08f);
    }
}

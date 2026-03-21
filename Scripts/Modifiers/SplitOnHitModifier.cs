using Godot;
using System.Collections.Generic;
using System.Linq;

namespace TheNewSurvivalGame;

/// <summary>
/// On enemy hit, spawns child projectiles at ±angle. Does not consume hit (projectile destroyed).
/// Child projectiles inherit parent modifiers except Split to avoid infinite recursion.
/// </summary>
public class SplitOnHitModifier : IProjectileModifier
{
    public float SplitAngleDegrees { get; }
    public int ChildCount { get; }

    public SplitOnHitModifier(float splitAngleDegrees = 45f, int childCount = 2)
    {
        SplitAngleDegrees = splitAngleDegrees;
        ChildCount = Mathf.Clamp(childCount, 2, 4);
    }

    public bool OnHit(Projectile projectile, ProjectileHitContext context)
    {
        if (context.Kind != ProjectileHitKind.Enemy) return false;

        var pos = context.Position;
        var baseDir = context.Direction;
        var baseAngle = baseDir.Angle();

        var childMods = projectile.Modifiers
            .Where(m => m is not SplitOnHitModifier)
            .ToList();

        int total = ChildCount;
        float step = (SplitAngleDegrees * 2f * Mathf.Pi / 180f) / Mathf.Max(1, total - 1);
        float startOffset = -SplitAngleDegrees * Mathf.Pi / 180f;

        for (int i = 0; i < total; i++)
        {
            float angle = baseAngle + startOffset + step * i;
            var dir = Vector2.Right.Rotated(angle);
            projectile.SpawnChild(pos + dir * 4f, angle, childMods);
        }

        return false;
    }
}

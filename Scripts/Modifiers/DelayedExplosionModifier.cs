using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// On hit, schedules an explosion after a delay at the impact point. Does not consume hit.
/// </summary>
public class DelayedExplosionModifier : IProjectileModifier
{
    public float DelaySeconds { get; }
    public float Radius { get; }
    public float DamageMultiplier { get; }
    public float ForceMagnitude { get; }

    public DelayedExplosionModifier(float delaySeconds = 0.3f, float radius = 60f, float damageMultiplier = 0.5f, float forceMagnitude = 100f)
    {
        DelaySeconds = delaySeconds;
        Radius = radius;
        DamageMultiplier = damageMultiplier;
        ForceMagnitude = forceMagnitude;
    }

    public bool OnHit(Projectile projectile, ProjectileHitContext context)
    {
        var pos = context.Position;
        float damage = projectile.Damage * DamageMultiplier;
        var tree = projectile.GetTree();
        var scene = tree.CurrentScene;

        var marker = new Node2D();
        marker.GlobalPosition = pos;
        scene.AddChild(marker);

        var timer = tree.CreateTimer(DelaySeconds);
        timer.Timeout += () =>
        {
            if (!GodotObject.IsInstanceValid(marker)) return;
            Explosion.Detonate(marker, Radius, damage, marker, ForceMagnitude, ForceType.Push);
            var gameFeel = tree.Root.GetNodeOrNull<GameFeel>("/root/GameFeel");
            gameFeel?.Shake(4f);
            marker.QueueFree();
        };

        return false;
    }
}

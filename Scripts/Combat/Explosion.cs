using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Radial damage at a point. Used by modifiers and future weapons.
/// </summary>
public static class Explosion
{
    public static void Detonate(Node2D origin, float radius, float damage, Node2D source)
    {
        var space = origin.GetWorld2D().DirectSpaceState;
        var shape = new CircleShape2D { Radius = radius };
        var query = new PhysicsShapeQueryParameters2D
        {
            Shape = shape,
            Transform = new Transform2D(0, origin.GlobalPosition),
            CollisionMask = 2
        };

        var results = space.IntersectShape(query, 32);

        foreach (var result in results)
        {
            var collider = result["collider"].As<Node2D>();
            if (collider?.IsInGroup("enemy") != true || collider is not IDamageable damageable) continue;

            damageable.TakeDamage(damage, origin.GlobalPosition, source);
        }
    }
}

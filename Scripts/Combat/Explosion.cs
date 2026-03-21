using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Radial damage and/or force at a point. Used by modifiers and weapons.
/// </summary>
public static class Explosion
{
    public static void Detonate(Node2D origin, float radius, float damage, Node2D source,
        float forceMagnitude = 0f, ForceType forceType = ForceType.Push)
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
        var center = origin.GlobalPosition;

        foreach (var result in results)
        {
            var collider = result["collider"].As<Node2D>();
            if (collider?.IsInGroup("enemy") != true) continue;

            if (collider is IDamageable damageable)
                damageable.TakeDamage(damage, center, source);

            if (forceMagnitude > 0f && collider is IForceReceiver receiver)
            {
                var toEnemy = collider.GlobalPosition - center;
                var dir = toEnemy.LengthSquared() > 0.01f ? toEnemy.Normalized() : Vector2.Right;
                var impulse = forceType == ForceType.Pull
                    ? ForceImpulse.Pull(-dir, forceMagnitude, center)  // Pull: toward center
                    : ForceImpulse.Push(dir, forceMagnitude, center);  // Push: away from center
                receiver.ApplyForce(impulse);
            }
        }

        ExplosionVisual.Spawn(origin, radius);
    }
}

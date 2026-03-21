using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Projectile that moves forward and applies knockback to enemies on collision.
/// Attach to an Area2D node. Add to "projectile" group; enemies in "enemy" group get hit.
/// </summary>
public partial class Projectile : Area2D
{
    [Export] public float Speed { get; set; } = 400f;
    [Export] public float KnockbackForce { get; set; } = 300f;
    [Export] public float Lifetime { get; set; } = 3f;

    /// <summary>
    /// Damage dealt on hit. Set by spawner (e.g. WeaponInstance) or uses default.
    /// </summary>
    public float Damage { get; set; } = 10f;

    private float _lifetimeRemaining;

    public override void _Ready()
    {
        _lifetimeRemaining = Lifetime;
        CollisionLayer = 4; // projectile layer
        CollisionMask = 2;  // only detect enemies

        BodyEntered += OnBodyEntered;
    }

    public override void _Draw()
    {
        // Simple triangle pointing right (projectile direction)
        Vector2[] points = { new(8, 0), new(-6, -4), new(-6, 4) };
        DrawColoredPolygon(points, Colors.White);
    }

    public override void _ExitTree()
    {
        BodyEntered -= OnBodyEntered;
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        Position += Vector2.Right.Rotated(Rotation) * Speed * dt;

        _lifetimeRemaining -= dt;
        if (_lifetimeRemaining <= 0f)
        {
            QueueFree();
        }
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body.IsInGroup("enemy"))
        {
            Vector2 direction = Vector2.Right.Rotated(Rotation);

            if (body is IDamageable damageable)
            {
                damageable.TakeDamage(Damage, GlobalPosition);
            }

            if (body is IForceReceiver forceReceiver)
            {
                var impulse = ForceImpulse.Push(direction, KnockbackForce, GlobalPosition);
                forceReceiver.ApplyForce(impulse);
            }
        }

        QueueFree();
    }
}

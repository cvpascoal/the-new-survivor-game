using Godot;
using System.Collections.Generic;

namespace TheNewSurvivalGame;

/// <summary>
/// Projectile that moves forward, applies force on hit, and supports modifiers.
/// Modifiers can intercept hits (e.g. bounce instead of destroy).
/// </summary>
public partial class Projectile : Area2D
{
    [Export] public float Speed { get; set; } = 400f;
    [Export] public float KnockbackForce { get; set; } = 300f;
    [Export] public float Lifetime { get; set; } = 3f;

    public float Damage { get; set; } = 10f;

    private float _lifetimeRemaining;
    private readonly List<IProjectileModifier> _modifiers = new();

    public override void _Ready()
    {
        _lifetimeRemaining = Lifetime;
        CollisionLayer = 4;
        CollisionMask = 2;

        BodyEntered += OnBodyEntered;
    }

    public override void _Draw()
    {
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

    public void AddModifier(IProjectileModifier modifier)
    {
        if (modifier != null)
            _modifiers.Add(modifier);
    }

    private void OnBodyEntered(Node2D body)
    {
        if (!body.IsInGroup("enemy")) return;

        Vector2 direction = Vector2.Right.Rotated(Rotation);

        if (body is IDamageable damageable)
        {
            damageable.TakeDamage(Damage, GlobalPosition, this);
        }

        if (body is IForceReceiver forceReceiver)
        {
            var impulse = ForceImpulse.Push(direction, KnockbackForce, GlobalPosition);
            forceReceiver.ApplyForce(impulse);
        }

        bool wasKill = body is IDamageable dmg && !dmg.IsAlive;
        var context = new ProjectileHitContext(body, GlobalPosition, direction, Damage, wasKill);

        var combatEvents = GetTree().Root.GetNodeOrNull<CombatEvents>("/root/CombatEvents");
        combatEvents?.EmitHit(this, body, Damage);

        bool consumeHit = false;
        foreach (var modifier in _modifiers)
        {
            if (modifier.OnHit(this, context))
            {
                consumeHit = true;
                break;
            }
        }

        if (!consumeHit)
        {
            QueueFree();
        }
    }
}

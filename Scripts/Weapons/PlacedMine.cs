using Godot;
using System.Collections.Generic;

namespace TheNewSurvivalGame;

/// <summary>
/// Placed charge: arms, then detonates on enemy proximity with radial force.
/// Bounce modifier: one random hop when placed (shape-level echo, not projectile bounce).
/// </summary>
public partial class PlacedMine : Node2D
{
    public float ArmTime { get; set; } = 0.35f;
    public float BlastRadius { get; set; } = 70f;
    public float Damage { get; set; } = 16f;
    public float KnockbackForce { get; set; } = 380f;
    public ForceType ForceType { get; set; } = ForceType.Push;
    public Color MineColor { get; set; } = new Color(0.9f, 0.85f, 0.2f, 0.85f);
    public float MaxLifetime { get; set; } = 9f;

    private Node2D _source;
    private List<IProjectileModifier> _modifiers;
    private float _armRemaining;
    private bool _armed;
    private float _age;
    private bool _detonated;

    public void Initialize(Node2D source, Vector2 globalPos, List<IProjectileModifier> modifiers)
    {
        _source = source;
        GlobalPosition = globalPos;
        _modifiers = modifiers ?? new List<IProjectileModifier>();

        foreach (var m in _modifiers)
        {
            if (m is BounceModifier)
            {
                GlobalPosition += Vector2.Right.Rotated((float)GD.RandRange(0, Mathf.Tau)) * 40f;
                break;
            }
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        _age += dt;
        if (_age >= MaxLifetime)
        {
            Detonate();
            return;
        }

        if (!_armed)
        {
            _armRemaining -= dt;
            if (_armRemaining <= 0f)
                _armed = true;
            QueueRedraw();
            return;
        }

        var space = GetWorld2D().DirectSpaceState;
        var circle = new CircleShape2D { Radius = BlastRadius * 0.15f };
        var query = new PhysicsShapeQueryParameters2D
        {
            Shape = circle,
            Transform = new Transform2D(0, GlobalPosition),
            CollisionMask = 2
        };

        foreach (var result in space.IntersectShape(query, 16))
        {
            var body = result["collider"].As<Node2D>();
            if (body?.IsInGroup("enemy") == true)
            {
                Detonate();
                return;
            }
        }

        QueueRedraw();
    }

    private void Detonate()
    {
        if (_detonated) return;
        _detonated = true;

        var space = GetWorld2D().DirectSpaceState;
        var circle = new CircleShape2D { Radius = BlastRadius };
        var query = new PhysicsShapeQueryParameters2D
        {
            Shape = circle,
            Transform = new Transform2D(0, GlobalPosition),
            CollisionMask = 2
        };

        foreach (var result in space.IntersectShape(query, 32))
        {
            var body = result["collider"].As<Node2D>();
            if (body?.IsInGroup("enemy") != true) continue;

            WeaponDamageHelper.ApplyDamageAndForce(_source, body, GlobalPosition, Vector2.Right, Damage, KnockbackForce,
                ForceType, ForceApplicationMode.Radial, GlobalPosition);
        }

        if (_modifiers != null)
        {
            foreach (var m in _modifiers)
            {
                if (m is GravityPullFieldModifier g)
                    Explosion.Detonate(this, g.Radius * 0.9f, Damage * g.DamageMultiplier, _source, g.PullForceMagnitude, ForceType.Pull);
            }

            ModifierShapeRouter.ChainAfterMineBlast(_source, GlobalPosition, Damage, _modifiers);
        }

        QueueFree();
    }

    public override void _Draw()
    {
        float r = _armed ? BlastRadius * 0.28f : BlastRadius * 0.18f;
        DrawCircle(Vector2.Zero, r, MineColor);
        DrawArc(Vector2.Zero, BlastRadius, 0, Mathf.Tau, 32, new Color(MineColor.R, MineColor.G, MineColor.B, 0.22f), 2f, true);
    }
}

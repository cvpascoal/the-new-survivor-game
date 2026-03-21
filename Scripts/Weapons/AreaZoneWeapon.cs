using Godot;
using System.Collections.Generic;

namespace TheNewSurvivalGame;

/// <summary>
/// Persistent circular zone on the player: periodic damage + pull/push force.
/// </summary>
public partial class AreaZoneWeapon : Area2D
{
    public float Radius { get; set; } = 90f;
    public float DamagePerTick { get; set; } = 6f;
    public float TickInterval { get; set; } = 0.35f;
    public float KnockbackForce { get; set; } = 120f;
    public ForceType ForceType { get; set; } = ForceType.Pull;
    public Color ZoneColor { get; set; } = new Color(0.3f, 0.6f, 1f, 0.35f);

    private readonly List<Node2D> _insideThisTick = new();

    private Node2D _player;
    private Node2D _damageSource;
    private List<IProjectileModifier> _modifiers;
    private float _tickCooldown;
    private float _delayedAcc;

    public void Initialize(Node2D player, Node2D damageSource, List<IProjectileModifier> modifiers)
    {
        _player = player;
        _damageSource = damageSource;
        _modifiers = modifiers ?? new List<IProjectileModifier>();
    }

    public override void _Ready()
    {
        CollisionLayer = 0;
        CollisionMask = 0;
        Monitoring = false;
        Monitorable = false;

        var shape = new CollisionShape2D();
        var circle = new CircleShape2D { Radius = Radius };
        shape.Shape = circle;
        AddChild(shape);
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        if (_player == null || !GodotObject.IsInstanceValid(_player))
        {
            QueueFree();
            return;
        }

        GlobalPosition = _player.GlobalPosition;

        WeaponModifierShapeEffects.ProcessAreaTick(
            _damageSource,
            GlobalPosition,
            dt,
            DamagePerTick,
            _modifiers,
            out float gravityPullBonus,
            ref _delayedAcc);

        _tickCooldown -= dt;
        if (_tickCooldown > 0f) return;
        _tickCooldown = TickInterval;

        var space = GetWorld2D().DirectSpaceState;
        var circle = new CircleShape2D { Radius = Radius };
        var query = new PhysicsShapeQueryParameters2D
        {
            Shape = circle,
            Transform = new Transform2D(0, GlobalPosition),
            CollisionMask = 2
        };

        var results = space.IntersectShape(query, 32);
        float pull = KnockbackForce + gravityPullBonus;
        _insideThisTick.Clear();

        foreach (var result in results)
        {
            var body = result["collider"].As<Node2D>();
            if (body?.IsInGroup("enemy") != true) continue;
            _insideThisTick.Add(body);

            WeaponDamageHelper.ApplyDamageAndForce(_damageSource, body, GlobalPosition, Vector2.Zero, DamagePerTick, pull, ForceType,
                ForceApplicationMode.Radial, GlobalPosition);
        }

        ModifierShapeRouter.ChainAfterAreaTick(_damageSource, GlobalPosition, DamagePerTick, _modifiers, _insideThisTick);

        QueueRedraw();
    }

    public override void _Draw()
    {
        DrawArc(Vector2.Zero, Radius, 0, Mathf.Tau, 48, ZoneColor, 3f, true);
    }
}

using Godot;
using System.Collections.Generic;

namespace TheNewSurvivalGame;

/// <summary>
/// Rotating blade hitboxes around the player. Tangential push. Chain from blade contact point.
/// Bounce modifier: inner echo ring. Split modifier: +extra blades (same router rules as other shapes).
/// </summary>
public partial class OrbitWeapon : Node2D
{
    public float Radius { get; set; } = 88f;
    public int BladeCount { get; set; } = 3;
    public float BladeHitRadius { get; set; } = 13f;
    public float AngularSpeed { get; set; } = 3.2f;
    public float DamagePerHit { get; set; } = 8f;
    public float KnockbackForce { get; set; } = 260f;
    public ForceType ForceType { get; set; } = ForceType.Push;
    public Color BladeColor { get; set; } = Colors.White;
    public float HitCooldownPerEnemy { get; set; } = 0.32f;
    public float EchoRingRadiusScale { get; set; } = 0.68f;
    public float EchoDamageScale { get; set; } = 0.5f;

    private Node2D _player;
    private Node2D _damageSource;
    private List<IProjectileModifier> _modifiers;
    private float _angle;
    private readonly Dictionary<Node2D, float> _enemyCooldown = new();
    private bool _echoRing;

    public void Initialize(Node2D player, Node2D damageSource, List<IProjectileModifier> modifiers, bool echoRing)
    {
        _player = player;
        _damageSource = damageSource;
        _modifiers = modifiers ?? new List<IProjectileModifier>();
        _echoRing = echoRing;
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
        _angle += AngularSpeed * dt;

        var keys = new List<Node2D>(_enemyCooldown.Keys);
        foreach (var e in keys)
        {
            if (!GodotObject.IsInstanceValid(e))
                _enemyCooldown.Remove(e);
            else
                _enemyCooldown[e] -= dt;
        }

        int n = Mathf.Max(1, BladeCount);
        for (int b = 0; b < n; b++)
        {
            float ba = _angle + b * Mathf.Tau / n;
            ProcessBladeRing(Radius, DamagePerHit, ba);
        }

        if (_echoRing)
        {
            for (int b = 0; b < n; b++)
            {
                float ba = _angle + b * Mathf.Tau / n + Mathf.Pi / n;
                ProcessBladeRing(Radius * EchoRingRadiusScale, DamagePerHit * EchoDamageScale, ba);
            }
        }

        QueueRedraw();
    }

    private void ProcessBladeRing(float ringRadius, float damage, float bladeAngle)
    {
        var center = GlobalPosition;
        var bladePos = center + Vector2.Right.Rotated(bladeAngle) * ringRadius;
        var radial = bladePos - center;
        var tangent = radial.LengthSquared() > 0.01f
            ? new Vector2(-radial.Y, radial.X).Normalized() * Mathf.Sign(AngularSpeed)
            : Vector2.Right;

        var space = GetWorld2D().DirectSpaceState;
        var circle = new CircleShape2D { Radius = BladeHitRadius };
        var query = new PhysicsShapeQueryParameters2D
        {
            Shape = circle,
            Transform = new Transform2D(0, bladePos),
            CollisionMask = 2
        };

        foreach (var result in space.IntersectShape(query, 12))
        {
            var body = result["collider"].As<Node2D>();
            if (body?.IsInGroup("enemy") != true) continue;

            if (_enemyCooldown.TryGetValue(body, out float cd) && cd > 0f) continue;

            WeaponDamageHelper.ApplyDamageAndForce(_damageSource, body, bladePos, tangent, damage, KnockbackForce, ForceType,
                ForceApplicationMode.Tangential);

            _enemyCooldown[body] = HitCooldownPerEnemy;

            ModifierShapeRouter.ChainAfterOrbitHit(_damageSource, bladePos, damage, _modifiers, body);
        }
    }

    public override void _Draw()
    {
        int n = Mathf.Max(1, BladeCount);
        for (int b = 0; b < n; b++)
        {
            float ba = _angle + b * Mathf.Tau / n;
            var p = Vector2.Right.Rotated(ba) * Radius;
            DrawCircle(p, BladeHitRadius * 0.6f, new Color(BladeColor.R, BladeColor.G, BladeColor.B, 0.75f));
        }

        if (_echoRing)
        {
            for (int b = 0; b < n; b++)
            {
                float ba = _angle + b * Mathf.Tau / n + Mathf.Pi / n;
                var p = Vector2.Right.Rotated(ba) * (Radius * EchoRingRadiusScale);
                DrawCircle(p, BladeHitRadius * 0.45f, new Color(BladeColor.R, BladeColor.G, BladeColor.B, 0.35f));
            }
        }

        DrawArc(Vector2.Zero, Radius, 0, Mathf.Tau, 48, new Color(BladeColor.R, BladeColor.G, BladeColor.B, 0.2f), 2f, true);
    }
}

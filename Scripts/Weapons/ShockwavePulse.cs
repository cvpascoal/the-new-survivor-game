using Godot;
using System.Collections.Generic;

namespace TheNewSurvivalGame;

/// <summary>
/// Expanding radial ring from the player: damage + push once per enemy per wave.
/// </summary>
public partial class ShockwavePulse : Node2D
{
    public float MaxRadius { get; set; } = 220f;
    public float ExpandDuration { get; set; } = 0.45f;
    public float Damage { get; set; } = 14f;
    public float KnockbackForce { get; set; } = 400f;
    public ForceType ForceType { get; set; } = ForceType.Push;
    public Color WaveColor { get; set; } = new Color(1f, 0.5f, 0.2f, 0.6f);

    private bool _chainOnce;

    private Node2D _player;
    private Node2D _damageSource;
    private List<IProjectileModifier> _modifiers;
    private float _elapsed;
    private readonly HashSet<Node2D> _hitEnemies = new();
    private float _lastRingRadius;
    private bool _finalModifiersApplied;

    public void Initialize(Node2D player, Node2D damageSource, List<IProjectileModifier> modifiers)
    {
        _player = player;
        _damageSource = damageSource;
        _modifiers = modifiers ?? new List<IProjectileModifier>();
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
        _elapsed += dt;
        float t = Mathf.Clamp(_elapsed / ExpandDuration, 0f, 1f);
        float radius = MaxRadius * EaseOutQuad(t);
        float ringThickness = 28f;
        float inner = Mathf.Max(0f, radius - ringThickness);
        float outer = radius;

        var space = GetWorld2D().DirectSpaceState;
        var circle = new CircleShape2D { Radius = outer };
        var query = new PhysicsShapeQueryParameters2D
        {
            Shape = circle,
            Transform = new Transform2D(0, GlobalPosition),
            CollisionMask = 2
        };

        var results = space.IntersectShape(query, 64);
        var dir = Vector2.Right;

        foreach (var result in results)
        {
            var body = result["collider"].As<Node2D>();
            if (body?.IsInGroup("enemy") != true || _hitEnemies.Contains(body)) continue;

            float dist = body.GlobalPosition.DistanceTo(GlobalPosition);
            if (dist < inner || dist > outer) continue;

            _hitEnemies.Add(body);
            dir = (body.GlobalPosition - GlobalPosition).Normalized();
            if (dir.LengthSquared() < 0.01f) dir = Vector2.Right;

            WeaponDamageHelper.ApplyDamageAndForce(_damageSource, body, GlobalPosition, dir, Damage, KnockbackForce, ForceType,
                ForceApplicationMode.Radial, GlobalPosition);

            if (!_chainOnce)
            {
                _chainOnce = true;
                ModifierShapeRouter.ChainAfterShockwaveHit(_damageSource, body.GlobalPosition, Damage, _modifiers, body);
            }
        }

        if (t >= 1f && !_finalModifiersApplied)
        {
            _finalModifiersApplied = true;
            WeaponModifierShapeEffects.ProcessShockwaveRing(
                _damageSource,
                GlobalPosition,
                radius,
                MaxRadius,
                Damage,
                _modifiers,
                true);
        }

        _lastRingRadius = radius;
        QueueRedraw();

        if (t >= 1f)
            QueueFree();
    }

    private static float EaseOutQuad(float x) => 1f - (1f - x) * (1f - x);

    public override void _Draw()
    {
        float t = Mathf.Clamp(_elapsed / ExpandDuration, 0f, 1f);
        float r = MaxRadius * EaseOutQuad(t);
        DrawArc(Vector2.Zero, r, 0, Mathf.Tau, 64, WaveColor, 4f, true);
    }
}

using Godot;
using System.Collections.Generic;

namespace TheNewSurvivalGame;

/// <summary>
/// Instant beam sweep: line/capsule overlap for one pulse of damage + force.
/// </summary>
public partial class BeamPulse : Node2D
{
    public float Length { get; set; } = 400f;
    public float Width { get; set; } = 28f;
    public float Damage { get; set; } = 10f;
    public float KnockbackForce { get; set; } = 300f;
    public ForceType ForceType { get; set; } = ForceType.Push;
    public Color BeamColor { get; set; } = Colors.Cyan;

    private Node2D _owner;
    private List<IProjectileModifier> _modifiers;
    private HashSet<Node2D> _hits;

    public void Initialize(Node2D owner, Vector2 globalStart, Vector2 aimDir, List<IProjectileModifier> modifiers)
    {
        _owner = owner;
        GlobalPosition = globalStart;
        GlobalRotation = aimDir.Angle();
        _modifiers = modifiers;
    }

    public override void _Ready()
    {
        ApplyBeamDamage();
        var end = GlobalPosition + Vector2.Right.Rotated(GlobalRotation) * Length;
        var mid = (GlobalPosition + end) * 0.5f;
        ModifierShapeRouter.ChainAfterBeam(_owner, mid, Damage, _modifiers, _hits);
        WeaponModifierShapeEffects.ProcessBeamFire(
            _owner,
            GlobalPosition,
            end,
            Damage,
            _modifiers);
        QueueRedraw();
        GetTree().CreateTimer(0.08f).Timeout += QueueFree;
    }

    public override void _Draw()
    {
        var half = Width * 0.5f;
        Vector2[] pts =
        {
            new(0, -half),
            new(Length, -half),
            new(Length, half),
            new(0, half)
        };
        DrawColoredPolygon(pts, new Color(BeamColor.R, BeamColor.G, BeamColor.B, 0.45f));
    }

    private void ApplyBeamDamage()
    {
        var dir = Vector2.Right.Rotated(GlobalRotation);
        var start = GlobalPosition;
        var end = start + dir * Length;
        var center = (start + end) * 0.5f;

        var space = GetWorld2D().DirectSpaceState;
        var rect = new RectangleShape2D { Size = new Vector2(Length, Width) };
        var xf = new Transform2D(GlobalRotation, center);

        var query = new PhysicsShapeQueryParameters2D
        {
            Shape = rect,
            Transform = xf,
            CollisionMask = 2
        };

        var results = space.IntersectShape(query, 64);
        _hits = new HashSet<Node2D>();

        foreach (var result in results)
        {
            var body = result["collider"].As<Node2D>();
            if (body?.IsInGroup("enemy") != true || _hits.Contains(body)) continue;
            _hits.Add(body);

            WeaponDamageHelper.ApplyDamageAndForce(_owner, body, body.GlobalPosition, dir, Damage, KnockbackForce, ForceType,
                ForceApplicationMode.Directional);
        }
    }
}

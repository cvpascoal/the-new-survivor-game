using Godot;
using System.Collections.Generic;

namespace TheNewSurvivalGame;

/// <summary>
/// Projectile that moves forward, applies force on hit, supports modifiers, bounces off walls.
/// </summary>
public partial class Projectile : Area2D
{
    [Export] public float Speed { get; set; } = 400f;
    [Export] public float KnockbackForce { get; set; } = 300f;
    [Export] public float Lifetime { get; set; } = 3f;

    public float Damage { get; set; } = 10f;

    /// <summary>Push repels; Pull attracts toward impact point.</summary>
    public ForceType ForceType { get; set; } = ForceType.Push;

    /// <summary>Directional = along travel; Radial = from projectile position as center.</summary>
    public ForceApplicationMode ForceApplicationMode { get; set; } = ForceApplicationMode.Directional;

    /// <summary>Visual color override for weapon identity.</summary>
    public Color ProjectileColor { get; set; } = Colors.White;

    /// <summary>Visual scale override (e.g. heavy cannon = larger).</summary>
    public float ProjectileScale { get; set; } = 1f;

    /// <summary>Scene used to spawn child projectiles (e.g. SplitModifier). Set by spawner.</summary>
    public PackedScene SourceScene { get; set; }

    /// <summary>
    /// Successful bounces (enemy or wall). Used by synergy modifiers.
    /// </summary>
    public int BounceCount { get; set; }

    private float _lifetimeRemaining;
    private readonly List<IProjectileModifier> _modifiers = new();

    public IReadOnlyList<IProjectileModifier> Modifiers => _modifiers;

    public override void _Ready()
    {
        _lifetimeRemaining = Lifetime;
        CollisionLayer = 4;
        CollisionMask = 2 | 16;

        BodyEntered += OnBodyEntered;
    }

    public override void _Draw()
    {
        float s = Mathf.Max(0.1f, ProjectileScale);
        Vector2[] points =
        {
            new(8 * s, 0),
            new(-6 * s, -4 * s),
            new(-6 * s, 4 * s)
        };
        Vector2 back = -Vector2.Right * (4.5f * s);
        for (int i = 2; i >= 0; i--)
        {
            float layer = i + 1;
            Color c = ProjectileColor;
            c.A *= 0.06f + layer * 0.07f;
            var o = back * layer * 0.55f;
            DrawColoredPolygon(new[] { points[0] + o, points[1] + o, points[2] + o }, c);
        }
        DrawColoredPolygon(points, ProjectileColor);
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

    /// <summary>
    /// Spawn a child projectile (e.g. from SplitModifier). Copies this projectile's stats.
    /// Modifiers list can be null (no modifiers) or a subset to avoid recursion.
    /// </summary>
    public Projectile SpawnChild(Vector2 position, float rotation, List<IProjectileModifier> modifiers = null)
    {
        var scene = SourceScene ?? GD.Load<PackedScene>("res://Scenes/Projectile.tscn") as PackedScene;
        if (scene == null) return null;

        var child = scene.Instantiate<Projectile>();
        if (child == null) return null;

        child.GlobalPosition = position;
        child.GlobalRotation = rotation;
        child.Damage = Damage;
        child.KnockbackForce = KnockbackForce;
        child.ForceType = ForceType;
        child.ForceApplicationMode = ForceApplicationMode;
        child.ProjectileColor = ProjectileColor;
        child.ProjectileScale = ProjectileScale;
        child.SourceScene = scene;

        if (modifiers != null)
        {
            foreach (var m in modifiers)
                child.AddModifier(m);
        }

        GetTree().CurrentScene.AddChild(child);
        return child;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body.IsInGroup("wall"))
        {
            HandleWallHit(body);
            return;
        }

        if (!body.IsInGroup("enemy")) return;

        Vector2 direction = Vector2.Right.Rotated(Rotation);

        WeaponDamageHelper.ApplyDamageAndForce(this, body, GlobalPosition, direction, Damage, KnockbackForce, ForceType,
            ForceApplicationMode, ForceApplicationMode == ForceApplicationMode.Radial ? GlobalPosition : null);

        bool wasKill = body is IDamageable dmg && !dmg.IsAlive;
        var context = ProjectileHitContext.ForEnemy(body, GlobalPosition, direction, Damage, wasKill);

        ProcessModifiers(context);
    }

    private void HandleWallHit(Node2D wall)
    {
        Vector2 direction = Vector2.Right.Rotated(Rotation);
        HitImpactVisual.Spawn(this, GlobalPosition, direction, 2.5f);
        Vector2 normalIntoArena = Vector2.Right;
        if (wall is WallSegment ws)
        {
            normalIntoArena = ws.NormalIntoArena;
        }
        else if (wall.HasMeta("normal_into_arena"))
        {
            normalIntoArena = (Vector2)wall.GetMeta("normal_into_arena");
        }

        var context = ProjectileHitContext.ForWall(wall, GlobalPosition, direction, normalIntoArena);
        ProcessModifiers(context);
    }

    private void ProcessModifiers(ProjectileHitContext context)
    {
        bool consumeHit = false;
        foreach (var modifier in _modifiers)
        {
            if (modifier.OnHit(this, context))
                consumeHit = true;
        }

        if (!consumeHit)
        {
            QueueFree();
        }
    }
}

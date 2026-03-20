using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Handles player movement (WASD/arrows) and auto-attack projectile spawning.
/// Attach to a CharacterBody2D node.
/// </summary>
public partial class PlayerController : CharacterBody2D
{
    [Export] public float MoveSpeed { get; set; } = 200f;
    [Export] public float AttackInterval { get; set; } = 0.5f;
    [Export] public PackedScene ProjectileScene { get; set; }

    private float _attackCooldown;
    private Vector2 _lastAimDirection = Vector2.Right;

    public override void _Ready()
    {
        _attackCooldown = 0f;

        if (ProjectileScene == null)
        {
            GD.PushError("PlayerController: ProjectileScene is not assigned. Auto-attack will not work.");
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        HandleMovement();
        HandleAutoAttack((float)delta);
        MoveAndSlide();
    }

    public override void _Draw()
    {
        DrawCircle(Vector2.Zero, 14f, Colors.DodgerBlue);
    }

    private void HandleMovement()
    {
        Vector2 input = Input.GetVector("move_left", "move_right", "move_up", "move_down");
        if (input.LengthSquared() > 0.01f)
            _lastAimDirection = input.Normalized();
        Velocity = input.Normalized() * MoveSpeed;
    }

    private void HandleAutoAttack(float delta)
    {
        if (ProjectileScene == null) return;

        _attackCooldown -= delta;
        if (_attackCooldown <= 0f)
        {
            SpawnProjectile();
            _attackCooldown = AttackInterval;
        }
    }

    private void SpawnProjectile()
    {
        Node2D projectile = ProjectileScene.Instantiate<Node2D>();
        if (projectile == null) return;

        projectile.GlobalPosition = GlobalPosition;
        projectile.GlobalRotation = GetAimDirection().Angle();

        GetTree().CurrentScene.AddChild(projectile);
    }

    /// <summary>
    /// Returns the aim direction. Override for mouse aim; default is last movement or right.
    /// </summary>
    protected virtual Vector2 GetAimDirection()
    {
        return _lastAimDirection;
    }
}

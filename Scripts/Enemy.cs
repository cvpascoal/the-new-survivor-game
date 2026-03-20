using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Basic enemy that moves toward the player and receives knockback from projectiles.
/// Attach to a CharacterBody2D node. Add to "enemy" group.
/// </summary>
public partial class Enemy : CharacterBody2D, IKnockbackable
{
    [Export] public float MoveSpeed { get; set; } = 80f;
    [Export] public float KnockbackDecay { get; set; } = 12f;

    private Vector2 _knockbackVelocity;
    private Node2D _player;

    public override void _Ready()
    {
        AddToGroup("enemy");
        _player = GetTree().GetFirstNodeInGroup("player") as Node2D;
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;

        Vector2 moveDir = Vector2.Zero;
        if (_player != null && IsInstanceValid(_player))
        {
            moveDir = (_player.GlobalPosition - GlobalPosition).Normalized();
        }

        _knockbackVelocity = _knockbackVelocity.MoveToward(Vector2.Zero, KnockbackDecay * dt);
        Velocity = moveDir * MoveSpeed + _knockbackVelocity;

        MoveAndSlide();
    }

    public void ApplyKnockback(Vector2 direction, float force)
    {
        _knockbackVelocity += direction * force;
    }

    public override void _Draw()
    {
        DrawCircle(Vector2.Zero, 12f, Colors.OrangeRed);
    }
}

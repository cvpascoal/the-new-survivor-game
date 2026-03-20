using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Basic enemy that moves toward the player, takes damage, and drops XP on death.
/// Add to "enemy" group.
/// </summary>
public partial class Enemy : CharacterBody2D, IKnockbackable, IDamageable
{
    [Export] public float MoveSpeed { get; set; } = 80f;
    [Export] public float KnockbackDecay { get; set; } = 12f;
    [Export] public float MaxHealth { get; set; } = 20f;
    [Export] public float XPValue { get; set; } = 1f;
    [Export] public PackedScene XPOrbScene { get; set; }

    private float _health;
    private Vector2 _knockbackVelocity;
    private Node2D _player;

    public bool IsAlive => _health > 0f;

    public override void _Ready()
    {
        AddToGroup("enemy");
        _health = MaxHealth;
        _player = GetTree().GetFirstNodeInGroup("player") as Node2D;

        if (XPOrbScene == null)
        {
            XPOrbScene = GD.Load<PackedScene>("res://Scenes/XPOrb.tscn");
        }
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

    public void TakeDamage(float amount, Vector2 sourcePosition)
    {
        _health -= amount;
        if (_health <= 0f)
        {
            Die();
        }
    }

    private void Die()
    {
        SpawnXP();
        QueueFree();
    }

    private void SpawnXP()
    {
        if (XPOrbScene == null) return;

        var orb = XPOrbScene.Instantiate<XPOrb>();
        if (orb == null) return;

        orb.GlobalPosition = GlobalPosition;
        orb.Value = XPValue;
        GetTree().CurrentScene.AddChild(orb);
    }

    public override void _Draw()
    {
        DrawCircle(Vector2.Zero, 12f, Colors.OrangeRed);
    }
}

using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// XP orb that drops from enemies. Moves toward player when in magnet range.
/// </summary>
public partial class XPOrb : Area2D
{
    [Export] public float Value { get; set; } = 1f;
    [Export] public float BaseSpeed { get; set; } = 80f;
    [Export] public float MagnetRange { get; set; } = 80f;

    private Node2D _player;

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    public override void _ExitTree()
    {
        BodyEntered -= OnBodyEntered;
    }

    public override void _PhysicsProcess(double delta)
    {
        _player ??= GetTree().GetFirstNodeInGroup("player") as Node2D;
        if (_player == null || !IsInstanceValid(_player)) return;

        float dist = GlobalPosition.DistanceTo(_player.GlobalPosition);
        float magnetRange = MagnetRange + GetMagnetBonus();

        if (dist < magnetRange)
        {
            Vector2 dir = (_player.GlobalPosition - GlobalPosition).Normalized();
            float speed = BaseSpeed * (1f + (magnetRange - dist) / magnetRange);
            Position += dir * speed * (float)delta;
        }
    }

    private float GetMagnetBonus()
    {
        var player = GetTree().GetFirstNodeInGroup("player") as PlayerController;
        return player?.MagnetRangeBonus ?? 0f;
    }

    public override void _Draw()
    {
        DrawCircle(Vector2.Zero, 4f, Colors.Gold);
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body.IsInGroup("player") && body is PlayerController player)
        {
            XpCollectVisual.Spawn(this, GlobalPosition, Value);
            player.CollectXP(Value);
            QueueFree();
        }
    }
}

using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Static wall for arena bounds. NormalIntoArena points from the wall face toward the playfield (used for bounce reflection).
/// </summary>
public partial class WallSegment : StaticBody2D
{
    [Export] public Vector2 NormalIntoArena { get; set; } = Vector2.Right;

    public override void _Ready()
    {
        AddToGroup("wall");
    }
}

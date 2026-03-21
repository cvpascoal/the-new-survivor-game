using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Spawns wall segments (visible + collision) around a rectangle.
/// </summary>
public partial class ArenaBounds : Node2D
{
    [Export] public Vector2 HalfExtents { get; set; } = new(420, 320);
    [Export] public float WallThickness { get; set; } = 24f;
    [Export] public Color WallColor { get; set; } = new Color(0.2f, 0.22f, 0.28f, 0.92f);
    [Export] public Color WallBorderColor { get; set; } = new Color(0.35f, 0.38f, 0.45f, 1f);

    public override void _Ready()
    {
        Vector2 c = Vector2.Zero;
        float hx = HalfExtents.X;
        float hy = HalfExtents.Y;
        float t = WallThickness;

        CreateWall(c + new Vector2(-hx - t * 0.5f, 0), new Vector2(t, hy * 2f + t * 2f), Vector2.Right);
        CreateWall(c + new Vector2(hx + t * 0.5f, 0), new Vector2(t, hy * 2f + t * 2f), Vector2.Left);
        CreateWall(c + new Vector2(0, -hy - t * 0.5f), new Vector2(hx * 2f + t * 2f, t), Vector2.Down);
        CreateWall(c + new Vector2(0, hy + t * 0.5f), new Vector2(hx * 2f + t * 2f, t), Vector2.Up);
    }

    private void CreateWall(Vector2 center, Vector2 size, Vector2 normalIntoArena)
    {
        var wall = new WallSegment { NormalIntoArena = normalIntoArena };
        wall.Position = center;
        wall.CollisionLayer = 16;
        wall.CollisionMask = 0;

        float hw = size.X * 0.5f;
        float hh = size.Y * 0.5f;
        var fill = new Polygon2D
        {
            Color = WallColor,
            Polygon = new[]
            {
                new Vector2(-hw, -hh),
                new Vector2(hw, -hh),
                new Vector2(hw, hh),
                new Vector2(-hw, hh)
            }
        };
        wall.AddChild(fill);

        var outline = new Line2D
        {
            DefaultColor = WallBorderColor,
            Width = 2f,
            Closed = true,
            Points = new[]
            {
                new Vector2(-hw, -hh),
                new Vector2(hw, -hh),
                new Vector2(hw, hh),
                new Vector2(-hw, hh)
            }
        };
        wall.AddChild(outline);

        var shape = new CollisionShape2D();
        var rect = new RectangleShape2D { Size = size };
        shape.Shape = rect;
        wall.AddChild(shape);

        AddChild(wall);
    }
}

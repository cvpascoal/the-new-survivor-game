using Godot;
using System.Collections.Generic;

namespace TheNewSurvivalGame;

/// <summary>
/// Jagged arcs from origin to chained targets — makes chain lightning obvious.
/// </summary>
public partial class ChainLightningVisual : Node2D
{
    public float Duration { get; set; } = 0.45f;
    public Color BoltColor { get; set; } = new Color(0.45f, 0.85f, 1f, 1f);

    private readonly List<(Vector2 From, Vector2 To)> _segments = new();
    private float _elapsed;

    public static void Spawn(Node2D source, Vector2 originGlobal, IReadOnlyList<Vector2> targetGlobals)
    {
        var tree = source.GetTree();
        var scene = tree?.CurrentScene;
        if (scene == null || targetGlobals == null || targetGlobals.Count == 0) return;

        var fx = new ChainLightningVisual
        {
            GlobalPosition = originGlobal,
            ZIndex = 55
        };

        var rng = new RandomNumberGenerator();
        rng.Randomize();

        foreach (var tgt in targetGlobals)
        {
            Vector2 a = Vector2.Zero;
            Vector2 b = tgt - originGlobal;
            int zigzags = 2 + (int)(rng.Randf() * 2f);
            Vector2 prev = a;
            for (int i = 1; i <= zigzags; i++)
            {
                float f = i / (float)(zigzags + 1);
                Vector2 basePt = a.Lerp(b, f);
                Vector2 perp = (b - a).Orthogonal().Normalized();
                float wobble = (rng.Randf() - 0.5f) * Mathf.Min(48f, (b - a).Length() * 0.12f);
                Vector2 mid = basePt + perp * wobble;
                fx._segments.Add((prev, mid));
                prev = mid;
            }
            fx._segments.Add((prev, b));
        }

        scene.AddChild(fx);
    }

    public override void _Process(double delta)
    {
        _elapsed += (float)delta;
        if (_elapsed >= Duration)
            QueueFree();
        else
            QueueRedraw();
    }

    public override void _Draw()
    {
        float t = _elapsed / Duration;
        float alpha = (1f - t) * 0.95f;
        var glow = new Color(BoltColor.R, BoltColor.G, BoltColor.B, alpha * 0.35f);
        var core = new Color(1f, 1f, 1f, alpha * 0.9f);

        foreach (var (from, to) in _segments)
        {
            DrawLine(from, to, glow, 7f);
            DrawLine(from, to, new Color(BoltColor.R, BoltColor.G, BoltColor.B, alpha * 0.85f), 3f);
            DrawLine(from, to, core, 1.2f);
        }
    }
}

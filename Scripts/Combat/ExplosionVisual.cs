using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Expanding ring + core flash so AoE hits are readable.
/// </summary>
public partial class ExplosionVisual : Node2D
{
    public float MaxRadius { get; set; } = 80f;
    public float Duration { get; set; } = 0.38f;
    public Color BlastColor { get; set; } = new Color(1f, 0.55f, 0.15f, 1f);

    private float _elapsed;

    public static void Spawn(Node2D origin, float radius, Color? color = null)
    {
        var tree = origin.GetTree();
        var scene = tree?.CurrentScene;
        if (scene == null) return;

        var fx = new ExplosionVisual
        {
            MaxRadius = radius,
            BlastColor = color ?? new Color(1f, 0.55f, 0.15f, 1f),
            GlobalPosition = origin.GlobalPosition,
            ZIndex = 50
        };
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
        float t = Mathf.Clamp(_elapsed / Duration, 0f, 1f);
        float expand = 1f - Mathf.Pow(1f - t, 2.2f);
        float r = MaxRadius * expand;
        float alpha = (1f - t) * 0.95f;

        var fill = new Color(BlastColor.R, BlastColor.G, BlastColor.B, alpha * 0.45f);
        var ring = new Color(1f, 0.95f, 0.7f, alpha);
        var core = new Color(1f, 1f, 1f, alpha * 0.55f * (1f - t));

        DrawCircle(Vector2.Zero, r * 0.15f + 4f, core);
        DrawCircle(Vector2.Zero, r, fill);
        DrawArc(Vector2.Zero, r, 0, Mathf.Tau, 72, ring, 5f + expand * 3f, true);
        DrawArc(Vector2.Zero, r * 0.72f, 0, Mathf.Tau, 48, new Color(ring.R, ring.G, ring.B, alpha * 0.5f), 2f, true);
    }
}

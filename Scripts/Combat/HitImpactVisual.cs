using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Brief radial sparks at impact — makes every weapon hit readable.
/// </summary>
public partial class HitImpactVisual : Node2D
{
    private Vector2 _outDir = Vector2.Right;
    private float _intensity = 1f;
    private float _elapsed;
    private const float Duration = 0.14f;
    private readonly RandomNumberGenerator _rng = new();
    private Vector2[] _sparkDirs;
    private float[] _sparkLenMul;

    public static void Spawn(Node2D source, Vector2 globalPosition, Vector2 outwardHint, float damage)
    {
        var scene = source.GetTree()?.CurrentScene;
        if (scene == null) return;

        Vector2 dir = outwardHint;
        if (dir.LengthSquared() < 0.01f)
            dir = Vector2.Right;
        dir = dir.Normalized();

        float i = Mathf.Clamp(Mathf.Sqrt(damage) * 0.12f, 0.55f, 2.2f);

        var fx = new HitImpactVisual
        {
            GlobalPosition = globalPosition,
            ZIndex = 48,
            _outDir = dir,
            _intensity = i
        };
        scene.AddChild(fx);
    }

    public override void _Ready()
    {
        _rng.Randomize();
        float baseAngle = _outDir.Angle();
        _sparkDirs = new Vector2[7];
        _sparkLenMul = new float[7];
        for (int i = 0; i < 7; i++)
        {
            float a = baseAngle + (i - 3) * 0.35f + (float)(_rng.Randf() - 0.5) * 0.2f;
            _sparkDirs[i] = Vector2.Right.Rotated(a);
            _sparkLenMul[i] = 0.45f + (float)_rng.Randf() * 0.55f;
        }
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
        if (_sparkDirs == null) return;

        float t = _elapsed / Duration;
        float alpha = (1f - t) * 0.95f;
        float scale = _intensity * (8f + 14f * (1f - t));

        for (int i = 0; i < 7; i++)
        {
            float len = scale * _sparkLenMul[i];
            var p2 = _sparkDirs[i] * len;
            DrawLine(Vector2.Zero, p2, new Color(1f, 0.95f, 0.75f, alpha * 0.9f), 2.2f);
            DrawLine(Vector2.Zero, p2 * 0.6f, new Color(1f, 1f, 1f, alpha), 1f);
        }

        float ringR = scale * 0.55f * (1f - t * 0.5f);
        DrawArc(Vector2.Zero, ringR, 0, Mathf.Tau, 24, new Color(1f, 0.85f, 0.4f, alpha * 0.65f), 2f, true);
    }
}

using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Pop when an enemy dies — separate from XP orb so the moment reads clearly.
/// </summary>
public partial class DeathBurstVisual : Node2D
{
    private float _elapsed;
    private const float Duration = 0.4f;
    private readonly RandomNumberGenerator _rng = new();
    private Vector2[] _rayDirs;
    private float[] _rayLenMul;

    public static void Spawn(Node2D worldAnchor, Vector2 globalPosition)
    {
        var scene = worldAnchor.GetTree()?.CurrentScene;
        if (scene == null) return;

        var fx = new DeathBurstVisual
        {
            GlobalPosition = globalPosition,
            ZIndex = 42
        };
        scene.AddChild(fx);
    }

    public override void _Ready()
    {
        _rng.Randomize();
        float rot = (float)_rng.Randf() * 0.15f;
        _rayDirs = new Vector2[12];
        _rayLenMul = new float[12];
        for (int i = 0; i < 12; i++)
        {
            float a = i / 12f * Mathf.Tau + rot + (float)(_rng.Randf() - 0.5) * 0.2f;
            _rayDirs[i] = Vector2.Right.Rotated(a);
            _rayLenMul[i] = 0.4f + (float)_rng.Randf() * 0.6f;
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
        if (_rayDirs == null) return;

        float t = _elapsed / Duration;
        float alpha = (1f - t);
        float expand = 18f + 40f * EaseOut(t);

        for (int i = 0; i < 12; i++)
        {
            var end = _rayDirs[i] * (expand * _rayLenMul[i]);
            var c = i % 3 == 0
                ? new Color(1f, 0.45f, 0.2f, alpha * 0.85f)
                : new Color(1f, 0.75f, 0.35f, alpha * 0.65f);
            DrawLine(Vector2.Zero, end, c, 2.5f);
        }

        DrawCircle(Vector2.Zero, expand * 0.2f * (1f - t), new Color(1f, 1f, 1f, alpha * 0.35f));
        DrawArc(Vector2.Zero, expand * 0.65f, 0, Mathf.Tau, 36, new Color(1f, 0.35f, 0.15f, alpha * 0.5f), 3f, true);
    }

    private static float EaseOut(float t) => 1f - Mathf.Pow(1f - t, 2.5f);
}

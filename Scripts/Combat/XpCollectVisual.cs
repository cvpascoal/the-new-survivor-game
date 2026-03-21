using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Quick gold burst when XP is picked up.
/// </summary>
public partial class XpCollectVisual : Node2D
{
    private float _elapsed;
    private const float Duration = 0.22f;

    public static void Spawn(Node2D anchor, Vector2 globalPosition, float value = 1f)
    {
        var scene = anchor.GetTree()?.CurrentScene;
        if (scene == null) return;

        var fx = new XpCollectVisual
        {
            GlobalPosition = globalPosition,
            ZIndex = 46
        };
        fx.SetMeta("xpScale", Mathf.Clamp(value, 0.5f, 5f));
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
        float alpha = (1f - t);
        float vs = HasMeta("xpScale") ? (float)GetMeta("xpScale") : 1f;
        float r = (6f + 22f * (1f - t)) * Mathf.Lerp(0.85f, 1.15f, vs / 3f);
        var gold = new Color(1f, 0.88f, 0.25f, alpha * 0.9f);
        var core = new Color(1f, 1f, 0.65f, alpha);

        DrawCircle(Vector2.Zero, r * 0.35f, core);
        DrawArc(Vector2.Zero, r, 0, Mathf.Tau, 32, gold, 2.5f, true);
        for (int i = 0; i < 6; i++)
        {
            float a = i / 6f * Mathf.Tau;
            DrawLine(Vector2.Zero, Vector2.Right.Rotated(a) * r * 0.85f, new Color(1f, 0.95f, 0.5f, alpha * 0.7f), 1.5f);
        }
    }
}

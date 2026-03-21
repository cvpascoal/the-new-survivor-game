using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Floating synergy text + escalation decay. Listens to CombatEvents.Synergy.
/// </summary>
public partial class SynergyFeedback : CanvasLayer
{
    private Label _label;
    private CombatEvents _combat;
    private Tween _tween;

    public override void _Ready()
    {
        Layer = 120;
        ProcessMode = ProcessModeEnum.Always;

        _combat = GetNode<CombatEvents>("/root/CombatEvents");
        _combat.Synergy += OnSynergy;

        _label = new Label();
        _label.HorizontalAlignment = HorizontalAlignment.Center;
        _label.VerticalAlignment = VerticalAlignment.Center;
        _label.AddThemeFontSizeOverride("font_size", 28);
        _label.AddThemeColorOverride("font_outline_color", Colors.Black);
        _label.AddThemeConstantOverride("outline_size", 6);
        _label.Visible = false;
        _label.AnchorLeft = 0f;
        _label.AnchorRight = 1f;
        _label.AnchorTop = 0.12f;
        _label.AnchorBottom = 0.35f;
        _label.OffsetLeft = 0;
        _label.OffsetRight = 0;
        _label.OffsetTop = 0;
        _label.OffsetBottom = 0;
        AddChild(_label);
    }

    public override void _ExitTree()
    {
        if (_combat != null)
            _combat.Synergy -= OnSynergy;
    }

    public override void _Process(double delta)
    {
        SynergyEscalation.ProcessFrame((float)delta);
    }

    private void OnSynergy(string label, float intensity)
    {
        _tween?.Kill();
        _label.Text = label;
        _label.Modulate = new Color(1f, 1f, 1f, 1f);
        _label.Scale = Vector2.One * 0.4f;
        _label.Visible = true;

        float i = Mathf.Clamp(intensity, 0.6f, 2.5f);
        if (label.Contains("SYNERGY") || label.Contains("CHAIN"))
            _label.AddThemeColorOverride("font_color", new Color(1f, 0.92f, 0.35f));
        else if (label.Contains("REACTION"))
            _label.AddThemeColorOverride("font_color", new Color(0.45f, 0.95f, 1f));
        else
            _label.AddThemeColorOverride("font_color", Colors.White);

        _tween = CreateTween();
        _tween.SetParallel(true);
        _tween.TweenProperty(_label, "scale", Vector2.One * (1f + (i - 1f) * 0.08f), 0.12f).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
        _tween.TweenProperty(_label, "modulate:a", 0f, 0.85f).SetDelay(0.35f).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
        _tween.Chain().TweenCallback(Callable.From(() => { _label.Visible = false; }));
    }
}

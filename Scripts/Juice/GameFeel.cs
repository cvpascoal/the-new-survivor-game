using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Screen shake and hit stop. Attach to Camera2D or call from autoload.
/// </summary>
public partial class GameFeel : Node
{
    [Export] public float ShakeDecay { get; set; } = 8f;
    [Export] public float HitStopDuration { get; set; } = 0.04f;
    [Export] public float SynergyHitStopScale { get; set; } = 0.65f;

    private Vector2 _shakeOffset;
    private float _shakeIntensity;
    private Camera2D _camera;
    private double _hitStopRemaining;

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;

        var combatEvents = GetNodeOrNull<CombatEvents>("/root/CombatEvents");
        if (combatEvents != null)
        {
            combatEvents.Hit += OnHit;
            combatEvents.Kill += OnKill;
            combatEvents.Bounce += OnBounce;
            combatEvents.Synergy += OnSynergySignal;
        }
    }

    public override void _ExitTree()
    {
        var combatEvents = GetNodeOrNull<CombatEvents>("/root/CombatEvents");
        if (combatEvents != null)
        {
            combatEvents.Hit -= OnHit;
            combatEvents.Kill -= OnKill;
            combatEvents.Bounce -= OnBounce;
            combatEvents.Synergy -= OnSynergySignal;
        }
    }

    private void OnHit(Node2D source, Node2D target, float damage)
    {
        Shake(2f);
    }

    private void OnKill(Node2D source, Node2D target)
    {
        Shake(4f);
        HitStop();
    }

    private void OnBounce(Node2D projectile, Vector2 position, Vector2 direction)
    {
        Shake(1f);
    }

    private void OnSynergySignal(string label, float intensity)
    {
        ApplySynergyJuice(intensity);
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;

        if (_hitStopRemaining > 0)
        {
            _hitStopRemaining -= dt;
            if (_hitStopRemaining <= 0)
            {
                Engine.TimeScale = 1f;
            }
            return;
        }

        if (_shakeIntensity > 0.01f)
        {
            _shakeIntensity = Mathf.MoveToward(_shakeIntensity, 0f, ShakeDecay * dt);
            _shakeOffset = new Vector2(
                (float)GD.RandRange(-1, 1) * _shakeIntensity,
                (float)GD.RandRange(-1, 1) * _shakeIntensity
            );

            if (_camera != null)
            {
                _camera.Offset = _shakeOffset;
            }
        }
        else if (_camera != null && _shakeOffset != Vector2.Zero)
        {
            _shakeOffset = Vector2.Zero;
            _camera.Offset = Vector2.Zero;
        }
    }

    public void SetCamera(Camera2D camera)
    {
        _camera = camera;
    }

    public void Shake(float intensity)
    {
        _shakeIntensity = Mathf.Max(_shakeIntensity, intensity);
    }

    public void HitStop()
    {
        _hitStopRemaining = HitStopDuration;
        Engine.TimeScale = 0.1f;
    }

    private void ApplySynergyJuice(float intensity)
    {
        float i = Mathf.Clamp(intensity, 0.5f, 3f);
        Shake(5f + i * 4f);
        float duration = HitStopDuration * SynergyHitStopScale * Mathf.Clamp(i * 0.35f, 0.4f, 1.2f);
        if (duration > 0.02f)
        {
            _hitStopRemaining = Mathf.Max(_hitStopRemaining, duration);
            Engine.TimeScale = Mathf.Min(Engine.TimeScale, 0.12f);
        }
    }
}

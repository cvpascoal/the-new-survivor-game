using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// In-game HUD: timer, XP bar, health bar.
/// </summary>
public partial class HUD : CanvasLayer
{
    private RunManager _runManager;
    private PlayerController _player;
    private Label _timerLabel;
    private ProgressBar _xpBar;
    private ProgressBar _healthBar;
    private Label _levelLabel;

    public override void _Ready()
    {
        _runManager = GetNode<RunManager>("/root/RunManager");
        _runManager.TimeUpdated += OnTimeUpdated;
        _runManager.RunStarted += OnRunStarted;

        _timerLabel = GetNode<Label>("TopBar/Timer");
        _xpBar = GetNode<ProgressBar>("BottomBar/XPBar");
        _healthBar = GetNode<ProgressBar>("BottomBar/HealthBar");
        _levelLabel = GetNode<Label>("BottomBar/LevelLabel");
    }

    public override void _Process(double _delta)
    {
        if (_player == null)
            _player = GetTree().GetFirstNodeInGroup("player") as PlayerController;

        if (_player != null && _runManager.State == RunState.Playing)
        {
            _xpBar.Value = _player.XPProgress * 100f;
            _healthBar.Value = _player.Health / _player.MaxHealth * 100f;
            _levelLabel.Text = $"Lv.{_player.Level}";
        }
    }

    public override void _ExitTree()
    {
        if (_runManager != null)
        {
            _runManager.TimeUpdated -= OnTimeUpdated;
            _runManager.RunStarted -= OnRunStarted;
        }
    }

    private void OnTimeUpdated(float remaining, float elapsed)
    {
        _timerLabel.Text = RunManager.FormatTime(remaining);
    }

    private void OnRunStarted()
    {
        _timerLabel.Text = RunManager.FormatTime(RunManager.RunDurationSeconds);
    }
}

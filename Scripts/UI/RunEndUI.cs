using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Game over / victory overlay. ProcessMode.Always to show when game is paused.
/// </summary>
public partial class RunEndUI : CanvasLayer
{
    [Export] public string RestartAction { get; set; } = "ui_accept";

    private RunManager _runManager;
    private Panel _panel;
    private Label _titleLabel;
    private Label _subtitleLabel;
    private Button _restartButton;

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;

        _runManager = GetNode<RunManager>("/root/RunManager");
        _runManager.RunEnded += OnRunEnded;

        _panel = GetNode<Panel>("Panel");
        _titleLabel = GetNode<Label>("Panel/MarginContainer/VBox/Title");
        _subtitleLabel = GetNode<Label>("Panel/MarginContainer/VBox/Subtitle");
        _restartButton = GetNode<Button>("Panel/MarginContainer/VBox/RestartButton");
        _restartButton.Pressed += OnRestartPressed;
        _panel.Visible = false;
    }

    public override void _ExitTree()
    {
        if (_runManager != null)
            _runManager.RunEnded -= OnRunEnded;
    }

    public override void _Input(InputEvent ev)
    {
        if (!_panel.Visible) return;
        if (ev.IsActionPressed(RestartAction))
        {
            OnRestartPressed();
            GetViewport().SetInputAsHandled();
        }
    }

    private void OnRunEnded(int endState)
    {
        _panel.Visible = true;
        if ((RunState)endState == RunState.Victory)
        {
            _titleLabel.Text = "Victory!";
            _subtitleLabel.Text = "You survived 15 minutes!";
        }
        else
        {
            _titleLabel.Text = "Game Over";
            _subtitleLabel.Text = "You died.";
        }
    }

    private void OnRestartPressed()
    {
        GetTree().Paused = false;
        GetTree().ReloadCurrentScene();
    }
}

using Godot;
using System.Collections.Generic;

namespace TheNewSurvivalGame;

/// <summary>
/// Level-up choice overlay. Pauses game, shows options, resumes on pick.
/// ProcessMode.Always so it works when game is paused.
/// </summary>
public partial class LevelUpUI : CanvasLayer
{
    [Export] public PackedScene UpgradeOptionScene { get; set; }

    private RunManager _runManager;
    private PlayerController _player;
    private UpgradeRegistry _registry;
    private HBoxContainer _optionsContainer;
    private Panel _panel;
    private Label _titleLabel;

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;

        _runManager = GetNode<RunManager>("/root/RunManager");
        _runManager.LevelUpRequested += OnLevelUpRequested;

        _panel = GetNode<Panel>("Panel");
        _titleLabel = GetNode<Label>("Panel/MarginContainer/VBoxContainer/Title");
        _optionsContainer = GetNode<HBoxContainer>("Panel/MarginContainer/VBoxContainer/Options");
        _panel.Visible = false;

        _registry = GetNode<UpgradeRegistry>("/root/UpgradeRegistry");
    }

    public override void _ExitTree()
    {
        if (_runManager != null)
            _runManager.LevelUpRequested -= OnLevelUpRequested;
    }

    private void OnLevelUpRequested()
    {
        _player ??= GetTree().GetFirstNodeInGroup("player") as PlayerController;
        if (_player == null) return;

        if (!_player.CanEquipMoreTalismans && !_player.CanEquipMoreWeapons && _player.PendingLevelUpChoices > 0)
        {
            _player.OnLevelUpChoiceMade();
            _runManager.ResumeFromLevelUp();
            return;
        }

        var options = _registry.GetLevelUpOptions(3, _player);
        if (options.Count == 0)
        {
            _player.OnLevelUpChoiceMade();
            _runManager.ResumeFromLevelUp();
            return;
        }

        _titleLabel.Text = $"Level {_player.Level} - Choose an upgrade";
        ClearOptions();
        CreateOptions(options);
        _panel.Visible = true;
    }

    private void ClearOptions()
    {
        foreach (var child in _optionsContainer.GetChildren())
        {
            child.QueueFree();
        }
    }

    private void CreateOptions(List<UpgradeData> options)
    {
        foreach (var upgrade in options)
        {
            var button = CreateUpgradeButton(upgrade);
            _optionsContainer.AddChild(button);
        }
    }

    private Button CreateUpgradeButton(UpgradeData upgrade)
    {
        var button = new Button();
        button.CustomMinimumSize = new Vector2(140, 80);
        button.Text = $"{upgrade.DisplayName}\n{upgrade.Description}";
        button.Pressed += () => OnUpgradeSelected(upgrade);
        return button;
    }

    private void OnUpgradeSelected(UpgradeData upgrade)
    {
        _player?.ApplyUpgrade(upgrade);
        _player?.OnLevelUpChoiceMade();
        _panel.Visible = false;
        _runManager.ResumeFromLevelUp();
    }
}

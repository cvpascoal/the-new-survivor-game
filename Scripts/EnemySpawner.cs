using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Spawns enemies over time. Spawn rate and count scale with elapsed time.
/// Spawns at edges of viewport. Extensible for multiple enemy types.
/// </summary>
public partial class EnemySpawner : Node2D
{
    [Export] public PackedScene EnemyScene { get; set; }
    [Export] public float BaseSpawnInterval { get; set; } = 2f;
    [Export] public float MinSpawnInterval { get; set; } = 0.4f;
    [Export] public float SpawnRateIncreasePerMinute { get; set; } = 0.15f;
    [Export] public float SpawnMargin { get; set; } = 50f;

    private float _spawnCooldown;
    private RunManager _runManager;
    private Camera2D _camera;
    private Node2D _player;

    public override void _Ready()
    {
        _runManager = GetNode<RunManager>("/root/RunManager");
        _runManager.RunStarted += OnRunStarted;
        _player = GetTree().GetFirstNodeInGroup("player") as Node2D;
        _camera = _player?.GetNodeOrNull<Camera2D>("Camera2D");
    }

    public override void _ExitTree()
    {
        if (_runManager != null)
            _runManager.RunStarted -= OnRunStarted;
    }

    public override void _Process(double delta)
    {
        if (_runManager.State != RunState.Playing || EnemyScene == null) return;

        _spawnCooldown -= (float)delta;
        if (_spawnCooldown <= 0f)
        {
            SpawnEnemy();
            _spawnCooldown = GetSpawnInterval();
        }
    }

    private void OnRunStarted()
    {
        _spawnCooldown = GetSpawnInterval();
    }

    private float GetSpawnInterval()
    {
        float elapsedMinutes = _runManager.ElapsedSeconds / 60f;
        float reduction = elapsedMinutes * SpawnRateIncreasePerMinute;
        float interval = BaseSpawnInterval - reduction;
        return Mathf.Max(MinSpawnInterval, interval);
    }

    private void SpawnEnemy()
    {
        var enemy = EnemyScene.Instantiate<Node2D>();
        if (enemy == null) return;

        enemy.GlobalPosition = GetSpawnPosition();
        GetTree().CurrentScene.AddChild(enemy);
    }

    private Vector2 GetSpawnPosition()
    {
        var viewport = GetViewport();
        if (viewport == null) return Vector2.Zero;

        Vector2 viewSize = viewport.GetVisibleRect().Size;
        Vector2 center = _player?.GlobalPosition ?? Vector2.Zero;

        float angle = (float)GD.RandRange(0, Mathf.Tau);
        float dist = Mathf.Max(viewSize.X, viewSize.Y) * 0.6f + SpawnMargin;
        return center + Vector2.FromAngle(angle) * dist;
    }
}

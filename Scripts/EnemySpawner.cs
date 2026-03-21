using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Spawns enemies over time. Spawn rate and count scale with elapsed time.
/// Spawns at edges of viewport. Extensible for multiple enemy types.
/// </summary>
public partial class EnemySpawner : Node2D
{
    [Export] public PackedScene EnemyScene { get; set; }
    [Export] public NodePath SpawnTargetPath { get; set; } = new NodePath("..");
    [Export] public float BaseSpawnInterval { get; set; } = 2f;
    [Export] public float MinSpawnInterval { get; set; } = 0.4f;
    [Export] public float SpawnRateIncreasePerMinute { get; set; } = 0.15f;
    [Export] public float SpawnMargin { get; set; } = 50f;

    private RunManager _runManager;
    private Node2D _player;
    private Node _spawnTarget;
    private Godot.Timer _timer;

    public override void _Ready()
    {
        _runManager = GetNode<RunManager>("/root/RunManager");
        _runManager.RunEnded += OnRunEnded;
        _player = GetTree().GetFirstNodeInGroup("player") as Node2D;
        _spawnTarget = GetNodeOrNull(SpawnTargetPath) ?? GetParent();

        if (EnemyScene == null)
            EnemyScene = GD.Load<PackedScene>("res://Scenes/Enemy.tscn");

        _timer = new Godot.Timer
        {
            OneShot = false,
            Autostart = false
        };
        _timer.Timeout += OnTimerTimeout;
        AddChild(_timer);

        // Spawn first enemy next frame (run will have started by then)
        CallDeferred(MethodName.DoInitialSpawn);
    }

    private void DoInitialSpawn()
    {
        // Always spawn one immediately - independent of RunManager timing
        SpawnEnemy();
        if (_timer != null && EnemyScene != null)
        {
            _timer.WaitTime = GetSpawnInterval();
            _timer.Start();
        }
    }

    public override void _ExitTree()
    {
        if (_runManager != null)
            _runManager.RunEnded -= OnRunEnded;
        if (_timer != null)
            _timer.Timeout -= OnTimerTimeout;
    }

    private void OnRunEnded(int _endState)
    {
        _timer?.Stop();
    }

    private float GetSpawnInterval()
    {
        float elapsedMinutes = _runManager.ElapsedSeconds / 60f;
        float reduction = elapsedMinutes * SpawnRateIncreasePerMinute;
        float interval = BaseSpawnInterval - reduction;
        return Mathf.Max(MinSpawnInterval, interval);
    }

    private void OnTimerTimeout()
    {
        SpawnEnemy();
        if (_timer != null)
        {
            _timer.WaitTime = GetSpawnInterval();
            _timer.Start();
        }
    }

    private void SpawnEnemy()
    {
        if (EnemyScene == null) return;
        if (_runManager != null && _runManager.State is RunState.Victory or RunState.GameOver)
            return;

        var enemy = EnemyScene.Instantiate<Enemy>();
        if (enemy == null) return;

        float roll = (float)GD.RandRange(0.0, 1.0);
        if (roll < 0.12f)
            enemy.ApplyArchetype(EnemyArchetype.Brute);
        else if (roll < 0.30f)
            enemy.ApplyArchetype(EnemyArchetype.Swift);

        Vector2 spawnPos = GetSpawnPosition();
        enemy.Position = spawnPos;
        AddChild(enemy);
    }

    private Vector2 GetSpawnPosition()
    {
        Vector2 center = _player != null && IsInstanceValid(_player)
            ? _player.GlobalPosition
            : new Vector2(400, 300);

        var viewport = GetViewport();
        float maxDim = 400f;
        if (viewport != null)
        {
            Vector2 viewSize = viewport.GetVisibleRect().Size;
            maxDim = Mathf.Max(Mathf.Max(viewSize.X, viewSize.Y), 400f);
        }

        float angle = (float)GD.RandRange(0, Mathf.Tau);
        float dist = Mathf.Max(maxDim * 0.52f, 150f);
        return center + Vector2.FromAngle(angle) * dist;
    }
}

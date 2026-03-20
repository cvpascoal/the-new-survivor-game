using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Manages run state, timer, and signals. Autoload singleton.
/// 15-minute runs. Victory on timeout, game over on player death.
/// </summary>
public partial class RunManager : Node
{
    public const float RunDurationSeconds = 15f * 60f; // 15 minutes

    [Signal]
    public delegate void RunStartedEventHandler();

    [Signal]
    public delegate void RunEndedEventHandler(int endState);

    [Signal]
    public delegate void TimeUpdatedEventHandler(float remainingSeconds, float elapsedSeconds);

    [Signal]
    public delegate void LevelUpRequestedEventHandler();

    public RunState State { get; private set; } = RunState.NotStarted;
    public float RemainingSeconds { get; private set; }
    public float ElapsedSeconds => RunDurationSeconds - RemainingSeconds;

    public override void _Process(double delta)
    {
        if (State != RunState.Playing) return;

        RemainingSeconds -= (float)delta;
        EmitSignal(SignalName.TimeUpdated, RemainingSeconds, ElapsedSeconds);

        if (RemainingSeconds <= 0f)
        {
            EndRun(RunState.Victory);
        }
    }

    public void StartRun()
    {
        State = RunState.Playing;
        RemainingSeconds = RunDurationSeconds;
        EmitSignal(SignalName.RunStarted);
        EmitSignal(SignalName.TimeUpdated, RemainingSeconds, 0f);
    }

    public void EndRun(RunState endState)
    {
        if (State == RunState.Victory || State == RunState.GameOver)
            return;

        State = endState;
        GetTree().Paused = true;
        EmitSignal(SignalName.RunEnded, (int)endState);
    }

    public void PauseForLevelUp()
    {
        if (State != RunState.Playing) return;
        State = RunState.Paused;
        GetTree().Paused = true;
    }

    public void ResumeFromLevelUp()
    {
        if (State != RunState.Paused) return;
        State = RunState.Playing;
        GetTree().Paused = false;
        EmitSignal(SignalName.LevelUpRequested);
    }

    /// <summary>
    /// Call when player levels up. Pauses game and emits LevelUpRequested for UI.
    /// </summary>
    public void RequestLevelUpChoice()
    {
        PauseForLevelUp();
        EmitSignal(SignalName.LevelUpRequested);
    }

    public void OnPlayerDied()
    {
        EndRun(RunState.GameOver);
    }

    /// <summary>
    /// Format remaining time as MM:SS.
    /// </summary>
    public static string FormatTime(float seconds)
    {
        int total = Mathf.Max(0, Mathf.FloorToInt(seconds));
        int mins = total / 60;
        int secs = total % 60;
        return $"{mins:D2}:{secs:D2}";
    }
}

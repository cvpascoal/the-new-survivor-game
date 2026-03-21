using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Light combo escalation: rapid synergies build intensity, then decay.
/// </summary>
public static class SynergyEscalation
{
    public const float StreakWindowSeconds = 2.2f;
    public const float MaxStreak = 10f;

    private static float _streak;
    private static float _windowRemaining;

    /// <summary>Call when a synergy fires. Returns intensity multiplier (1.0–~1.5).</summary>
    public static float RegisterSynergy()
    {
        _streak = Mathf.Min(_streak + 1f, MaxStreak);
        _windowRemaining = StreakWindowSeconds;
        return 1f + Mathf.Min(_streak * 0.06f, 0.55f);
    }

    public static void ProcessFrame(float delta)
    {
        _windowRemaining -= delta;
        if (_windowRemaining <= 0f)
            _streak = Mathf.MoveToward(_streak, 0f, delta * 3f);
    }

    public static float CurrentStreak => _streak;

    public static void Reset()
    {
        _streak = 0f;
        _windowRemaining = 0f;
    }
}

namespace TheNewSurvivalGame;

public enum RunState
{
    NotStarted,
    Playing,
    Paused,      // e.g. during level-up choice
    Victory,     // 15 min survived
    GameOver,    // player died
}

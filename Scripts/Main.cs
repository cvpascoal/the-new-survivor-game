using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Root scene controller. Starts the run when the map loads.
/// Extensible: swap Main scene for different maps; each map starts its own run.
/// </summary>
public partial class Main : Node2D
{
    public override void _Ready()
    {
        var runManager = GetNode<RunManager>("/root/RunManager");
        runManager.StartRun();
    }
}

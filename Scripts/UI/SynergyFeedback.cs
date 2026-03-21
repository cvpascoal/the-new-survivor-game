using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Runs synergy streak decay (no on-screen text — VFX + GameFeel handle feedback).
/// </summary>
public partial class SynergyFeedback : CanvasLayer
{
    public override void _Ready()
    {
        Layer = 120;
        ProcessMode = ProcessModeEnum.Always;
    }

    public override void _Process(double delta)
    {
        SynergyEscalation.ProcessFrame((float)delta);
    }
}

using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Central event bus for combat. Upgrades and juice can hook into these.
/// Autoload singleton.
/// </summary>
public partial class CombatEvents : Node
{
    [Signal]
    public delegate void HitEventHandler(Node2D source, Node2D target, float damage);

    [Signal]
    public delegate void KillEventHandler(Node2D source, Node2D target);

    [Signal]
    public delegate void BounceEventHandler(Node2D projectile, Vector2 position, Vector2 direction);

    /// <summary>label = short text (e.g. SYNERGY!), intensity scales juice (1 = normal).</summary>
    [Signal]
    public delegate void SynergyEventHandler(string label, float intensity);

    public void EmitHit(Node2D source, Node2D target, float damage)
    {
        EmitSignal(SignalName.Hit, source, target, damage);
    }

    public void EmitKill(Node2D source, Node2D target)
    {
        EmitSignal(SignalName.Kill, source, target);
    }

    public void EmitBounce(Node2D projectile, Vector2 position, Vector2 direction)
    {
        EmitSignal(SignalName.Bounce, projectile, position, direction);
    }

    public void EmitSynergy(string label, float intensity = 1f)
    {
        EmitSignal(SignalName.Synergy, label, intensity);
    }
}

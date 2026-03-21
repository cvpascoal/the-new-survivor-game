using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Defines how a weapon applies force. Weapons are not just damage sources—
/// they define force type (push/pull), magnitude, and visual identity.
/// </summary>
[GlobalClass]
public partial class ForceProfile : Resource
{
    /// <summary>Push repels; Pull attracts toward impact point.</summary>
    [Export] public ForceType Type { get; set; } = ForceType.Push;

    /// <summary>Base force magnitude. Actual knockback = Magnitude / target mass.</summary>
    [Export] public float Magnitude { get; set; } = 300f;

    /// <summary>Optional: override projectile color for visual identity.</summary>
    [Export] public Color ProjectileColor { get; set; } = Colors.White;

    /// <summary>Optional: scale projectile for size/weight feel.</summary>
    [Export] public float ProjectileScale { get; set; } = 1f;

    /// <summary>Create a push profile (e.g. cannon, burst).</summary>
    public static ForceProfile CreatePush(float magnitude, Color? color = null, float scale = 1f) =>
        new() { Type = ForceType.Push, Magnitude = magnitude, ProjectileColor = color ?? Colors.White, ProjectileScale = scale };

    /// <summary>Create a pull profile (e.g. vortex, gravity well).</summary>
    public static ForceProfile CreatePull(float magnitude, Color? color = null, float scale = 1f) =>
        new() { Type = ForceType.Pull, Magnitude = magnitude, ProjectileColor = color ?? Colors.White, ProjectileScale = scale };
}

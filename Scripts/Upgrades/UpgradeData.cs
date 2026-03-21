using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Data for a single upgrade (weapon or talisman).
/// Create Resources in editor or via code. Extensible for future upgrade types.
/// </summary>
[GlobalClass]
public partial class UpgradeData : Resource
{
    [Export] public string Id { get; set; } = "";
    [Export] public string DisplayName { get; set; } = "";
    [Export] public string Description { get; set; } = "";
    [Export] public UpgradeType Type { get; set; }
    [Export] public Texture2D Icon { get; set; }

    // Weapon-specific
    [Export] public PackedScene WeaponScene { get; set; }
    [Export] public int WeaponSlotIndex { get; set; }

    // Talisman-specific (passive stats)
    [Export] public int TalismanSlotIndex { get; set; }
    [Export] public float DamageMultiplier { get; set; } = 1f;
    [Export] public float ForceMultiplier { get; set; } = 1f;
    [Export] public float SpeedMultiplier { get; set; } = 1f;
    [Export] public float CooldownMultiplier { get; set; } = 1f;
    [Export] public float MagnetRangeBonus { get; set; } = 0f;
    [Export] public float MaxHealthBonus { get; set; } = 0f;
}

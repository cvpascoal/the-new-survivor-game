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
    [Export] public WeaponShapeType WeaponShape { get; set; } = WeaponShapeType.Projectile;
    [Export] public int WeaponSlotIndex { get; set; }
    [Export] public float WeaponBeamLength { get; set; } = 420f;
    [Export] public float WeaponBeamWidth { get; set; } = 26f;
    [Export] public float WeaponAreaRadius { get; set; } = 95f;
    [Export] public float WeaponShockwaveMaxRadius { get; set; } = 240f;
    [Export] public float WeaponShockwaveExpandDuration { get; set; } = 0.45f;
    [Export] public float WeaponMineArmTime { get; set; } = 0.35f;
    [Export] public float WeaponMineBlastRadius { get; set; } = 72f;
    [Export] public float WeaponMinePlaceDistance { get; set; } = 110f;
    [Export] public float WeaponOrbitRadius { get; set; } = 88f;
    [Export] public int WeaponOrbitBladeCount { get; set; } = 3;
    [Export] public float WeaponOrbitBladeHitRadius { get; set; } = 13f;
    [Export] public float WeaponOrbitAngularSpeed { get; set; } = 3.2f;
    /// <summary>Per-bounce knockback multiplier for Ricochet Disk (&gt;1).</summary>
    [Export] public float WeaponBounceKnockbackScalePerHit { get; set; } = 1f;
    [Export] public ForceApplicationMode WeaponForceApplicationMode { get; set; } = ForceApplicationMode.Directional;
    [Export] public float WeaponBaseDamage { get; set; } = 10f;
    [Export] public float WeaponAttackInterval { get; set; } = 0.5f;
    [Export] public float WeaponKnockbackForce { get; set; } = 300f;
    [Export] public ForceType WeaponForceType { get; set; } = ForceType.Push;
    [Export] public Color WeaponProjectileColor { get; set; } = Colors.White;
    [Export] public float WeaponProjectileScale { get; set; } = 1f;
    /// <summary>0 = no bounce. 1+ enables BounceModifier.</summary>
    [Export] public int WeaponModifierBounceCount { get; set; }
    /// <summary>Explodes on final bounce (requires BounceCount &gt; 0).</summary>
    [Export] public bool WeaponModifierExplodeOnFinalBounce { get; set; }
    /// <summary>2+ = split into N projectiles on enemy hit.</summary>
    [Export] public int WeaponModifierSplitCount { get; set; }
    [Export] public float WeaponModifierSplitAngle { get; set; } = 45f;

    /// <summary>Modifier ID for modifier talismans (e.g. split, chain, gravity_pull).</summary>
    [Export] public string ModifierId { get; set; }

    // Talisman-specific (passive stats)
    [Export] public int TalismanSlotIndex { get; set; }
    [Export] public float DamageMultiplier { get; set; } = 1f;
    [Export] public float ForceMultiplier { get; set; } = 1f;
    [Export] public float SpeedMultiplier { get; set; } = 1f;
    [Export] public float CooldownMultiplier { get; set; } = 1f;
    [Export] public float MagnetRangeBonus { get; set; } = 0f;
    [Export] public float MaxHealthBonus { get; set; } = 0f;
}

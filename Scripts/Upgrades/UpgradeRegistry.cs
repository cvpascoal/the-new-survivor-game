using Godot;
using System.Collections.Generic;
using System.Linq;

namespace TheNewSurvivalGame;

/// <summary>
/// Registry of all available upgrades. Extensible: add more via Resources or code.
/// </summary>
public partial class UpgradeRegistry : Node
{
    private readonly List<UpgradeData> _weapons = new();
    private readonly List<UpgradeData> _talismans = new();

    public override void _Ready()
    {
        RegisterDefaultUpgrades();
    }

    private void RegisterDefaultUpgrades()
    {
        var projectileScene = GD.Load<PackedScene>("res://Scenes/Projectile.tscn");

        // Weapons: shape + force profile (see Scripts/Weapons/MODIFIER_SHAPE_BEHAVIOR.md)
        _weapons.Add(new UpgradeData
        {
            Id = "weapon_singularity_field",
            DisplayName = "Singularity Field",
            Description = "Area: radial pull — drags the whole pack inward. Chain arcs to the outer ring.",
            Type = UpgradeType.Weapon,
            WeaponScene = projectileScene,
            WeaponShape = WeaponShapeType.Area,
            WeaponSlotIndex = -1,
            WeaponBaseDamage = 7f,
            WeaponAttackInterval = 0.4f,
            WeaponKnockbackForce = 210f,
            WeaponForceType = ForceType.Pull,
            WeaponForceApplicationMode = ForceApplicationMode.Radial,
            WeaponProjectileColor = new Color(0.25f, 0.45f, 0.95f),
            WeaponProjectileScale = 1.15f,
            WeaponAreaRadius = 105f
        });
        _weapons.Add(new UpgradeData
        {
            Id = "weapon_shockwave_pulse",
            DisplayName = "Shockwave Pulse",
            Description = "Radial push wave. First ring hit can chain lightning outward.",
            Type = UpgradeType.Weapon,
            WeaponScene = projectileScene,
            WeaponShape = WeaponShapeType.Shockwave,
            WeaponSlotIndex = -1,
            WeaponBaseDamage = 16f,
            WeaponAttackInterval = 0.72f,
            WeaponKnockbackForce = 530f,
            WeaponForceType = ForceType.Push,
            WeaponForceApplicationMode = ForceApplicationMode.Radial,
            WeaponProjectileColor = new Color(1f, 0.55f, 0.15f),
            WeaponProjectileScale = 1.35f,
            WeaponShockwaveMaxRadius = 265f,
            WeaponShockwaveExpandDuration = 0.48f
        });
        _weapons.Add(new UpgradeData
        {
            Id = "weapon_ricochet_disk",
            DisplayName = "Ricochet Disk",
            Description = "Directional projectile: each bounce ramps knockback. Bounce talisman = beam echo.",
            Type = UpgradeType.Weapon,
            WeaponScene = projectileScene,
            WeaponShape = WeaponShapeType.Projectile,
            WeaponSlotIndex = -1,
            WeaponBaseDamage = 9f,
            WeaponAttackInterval = 0.42f,
            WeaponKnockbackForce = 240f,
            WeaponForceType = ForceType.Push,
            WeaponForceApplicationMode = ForceApplicationMode.Directional,
            WeaponProjectileColor = new Color(0.95f, 0.95f, 0.35f),
            WeaponProjectileScale = 1.05f,
            WeaponModifierBounceCount = 8,
            WeaponBounceKnockbackScalePerHit = 1.07f
        });
        _weapons.Add(new UpgradeData
        {
            Id = "weapon_plasma_mine",
            DisplayName = "Plasma Mine",
            Description = "Place an armed charge. Radial blast; Bounce modifier = random hop when placed.",
            Type = UpgradeType.Weapon,
            WeaponScene = projectileScene,
            WeaponShape = WeaponShapeType.Mine,
            WeaponSlotIndex = -1,
            WeaponBaseDamage = 17f,
            WeaponAttackInterval = 0.85f,
            WeaponKnockbackForce = 420f,
            WeaponForceType = ForceType.Push,
            WeaponForceApplicationMode = ForceApplicationMode.Radial,
            WeaponProjectileColor = new Color(0.3f, 1f, 0.5f),
            WeaponProjectileScale = 1f,
            WeaponMineArmTime = 0.38f,
            WeaponMineBlastRadius = 78f,
            WeaponMinePlaceDistance = 115f,
            WeaponModifierBounceCount = 1
        });
        _weapons.Add(new UpgradeData
        {
            Id = "weapon_cyclone_ring",
            DisplayName = "Cyclone Ring",
            Description = "Orbit: tangential slice. Chain jumps from blade hits. Split adds blades; Bounce adds inner echo ring.",
            Type = UpgradeType.Weapon,
            WeaponScene = projectileScene,
            WeaponShape = WeaponShapeType.Orbit,
            WeaponSlotIndex = -1,
            WeaponBaseDamage = 8f,
            WeaponAttackInterval = 0.5f,
            WeaponKnockbackForce = 270f,
            WeaponForceType = ForceType.Push,
            WeaponForceApplicationMode = ForceApplicationMode.Tangential,
            WeaponProjectileColor = new Color(0.85f, 0.35f, 1f),
            WeaponProjectileScale = 1f,
            WeaponOrbitRadius = 92f,
            WeaponOrbitBladeCount = 3,
            WeaponOrbitBladeHitRadius = 14f,
            WeaponOrbitAngularSpeed = 3.4f
        });
        _weapons.Add(new UpgradeData
        {
            Id = "weapon_beam_prism",
            DisplayName = "Beam Prism",
            Description = "Instant line sweep. Gravity Well pulls at beam midpoint.",
            Type = UpgradeType.Weapon,
            WeaponScene = projectileScene,
            WeaponShape = WeaponShapeType.Beam,
            WeaponSlotIndex = -1,
            WeaponBaseDamage = 11f,
            WeaponAttackInterval = 0.55f,
            WeaponKnockbackForce = 320f,
            WeaponForceType = ForceType.Push,
            WeaponProjectileColor = new Color(0.4f, 1f, 0.95f),
            WeaponProjectileScale = 1f,
            WeaponBeamLength = 460f,
            WeaponBeamWidth = 32f
        });
        _weapons.Add(new UpgradeData
        {
            Id = "weapon_chaos_burst",
            DisplayName = "Chaos Burst",
            Description = "Bounces 5 times, explodes on final hit. Chaotic ricochet.",
            Type = UpgradeType.Weapon,
            WeaponScene = projectileScene,
            WeaponSlotIndex = -1,
            WeaponBaseDamage = 6f,
            WeaponAttackInterval = 0.35f,
            WeaponKnockbackForce = 180f,
            WeaponForceType = ForceType.Push,
            WeaponProjectileColor = new Color(0.9f, 0.4f, 0.9f),
            WeaponProjectileScale = 0.85f,
            WeaponModifierBounceCount = 5,
            WeaponModifierExplodeOnFinalBounce = true
        });
        _weapons.Add(new UpgradeData
        {
            Id = "weapon_scatter_shot",
            DisplayName = "Scatter Shot",
            Description = "Splits into 2 on hit. Spreads chaos.",
            Type = UpgradeType.Weapon,
            WeaponScene = projectileScene,
            WeaponSlotIndex = -1,
            WeaponBaseDamage = 8f,
            WeaponAttackInterval = 0.5f,
            WeaponKnockbackForce = 200f,
            WeaponForceType = ForceType.Push,
            WeaponProjectileColor = new Color(0.6f, 1f, 0.5f),
            WeaponProjectileScale = 0.9f,
            WeaponModifierSplitCount = 2,
            WeaponModifierSplitAngle = 45f
        });

        // Modifier talismans (add behavior to ALL projectiles)
        _talismans.Add(new UpgradeData
        {
            Id = "talisman_split",
            DisplayName = "Scatter Charm",
            Description = "Projectiles split into 2 on enemy hit.",
            Type = UpgradeType.Talisman,
            ModifierId = "split"
        });
        _talismans.Add(new UpgradeData
        {
            Id = "talisman_chain",
            DisplayName = "Chain Lightning",
            Description = "Projectiles chain to 3 nearby enemies (70% dmg each).",
            Type = UpgradeType.Talisman,
            ModifierId = "chain"
        });
        _talismans.Add(new UpgradeData
        {
            Id = "talisman_gravity",
            DisplayName = "Gravity Well",
            Description = "Projectiles create a pull field on hit.",
            Type = UpgradeType.Talisman,
            ModifierId = "gravity_pull"
        });
        _talismans.Add(new UpgradeData
        {
            Id = "talisman_delayed_burst",
            DisplayName = "Delayed Burst",
            Description = "Projectiles explode 0.3s after hit.",
            Type = UpgradeType.Talisman,
            ModifierId = "delayed_explosion"
        });
        _talismans.Add(new UpgradeData
        {
            Id = "talisman_force_invert",
            DisplayName = "Force Inversion",
            Description = "Projectiles apply a tug in the opposite direction.",
            Type = UpgradeType.Talisman,
            ModifierId = "force_invert"
        });

        // Talismans (passives)
        _talismans.Add(new UpgradeData
        {
            Id = "talisman_damage",
            DisplayName = "Power Stone",
            Description = "+15% damage",
            Type = UpgradeType.Talisman,
            DamageMultiplier = 1.15f
        });
        _talismans.Add(new UpgradeData
        {
            Id = "talisman_speed",
            DisplayName = "Swift Feather",
            Description = "+10% attack speed",
            Type = UpgradeType.Talisman,
            CooldownMultiplier = 1.1f
        });
        _talismans.Add(new UpgradeData
        {
            Id = "talisman_magnet",
            DisplayName = "Magnet Charm",
            Description = "+40 XP pull range",
            Type = UpgradeType.Talisman,
            MagnetRangeBonus = 40f
        });
        _talismans.Add(new UpgradeData
        {
            Id = "talisman_health",
            DisplayName = "Vitality Gem",
            Description = "+25 max health",
            Type = UpgradeType.Talisman,
            MaxHealthBonus = 25f
        });
        _talismans.Add(new UpgradeData
        {
            Id = "talisman_force",
            DisplayName = "Impact Shard",
            Description = "+25% knockback",
            Type = UpgradeType.Talisman,
            ForceMultiplier = 1.25f
        });
    }

    /// <summary>
    /// Get random upgrade options for level-up choice. Excludes already owned.
    /// Includes weapons when player has empty weapon slots.
    /// </summary>
    public List<UpgradeData> GetLevelUpOptions(int count, PlayerController player)
    {
        var pool = new List<UpgradeData>();
        pool.AddRange(_talismans);

        var ownedWeaponIds = new HashSet<string>();
        if (player.CanEquipMoreWeapons)
        {
            foreach (var w in player.WeaponSlots)
            {
                if (w != null && !string.IsNullOrEmpty(w.UpgradeId))
                    ownedWeaponIds.Add(w.UpgradeId);
            }
            foreach (var weapon in _weapons)
            {
                if (!ownedWeaponIds.Contains(weapon.Id))
                    pool.Add(weapon);
            }
        }

        var ownedTalismanIds = new HashSet<string>();
        foreach (var t in player.TalismanSlots)
        {
            if (t != null) ownedTalismanIds.Add(t.Id);
        }

        var available = pool.FindAll(u =>
            u.Type == UpgradeType.Weapon ? !ownedWeaponIds.Contains(u.Id) : !ownedTalismanIds.Contains(u.Id));
        available = available.OrderBy(_ => GD.Randi()).ToList();

        var result = new List<UpgradeData>();
        for (int i = 0; i < Mathf.Min(count, available.Count); i++)
        {
            result.Add(available[i]);
        }
        return result;
    }

    public void RegisterWeapon(UpgradeData upgrade)
    {
        if (upgrade.Type == UpgradeType.Weapon && !_weapons.Contains(upgrade))
            _weapons.Add(upgrade);
    }

    public void RegisterTalisman(UpgradeData upgrade)
    {
        if (upgrade.Type == UpgradeType.Talisman && !_talismans.Contains(upgrade))
            _talismans.Add(upgrade);
    }
}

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
    /// </summary>
    public List<UpgradeData> GetLevelUpOptions(int count, PlayerController player)
    {
        var pool = new List<UpgradeData>();
        pool.AddRange(_talismans);

        var owned = new HashSet<string>();
        foreach (var t in player.TalismanSlots)
        {
            if (t != null) owned.Add(t.Id);
        }

        var available = pool.FindAll(u => !owned.Contains(u.Id));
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

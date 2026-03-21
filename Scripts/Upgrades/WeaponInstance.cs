using Godot;
using System.Collections.Generic;
using System.Linq;

namespace TheNewSurvivalGame;

/// <summary>
/// Runtime instance of an equipped weapon. Handles cooldown and spawning.
/// Modifiers are applied to each spawned projectile.
/// </summary>
public class WeaponInstance
{
    /// <summary>UpgradeData.Id for level-up exclusion.</summary>
    public string UpgradeId { get; set; } = "";

    public PackedScene ProjectileScene { get; set; }
    public float BaseDamage { get; set; } = 10f;
    public float AttackInterval { get; set; } = 0.5f;
    public float KnockbackForce { get; set; } = 300f;
    public ForceType ForceType { get; set; } = ForceType.Push;
    public Color ProjectileColor { get; set; } = Colors.White;
    public float ProjectileScale { get; set; } = 1f;
    public List<IProjectileModifier> Modifiers { get; } = new();

    private float _cooldownRemaining;

    public void Tick(float delta, float cooldownMultiplier)
    {
        if (ProjectileScene == null) return;
        _cooldownRemaining -= delta;
    }

    public bool CanFire => ProjectileScene != null && _cooldownRemaining <= 0f;

    public void Fire(Node2D owner, Vector2 position, float aimAngle, float damageMultiplier, float forceMultiplier, float cooldownMultiplier,
        IEnumerable<IProjectileModifier> extraModifiers = null)
    {
        if (!CanFire) return;

        var projectile = ProjectileScene.Instantiate<Projectile>();
        if (projectile == null) return;

        projectile.GlobalPosition = position;
        projectile.GlobalRotation = aimAngle;
        projectile.Damage = BaseDamage * damageMultiplier;
        projectile.KnockbackForce = KnockbackForce * forceMultiplier;
        projectile.ForceType = ForceType;
        projectile.ProjectileColor = ProjectileColor;
        projectile.ProjectileScale = ProjectileScale;
        projectile.SourceScene = ProjectileScene;

        foreach (var modifier in Modifiers)
            projectile.AddModifier(modifier);
        foreach (var modifier in extraModifiers ?? Enumerable.Empty<IProjectileModifier>())
            projectile.AddModifier(modifier);

        owner.GetTree().CurrentScene.AddChild(projectile);
        _cooldownRemaining = AttackInterval / cooldownMultiplier;
    }

    public void ResetCooldown()
    {
        _cooldownRemaining = 0f;
    }
}

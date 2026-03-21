using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Runtime instance of an equipped weapon. Handles cooldown and spawning.
/// Extensible: add new weapon types by creating different spawn logic.
/// </summary>
public class WeaponInstance
{
    public PackedScene ProjectileScene { get; set; }
    public float BaseDamage { get; set; } = 10f;
    public float AttackInterval { get; set; } = 0.5f;
    public float KnockbackForce { get; set; } = 300f;

    private float _cooldownRemaining;

    public void Tick(float delta, float cooldownMultiplier)
    {
        if (ProjectileScene == null) return;
        _cooldownRemaining -= delta;
    }

    public bool CanFire => ProjectileScene != null && _cooldownRemaining <= 0f;

    public void Fire(Node2D owner, Vector2 position, float aimAngle, float damageMultiplier, float forceMultiplier, float cooldownMultiplier)
    {
        if (!CanFire) return;

        var projectile = ProjectileScene.Instantiate<Projectile>();
        if (projectile == null) return;

        projectile.GlobalPosition = position;
        projectile.GlobalRotation = aimAngle;
        projectile.Damage = BaseDamage * damageMultiplier;
        projectile.KnockbackForce = KnockbackForce * forceMultiplier;

        owner.GetTree().CurrentScene.AddChild(projectile);
        _cooldownRemaining = AttackInterval / cooldownMultiplier;
    }

    public void ResetCooldown()
    {
        _cooldownRemaining = 0f;
    }
}

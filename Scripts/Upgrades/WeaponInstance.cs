using Godot;
using System.Collections.Generic;
using System.Linq;

namespace TheNewSurvivalGame;

/// <summary>
/// Runtime weapon: shape + force application + modifiers. Non-projectile shapes route via ModifierShapeRouter.
/// </summary>
public class WeaponInstance
{
    public string UpgradeId { get; set; } = "";

    public PackedScene ProjectileScene { get; set; }
    public WeaponShapeType Shape { get; set; } = WeaponShapeType.Projectile;

    public float BaseDamage { get; set; } = 10f;
    public float AttackInterval { get; set; } = 0.5f;
    public float KnockbackForce { get; set; } = 300f;
    public ForceType ForceType { get; set; } = ForceType.Push;
    public ForceApplicationMode ForceMode { get; set; } = ForceApplicationMode.Directional;
    public Color ProjectileColor { get; set; } = Colors.White;
    public float ProjectileScale { get; set; } = 1f;

    public float BeamLength { get; set; } = 420f;
    public float BeamWidth { get; set; } = 26f;
    public float AreaRadius { get; set; } = 95f;
    public float ShockwaveMaxRadius { get; set; } = 240f;
    public float ShockwaveExpandDuration { get; set; } = 0.45f;
    public float MineArmTime { get; set; } = 0.35f;
    public float MineBlastRadius { get; set; } = 72f;
    public float MinePlaceDistance { get; set; } = 110f;
    public float OrbitRadius { get; set; } = 88f;
    public int OrbitBladeCount { get; set; } = 3;
    public float OrbitBladeHitRadius { get; set; } = 13f;
    public float OrbitAngularSpeed { get; set; } = 3.2f;
    public float BounceKnockbackScalePerHit { get; set; } = 1f;

    public List<IProjectileModifier> Modifiers { get; } = new();

    public Node ActiveShapeNode { get; set; }

    private float _cooldownRemaining;

    public void Tick(float delta, float cooldownMultiplier)
    {
        if (ProjectileScene == null) return;
        if (Shape == WeaponShapeType.Area && GodotObject.IsInstanceValid(ActiveShapeNode))
            return;
        _cooldownRemaining -= delta;
    }

    public bool CanFire
    {
        get
        {
            if (Shape == WeaponShapeType.Area || Shape == WeaponShapeType.Orbit)
            {
                if (GodotObject.IsInstanceValid(ActiveShapeNode))
                    return false;
                return ProjectileScene != null && _cooldownRemaining <= 0f;
            }
            return ProjectileScene != null && _cooldownRemaining <= 0f;
        }
    }

    public void Fire(Node2D owner, Vector2 position, float aimAngle, float damageMultiplier, float forceMultiplier, float cooldownMultiplier,
        IEnumerable<IProjectileModifier> extraModifiers = null)
    {
        if (!CanFire) return;

        var combined = Modifiers.Concat(extraModifiers ?? Enumerable.Empty<IProjectileModifier>()).ToList();

        switch (Shape)
        {
            case WeaponShapeType.Projectile:
                FireProjectile(owner, position, aimAngle, damageMultiplier, forceMultiplier, cooldownMultiplier, combined);
                break;
            case WeaponShapeType.Beam:
                FireBeam(owner, position, aimAngle, damageMultiplier, forceMultiplier, cooldownMultiplier, combined);
                break;
            case WeaponShapeType.Area:
                FireArea(owner, damageMultiplier, forceMultiplier, cooldownMultiplier, combined);
                break;
            case WeaponShapeType.Shockwave:
                FireShockwave(owner, damageMultiplier, forceMultiplier, cooldownMultiplier, combined);
                break;
            case WeaponShapeType.Mine:
                FireMine(owner, position, aimAngle, damageMultiplier, forceMultiplier, cooldownMultiplier, combined);
                break;
            case WeaponShapeType.Orbit:
                FireOrbit(owner, damageMultiplier, forceMultiplier, cooldownMultiplier, combined);
                break;
            default:
                FireProjectile(owner, position, aimAngle, damageMultiplier, forceMultiplier, cooldownMultiplier, combined);
                break;
        }
    }

    private void FireProjectile(Node2D owner, Vector2 position, float aimAngle, float damageMultiplier, float forceMultiplier,
        float cooldownMultiplier, List<IProjectileModifier> combined)
    {
        var projectile = ProjectileScene.Instantiate<Projectile>();
        if (projectile == null) return;

        projectile.GlobalPosition = position;
        projectile.GlobalRotation = aimAngle;
        projectile.Damage = BaseDamage * damageMultiplier;
        projectile.KnockbackForce = KnockbackForce * forceMultiplier;
        projectile.ForceType = ForceType;
        projectile.ForceApplicationMode = ForceMode;
        projectile.ProjectileColor = ProjectileColor;
        projectile.ProjectileScale = ProjectileScale;
        projectile.SourceScene = ProjectileScene;

        foreach (var modifier in combined)
            projectile.AddModifier(modifier);

        owner.GetTree().CurrentScene.AddChild(projectile);
        _cooldownRemaining = AttackInterval / cooldownMultiplier;
    }

    private void FireBeam(Node2D owner, Vector2 position, float aimAngle, float damageMultiplier, float forceMultiplier,
        float cooldownMultiplier, List<IProjectileModifier> combined)
    {
        var splitMod = combined.OfType<SplitOnHitModifier>().FirstOrDefault();
        int fanCount = splitMod != null ? Mathf.Max(1, splitMod.ChildCount) : 1;
        float halfSpreadRad = splitMod != null ? splitMod.SplitAngleDegrees * Mathf.Pi / 180f * 0.5f : 0f;

        for (int f = 0; f < fanCount; f++)
        {
            float t = fanCount <= 1 ? 0f : (f / (float)(fanCount - 1)) * 2f - 1f;
            float a = aimAngle + t * halfSpreadRad;
            SpawnBeamPulse(owner, position, a, damageMultiplier, forceMultiplier, combined);
        }

        if (combined.Any(m => m is BounceModifier))
        {
            owner.GetTree().CreateTimer(0.14f).Timeout += () =>
            {
                if (!GodotObject.IsInstanceValid(owner)) return;
                SpawnBeamPulse(owner, position, aimAngle, damageMultiplier, forceMultiplier, combined, 0.55f, 0.5f);
            };
        }

        _cooldownRemaining = AttackInterval / cooldownMultiplier;
    }

    private void SpawnBeamPulse(Node2D owner, Vector2 position, float aimAngle, float damageMultiplier, float forceMultiplier,
        List<IProjectileModifier> combined, float widthScale = 1f, float damageScale = 1f)
    {
        var beam = new BeamPulse
        {
            Length = BeamLength,
            Width = BeamWidth * widthScale,
            Damage = BaseDamage * damageMultiplier * damageScale,
            KnockbackForce = KnockbackForce * forceMultiplier * damageScale,
            ForceType = ForceType,
            BeamColor = ProjectileColor
        };
        beam.Initialize(owner, position, Vector2.Right.Rotated(aimAngle), combined);
        owner.GetTree().CurrentScene.AddChild(beam);
    }

    private void FireArea(Node2D owner, float damageMultiplier, float forceMultiplier, float cooldownMultiplier, List<IProjectileModifier> combined)
    {
        var zone = new AreaZoneWeapon
        {
            Radius = AreaRadius,
            DamagePerTick = BaseDamage * damageMultiplier,
            TickInterval = AttackInterval / Mathf.Max(0.01f, cooldownMultiplier),
            KnockbackForce = KnockbackForce * forceMultiplier,
            ForceType = ForceType,
            ZoneColor = new Color(ProjectileColor.R, ProjectileColor.G, ProjectileColor.B, 0.35f)
        };
        zone.Initialize(owner, owner, combined);
        owner.AddChild(zone);
        ActiveShapeNode = zone;
        _cooldownRemaining = AttackInterval / cooldownMultiplier;
    }

    private void FireShockwave(Node2D owner, float damageMultiplier, float forceMultiplier, float cooldownMultiplier, List<IProjectileModifier> combined)
    {
        var wave = new ShockwavePulse
        {
            MaxRadius = ShockwaveMaxRadius,
            ExpandDuration = ShockwaveExpandDuration,
            Damage = BaseDamage * damageMultiplier,
            KnockbackForce = KnockbackForce * forceMultiplier,
            ForceType = ForceType,
            WaveColor = new Color(ProjectileColor.R, ProjectileColor.G, ProjectileColor.B, 0.55f)
        };
        wave.Initialize(owner, owner, combined);
        owner.AddChild(wave);
        _cooldownRemaining = AttackInterval / cooldownMultiplier;
    }

    private void FireOrbit(Node2D owner, float damageMultiplier, float forceMultiplier, float cooldownMultiplier, List<IProjectileModifier> combined)
    {
        var splitMod = combined.OfType<SplitOnHitModifier>().FirstOrDefault();
        int blades = OrbitBladeCount + (splitMod != null ? splitMod.ChildCount : 0);
        bool echoRing = combined.Any(m => m is BounceModifier);

        var orbit = new OrbitWeapon
        {
            Radius = OrbitRadius,
            BladeCount = Mathf.Max(1, blades),
            BladeHitRadius = OrbitBladeHitRadius,
            AngularSpeed = OrbitAngularSpeed,
            DamagePerHit = BaseDamage * damageMultiplier,
            KnockbackForce = KnockbackForce * forceMultiplier,
            ForceType = ForceType,
            BladeColor = ProjectileColor
        };
        orbit.Initialize(owner, owner, combined, echoRing);
        owner.AddChild(orbit);
        ActiveShapeNode = orbit;
        _cooldownRemaining = AttackInterval / cooldownMultiplier;
    }

    private void FireMine(Node2D owner, Vector2 position, float aimAngle, float damageMultiplier, float forceMultiplier,
        float cooldownMultiplier, List<IProjectileModifier> combined)
    {
        var aim = Vector2.Right.Rotated(aimAngle);
        var mine = new PlacedMine
        {
            ArmTime = MineArmTime,
            BlastRadius = MineBlastRadius,
            Damage = BaseDamage * damageMultiplier,
            KnockbackForce = KnockbackForce * forceMultiplier,
            ForceType = ForceType,
            MineColor = new Color(ProjectileColor.R, ProjectileColor.G, ProjectileColor.B, 0.9f)
        };
        mine.Initialize(owner, position + aim * MinePlaceDistance, combined);
        owner.GetTree().CurrentScene.AddChild(mine);
        _cooldownRemaining = AttackInterval / cooldownMultiplier;
    }

    public void ResetCooldown()
    {
        _cooldownRemaining = 0f;
    }
}

using Godot;
using System.Collections.Generic;

namespace TheNewSurvivalGame;

/// <summary>
/// Handles player movement, health, weapon slots, talisman slots, XP/leveling.
/// Designed for extensibility: add characters via CharacterData, maps via MapManager.
/// </summary>
public partial class PlayerController : CharacterBody2D
{
    [Export] public float BaseMoveSpeed { get; set; } = 200f;
    [Export] public float BaseMaxHealth { get; set; } = 100f;
    [Export] public float ContactDamage { get; set; } = 10f;
    [Export] public float ContactDamageCooldown { get; set; } = 0.5f;

    [Export] public PackedScene ProjectileScene { get; set; }

    public const int WeaponSlotCount = 4;
    public const int TalismanSlotCount = 4;

    public float MaxHealth { get; private set; }
    public float Health { get; private set; }
    public float MoveSpeed => BaseMoveSpeed * _cooldownMultiplier;
    public float MagnetRangeBonus { get; private set; }

    public int Level { get; private set; } = 1;
    public float XP { get; private set; }
    public float XPToNextLevel => GetXPForLevel(Level);
    public float XPProgress => XPToNextLevel > 0 ? XP / XPToNextLevel : 1f;
    public int PendingLevelUpChoices { get; private set; }

    public WeaponInstance[] WeaponSlots { get; } = new WeaponInstance[WeaponSlotCount];
    public UpgradeData[] TalismanSlots { get; } = new UpgradeData[TalismanSlotCount];

    /// <summary>Modifiers from talismans; applied to all projectiles.</summary>
    public List<IProjectileModifier> GlobalProjectileModifiers { get; } = new();

    private float _attackCooldown;
    private Vector2 _lastAimDirection = Vector2.Right;
    private float _contactDamageCooldown;
    private float _cooldownMultiplier = 1f;
    private float _damageMultiplier = 1f;
    private float _forceMultiplier = 1f;
    private RunManager _runManager;

    public override void _Ready()
    {
        AddToGroup("player");
        MaxHealth = BaseMaxHealth;
        Health = MaxHealth;
        _runManager = GetNode<RunManager>("/root/RunManager");

        _runManager.RunStarted += OnRunStarted;

        var gameFeel = GetNodeOrNull<GameFeel>("/root/GameFeel");
        var camera = GetNodeOrNull<Camera2D>("Camera2D");
        if (gameFeel != null && camera != null)
            gameFeel.SetCamera(camera);

        InitializeWeaponSlots();
        RecalculateTalismanStats();
    }

    public override void _ExitTree()
    {
        if (_runManager != null)
        {
            _runManager.RunStarted -= OnRunStarted;
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_runManager.State != RunState.Playing) return;

        float dt = (float)delta;
        HandleMovement();
        HandleWeapons(dt);
        HandleContactDamage(dt);
        MoveAndSlide();
    }

    public override void _Draw()
    {
        DrawCircle(Vector2.Zero, 14f, Colors.DodgerBlue);
    }

    private void OnRunStarted()
    {
        Health = MaxHealth;
        _contactDamageCooldown = 0f;
    }

    private void InitializeWeaponSlots()
    {
        // Slot 0: Pulse Shot — simple push weapon, immediate feel
        if (ProjectileScene != null)
        {
            WeaponSlots[0] = new WeaponInstance
            {
                ProjectileScene = ProjectileScene,
                Shape = WeaponShapeType.Projectile,
                ForceMode = ForceApplicationMode.Directional,
                BaseDamage = 10f,
                AttackInterval = 0.5f,
                KnockbackForce = 300f,
                ForceType = ForceType.Push,
                ProjectileColor = Colors.White,
                ProjectileScale = 1f
            };
        }
    }

    private void RecalculateTalismanStats()
    {
        _damageMultiplier = 1f;
        _forceMultiplier = 1f;
        _cooldownMultiplier = 1f;
        MagnetRangeBonus = 0f;
        float healthBonus = 0f;

        foreach (var talisman in TalismanSlots)
        {
            if (talisman == null) continue;
            _damageMultiplier *= talisman.DamageMultiplier;
            _forceMultiplier *= talisman.ForceMultiplier;
            _cooldownMultiplier *= talisman.CooldownMultiplier;
            MagnetRangeBonus += talisman.MagnetRangeBonus;
            healthBonus += talisman.MaxHealthBonus;
        }

        MaxHealth = BaseMaxHealth + healthBonus;
        if (Health > MaxHealth) Health = MaxHealth;
    }

    private void HandleMovement()
    {
        Vector2 input = Input.GetVector("move_left", "move_right", "move_up", "move_down");
        if (input.LengthSquared() > 0.01f)
            _lastAimDirection = input.Normalized();
        Velocity = input.Normalized() * MoveSpeed;
    }

    private void HandleWeapons(float delta)
    {
        for (int i = 0; i < WeaponSlotCount; i++)
        {
            var weapon = WeaponSlots[i];
            if (weapon == null) continue;

            weapon.Tick(delta, _cooldownMultiplier);
            if (weapon.CanFire)
            {
                weapon.Fire(this, GlobalPosition, GetAimDirection().Angle(), _damageMultiplier, _forceMultiplier, _cooldownMultiplier, GlobalProjectileModifiers);
            }
        }
    }

    private void HandleContactDamage(float delta)
    {
        _contactDamageCooldown -= delta;

        for (int i = 0; i < GetSlideCollisionCount(); i++)
        {
            var collision = GetSlideCollision(i);
            var body = collision.GetCollider() as Node2D;
            if (body?.IsInGroup("enemy") == true && _contactDamageCooldown <= 0f)
            {
                TakeDamage(ContactDamage, body.GlobalPosition);
                _contactDamageCooldown = ContactDamageCooldown;
                break;
            }
        }
    }

    public void TakeDamage(float amount, Vector2 sourcePosition, Node2D source = null)
    {
        Health -= amount;
        if (Health <= 0f)
        {
            Health = 0f;
            _runManager.OnPlayerDied();
        }
    }

    public void CollectXP(float amount)
    {
        XP += amount;

        while (XP >= XPToNextLevel)
        {
            XP -= XPToNextLevel;
            Level++;
            PendingLevelUpChoices++;
        }

        if (PendingLevelUpChoices > 0 && _runManager.State == RunState.Playing)
        {
            _runManager.RequestLevelUpChoice();
        }
    }

    /// <summary>
    /// Call when player made a level-up choice. Decrements pending and may trigger next choice.
    /// </summary>
    public void OnLevelUpChoiceMade()
    {
        PendingLevelUpChoices--;
        if (PendingLevelUpChoices > 0)
        {
            _runManager.RequestLevelUpChoice();
        }
    }

    public void ApplyUpgrade(UpgradeData upgrade)
    {
        if (upgrade == null) return;

        if (upgrade.Type == UpgradeType.Weapon && upgrade.WeaponScene != null)
        {
            int slot = upgrade.WeaponSlotIndex >= 0
                ? Mathf.Clamp(upgrade.WeaponSlotIndex, 0, WeaponSlotCount - 1)
                : FindFirstEmptyWeaponSlot();
            if (slot >= 0 && WeaponSlots[slot] == null)
            {
                var weapon = new WeaponInstance
                {
                    UpgradeId = upgrade.Id,
                    ProjectileScene = upgrade.WeaponScene,
                    Shape = upgrade.WeaponShape,
                    BaseDamage = upgrade.WeaponBaseDamage,
                    AttackInterval = upgrade.WeaponAttackInterval,
                    KnockbackForce = upgrade.WeaponKnockbackForce,
                    ForceType = upgrade.WeaponForceType,
                    ProjectileColor = upgrade.WeaponProjectileColor,
                    ProjectileScale = upgrade.WeaponProjectileScale,
                    BeamLength = upgrade.WeaponBeamLength,
                    BeamWidth = upgrade.WeaponBeamWidth,
                    AreaRadius = upgrade.WeaponAreaRadius,
                    ShockwaveMaxRadius = upgrade.WeaponShockwaveMaxRadius,
                    ShockwaveExpandDuration = upgrade.WeaponShockwaveExpandDuration,
                    MineArmTime = upgrade.WeaponMineArmTime,
                    MineBlastRadius = upgrade.WeaponMineBlastRadius,
                    MinePlaceDistance = upgrade.WeaponMinePlaceDistance,
                    OrbitRadius = upgrade.WeaponOrbitRadius,
                    OrbitBladeCount = upgrade.WeaponOrbitBladeCount,
                    OrbitBladeHitRadius = upgrade.WeaponOrbitBladeHitRadius,
                    OrbitAngularSpeed = upgrade.WeaponOrbitAngularSpeed,
                    ForceMode = upgrade.WeaponForceApplicationMode
                };
                if (upgrade.WeaponModifierBounceCount > 0)
                {
                    int maxBounces = upgrade.WeaponModifierBounceCount;
                    float bounceScale = upgrade.WeaponBounceKnockbackScalePerHit > 1.001f
                        ? upgrade.WeaponBounceKnockbackScalePerHit
                        : 1f;
                    weapon.Modifiers.Add(new BounceModifier(maxBounces, bounceScale));
                    if (upgrade.WeaponModifierExplodeOnFinalBounce)
                        weapon.Modifiers.Add(new ExplodeOnFinalBounceModifier(maxBounces));
                }
                if (upgrade.WeaponModifierSplitCount >= 2)
                    weapon.Modifiers.Add(new SplitOnHitModifier(upgrade.WeaponModifierSplitAngle, upgrade.WeaponModifierSplitCount));
                WeaponSlots[slot] = weapon;
            }
        }
        else if (upgrade.Type == UpgradeType.Talisman)
        {
            for (int i = 0; i < TalismanSlotCount; i++)
            {
                if (TalismanSlots[i] == null)
                {
                    TalismanSlots[i] = upgrade;
                    if (!string.IsNullOrEmpty(upgrade.ModifierId))
                    {
                        var mod = ModifierFactory.Create(upgrade.ModifierId);
                        if (mod != null) GlobalProjectileModifiers.Add(mod);
                    }
                    RecalculateTalismanStats();
                    break;
                }
            }
        }
    }

    public bool CanEquipMoreTalismans => System.Array.IndexOf(TalismanSlots, null) >= 0;

    public bool CanEquipMoreWeapons => FindFirstEmptyWeaponSlot() >= 0;

    private int FindFirstEmptyWeaponSlot()
    {
        for (int i = 0; i < WeaponSlotCount; i++)
        {
            if (WeaponSlots[i] == null) return i;
        }
        return -1;
    }

    protected virtual Vector2 GetAimDirection()
    {
        return _lastAimDirection;
    }

    public static float GetXPForLevel(int level)
    {
        return 5f + level * 3f;
    }
}

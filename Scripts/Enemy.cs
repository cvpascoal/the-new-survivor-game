using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Basic enemy that moves toward the player, takes damage, and drops XP on death.
/// Implements force system: Mass affects knockback (lighter = more, heavier = less).
/// </summary>
public partial class Enemy : CharacterBody2D, IForceReceiver, IDamageable
{
    [Export] public float MoveSpeed { get; set; } = 80f;
    /// <summary>
    /// How fast knockback velocity decays toward zero (units per second).
    /// ~300 = hit knocks for ~1 sec before enemy resumes chasing.
    /// </summary>
    [Export] public float ForceDecay { get; set; } = 300f;
    [Export] public float MaxHealth { get; set; } = 20f;
    [Export] public float XPValue { get; set; } = 1f;
    [Export] public PackedScene XPOrbScene { get; set; }

    /// <summary>
    /// Mass affects force response. Lighter = more knockback, heavier = less.
    /// </summary>
    [Export] public float Mass { get; set; } = ForceConstants.DefaultEnemyMass;

    private float _health;
    private float _hitFlash;
    private Vector2 _forceVelocity;
    private Node2D _player;

    public bool IsAlive => _health > 0f;

    public override void _Ready()
    {
        AddToGroup("enemy");
        _health = MaxHealth;
        _player = GetTree().GetFirstNodeInGroup("player") as Node2D;

        if (XPOrbScene == null)
        {
            XPOrbScene = GD.Load<PackedScene>("res://Scenes/XPOrb.tscn");
        }
    }

    /// <summary>
    /// Call before adding to tree so _Ready uses correct MaxHealth.
    /// </summary>
    public void ApplyArchetype(EnemyArchetype archetype)
    {
        switch (archetype)
        {
            case EnemyArchetype.Brute:
                MaxHealth = 45f;
                Mass = 2.2f;
                MoveSpeed = 55f;
                XPValue = 2f;
                break;
            case EnemyArchetype.Swift:
                MaxHealth = 12f;
                Mass = 0.45f;
                MoveSpeed = 130f;
                XPValue = 1f;
                break;
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;

        Vector2 moveDir = Vector2.Zero;
        if (_player != null && IsInstanceValid(_player))
        {
            moveDir = (_player.GlobalPosition - GlobalPosition).Normalized();
        }

        _forceVelocity = _forceVelocity.MoveToward(Vector2.Zero, ForceDecay * dt);
        Velocity = moveDir * MoveSpeed + _forceVelocity;

        MoveAndSlide();
    }

    public void ApplyForce(ForceImpulse impulse)
    {
        Vector2 delta = impulse.GetVelocityDelta(Mass);
        _forceVelocity += delta;
    }

    public void TakeDamage(float amount, Vector2 sourcePosition, Node2D source = null)
    {
        _health -= amount;
        _hitFlash = 1f;
        QueueRedraw();
        if (_health <= 0f)
        {
            Die(source);
        }
    }

    private void Die(Node2D killer)
    {
        DeathBurstVisual.Spawn(this, GlobalPosition);

        var combatEvents = GetTree().Root.GetNodeOrNull<CombatEvents>("/root/CombatEvents");
        combatEvents?.EmitKill(killer, this);

        SpawnXP();
        QueueFree();
    }

    private void SpawnXP()
    {
        if (XPOrbScene == null) return;

        var orb = XPOrbScene.Instantiate<XPOrb>();
        if (orb == null) return;

        orb.GlobalPosition = GlobalPosition;
        orb.Value = XPValue;
        GetTree().CurrentScene.AddChild(orb);
    }

    public override void _Draw()
    {
        Color c = Mass > 1.5f ? Colors.DarkRed : Mass < 0.6f ? Colors.Yellow : Colors.OrangeRed;
        if (_hitFlash > 0f)
            c = c.Lerp(Colors.White, _hitFlash * 0.55f);
        float r = Mass > 1.5f ? 14f : Mass < 0.6f ? 9f : 12f;
        DrawCircle(Vector2.Zero, r, c);
    }
}

using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Shared damage + force for any weapon shape.
/// Directional: push along direction; pull toward hit position along (hit - enemy).
/// Radial: push away from center; pull toward center.
/// </summary>
public static class WeaponDamageHelper
{
    public static void ApplyDamageAndForce(
        Node2D source,
        Node2D enemy,
        Vector2 hitPosition,
        Vector2 direction,
        float damage,
        float knockbackForce,
        ForceType forceType,
        ForceApplicationMode applicationMode = ForceApplicationMode.Directional,
        Vector2? radialCenter = null)
    {
        if (enemy is IDamageable damageable)
            damageable.TakeDamage(damage, hitPosition, source);

        if (enemy is not IForceReceiver forceReceiver) goto EmitHit;

        Vector2 center = radialCenter ?? hitPosition;
        Vector2 forceDir;

        if (applicationMode == ForceApplicationMode.Radial)
        {
            var toEnemy = enemy.GlobalPosition - center;
            var radialOut = toEnemy.LengthSquared() > 0.01f ? toEnemy.Normalized() : Vector2.Right;
            forceDir = forceType == ForceType.Push ? radialOut : -radialOut;
        }
        else if (applicationMode == ForceApplicationMode.Tangential)
        {
            forceDir = direction;
            if (forceDir.LengthSquared() < 0.01f) forceDir = Vector2.Right;
            if (forceType == ForceType.Pull) forceDir = -forceDir;
        }
        else
        {
            forceDir = forceType == ForceType.Pull
                ? (hitPosition - enemy.GlobalPosition).Normalized()
                : direction;
            if (forceDir.LengthSquared() < 0.01f) forceDir = Vector2.Right;
        }

        var impulse = forceType == ForceType.Pull
            ? ForceImpulse.Pull(forceDir, knockbackForce, hitPosition)
            : ForceImpulse.Push(forceDir, knockbackForce, hitPosition);
        forceReceiver.ApplyForce(impulse);

    EmitHit:
        var combatEvents = source.GetTree().Root.GetNodeOrNull<CombatEvents>("/root/CombatEvents");
        combatEvents?.EmitHit(source, enemy, damage);

        Vector2 outDir = enemy.GlobalPosition - hitPosition;
        if (outDir.LengthSquared() < 4f)
            outDir = direction.LengthSquared() > 0.01f ? direction : Vector2.Right;
        else
            outDir = outDir.Normalized();
        HitImpactVisual.Spawn(source, hitPosition, outDir, damage);
    }
}

using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// On enemy hit, applies an additional impulse in the opposite force type (push→pull or pull→pull).
/// Creates a brief "tug" or reversal effect. Does not consume hit.
/// </summary>
public class ForceInversionModifier : IProjectileModifier
{
    public float InvertedForceMultiplier { get; }

    public ForceInversionModifier(float invertedForceMultiplier = 0.5f)
    {
        InvertedForceMultiplier = invertedForceMultiplier;
    }

    public bool OnHit(Projectile projectile, ProjectileHitContext context)
    {
        if (context.Kind != ProjectileHitKind.Enemy) return false;
        if (context.Target is not IForceReceiver receiver) return false;

        float magnitude = projectile.KnockbackForce * InvertedForceMultiplier;
        var dir = (context.Target.GlobalPosition - context.Position).Normalized();
        if (dir.LengthSquared() < 0.01f) dir = Vector2.Right;

        var invertedType = projectile.ForceType == ForceType.Push ? ForceType.Pull : ForceType.Push;
        var impulse = invertedType == ForceType.Pull
            ? ForceImpulse.Pull(-dir, magnitude, context.Position)  // Pull toward impact
            : ForceImpulse.Push(dir, magnitude, context.Position);  // Push away from impact

        receiver.ApplyForce(impulse);
        return false;
    }
}

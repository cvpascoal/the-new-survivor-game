# Modifier behavior by shape (generic routing)

No per-weapon pairs: **shape category** + **modifier type** via `ModifierShapeRouter` and `ChainLightningUtility`.

## Chain Lightning

| Shape | Behavior |
|--------|----------|
| **Projectile** | From impact point; excludes primary target. |
| **Beam** | From beam midpoint; excludes enemies already hit by the sweep. |
| **Area** | From field center each tick; excludes enemies inside the zone (arcs to outer pack). |
| **Shockwave** | Once per wave, from first enemy touched by the ring. |
| **Mine** | From blast center; excludes none (full radial chain). |

## Bounce

| Shape | Behavior |
|--------|----------|
| **Projectile** | Reflect velocity; optional `KnockbackScalePerBounce` (Ricochet Disk). |
| **Beam** | Echo beam: delayed second sweep, narrower, ~50% damage. |
| **Mine** | One random **placement hop** when armed (not a wall bounce). |
| **Area / Shockwave** | No default bounce (no traveling body). |

## Split (Scatter)

| Shape | Behavior |
|--------|----------|
| **Projectile** | Fan of child projectiles on hit. |
| **Beam** | Fan of simultaneous beam pulses (uses `SplitOnHitModifier` angles/count). |

## Orbit

| Modifier | Behavior |
|----------|-----------|
| **Chain** | From **blade contact point**; excludes the enemy struck so arcs jump to nearby foes (unlike projectile, which excludes from **impact** on a moving shot). |
| **Bounce** | **Inner echo ring** — half-damage blades on a smaller radius, phase-offset (not wall bounce). |
| **Split** | **+N blades** (`ChildCount` from `SplitOnHitModifier`) around the orbit. |

## Force profiles

- **Directional** — default for projectiles & beams (push along travel / pull toward impact).
- **Radial** — shockwaves, singularity field, mines (push/pull from center).
- **Tangential** — orbit blades (push along spin direction).

See `ForceApplicationMode` and `WeaponDamageHelper`.

# Mirefang VFX — Unity Integration Checklist

Status: wiring guide for the source components. Not yet executed in Unity; the production Mirefang prefab and authored effect prefabs are still required.

## 1. Create the effect prefabs

Create original URP ParticleSystem prefabs and place them in the Mirefang VFX art folder. Register these exact keys in `MysteryWorldsVfxPool`:

| Key | Suggested prefab | Attachment |
|---|---|---|
| `mirefang.tail-charge` | `PF_VFX_MF_TailCharge` | Tail paddle joint |
| `mirefang.charge-ripple` | `PF_VFX_MF_ChargeRipple` | Water impact anchor |
| `mirefang.left-current` | `PF_VFX_MF_LeftCurrent` | Left sweep anchor |
| `mirefang.right-current` | `PF_VFX_MF_RightCurrent` | Right sweep anchor |
| `mirefang.marshbreaker-pulse` | `PF_VFX_MF_MarshbreakerPulse` | Water impact anchor |

Each prefab must contain one or more ParticleSystem components. Use short-lived effects; avoid looping systems unless they are explicitly stopped by a controller. Keep mobile particle counts low and avoid particle lights, collision, trails, and noise by default.

## 2. Add the shared pool

1. Add `MysteryWorldsVfxPool` to a dedicated VFX manager object in the creature prefab or scene.
2. Add the five effect definitions above and assign their authored prefabs.
3. Start with per-effect instance caps of 1–2 and a global active cap of 8 for this creature.
4. Keep effect prefabs disabled from gameplay logic; only the pool should spawn/play them.
5. Ensure the pool remains available while the creature's animation events run.

## 3. Add the animation-event relay

1. Add `MysteryWorldsVfxAnimationEventRelay` to the animated Mirefang root.
2. Assign the pool, tail joint, water impact point, and left/right current anchors.
3. Add animation events to the artist-authored clips using these exact function names:
   - `Vfx_TailCharge` in `MF_Tail_Charge`
   - `Vfx_LeftCurrent` in `MF_Tail_Sweep_L`
   - `Vfx_RightCurrent` in `MF_Tail_Sweep_R`
   - `Vfx_MarshbreakerPulse` in `MF_Marshbreaker_Pulse`
4. Place each event at the visual release frame, not merely at the start of the clip.
5. Do not use VFX events to apply damage, knockback, hit detection, reward unlocks, or state transitions.

## 4. Validation

- Missing pool, anchor, key, or prefab must skip only the visual effect.
- Run each clip repeatedly and confirm pooled instances return after particles finish.
- Confirm attached tail effects follow the joint and water rings remain on the water plane.
- Confirm left and right currents are distinct and do not obstruct the camera.
- Test mobile tier on the target Android device and record frame-time and overdraw.
- If the water anchor is not over water, the gameplay system should suppress the ripple event; do not create a fake water surface.

## Current blockers

The source bridge and pool exist in the feature branch, but no production Mirefang prefab, tail rig, authored effect prefabs, animation clips, Unity compile, or Android performance capture has been verified. Do not mark this VFX set complete until all validation checks pass.

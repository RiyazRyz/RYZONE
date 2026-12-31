# MYSTERY WORLDS — Original Hero Hair & Cloth Secondary Motion Pipeline

## Status
This is a production specification only. It does not create hair, cloth, physics, animations, or a character asset. Use only the approved original hero design and independently authored or correctly licensed source assets.

## 1. Motion design principles
- Secondary motion must support the hero's movement, not distract from gameplay.
- Hair and loose cloth should react with restrained follow-through, damping, and settling.
- The face, hands, navigation instrument, and important gameplay silhouettes must remain visible.
- Avoid exaggerated swinging, clipping, jitter, or motion that continues after the character stops.
- Core movement must remain readable when secondary simulation is disabled.

## 2. Hair authoring
- Build a stable scalp/base mesh and separate the hair into sensible movement groups.
- Keep hair geometry away from eyelids, eyes, mouth, neck, and shoulder intersections.
- Use a small number of secondary-motion bones for selected locks or ponytail sections where practical.
- Weight hair roots firmly to the head; progressively soften weights toward moving tips.
- Avoid excessive transparent cards and overdraw; validate from the actual third-person camera distance.
- Provide a static or baked fallback for low graphics tiers.

## 3. Cloth authoring
- Main jacket, trousers, gloves, and fitted garments should primarily use stable skinning.
- Simulate only selected loose parts such as the short mantle or a free fabric flap.
- Keep seams, straps, sash attachments, and hard fasteners constrained so they do not detach or pass through the body.
- Define cloth constraints and collision proxies conservatively; avoid relying on detailed per-bone collision meshes.
- Check self-intersection and body clipping during idle, walk, run, jump, land, turn, and ability animations.
- Provide a low-cost bone-driven or baked fallback when simulation is unavailable or too expensive.

## 4. Simulation and stability
- Start with low-amplitude motion and increase only after visual review.
- Tune stiffness, damping, gravity influence, and motion limits against the actual animation set.
- Ensure the system resets or settles correctly after teleport, respawn, scene load, and animation state changes.
- Avoid unstable behaviour when frame rate varies or the device is under load.
- Do not allow simulated parts to affect gameplay collision or hit detection unless explicitly designed and tested.
- Prefer deterministic, bounded motion; disable or simplify secondary motion when performance or stability degrades.

## 5. Unity implementation choices
- Select the secondary-motion implementation only after checking the exact Unity version, render pipeline, platform support, and licence.
- Use Unity-supported cloth features only where their current platform behaviour is verified; do not assume every editor feature behaves identically on Android.
- Bone-driven secondary motion is the preferred fallback for predictable mobile performance.
- Keep simulation components on clearly named objects and expose per-tier enable/disable settings.
- Do not add a third-party physics package until its source, licence, maintenance status, and Android compatibility are reviewed.

## 6. Suggested quality tiers
| Tier | Hair | Loose cloth |
|---|---|---|
| High | Limited bone-driven tip motion; optional verified simulation | Selected mantle/flap simulation if stable |
| Balanced | Reduced bone count and motion amplitude | Bone-driven mantle with reduced update cost |
| Low | Static or minimal bone motion | Baked or static cloth pose |

These are design targets, not measured device performance guarantees. Final settings must be profiled on the target Android device.

## 7. Validation matrix
Test each configuration with:
- Idle: subtle motion settles without continuous oscillation.
- Walk and run: hair and fabric follow movement without clipping.
- Jump and land: no sudden stretch, pop, or penetration.
- Turn and stop: motion damps naturally and does not keep swinging.
- Ability action: effects and hands remain visible.
- Camera close-up and gameplay distance: no distracting intersections or transparent overdraw.
- Frame-rate variation: no explosive motion, jitter, or unstable settling.
- Respawn and scene reload: simulation returns to a valid pose.

Record device model, OS, Unity version, graphics tier, average and worst frame-time, memory, thermal behaviour, and visual defects.

## 8. Acceptance checklist
- [ ] Approved original hair and garment designs.
- [ ] Hair groups and cloth panels documented.
- [ ] Stable skinning and weights reviewed.
- [ ] Secondary-motion setup uses verified platform-supported components.
- [ ] Collision and clipping reviewed across the full animation set.
- [ ] High, Balanced, and Low fallbacks configured.
- [ ] Frame-rate variation and scene lifecycle tested.
- [ ] Android performance evidence recorded.
- [ ] External tools/assets and licences recorded.

## Current project reality
No production hair or cloth assets, simulation setup, or Android performance evidence are included by this document. All acceptance items remain open until implementation and testing are completed.
# MYSTERY WORLDS — HD 3D Graphics & VFX Acceptance Standard

Status: production requirement and measurable acceptance contract. This document is not a claim that HD models, textures, VFX prefabs, scenes, or Android builds already exist.

## Visual target

Create an original, high-end realistic 3D adventure presentation for Android. The target is premium visual quality, not imitation of another game's assets or recognizable art direction. All 15 Level 1 steps and later worlds must follow this standard.

## 1. Character and creature assets

Every Avatar and creature asset must include:
- A clean, production topology mesh with authored silhouette and no placeholder primitives.
- A complete UV layout with no unintended overlaps; seams placed away from prominent camera views.
- PBR material maps appropriate to the surface: Base Color, Normal, Metallic, Roughness/Smoothness, and Ambient Occlusion where useful.
- Consistent real-world scale, correct pivot/origin, and documented forward/up axes.
- A humanoid or creature rig suited to its anatomy, validated skin weights, and authored animation clips.
- LOD0/LOD1/LOD2 meshes with controlled silhouette loss; use a simplified collision representation separate from the render mesh.
- Mobile texture variants and compression settings; retain high-resolution source maps outside the runtime build where practical.

Do not label a creature production-ready until its model, materials, rig, skinning, animation clips, prefab, and import audit are all present.

## 2. Environment and static scenery

- Build original terrain, rocks, trees, plants, water surfaces, and props with PBR materials and coherent scale.
- Background foliage, clouds, hills, mountains, and static props must remain still; only the Avatar, creatures, water, and authored VFX may move.
- Use LODs, occlusion culling, baked lighting where appropriate, and controlled material variety.
- No temples, mosques, churches, shrines, religious symbols, worship-place silhouettes, or structures/shapes resembling places of worship anywhere in the world.
- Avoid dense transparent foliage and excessive real-time shadow casters on mobile.

## 3. Lighting and rendering

- Unity Universal Render Pipeline (URP) is the mobile rendering baseline.
- Use physically plausible material response, a deliberate key/fill/rim-light approach, and baked or mixed lighting for static environments where appropriate.
- Real-time shadows must be limited to selected gameplay-critical objects and tested on target Android hardware.
- Reflections must use mobile-appropriate probes or simplified alternatives; do not rely on desktop-only rendering features.
- Keep post-processing restrained: tone mapping, color grading, and subtle bloom only when performance and readability allow.
- No harsh full-screen flashes, camera-obscuring effects, or rapidly strobing light.

## 4. VFX production quality

Every effect must be an original, authored prefab using URP-compatible shaders and Particle Systems or a justified lightweight alternative.
- Distinct visual identity for each creature's charge, attack, impact, and victory effects.
- Distinct, readable Avatar power cast/impact/landing, puzzle feedback, portal transition, co-op heal, and Golden Egg reveal/reward effects.
- Use authored anchors on the relevant rig; keep effects localized to the action.
- Use pooling, per-effect instance caps, short lifetimes, low transparent overdraw, and bounded particle counts.
- No firearm-like muzzle flashes, weapon replicas, gore, or effects that obscure gameplay targets.
- VFX are cosmetic only; combat, damage, lives, unlocks, and rewards remain controlled by gameplay code.
- The Golden Egg is the ordinary Level 1 final reward. Monthly special rewards remain future-only and must not be implemented now.

## 5. Android quality tiers

Create and validate three explicit runtime tiers. These are targets to profile, not guaranteed frame rates.

| Setting | High | Balanced | Performance |
|---|---|---|---|
| Render scale | 1.0 | 0.9–1.0 | 0.75–0.9 |
| Shadows | Selected real-time + baked | Reduced distance/casters | Mostly baked or off |
| Texture quality | High supported mobile tier | Medium | Reduced memory tier |
| VFX budget | Full authored mobile budget | Reduced emission/count | Minimal essential cues |
| Post-processing | Restrained full mobile set | Reduced | Minimal/off |
| LOD | Highest practical distance | Earlier LOD transitions | Aggressive LOD transitions |

All tiers must preserve readable silhouettes, gameplay cues, and safe progression. Never silently drop essential hit, puzzle, or reward feedback.

## 6. Performance and device acceptance

Measure on the actual target Android device; Editor/Game view performance is not device evidence.
Record:
- Device model, Android version, Unity version, URP version, build configuration, and selected quality tier.
- Median and 1% low frame rate during a repeatable creature encounter and VFX-heavy sequence.
- CPU/GPU frame time, memory use, thermal behavior during a sustained session, and load time.
- Particle counts, transparent overdraw, draw calls/batches, shader variants, and texture memory.
- Screenshots/video from gameplay camera distance and close-up for every creature/effect family.

A scene is accepted only when it compiles, has no missing references, passes the relevant Editor audits, and is reviewed on target Android hardware. Record failures as pending; do not mark them complete based on a design document or generated preview.

## 7. Level 1 — 15-step visual acceptance

- Steps 1–14: each creature must have its own original HD model/material/rig/animation package and its own four VFX identities (charge, attack, impact, victory).
- Step 15: the Golden Egg must have its own authored model/material and reveal/reward VFX.
- All 15 steps must use the same scene-quality, camera-readability, lighting, and mobile-performance acceptance gates.
- Do not use placeholder cubes, untextured greyboxes, stock-looking stand-ins, or copied game assets as final content.

## 8. Production sequence and honest status

1. Lock this standard and the existing VFX event registry.
2. Complete and validate one creature end-to-end as the reference-quality asset pipeline.
3. Apply the verified pipeline to the remaining 13 creatures.
4. Complete the Avatar and shared world/environment asset packages.
5. Author and register all creature, Avatar, puzzle, portal, co-op, and Egg VFX prefabs.
6. Assemble the actual Unity scenes and connect all serialized references.
7. Run Editor audits and Unity compilation; fix every blocking issue.
8. Build Android High/Balanced/Performance tiers and profile them on the target device.
9. Mark each step complete only with asset, scene, test, and device evidence.

Current boundary: source scripts and authoring specifications exist in the repository, but the final HD creature/Avatar assets, production VFX prefabs, complete scenes, Unity test results, and device performance captures are not yet verified.
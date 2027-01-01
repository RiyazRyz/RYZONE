# MYSTERY WORLDS — Original Hero Avatar Production & Import Acceptance

Status: PRODUCTION SPECIFICATION ONLY — no finished Avatar model, textures, rig, animation clips, prefab, scene, or APK is included by this document.

Target project: Unity 6000.3.0f1, URP 17.3.0  
Target platform: Android mobile  
Scope: one original, non-licensed player Hero Avatar for Level 1.

## 1. Originality and visual direction

Create an original, believable adventure-game human character. Do not reproduce or closely imitate any identifiable character, costume, face, silhouette, animation, logo, or asset from PUBG, Free Fire, or another existing game.

The character must read clearly at mobile camera distance. Use natural anatomy, believable proportions, authored facial features, clean topology, physically based skin/fabric/leather/metal materials, and a coherent original outfit. Avoid exaggerated body proportions or sexualized styling. Keep the outfit practical for exploration across forest, swamp, rocky pass, cliffside, and shallow/deep-water areas.

Global world-art restriction: no temples, mosques, churches, shrines, religious symbols, worship-place silhouettes, or structures resembling places of worship may appear on the Avatar, clothing, accessories, props, or in any associated presentation scene.

## 2. Required deliverables

The Avatar is not production-ready until all of the following source assets are supplied and reviewed:

- Editable high-quality source project (Blender or another documented DCC format).
- Clean game-ready humanoid mesh with documented topology and scale.
- Separate, named mesh parts where useful: body, head, hair, upper/lower clothing, footwear, and accessories.
- UV-unwrapped low-poly game mesh; no overlapping UVs except documented mirrored/stacked regions.
- PBR texture set with documented colour space and channel packing: base colour, tangent-space normal, roughness, ambient occlusion; metallic only where physically justified.
- Rigged skeleton with a valid Unity Humanoid Avatar and documented bone naming/mapping.
- Skin weights checked through full motion range; no severe shoulder, elbow, wrist, hip, knee, ankle, neck, or facial deformation.
- Animator Controller and authored clips: Idle, Walk, Run, Start/Stop, Jump, Fall/Land, Turn, and non-graphic hit/knockback/recovery.
- Optional facial blendshapes only if authored and tested; they are not a blocker for first playable integration.
- Unity prefab with Animator, SkinnedMeshRenderer, colliders appropriate to the player controller, and documented references.
- At least two authored LOD levels plus a documented culling strategy; do not create fake LODs by duplicating the same mesh.
- Source/licence statement for every externally sourced component. Prefer original authored content.

## 3. Mobile review budgets (initial targets, not universal limits)

These are review thresholds for a first Android pass. They must be validated on the target device and may be adjusted after profiling:

| Area | Initial review target |
|---|---:|
| LOD0 hero mesh | 25k–45k triangles total |
| LOD1 | 12k–22k triangles |
| LOD2 | 4k–9k triangles |
| Material slots | 6 or fewer where practical |
| Skinning bones | 80 or fewer preferred |
| Texture sets | 2K maximum for the first mobile pass |
| Real-time character lights | Avoid per-character lights |
| Shadow casting | Main hero only, tuned for device |
| Animation | Reuse one Animator where possible; avoid unnecessary always-on layers |

Do not reduce quality blindly to hit a number. Measure frame time, memory, skinning cost, draw calls, overdraw, and thermal behaviour on the actual Android device.

## 4. Import and Unity setup

1. Import the authored model into the project under `Assets/MysteryWorlds/Art/Characters/Hero/Source/`.
2. Set model scale and axis conversion explicitly; record the chosen real-world height.
3. Configure Rig = Humanoid and run Configure Avatar. Confirm the Avatar is valid and human.
4. Import animation clips with consistent naming, root-motion policy, and loop settings.
5. Assign URP-compatible materials. Confirm base colour, normal map, roughness/smoothness conversion, and texture compression.
6. Build LOD0/LOD1/LOD2 from genuinely simplified meshes; set screen-relative transition heights after camera tests.
7. Create the prefab at `Assets/MysteryWorlds/Art/Characters/Hero/Prefabs/PF_MW_Hero.prefab`.
8. Connect the prefab to the existing player integration tool only after the authored prefab passes the audits.
9. Check capsule/collider fit, ground contact, slope movement, jump/landing, and camera clipping in a test scene.
10. Profile on the target Android phone. Record device model, OS, graphics API, resolution, quality tier, average/minimum FPS, frame time, and memory.

## 5. Existing project audit tools

Run these against the imported authored assets; they are structural checks, not visual certification:

- `MYSTERY WORLDS/Art Pipeline/Character Rig & Animation Audit`
- `MYSTERY WORLDS/Art Pipeline/Character Material Audit`
- `MYSTERY WORLDS/Art Pipeline/Hero Mobile LOD Audit`
- `MYSTERY WORLDS/Art Pipeline/HD Asset Intake Audit`
- `MYSTERY WORLDS/Art Pipeline/Scene Readiness Validator` after scene integration.

A structural pass does not prove realistic appearance, good skinning, natural animation, stable FPS, or successful Android deployment. Review the actual character in motion and on device.

## 6. Acceptance gate

Mark the Avatar COMPLETE only when all are true:

- Original model and source project are present in the repository.
- Game-ready mesh, UVs, PBR maps, rig, and required animation clips are imported.
- Humanoid Avatar is valid; no missing skin bones or severe deformation.
- Material audit and mobile LOD audit have been run and their reports retained.
- Prefab is integrated into a test scene with working movement and camera.
- Visual review confirms the character is readable and coherent in all five Level 1 environment lighting conditions.
- Android device profiling has been completed and documented.
- Asset provenance/licensing and the global non-religious art restriction have been checked.

## 7. Current completion statement

At the time this specification is added, the repository contains audit/authoring tools but no verified production Hero Avatar model or texture/animation package. This document does not create those assets and must not be reported as a completed playable Avatar.

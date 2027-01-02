# MYSTERY WORLDS — Level 1 Artist Delivery Specification

Status: handoff specification only. This document does not claim that any production asset has been delivered or approved.

## Purpose

Use this specification for original, properly licensed production art for the 14 Level 1 creatures and the Golden Egg reward. The CI preflight reads an external delivery folder; it does not import assets into Unity or approve quality or rights.

## Package layout

Create one folder for each exact ID below inside a single external delivery root:

```text
<delivery-root>/
  thornmaw-boar/
  mirefang-crocodile/
  canopy-prowler/
  venomcrest-serpent/
  stonehide-bear/
  webveil-spider/
  emberclaw-scorpion/
  mistfang-wolf/
  cliffstorm-eagle/
  rootbreaker-ram/
  deepwater-guardian/
  nightglass-panther/
  ironback-monitor/
  rock-titan/
  golden-egg/
```

Do not rename IDs. Keep source files, exports, Unity files, textures, and rights evidence within the matching package folder.

## Required contents in every package

- Editable native source project (for example .blend, .ma/.mb, .max, .ztl, or .abc).
- Non-empty production model export (.fbx, .glb, or .gltf).
- Unity prefab (.prefab), material (.mat), texture image(s), animation clip (.anim), and Animator Controller (.controller).
- `Licences/asset-provenance.json` containing truthful, verifiable creator/source, rights-holder, licence/permission, and source-file evidence. Never invent identities, licences, permissions, or hashes. If a field is unknown, resolve it with the creator before delivery rather than guessing.

The Golden Egg package must additionally include its reveal VFX prefab, named so it contains `VFX_GoldenEggReveal`. In the Unity project, the required final paths are:

- `Assets/MysteryWorlds/Art/Rewards/GoldenEgg/PF_GoldenEgg.prefab`
- `Assets/MysteryWorlds/Art/Rewards/GoldenEgg/VFX/VFX_GoldenEggReveal.prefab`

## Model and animation acceptance brief

For each creature, deliver an original, recognisable silhouette that matches its creature-specific art brief. The neutral-grey silhouette must read clearly before materials are applied. Provide clean production topology, complete UVs, authored PBR texture maps, sensible material assignments, a deformation-ready rig and skin weights, and a reviewed set of animation clips. The Unity prefab must contain the correct renderers, Animator/controller, colliders, and gameplay attachment points required by its creature-specific setup.

Animation review should cover the project's named states where appropriate: Idle, Walk, Run, Charge, Attack, Hit, Retreat, Turn_L, Turn_R, and Stagger. Creature-specific movement may vary; do not force unsuitable motion onto a creature simply to satisfy a checklist. Check loop continuity, foot/ground contact, deformation, clipping, and event timing in the actual imported clips.

For mobile readiness, provide appropriate LODs and collision meshes, use efficient texture sizes and material counts, and record triangle counts and texture dimensions. Final budgets must be agreed against the project's target device and measured in Unity; this document does not invent a universal polygon or texture budget.

## Global art-direction and gameplay constraints

- Original designs only; do not copy recognisable characters, creatures, or assets from other games or franchises.
- No temples, mosques, churches, shrines, religious symbols, worship-place silhouettes, or architecture resembling any place of worship anywhere in environments, props, backgrounds, or assets.
- No guns or gore. Creature encounters use the game's fantasy-power system.
- Keep background scenery static. Only the player/avatar, creatures, water, and authored VFX may animate.
- Preserve the established three-life player system.
- Rock Titan must retain its established original identity; do not substitute a different creature design.

## Evidence required with delivery

Include:
1. Editable source file and exported model.
2. Front, side, back, and three-quarter neutral-grey screenshots.
3. UV layout and texture-map previews with map names and dimensions.
4. Rig/bone and skin-weight review screenshots.
5. Animation contact sheet or short review captures for each delivered clip.
6. LOD/mesh statistics and collision-mesh evidence.
7. Unity prefab hierarchy and Inspector screenshots after import.
8. A completed provenance manifest with source/creator and licence evidence.

Screenshots support review but do not replace the underlying editable files or licence documents.

## Run the read-only preflight

From the repository root, point the script at the external delivery root:

```bash
python mystery-worlds/UnityProject/Tools/Blender/prepare_level1_artist_delivery.py \
  --delivery-root /path/to/level1-delivery \
  --write-report /path/outside/unity-assets/level1-delivery-report.json
```

The script reports package structure only. A pass means the required file categories and manifest files are present; it does not establish that the assets are valid, original, legally licensed, visually acceptable, correctly rigged, or usable in Unity.

## Approval sequence

1. Artist completes and signs off the editable source and delivery evidence.
2. Rights-holder/source and licence evidence are checked by a human reviewer.
3. Run the external delivery preflight and provenance/hash validator.
4. Import into the declared Unity version and run the creature, animation, VFX, and prefab Editor audits.
5. Perform scene, Play Mode, progression, save/resume, and mobile performance reviews.
6. Only after all required evidence is accepted may the production tracker be updated.

Never copy staging blockouts, sculpt starters, proxy meshes, empty prefabs, placeholder textures, or fabricated provenance files into production folders to make a gate pass.

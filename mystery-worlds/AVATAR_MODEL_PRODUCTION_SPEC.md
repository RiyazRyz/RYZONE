# MYSTERY WORLDS — Original Male & Female Avatar Production Specification

## Purpose
Create two original, game-ready human player avatars for MYSTERY WORLDS: one male-presenting and one female-presenting. Both must use the same gameplay skeleton, scale, animation contract, material pipeline, and avatar mount so either can be selected without changing gameplay code.

This document is a production specification, not a claim that the models have already been created.

## Art direction
- Semi-realistic, colorful, grounded fantasy-adventure style; readable on mid-range Android devices.
- Original silhouettes, faces, hairstyles, clothing, and accessories. Do not copy PUBG, Free Fire, or any other game's characters or assets.
- Neutral, welcoming explorer styling suitable for a broad audience.
- No religious buildings, worship-place silhouettes, religious symbols, or religious props.
- Keep both avatars age-appropriate and non-sexualized. Avoid exaggerated body proportions or revealing outfits.
- Male and female options are a choice of avatar presentation, not different gameplay classes or power levels.

## Shared technical contract
- Deliver editable Blender source (.blend) and Unity-ready FBX for each avatar.
- Unity scale: 1 unit = 1 metre; feet at world origin; character faces +Z.
- Neutral A-pose or T-pose, consistent across both models.
- One clean humanoid armature per model, compatible with Unity Humanoid retargeting.
- Skinned mesh with complete required humanoid bone weights; no detached or unweighted deforming parts.
- One UV set in the 0–1 range; sensible texel density and no unintended overlaps.
- PBR materials with packed or separately delivered texture maps; mobile-friendly texture budget (target 2K for the main character, with 1K variants if needed).
- Avoid excessive materials, transparent surfaces, tiny geometry, and expensive shader features.
- Include source textures and a brief asset manifest listing software/version, units, texture sizes, material names, and license/originality declaration.

## Model A — Male avatar
- Distinct original face, short-to-medium practical hairstyle, natural proportions, and clear facial readability.
- Layered explorer outfit: durable top, utility trousers, practical footwear, and restrained accessories.
- Clothing must be fully rigged and deform cleanly at shoulders, elbows, hips, knees, and ankles.
- No weapon props or real-world combat gear.

## Model B — Female avatar
- Distinct original face and hairstyle; do not simply reuse Model A's head with cosmetic changes.
- Practical explorer outfit with equivalent coverage, material quality, detail density, and silhouette readability to Model A.
- Natural proportions and comfortable footwear suitable for running, jumping, and climbing animations.
- Clothing must be fully rigged and deform cleanly at shoulders, elbows, hips, knees, and ankles.
- No weapon props or real-world combat gear.

## Animation and compatibility checks
Both models must pass the same tests:
1. Import as Humanoid in the target Unity version with no invalid or missing required bones.
2. Confirm Avatar is valid and SkinnedMeshRenderer is present.
3. Test idle, walk, run, jump, crouch, and basic interaction retargeting.
4. Inspect shoulder, elbow, wrist, hip, knee, and ankle deformation.
5. Confirm feet placement, forward direction, scale, collider fit, and avatar mount alignment.
6. Check materials and textures on a representative Android device; verify acceptable frame time and memory use.
7. Register each approved prefab with the existing avatar selection/spawn system only after validation.

## Suggested project paths
- Assets/Art/Characters/Player/Male/Source/
- Assets/Art/Characters/Player/Male/Textures/
- Assets/Art/Characters/Player/Male/Prefabs/
- Assets/Art/Characters/Player/Female/Source/
- Assets/Art/Characters/Player/Female/Textures/
- Assets/Art/Characters/Player/Female/Prefabs/

## Acceptance gate
A model is not complete merely because a Blender file or FBX exists. Each avatar is complete only after the source, FBX, textures, rig, Unity Humanoid validation, animation retargeting, Android visual/performance checks, and approved prefab registration have all passed. Record the evidence for each model separately.

## Current status
- Production Male model: NOT CREATED.
- Production Female model: NOT CREATED.
- Existing Unity avatar integration scripts: previously audited; see AVATAR_3D_MODEL_AUDIT.md.
- Unity import, animation, and Android tests: NOT RUN.
- Next production input: original model creation in Blender or supply of suitable original source models.
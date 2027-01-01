# MYSTERY WORLDS — Golden Egg Production Art Brief

**Reward ID:** `golden-egg`  
**Location:** Level 1, Step 15  
**Asset status:** Production art handoff only. No actual mesh, texture, prefab, animation, or VFX asset is claimed to exist.

## 1. Original shape and visual identity

Create an original, premium reward object: a slightly elongated egg with a gently asymmetrical crown, a softly flattened stable base, and a subtle three-layer shell construction. Its silhouette must remain unmistakably egg-shaped from front, side, and three-quarter views. Do not add religious symbols, crests, letters, logos, faces, or recognizable franchise motifs.

The shell should use a rich warm-gold base with restrained lighter gold edge variation and a few shallow, irregular mineral-like bands. These bands must be decorative material detail, not glyphs, runes, religious marks, or repeated ritual patterns. Keep the object elegant and readable rather than overloaded with spikes, jewels, or ornaments.

## 2. Mesh, UV, and PBR

- Supply a clean production mesh with controlled topology and smooth curvature.
- Provide UV0 without unintended overlap and suitable texel density.
- Author maps: `GE_Albedo`, `GE_Normal`, `GE_MetallicSmoothness`, and `GE_AO`.
- Use a URP-compatible PBR material: metallic gold with controlled smoothness; avoid mirror-like full-screen reflections.
- Provide sensible mesh bounds, normals, tangents, pivot at the base, and documented scale.
- Provide LODs appropriate for close reveal and normal gameplay camera distance.
- Supply a simple interaction collider separate from the render mesh.

## 3. Animation

Provide an original, subtle reveal animation clip named exactly `GE_Reveal`. The egg may rise slightly, settle, and make one restrained turn. It must not spin continuously or distract from UI. Provide an Animator Controller named `AC_GoldenEgg` with a clear reveal trigger and stable idle state. Keep the animation independent of background scenery.

## 4. Reveal VFX

Create a small URP-compatible effect prefab named `VFX_GoldenEggReveal`:
- A brief soft light pulse around the egg.
- A small number of slow, low-overdraw sparkles.
- No strobing, full-screen flash, heavy bloom, or camera-obscuring burst.
- No shapes resembling religious symbols, worship architecture, logos, or lettering.
- Pool or cap particle use and verify on target Android hardware.

A short original audio cue may accompany the reveal; it must be a project-owned or properly licensed asset.

## 5. Unity package and naming

Expected folder:
`Assets/MysteryWorlds/Art/Rewards/GoldenEgg/`

Suggested structure:
- `Models/GoldenEgg.fbx`
- `Prefabs/PF_GoldenEgg.prefab`
- `Materials/M_GoldenEgg.mat`
- `Textures/GE_Albedo.png`
- `Textures/GE_Normal.png`
- `Textures/GE_MetallicSmoothness.png`
- `Textures/GE_AO.png`
- `Animations/GE_Reveal.anim`
- `Animations/AC_GoldenEgg.controller`
- `VFX/VFX_GoldenEggReveal.prefab`

Use appropriate Unity importer settings and URP shader. Keep source art and licence/creator attribution in the project's asset provenance record.

## 6. Acceptance evidence

Before marking the egg production-ready, inspect:
1. Source model and front/side/three-quarter views.
2. UV layout and all four named texture maps.
3. Material response under the actual URP lighting setup.
4. Mesh bounds, pivot, collider, and LOD configuration.
5. Imported `GE_Reveal` clip and `AC_GoldenEgg` controller.
6. Reveal VFX prefab, particle budget, and missing-reference check.
7. Actual Step 15 scene integration and UI state wiring.
8. Unity Play Mode test after all 14 accepted creature victories.
9. One-time claim, retry, save/resume, and duplicate-callback tests.
10. Android device visual/performance evidence.

Do not treat a concept image, design brief, source-only check, or placeholder primitive as a finished 3D reward asset.

## 7. Global constraints

No worship-place architecture or symbols, no guns, no gore, and no monthly cash reward. Golden Egg is the ordinary Level 1 in-game reward, unlocked only after all 14 accepted creature victories.

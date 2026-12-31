# MYSTERY WORLDS — Mirefang HD Sculpt, Retopology & PBR Production Guide

Status: production specification only. No HD sculpt, retopology, UVs, texture images,
rig, or final Unity asset is created by this document.

## 1. Original silhouette lock
- Original swamp guardian quadruped; do not trace a real crocodile photo or any named game creature.
- Low broad torso, raised shoulder ridge, lower rear body, gently arched tapering tail.
- Three asymmetrical blunt crown fins; wide split brow shield; layered marsh-filter cheek frills.
- Broad short snout with rounded sensory pad; amber eyes; four wide mud-grip feet.
- Fan tail paddle with three rounded lobes and one central mineral channel.
- Irregular offset mineral scutes; paired shallow dorsal teal channels.
- No weapon-like spikes, oversized claws, gore, or copied franchise details.

## 2. Sculpt stages
1. Primary forms: torso, shoulder, hip, skull, jaw, limbs, tail.
2. Secondary forms: crown fins, brow shield, cheek frills, toe webbing, tail paddle.
3. Tertiary forms: restrained mineral pores, scute edge wear, subtle skin folds and mud-worn transitions.
4. Silhouette review: front, side, rear, top, and three-quarter views at both close and gameplay camera distances.
5. Retopology: clean quad-dominant deformation loops around jaw, shoulders, hips, elbows, knees, tail base, and frill roots.
6. Deformation test: bend tail and limbs; open jaw; rotate neck; confirm no pinching or detached plates.

## 3. Suggested mesh budgets (starting targets, profile after first Android test)
| Asset part | High-resolution sculpt target | In-game LOD0 target |
|---|---:|---:|
| Main body, head, limbs, tail | 1.5–3.0 million sculpt faces | 35k–55k triangles |
| Separate mineral plates and frills | 0.3–0.8 million sculpt faces | 8k–14k triangles |
| Eyes, mouth details, small accents | sculpt as needed | 1k–3k triangles |
| **Combined target** | artist-dependent | **44k–72k triangles** |

These are planning budgets, not verified performance limits. Reduce after profiling on the target Android device.

## 4. UV and texture plan
- Use one primary 4K texture set for the hero creature during authoring; create 2K/1K mobile variants after profiling.
- Keep consistent texel density; reserve UV space for face, eyes, crown fins, and tail paddle.
- Avoid tiny disconnected UV islands where they create visible seams.
- Bake high-to-low normal and ambient-occlusion maps after cage validation.
- Required maps: Base Color, Tangent Normal, Metallic, Roughness/Smoothness, Ambient Occlusion.
- Optional maps: packed mask (R=metallic, G=AO, B=detail mask), subtle emissive for teal channels only.
- No text, logos, symbols, or religious motifs in the textures.

## 5. Material identity
- Skin: dark peat olive-green, mostly matte, broad soft roughness variation.
- Mineral plates: deep blue-green, slightly harder surface, restrained edge wear.
- Belly: warm grey-olive, softer roughness and broad natural color variation.
- Power channels: muted teal emissive, readable but never neon-saturated.
- Eyes: amber iris with restrained wet highlight; no glowing oversized eyes.
- Teeth: small, rounded, stylized, non-graphic.

## 6. Rig and animation handoff
Required named bones / controls:
- root, pelvis, spine_01, spine_02, neck, head, jaw
- shoulder_L/R, upper_foreleg_L/R, lower_foreleg_L/R, forefoot_L/R
- upper_hindleg_L/R, lower_hindleg_L/R, hindfoot_L/R
- tail_01 through tail_06, tail_paddle
- crown_fin controls optional; cheek_frill_L/R optional

Required original clips:
- Idle_Breathe, Alert_Sense, Walk_Marsh, Run_Marsh, Swim_TailPropulsion
- RippleCharge_Tail, TwinCurrentSweep_Left, TwinCurrentSweep_Right
- MarshbreakerPulse_TailStrike, Hit_Recoil, Retreat, Defeat_NonGraphic

Animation rules:
- Only the creature, player avatar, and water may move in the environment.
- Tail power must have a clear wind-up and recovery; never remove the dodge window.
- Background vegetation, clouds, terrain, rocks, and props remain static.
- Defeat remains non-graphic.

## 7. Unity import and mobile validation
- Export a clean GLB/FBX with applied transforms, correct forward axis, named armature, and no hidden authoring objects.
- Import as a Generic rig unless a Humanoid retargeting need is proven; this creature is quadruped.
- Verify mesh bounds, normals, tangents, material slots, bone weights, root bone, and animation clip loop settings.
- Create LOD0/LOD1/LOD2; profile screen coverage before fixing reduction percentages.
- Use URP-compatible materials, compressed textures, mipmaps, and sensible shader variants.
- Test draw calls, overdraw, skinning cost, memory, and frame time on the actual Android target.
- Run the creature rig audit and a manual animation review; an audit alone cannot certify art quality.

## 8. Acceptance gate
Do not mark Mirefang as HD complete until all are present in the repository:
- authored high-resolution sculpt source
- clean retopologized production mesh
- UV layout and baked PBR texture maps
- valid quadruped rig and deformation evidence
- required animation clips
- Unity prefab with assigned combo component and authored VFX
- successful Unity import/compile and Android gameplay test evidence

## 9. Current truthful status
The current Blender generator still creates a primitive-based silhouette blockout only.
The Marshbreaker runtime code and optional animation/VFX hooks are committed, but have not
been compiled or tested in Unity. This guide is a handoff specification, not an HD asset.

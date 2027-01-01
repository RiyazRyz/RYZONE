# MYSTERY WORLDS — Creature Art Brief: Mirefang Crocodile

**Creature ID:** `mirefang-crocodile`  
**Level:** 1, Step 2  
**Unity destination:** `Assets/MysteryWorlds/Art/Characters/MirefangCrocodile/`  
**Status:** Design and production handoff only — no model, textures, rig, prefab, or animation is claimed to exist.

## 1. Original visual identity

Create an original, biologically plausible giant freshwater crocodilian encounter creature. Its identity is a broad, low-slung aquatic ambush animal with a distinctive layered crown of naturally grown mineralized osteoderm plates. It must read as a crocodilian from the normal mobile gameplay camera without resembling a known game creature.

- Long, muscular tail with believable taper and lateral swimming articulation; four short but powerful limbs with individually readable toes and claws.
- Broad flattened skull, long closed-mouth silhouette, strong jaw hinge, small raised eyes and nostrils placed naturally for a partly submerged animal.
- Irregular rows of thick, low, backward-swept osteoderm plates along the neck and back. These are organic skin structures, not spikes, weapons, armour, crowns, or religious shapes.
- Distinctive asymmetry in scale groupings, subtle scars only as healed surface variation (no injury depiction), layered belly scutes, and believable wet/dry skin transitions.
- Palette: deep swamp olive, muted charcoal, dark peat brown, and restrained warm ochre on selected scutes. Avoid neon body-wide glow and toy-like saturation.
- Readable silhouette at gameplay distance; preserve eye, jaw, limb, and tail readability at lower LODs.
- Defeat presentation is non-graphic: it withdraws into water or settles into a calm crystal-rest/dissolve state. No blood or injury detail.

## 2. Model, topology and material delivery

Deliver original editable source and Unity-importable files. Do not submit primitives, a greybox, screenshot-only art, or unlicensed downloaded models.

- Clean deformation-ready topology with named meshes, documented scale, and documented forward/up axes.
- Separate deforming regions for skull/jaw, neck, torso, limbs, tail and any flexible facial features.
- UV0 with controlled texel density and no unintended overlaps; seams should not cross prominent gameplay-camera surfaces where avoidable.
- PBR maps: Base Color, Tangent-Space Normal, Metallic/Smoothness workflow documented, and Ambient Occlusion where useful.
- Separate material assignments for wet/dry hide, osteoderm plates, claws, eyes and mouth interior. Keep shader count economical.
- LOD0/LOD1/LOD2 with silhouette-preserving reductions and a simplified collision mesh. Tail and jaw shape must remain recognizable at LOD1.
- Mobile texture variants with documented dimensions, compression and mipmap settings. Avoid expensive transparency and unnecessary shader features.

## 3. Rig and animation package

Use a stable quadruped rig with additional tail and jaw articulation. Skin weights must support a smooth body wave without collapsing the torso or tail base.

Required distinct imported clips (use these exact names for the handoff):

1. `MF_Idle` — low breathing motion, subtle eye/head tracking and restrained tail movement.
2. `MF_Walk` — deliberate four-limb gait on land.
3. `MF_Swim` — controlled aquatic body wave and tail propulsion.
4. `MF_Run` — short, grounded acceleration on land.
5. `MF_Lunge` — readable forward encounter lunge with clear anticipation and recovery.
6. `MF_Attack` — non-graphic jaw/body encounter motion, no gore.
7. `MF_Hit` — brief stagger and recovery.
8. `MF_Retreat` — withdraw toward water without abrupt snapping.
9. `MF_Turn_L` — left turn with coordinated tail follow-through.
10. `MF_Turn_R` — right turn with coordinated tail follow-through.

Clips must be authored and imported, not represented only by Animator parameter names. Document loop settings, root-motion policy, clip lengths, transition conditions and any animation events. Confirm clean transitions between land locomotion, swim, lunge, attack, hit and retreat. Do not animate scenery.

## 4. Unity prefab and gameplay integration

The final prefab must contain a complete render hierarchy, SkinnedMeshRenderer(s), root bone and bone arrays, Animator with assigned RuntimeAnimatorController, all material references, LODGroup and correctly scaled colliders.

- Use the exact ID `mirefang-crocodile` wherever the creature identity is serialized.
- Integrate with existing Level 1 AI, combatant, player-life and victory systems only after inspecting their current source and serialized fields. Do not invent or rename APIs.
- Assign a creature-specific AI profile whose `creatureId` exactly matches `mirefang-crocodile`; validate it with `IsValidFor("mirefang-crocodile")`.
- AI controller, combatant, NavMeshAgent and dedicated attack-contact component must be wired consistently with the existing encounter architecture; keep the required root-component placement consistent with the inspected source contract.
- Provide a dedicated attack-contact trigger and animation-timed open/close windows. Hitbox must match the authored jaw/body motion and must not remain active during idle, locomotion or retreat.
- Provide explicit water-entry, swim and retreat markers as scene integration anchors. Scene targets and NavMesh/water volumes require scene-level setup; do not bake scene-specific references into a reusable prefab.
- No movement on scenery or props. Water may move; background scenery remains static.

## 5. VFX and water interaction

Provide separate original URP-compatible, pooled and bounded effects:

- Surface entry/exit: localized splash, droplets and ripples.
- Lunge cue: restrained water displacement and body-motion cue.
- Attack contact: localized readable impact feedback; no firearm-like flash.
- Victory: calm retreat ripple or crystal-rest/dissolve cue.

VFX must not own damage, lives, progression, unlocks or rewards. Gameplay code remains authoritative. Avoid full-screen flashes, rapid strobing, excessive particles, or effects that hide the creature. Water is allowed to move; shoreline props and foliage remain static.

## 6. Validation evidence required

Record the following before marking the creature verified:

- Original source provenance and ownership/licence confirmation.
- Unity screenshots at close-up and normal mobile gameplay distance.
- Model scale, triangle counts per LOD, texture dimensions and material map list.
- Rig hierarchy, root bone, skin-weight evidence and all ten imported clip names.
- Prefab component/reference audit output, collider review and LOD review.
- Water-entry/swim scene setup, NavMesh or alternative movement validation, and encounter target wiring.
- Unity import and C# compile result; Play Mode evidence for land movement, swimming, attack-window contact, recovery and accepted victory.
- Android build and device profiling evidence for frame pacing, memory, thermal behaviour and visual readability.

File presence alone is not approval. Do not mark this creature verified until actual assets and tests have been inspected.

## 7. Global restrictions

No temples, mosques, churches, shrines, worship buildings, religious symbols, or shapes resembling places of worship anywhere in the game. No guns, gore, copied proprietary characters/models/animations/effects/sounds, or placeholder art as final content. Only Avatar, creatures and water may move; background scenery and props remain static.

## 8. Delivery folder structure

```text
MirefangCrocodile/
  Source/
  Models/
  Textures/
  Materials/
  Rig/
  Animations/
  Prefabs/
  VFX/
  Evidence/
```

Keep editable source and exported runtime assets together with a short import/readme note. Do not create empty placeholder assets to satisfy production checks.

# MYSTERY WORLDS — Creature Art Brief: Stonehide Bear

**Creature ID:** `stonehide-bear`  
**Level:** 1, Step 5  
**Unity destination:** `Assets/MysteryWorlds/Art/Characters/StonehideBear/`  
**Status:** Design and production handoff only — no model, textures, rig, prefab, or animation is claimed to exist.

## 1. Original visual identity

Create an original, massive forest-and-mountain bear-like creature with a distinctive natural hide of broad, stone-textured keratinized plates across its shoulders and upper back. The creature must remain clearly animal-like, powerful and believable. Do not copy any known game, film, comic, toy or mythology creature.

- Heavy quadruped anatomy: broad chest, powerful shoulder mass, strong forelimbs, substantial hindquarters and a short, weight-bearing neck.
- Large paws with clearly separated toes and blunt, naturally curved claws. Paws must make believable ground contact during locomotion.
- Broad bear-like head with a short muzzle, small rounded ears, deep-set eyes and a clearly readable jaw. Avoid humanoid facial proportions.
- Signature stonehide: irregular overlapping mineralized skin plates concentrated over the shoulder ridge and upper back, blending into thick hide around the neck and flanks. Plates are organic growth, not armour, weapons, spikes or architecture.
- Keep the belly, inner limbs and face covered in thick, coarse fur to contrast with the plated hide. Plate edges must be rounded and naturally worn.
- Palette: dark earth brown, muted granite grey, warm clay undertones and restrained moss in creases. Eyes may use a subtle warm amber tone. No bright neon cracks or continuous body glow.
- Surface detail should read at gameplay distance: large plate forms first, then restrained micro-texture. Avoid noisy high-frequency detail that shimmers on mobile screens.
- Defeat presentation is non-graphic: the bear calmly retreats or settles into a crystal-rest/dissolve state. No blood or injury detail.

## 2. Model, topology and material delivery

Deliver original editable source and Unity-importable files. Do not submit primitives, a greybox, screenshot-only art, or unlicensed downloaded models.

- Clean deformation-ready topology with documented scale, forward/up axes and named mesh objects.
- Separate deformation regions for jaw, neck, torso, shoulder mass, forelimbs, paws, hips, hind limbs and tail if present.
- Stonehide plates must follow the shoulder and back deformation without floating, clipping or forming rigid armour-like shells.
- UV0 with controlled texel density and no unintended overlaps. Preserve readable plate boundaries and fur direction around the face and limbs.
- PBR maps: Base Color, Tangent-Space Normal, Metallic/Smoothness workflow documented, and Ambient Occlusion where useful. Organic hide, fur and stone-like plates should use physically plausible non-metallic response.
- Separate economical material assignments for fur, plated hide, claws, eyes and mouth interior. Keep shader count mobile-friendly.
- LOD0/LOD1/LOD2 with silhouette-preserving reductions. Preserve head, shoulder hump and forelimb proportions at LOD1; simplify fine fur and plate micro-detail at distance.
- Supply simplified collision geometry suitable for a heavy quadruped. Avoid numerous small colliders and ensure the main body collider matches the visible silhouette.
- Document texture dimensions, compression, mipmaps and mobile memory budget. Avoid expensive real-time fur, unnecessary transparency and costly shader features.

## 3. Rig and animation package

Use a stable quadruped rig with a strong shoulder/torso deformation chain, articulated paws and jaw. Skin weights must support heavy steps, turns, rearing and grounded recovery without foot sliding or mesh collapse.

Required distinct imported clips (use these exact names for the handoff):

1. `SHB_Idle` — grounded breathing, subtle head movement and weight shifts.
2. `SHB_Walk` — heavy, deliberate four-limb gait with planted paw contacts.
3. `SHB_Run` — short powerful quadruped charge with controlled body bounce.
4. `SHB_Raise` — lift the front body into a stable upright warning pose.
5. `SHB_Slam` — non-graphic ground-directed encounter motion with clear anticipation and recovery.
6. `SHB_Swipe` — readable forelimb encounter sweep, with a controlled stop.
7. `SHB_Attack` — distinct close-range encounter action; no gore or injury detail.
8. `SHB_Hit` — brief stagger and recovery while maintaining balance.
9. `SHB_Retreat` — heavy but controlled withdrawal with believable foot placement.
10. `SHB_Turn` — coordinated grounded turn with shoulder and hindquarter follow-through.

Clips must be authored and imported, not represented only by Animator parameter names. Document loop settings, root-motion policy, clip lengths, transition conditions and animation events. Ensure clean transitions among idle, walk, run, raise, slam, swipe, attack, hit, retreat and turn. No scenery or props may animate.

## 4. Unity prefab and gameplay integration

The final prefab must contain a complete render hierarchy, SkinnedMeshRenderer(s), root bone and bone arrays, Animator with assigned RuntimeAnimatorController, all material references, LODGroup and correctly scaled colliders.

- Use the exact ID `stonehide-bear` wherever the creature identity is serialized.
- Integrate with existing Level 1 AI, combatant, player-life and victory systems only after inspecting their current source and serialized fields. Do not invent or rename APIs.
- Assign a creature-specific AI profile whose `creatureId` exactly matches `stonehide-bear`; validate it with `IsValidFor("stonehide-bear")`.
- AI controller, combatant, NavMeshAgent and dedicated attack-contact component must be wired consistently with the existing encounter architecture and its required root-component placement.
- Provide dedicated attack-contact trigger geometry and animation-timed active windows. Each trigger must match the authored forelimb/body movement and remain inactive outside the intended encounter window.
- Heavy locomotion must be validated for ground slope, stopping distance, turning radius and foot contact on the actual arena navigation surface.
- Scene targets and NavMesh configuration require scene-level setup; do not bake scene-specific references into a reusable prefab.
- Keep movement limited to the Avatar, creatures and water. Rocks, trees, plants and all other scenery remain static.

## 5. VFX and encounter feedback

Provide separate original URP-compatible, pooled and bounded effects:

- Heavy step cue: small localized dust/ground-contact effect; do not animate surrounding rocks or props.
- Slam cue: brief localized ground ripple and restrained fantasy particles, without terrain deformation.
- Attack contact: readable localized fantasy impact feedback; no firearm-like flash.
- Victory: calm retreat cue or crystal-rest/dissolve effect.

VFX must not own damage, lives, progression, unlocks or rewards. Gameplay code remains authoritative. Avoid full-screen flashes, rapid strobing, excessive particles or effects that obscure the creature.

## 6. Validation evidence required

Record the following before marking the creature verified:

- Original source provenance and ownership/licence confirmation.
- Unity screenshots at close-up and normal mobile gameplay distance.
- Model scale, triangle counts per LOD, texture dimensions and material map list.
- Rig hierarchy, root bone, skin-weight evidence and all ten imported clip names.
- Prefab component/reference audit output, collider review and LOD review.
- Scene evidence for grounded navigation, slope handling, stopping distance, attack-trigger timing and encounter target wiring.
- Unity import and C# compile result; Play Mode evidence for walk, run, raise, slam, swipe, attack contact, recovery and accepted victory.
- Android build and device profiling evidence for frame pacing, memory, thermal behaviour and visual readability.

File presence alone is not approval. Do not mark this creature verified until actual assets and tests have been inspected.

## 7. Global restrictions

No temples, mosques, churches, shrines, worship buildings, religious symbols, or shapes resembling places of worship anywhere in the game. No guns, gore, copied proprietary characters/models/animations/effects/sounds, or placeholder art as final content. Only Avatar, creatures and water may move; background scenery and props remain static.

## 8. Delivery folder structure

```text
StonehideBear/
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

# MYSTERY WORLDS — Creature Art Brief: Canopy Prowler

**Creature ID:** `canopy-prowler`  
**Level:** 1, Step 3  
**Unity destination:** `Assets/MysteryWorlds/Art/Characters/CanopyProwler/`  
**Status:** Design and production handoff only — no model, textures, rig, prefab, or animation is claimed to exist.

## 1. Original visual identity

Create an original, agile arboreal ambush creature with the broad biological read of a large forest-climbing mammal, but with a distinctive silhouette and anatomy. It must be recognizable as its own creature at the normal mobile gameplay camera distance and must not copy a known game, film, comic or toy character.

- Compact, powerful torso; long flexible spine; strong shoulder and hip groups; four grasping limbs with individually readable digits and curved climbing claws.
- Broad padded paws with textured grip surfaces; forelimbs slightly longer than hind limbs to support controlled climbing and hanging poses.
- A long balancing tail with a subtle flattened terminal tuft of layered keratin scales. The tail is an anatomical balance feature, not a weapon.
- Head has a short tapered muzzle, forward-facing eyes, small rounded ears and distinctive paired brow ridges. Keep the face readable and avoid exaggerated horror styling.
- Signature markings: broken bands of muted leaf-green and warm umber over a dark moss-brown coat, with pale cream underside and restrained amber eye colour. Markings must be original and asymmetrical, not camouflage copied from a reference franchise.
- Surface detail: short dense fur clumps represented efficiently through sculpted forms and normal maps; restrained roughness variation; no expensive full-body real-time fur.
- Avoid luminous stripes, oversized spikes, armour plates or mechanical parts. The creature is a natural animal, not a robot or a humanoid.
- Defeat presentation is non-graphic: it retreats to a safe perch or settles into a calm crystal-rest/dissolve state. No blood or injury detail.

## 2. Model, topology and material delivery

Deliver original editable source and Unity-importable files. Do not submit primitives, a greybox, screenshot-only art, or unlicensed downloaded models.

- Clean deformation-ready topology with named meshes, documented real-world scale, and documented forward/up axes.
- Separate deformation regions for jaw, neck, torso, shoulders, forelimbs, digits, hips, hind limbs, tail and ears.
- UV0 with controlled texel density and no unintended overlaps. Keep face, hands/paws and shoulder markings crisp at the expected camera distance.
- PBR maps: Base Color, Tangent-Space Normal, Metallic/Smoothness workflow documented, and Ambient Occlusion where useful. Fur/skin should remain non-metallic.
- Separate economical material assignments for coat, underside, claws, eyes and mouth interior. Use no more material slots than needed.
- LOD0/LOD1/LOD2 with silhouette-preserving reductions. Preserve the head, limb and tail outline at LOD1; simplify small fur clumps at distance.
- Supply a simplified collision representation suitable for a fast quadruped. Avoid dozens of small colliders.
- Document texture dimensions, compression, mipmaps and mobile memory budget. Avoid expensive transparency, shell-fur layers and unnecessary shader features.

## 3. Rig and animation package

Use a quadruped rig with a flexible spine, articulated shoulder/hip groups, digit control and a multi-segment tail. Skin weights must support climbing, crouching, landing and fast directional changes without mesh collapse.

Required distinct imported clips (use these exact names for the handoff):

1. `CP_Idle` — alert crouched breathing, subtle head/ear tracking and balancing tail.
2. `CP_Walk` — quiet four-limb stalking gait.
3. `CP_Run` — fast grounded quadruped sprint.
4. `CP_Climb` — controlled upward movement on a fixed climbable surface.
5. `CP_Hang` — stable hanging pose with small balance corrections.
6. `CP_Pounce` — readable anticipation, leap and controlled landing.
7. `CP_Attack` — brief non-graphic close-range encounter motion.
8. `CP_Hit` — short stagger and recovery.
9. `CP_Retreat` — disengage and move toward a fixed perch/route marker.
10. `CP_Turn` — coordinated turn with spine and tail follow-through.

Clips must be authored and imported, not represented only by Animator parameter names. Document loop settings, root-motion policy, clip lengths, transition conditions and animation events. Ensure stable transitions among stalk, sprint, climb, hang, pounce, attack, hit and retreat. Climb/hang animation must not require foliage or background props to animate.

## 4. Unity prefab and gameplay integration

The final prefab must contain a complete render hierarchy, SkinnedMeshRenderer(s), root bone and bone arrays, Animator with assigned RuntimeAnimatorController, all material references, LODGroup and correctly scaled colliders.

- Use the exact ID `canopy-prowler` wherever the creature identity is serialized.
- Integrate with existing Level 1 AI, combatant, player-life and victory systems only after inspecting their current source and serialized fields. Do not invent or rename APIs.
- Assign a creature-specific AI profile whose `creatureId` exactly matches `canopy-prowler`; validate it with `IsValidFor("canopy-prowler")`.
- AI controller, combatant, NavMeshAgent and dedicated attack-contact component must be wired consistently with the existing encounter architecture and its required root-component placement.
- Provide a dedicated attack-contact trigger and animation-timed active window. The hitbox must match the authored attack motion and must not remain active during idle, stalking, climbing, hanging or retreat.
- Climb and perch points must be explicit scene integration anchors on static geometry. Scene references and traversal routes require scene-level setup; do not bake scene-specific references into a reusable prefab.
- Keep movement limited to the Avatar, creatures and water. The Canopy Prowler may move across fixed branches; branches, leaves, trees and all other scenery remain static.

## 5. VFX and encounter feedback

Provide separate original URP-compatible, pooled and bounded effects:

- Pounce cue: subtle dust/leaf particles close to the landing point. Particles must not imply that foliage itself is moving.
- Attack contact: localized readable fantasy impact feedback; no firearm-like flash.
- Hit feedback: restrained material or particle cue that does not obscure the creature.
- Victory: calm retreat/perch transition or crystal-rest/dissolve cue.

VFX must not own damage, lives, progression, unlocks or rewards. Gameplay code remains authoritative. Avoid full-screen flashes, rapid strobing, excessive particles or effects that hide the creature.

## 6. Validation evidence required

Record the following before marking the creature verified:

- Original source provenance and ownership/licence confirmation.
- Unity screenshots at close-up and normal mobile gameplay distance.
- Model scale, triangle counts per LOD, texture dimensions and material map list.
- Rig hierarchy, root bone, skin-weight evidence and all ten imported clip names.
- Prefab component/reference audit output, collider review and LOD review.
- Scene evidence for static climb/perch anchors, traversal route, NavMesh or alternative movement validation, and encounter target wiring.
- Unity import and C# compile result; Play Mode evidence for stalking, sprint, climb, hang, pounce, attack-window contact, recovery and accepted victory.
- Android build and device profiling evidence for frame pacing, memory, thermal behaviour and visual readability.

File presence alone is not approval. Do not mark this creature verified until actual assets and tests have been inspected.

## 7. Global restrictions

No temples, mosques, churches, shrines, worship buildings, religious symbols, or shapes resembling places of worship anywhere in the game. No guns, gore, copied proprietary characters/models/animations/effects/sounds, or placeholder art as final content. Only Avatar, creatures and water may move; background scenery and props remain static.

## 8. Delivery folder structure

```text
CanopyProwler/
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

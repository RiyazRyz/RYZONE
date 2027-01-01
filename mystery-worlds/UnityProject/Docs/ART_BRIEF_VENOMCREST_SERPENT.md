# MYSTERY WORLDS — Creature Art Brief: Venomcrest Serpent

**Creature ID:** `venomcrest-serpent`  
**Level:** 1, Step 4  
**Unity destination:** `Assets/MysteryWorlds/Art/Characters/VenomcrestSerpent/`  
**Status:** Design and production handoff only — no model, textures, rig, prefab, or animation is claimed to exist.

## 1. Original visual identity

Create an original large forest-floor serpent with a clear, readable snake silhouette and a distinctive crest of flexible, leaf-shaped scales behind the skull. It should feel ancient and alert rather than monstrous or horror-themed. Its design must be original and must not copy a known game, film, comic, toy or mythology character.

- Long, continuous, muscular body with believable taper from the broad neck to the tail tip. The body must form smooth S-curves and grounded coils without sharp kinks.
- Broad but naturally proportioned head, clearly separated from the neck by subtle scale transitions; readable jawline, nostrils and eyes.
- Signature crest: a short row of overlapping, flexible keratin fins behind the head, swept backward and following the neck contour. These are organic scales, not horns, blades, a crown or a religious shape.
- Distinctive cheek scale fans and alternating dorsal scale bands create a recognizable head/neck silhouette from the normal gameplay camera.
- Palette: deep forest teal, muted jade, dark bark green and warm sand-coloured underside. Use restrained amber-gold eye detail and subtle pale markings. Avoid neon green body glow.
- Fine scale pattern should be physically plausible and controlled at gameplay distance; use normal/roughness detail rather than excessive geometry.
- Keep body thickness and head scale consistent with an agile but substantial animal. No humanoid features, armour, mechanical parts or oversized fangs.
- Defeat presentation is non-graphic: the serpent calmly withdraws into cover or settles into a crystal-rest/dissolve state. No blood, injury or realistic venom depiction.

## 2. Model, topology and material delivery

Deliver original editable source and Unity-importable files. Do not submit primitives, a greybox, screenshot-only art, or unlicensed downloaded models.

- Clean deformation-ready topology with documented scale, forward/up axes and named mesh objects.
- A continuous body mesh with sufficient, evenly distributed edge flow for smooth lateral undulation and coiling; avoid unnecessary dense geometry.
- Separate head/jaw and crest meshes only where they improve deformation or material control. Crest pieces must flex with the neck and not detach or intersect.
- UV0 with controlled texel density, consistent scale-pattern density and no unintended overlaps. Keep head and crest markings crisp.
- PBR maps: Base Color, Tangent-Space Normal, Metallic/Smoothness workflow documented, and Ambient Occlusion where useful. Skin/scales should remain predominantly non-metallic.
- Separate economical material assignments for dorsal scales, underside, crest, eyes and mouth interior.
- LOD0/LOD1/LOD2 with silhouette-preserving reductions. Preserve head, crest and body contour at LOD1; simplify tiny scale details at distance.
- Supply simplified collision geometry suitable for a long articulated creature. Avoid a collider per scale or excessive overlapping body colliders.
- Document texture dimensions, compression, mipmaps and mobile memory budget. Avoid expensive transparency and unnecessary shader features.

## 3. Rig and animation package

Use a continuous chain of spine bones with enough segments for smooth S-curves, turns and coils. Add head, jaw and crest controls as needed. Skin weights must avoid pinching, stretching and visible intersections along the body.

Required distinct imported clips (use these exact names for the handoff):

1. `VS_Idle` — restrained breathing and small head/crest tracking while the body remains settled.
2. `VS_Slither` — smooth forward ground locomotion with coordinated lateral body waves.
3. `VS_Coil` — controlled defensive coil with stable body contact and no mesh intersections.
4. `VS_Uncoil` — smooth return from the coil to locomotion-ready posture.
5. `VS_Raise` — lift the front body and head while maintaining believable support.
6. `VS_Sway` — readable side-to-side warning motion; crest flex remains subtle.
7. `VS_Strike` — brief forward encounter movement with clear anticipation and recovery.
8. `VS_Hit` — short non-graphic stagger and recovery travelling naturally through the body.
9. `VS_Retreat` — controlled withdrawal with continuous ground contact.
10. `VS_Turn` — coordinated directional turn with body follow-through.

Clips must be authored and imported, not represented only by Animator parameter names. Document loop settings, root-motion policy, clip lengths, transition conditions and animation events. Ensure smooth transitions among idle, slither, coil, uncoil, raise, strike, hit, retreat and turn. The animation must not move scenery or props.

## 4. Unity prefab and gameplay integration

The final prefab must contain a complete render hierarchy, SkinnedMeshRenderer(s), root bone and bone arrays, Animator with assigned RuntimeAnimatorController, all material references, LODGroup and correctly scaled colliders.

- Use the exact ID `venomcrest-serpent` wherever the creature identity is serialized.
- Integrate with existing Level 1 AI, combatant, player-life and victory systems only after inspecting their current source and serialized fields. Do not invent or rename APIs.
- Assign a creature-specific AI profile whose `creatureId` exactly matches `venomcrest-serpent`; validate it with `IsValidFor("venomcrest-serpent")`.
- AI controller, combatant, NavMeshAgent and dedicated attack-contact component must be wired consistently with the existing encounter architecture and its required root-component placement.
- Provide a dedicated attack-contact trigger and animation-timed active window. The hitbox must match the authored encounter motion and must not remain active during idle, slither, coil, uncoil or retreat.
- Long-body navigation and turning need scene-level validation around the intended arena geometry. Avoid baking scene-specific targets or route references into a reusable prefab.
- Any fantasy venom/crest effect is a visual encounter cue only; it must not simulate real-world poison, gas or chemical behaviour. Gameplay damage and player-life changes remain controlled by existing gameplay code.
- Keep movement limited to the Avatar, creatures and water. Ground cover, rocks, plants and all other scenery remain static.

## 5. VFX and encounter feedback

Provide separate original URP-compatible, pooled and bounded effects:

- Crest cue: restrained magical colour shimmer local to the crest, without a continuous neon glow.
- Strike cue: a short, localized fantasy energy trail that clearly ends with the authored movement.
- Contact feedback: readable localized impact effect, not a projectile or firearm-like flash.
- Victory: calm retreat cue or crystal-rest/dissolve effect.

VFX must not own damage, lives, progression, unlocks or rewards. Gameplay code remains authoritative. Avoid full-screen flashes, rapid strobing, excessive particles, toxic-cloud simulations, or effects that hide the creature.

## 6. Validation evidence required

Record the following before marking the creature verified:

- Original source provenance and ownership/licence confirmation.
- Unity screenshots at close-up and normal mobile gameplay distance.
- Model scale, triangle counts per LOD, texture dimensions and material map list.
- Spine rig hierarchy, root bone, skin-weight evidence and all ten imported clip names.
- Prefab component/reference audit output, collider review and LOD review.
- Scene evidence for long-body navigation, turning clearance, encounter target wiring and attack-contact timing.
- Unity import and C# compile result; Play Mode evidence for slither, coil/uncoil, raised pose, strike, contact, recovery and accepted victory.
- Android build and device profiling evidence for frame pacing, memory, thermal behaviour and visual readability.

File presence alone is not approval. Do not mark this creature verified until actual assets and tests have been inspected.

## 7. Global restrictions

No temples, mosques, churches, shrines, worship buildings, religious symbols, or shapes resembling places of worship anywhere in the game. No guns, gore, copied proprietary characters/models/animations/effects/sounds, or placeholder art as final content. Only Avatar, creatures and water may move; background scenery and props remain static.

## 8. Delivery folder structure

```text
VenomcrestSerpent/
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

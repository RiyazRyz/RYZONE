# MYSTERY WORLDS — Step 14 Art Brief: Rock Titan

**Creature ID:** `rock-titan`  
**Encounter:** Level 1, Step 14 (final creature encounter before the Golden Egg reward)  
**Asset status:** Design specification only — no production model, prefab, rig, animation, texture, or VFX asset is claimed to exist.

## 1. Original visual identity

Create a wholly original colossal stone creature. Its silhouette must read as a **tall, narrow, asymmetrical walking monolith**, not a bear, monitor lizard, golem copied from an existing franchise, or a conventional humanoid with rocks attached.

- Torso: a suspended, tapered central stone mass with a deep open negative-space gap through the upper chest; no human-like ribcage.
- Head: a small, faceted, floating crown-stone held above the shoulders by a visible mineral neck-column; no human face, mouth, or familiar animal skull.
- Arms: two unequal-length articulated stone spars ending in broad three-pronged mineral hands; avoid conventional fists or claws.
- Legs: short, widely spaced, pillar-like legs with offset slab feet and visible pivot joints; locomotion must remain readable and physically grounded.
- Back: three separated, upright basalt fins arranged like an uneven geological ridge, not a shell or continuous armored back.
- Surface signature: large interlocking charcoal basalt plates, thin pale quartz seams, and a few muted amber mineral inclusions. The quartz seams are material detail, not emissive religious or symbolic markings.
- Distinctive recognition test: the creature must remain identifiable in a flat black silhouette from front, side, and three-quarter views.

No copied character design, recognizable franchise silhouette, logo, insignia, or protected visual element.

## 2. Scale and proportions

- Target height: approximately 2.5–3 times the Avatar height; tune final scale to the camera and mobile scene.
- Broad stance and low centre of mass; the upper torso may be tall, but must not look like a human body.
- Preserve clear separation between torso, arms, legs, and back fins so animation does not collapse into one rigid rock mass.
- Keep collision and hit volumes simple, stable, and proportionate to the visible mesh.

## 3. Production modelling and materials

- Deliver clean, triangulation-safe production topology with readable large, medium, and fine forms.
- Supply UV0 for base material and UV1 if required by the selected mobile lighting/lightmap workflow.
- Provide artist-authored texture maps: `RT_Albedo`, `RT_Normal`, `RT_MetallicSmoothness`, and `RT_AO`.
- Use physically based materials compatible with the project's URP setup. Basalt should remain predominantly rough; quartz seams may have restrained smoothness variation. Avoid excessive glow, noisy micro-detail, or expensive transparent layers.
- Include sensible mesh bounds, normals, tangents, and mobile-appropriate texture resolutions.
- Provide at least three LOD levels with measured triangle reduction and stable silhouette preservation. Add a simple collision representation separate from render meshes.

## 4. Rig and skinning

Use a custom articulated rig for the monolith anatomy. Do not use a stock humanoid rig.

Required structure:
- Root and stable ground pivot.
- Independent pelvis/core and upper-torso control.
- Separate left/right shoulder, arm, wrist, and three-pronged hand controls.
- Separate left/right hip, leg, and foot controls.
- Independent controls for the three dorsal fins and crown-stone.
- Skin weights or rigid-part constraints suitable for the intended articulated stone construction; avoid visibly stretching rigid plates.
- Validate root bone, renderer bone references, weights, bounds, and deformation at all extreme poses.

## 5. Exact animation clip names

Import ten distinct clips with these exact names:

1. `RT_Idle`
2. `RT_Walk`
3. `RT_Run`
4. `RT_Charge`
5. `RT_Slam`
6. `RT_Hit`
7. `RT_Retreat`
8. `RT_Turn_L`
9. `RT_Turn_R`
10. `RT_Stagger`

Animation direction:
- Idle: subtle weight settling and tiny mineral shifts; background rocks must not animate.
- Walk/run: deliberate alternating pillar steps with torso counterbalance.
- Charge: clear anticipation, short forward commitment, then recovery.
- Slam: readable overhead arm movement and grounded impact; no gore or debris that obscures the Avatar.
- Hit/stagger: controlled recoil while preserving the stone silhouette.
- Retreat: turn and step away; no disintegration or graphic damage.
- Turns: planted, stable foot pivots with no sliding.

## 6. Unity encounter integration

Use the existing shared Level 1 architecture; do not create a parallel combat system.

- `MysteryWorldsCreatureAiProfile.creatureId` must be exactly `rock-titan`; profile must pass `IsValidFor("rock-titan")`.
- `MysteryWorldsCreatureAiController` must reference the matching profile, Avatar target, Animator, and attack-contact trigger. Keep `NavMeshAgent` settings appropriate to the large footprint and baked navigation.
- Animator parameters: `IsMoving` (bool), `Speed` (float), and `Attack` (trigger).
- `MysteryWorldsCreatureCombatant` must use exact ID `rock-titan` and remain the single authority for health and accepted victory.
- `MysteryWorldsCreatureAttackContact` must use a dedicated trigger collider and the existing player-life hit path with per-player cooldown.
- Keep AI controller, combatant, NavMeshAgent, and attack-contact script on the same root unless a deliberate architecture change is made and re-audited.
- Ensure attack contact is active only during the authored attack window; validate that the large model does not cause repeated or unintended contacts.
- Victory must be accepted once and advance Level 1 progression exactly once.

## 7. Encounter VFX

Author lightweight URP-compatible prefabs:
- Charge: restrained dust-free mineral glint or brief ground-light pulse.
- Slam: short, localized ground ripple and a few small stone motes.
- Hit: brief quartz seam flicker.
- Victory: calm, non-graphic settling effect; the creature retreats or enters a stable rest state.

VFX must not resemble religious symbols, ritual patterns, worship structures, or logos. Keep particle counts, overdraw, and shader cost mobile-friendly. Do not animate background scenery or props.

## 8. Required validation evidence

Before marking Step 14 verified, supply and inspect:

1. Original source model and front/side/three-quarter silhouette views.
2. UVs, all four named texture maps, material setup, and texture import settings.
3. Rig hierarchy, skinning/rigid-part setup, root bone, and deformation evidence.
4. All ten exact imported animation clips and Animator/controller parameter evidence.
5. LODGroup, mesh bounds, collision setup, and triangle counts per LOD.
6. Prefab with exact creature ID and all required AI/combat components wired.
7. Attack trigger timing and NavMesh pathing in the actual scene.
8. Encounter-integration audit result, then Unity Play Mode evidence.
9. Android build and physical-device performance/control evidence.

A written brief, source-code audit, or GitHub check alone is not proof of a completed creature. Keep Step 14 **Not asset-verified** until all applicable evidence is inspected.

## 9. Global project constraints

- No temples, mosques, churches, shrines, worship buildings, religious symbols, or shapes resembling places of worship.
- No guns; use fantasy powers only.
- No gore or graphic injury. Use non-graphic retreat/rest/collapse presentation.
- Only the Avatar, creatures, and water may move. Background scenery and props remain static.
- Keep all designs original and avoid copying proprietary characters, models, animations, effects, sounds, skins, or silhouettes.

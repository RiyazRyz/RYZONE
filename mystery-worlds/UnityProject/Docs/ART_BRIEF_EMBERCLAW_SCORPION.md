# MYSTERY WORLDS — Step 7 Creature Art Brief: Emberclaw Scorpion

**Creature ID:** `emberclaw-scorpion`  
**Level:** 1  
**Step:** 7 of 15  
**Asset status:** Design specification only — no production model, prefab, rig, animation, material, texture, or VFX asset is claimed to exist.

## 1. Original visual identity

Create an original fantasy arthropod called **Emberclaw Scorpion**. It must have a recognisable scorpion-inspired fantasy read while avoiding a stock scorpion asset or any recognisable creature from another game, film, or franchise.

- Build a low, forward-weighted body with a broad, angular dorsal carapace shaped like overlapping volcanic-glass plates. Avoid a generic smooth oval body.
- Use two clearly differentiated front claws: one broad, shield-like crusher claw and one narrower, split-tip precision claw. Their proportions and surface detailing should form a distinctive, readable silhouette.
- Use four pairs of walking legs with wide, faceted joint guards and compact feet. Keep leg lengths and spacing deliberately designed for stable locomotion and a clear mobile-screen silhouette.
- The segmented tail arches in a distinctive offset S-curve and ends in a blunt, faceted crystal lantern tip. It is a fantasy visual feature, not a realistic venom-delivery anatomy reference.
- Palette: charcoal basalt, warm copper seams, and a small amount of amber-orange emissive crystal. Keep emissive accents restrained and avoid a generic bright-red lava monster look.
- Add original etched geometric plate markings that do not resemble symbols, lettering, or religious motifs.
- Ensure the creature reads clearly from front, side, rear, and gameplay camera distance.

## 2. Materials, geometry, and LOD

- Deliver clean production geometry with consistent normals, non-overlapping UVs where required, documented mesh statistics, and sensible texel density.
- Author PBR maps: base colour/albedo, tangent-space normal, metallic/roughness (or the project's approved metallic-smoothness packing), and ambient occlusion.
- Distinguish rough basalt plates, brushed copper seams, and polished crystal through physically plausible roughness and metallic response.
- Supply at least three authored LOD levels with tested transitions and no claw, tail, or silhouette popping.
- Keep material count, shader complexity, texture memory, and particle budget suitable for Unity 6 URP mobile targets.
- No placeholder primitives, generated default materials, or untextured proxy meshes may be accepted as final art.

## 3. Rig and animation

Use a stable Generic rig with a clear root, body control, independent leg chains, two claw chains, and a segmented tail chain. Skin weights and joint limits must avoid visible deformation or self-intersection. Include a dedicated attack-contact trigger child on the prefab root as required by the existing encounter architecture.

Required imported clips (exact names):

1. `EC_Idle`
2. `EC_Walk`
3. `EC_Run`
4. `EC_Stalk`
5. `EC_Claw_Swipe`
6. `EC_Tail_Slam`
7. `EC_Hit`
8. `EC_Retreat`
9. `EC_Turn_L`
10. `EC_Turn_R`

Animation requirements:
- Keep eight-leg foot placement coordinated, stable, and free of obvious foot sliding.
- Stalk is a low, measured approach with readable anticipation.
- Claw swipe and tail slam use clear anticipation, a controlled attack window, and recovery. Gameplay hit acceptance remains governed by the existing attack-contact and combat systems.
- Hit and retreat communicate state without gore, dismemberment, or graphic impact.
- Tail segments must follow smoothly without clipping through the body or ground.
- Provide loop settings, root-motion policy, frame rate, and clip ranges in the import handoff.

## 4. Unity prefab and gameplay integration

Required prefab path:

`Assets/MysteryWorlds/Art/Characters/EmberclawScorpion/Prefabs/PF_EmberclawScorpion.prefab`

Required root components:
- `MysteryWorldsCreatureAiProfile` with `creatureId = "emberclaw-scorpion"` and a profile that passes `IsValidFor("emberclaw-scorpion")`.
- `MysteryWorldsCreatureAiController` with the profile, Avatar target reference, Animator, NavMeshAgent, and attack-contact trigger assigned.
- `MysteryWorldsCreatureCombatant` with exact creature ID `emberclaw-scorpion`; accepted power hits must use existing combat authority and raise the victory event only once.
- `MysteryWorldsCreatureAttackContact` on a dedicated trigger object with a trigger collider and the expected player-life reference path.
- Animator parameters expected by the existing AI integration: `IsMoving` (bool), `Speed` (float), and `Attack` (trigger).
- Keep AI controller, combatant, and attack-contact integration on the same root unless the architecture is deliberately revised and re-audited.

The encounter must target the Avatar through existing runtime references. Do not hard-code scene object names or assume a NavMesh exists. Validate baked navigation, claw/tail attack windows, and collision clearance in the actual scene.

## 5. Encounter VFX

Create original, lightweight URP VFX prefabs:
- `VFX_EC_ClawTell`: brief copper-amber glint during attack anticipation.
- `VFX_EC_TailImpact`: compact ground ripple and a few fading crystal motes on accepted impact; no debris storm or gore.
- `VFX_EC_Retreat`: dimming amber motes as the creature withdraws.
- `VFX_EC_Victory`: short crystal-light fade and soft plate glint after accepted victory.

Effects must be attached to the creature or encounter impact point. Do not animate scenery, rocks, plants, clouds, or other background props. Only the Avatar, creatures, and water may move. Keep VFX lightweight and avoid implying that static environment geometry is moving.

## 6. Audio direction

Use newly authored or properly licensed sounds only: muted articulated plate movement, restrained claw contact, and a short crystal resonance. No copied game/film sounds and no frightening or graphic audio.

## 7. Validation and evidence

Before marking Step 7 asset-verified, provide:
- Source model and texture inventory with licences/provenance.
- Unity import settings, mesh/UV/normal/bounds report, material map review, and LOD evidence.
- Rig hierarchy, skin-weight review, root-bone evidence, and all ten imported clip names.
- Prefab component/reference audit, Animator/controller parameter audit, and attack-trigger wiring evidence.
- AI profile validation for exact ID `emberclaw-scorpion`.
- Claw and tail collision-clearance review and attack-window evidence in the actual scene.
- VFX prefab inventory and mobile shader/particle budget review.
- Unity Editor audit output, successful C# compile, baked-navigation check, and Play Mode encounter test.
- Android build and physical-device evidence for frame pacing, touch controls, memory, and thermal behaviour.

A written brief or source-code audit alone is not proof of a completed creature asset. Keep Step 7 **Not asset-verified** until the full evidence exists.

## 8. Global project restrictions

- No temples, mosques, churches, shrines, worship buildings, religious symbols, or shapes resembling places of worship.
- No guns; fantasy powers only.
- No gore; defeated creatures retreat, dissolve, enter a crystal-rest state, or collapse non-graphically.
- Only the Avatar, creatures, and water may move; background scenery and props remain static.
- Preserve the original creature identity and do not copy proprietary characters, models, animations, effects, sounds, skins, or silhouettes.

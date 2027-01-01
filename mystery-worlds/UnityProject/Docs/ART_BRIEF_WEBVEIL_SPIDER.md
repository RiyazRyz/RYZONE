# MYSTERY WORLDS — Step 6 Creature Art Brief: Webveil Spider

**Creature ID:** `webveil-spider`  
**Level:** 1  
**Step:** 6 of 15  
**Asset status:** Design specification only — no production model, prefab, rig, animation, material, texture, or VFX asset is claimed to exist.

## 1. Original visual identity

Create an original fantasy arachnid called **Webveil Spider**. It must not resemble a stock spider asset or a recognisable creature from another game, film, or franchise.

- Use a compact, elevated central body with a distinctive shield-like upper carapace and a clearly readable separation between body and abdomen.
- Give it eight articulated legs, but use an original silhouette: the front pair are shorter sensory limbs held in a wide forward arc; the six support limbs have staggered lengths and broad, faceted joint guards. Avoid the familiar oversized round-abdomen / thin-leg stock-spider outline.
- The abdomen carries layered, translucent-looking fantasy silk fins integrated into the shell. These are rigid visual structures, not moving environmental foliage.
- Surface identity: dark mineral-teal carapace, muted pearl-grey underside, and restrained luminous mint markings arranged in an original broken-chevron pattern. Avoid copying any known character palette or markings.
- Eyes are small, clustered, and softly reflective; no exaggerated horror styling.
- Keep proportions readable at mobile gameplay distance and in a small HUD portrait.

## 2. Materials, geometry, and LOD

- Deliver a clean, production-ready, triangulated model with consistent normals, non-overlapping UVs where required, sensible texel density, and documented mesh statistics.
- Author physically based maps: base colour/albedo, tangent-space normal, metallic/roughness (or the project's approved metallic-smoothness packing), and ambient occlusion.
- Use subtle shell roughness variation and controlled edge highlights; avoid excessive emissive coverage.
- Supply at least three authored LOD levels with tested transitions and no silhouette popping.
- Keep material count and shader complexity suitable for Unity 6 URP mobile targets. Provide texture sizes and compression settings in the handoff.
- No placeholder primitives, generated default materials, or untextured proxy meshes may be accepted as final art.

## 3. Rig and animation

Use a stable Generic rig with a clear root, body control, abdomen control, and independently articulated leg chains. Skin weights must avoid visible joint collapse. Include a dedicated attack-contact trigger child on the prefab root as required by the existing encounter architecture.

Required imported clips (exact names):

1. `WV_Idle`
2. `WV_Walk`
3. `WV_Run`
4. `WV_Creep`
5. `WV_Leap`
6. `WV_Attack`
7. `WV_Hit`
8. `WV_Retreat`
9. `WV_Turn_L`
10. `WV_Turn_R`

Animation requirements:
- Use coordinated, grounded eight-leg locomotion with clear foot placement and no foot sliding.
- Creep is a low, deliberate approach; leap is a short fantasy encounter movement, not an instruction for real-world animal behaviour.
- Attack uses a readable, non-graphic forward silk-burst or limb feint. The actual gameplay hit is controlled by the authored attack window and trigger.
- Hit and retreat must communicate state clearly without gore or dismemberment.
- Turn clips must rotate the body and leg placement coherently.
- Provide loop settings, root-motion policy, frame rate, and clip ranges in the import handoff.

## 4. Unity prefab and gameplay integration

Required prefab path:

`Assets/MysteryWorlds/Art/Characters/WebveilSpider/Prefabs/PF_WebveilSpider.prefab`

Required root components:
- `MysteryWorldsCreatureAiProfile` with `creatureId = "webveil-spider"` and a profile that passes `IsValidFor("webveil-spider")`.
- `MysteryWorldsCreatureAiController` with the profile, Avatar target reference, Animator, NavMeshAgent, and attack-contact trigger assigned.
- `MysteryWorldsCreatureCombatant` with exact creature ID `webveil-spider`; accepted power hits must use the existing combat authority and raise the victory event only once.
- `MysteryWorldsCreatureAttackContact` on the dedicated trigger object, with a trigger collider and the expected player-life reference path.
- Animator parameters expected by the existing AI integration: `IsMoving` (bool), `Speed` (float), and `Attack` (trigger).
- Keep AI controller, combatant, and attack-contact integration on the same root unless the architecture is deliberately revised and re-audited.

The encounter must target the Avatar through existing runtime references. Do not hard-code scene object names or assume a NavMesh exists. Validate baked navigation and trigger timing in the actual scene.

## 5. Encounter VFX and silk props

Create original, lightweight URP VFX prefabs:
- `VFX_WV_SilkTell`: brief, restrained mint filament cue before an attack.
- `VFX_WV_Impact`: soft geometric ripple on accepted impact; no gore.
- `VFX_WV_Retreat`: a few fading silk motes as the creature exits the encounter.
- `VFX_WV_Victory`: a short, low-cost shell-glint and filament dissolve after accepted victory.

Any web strands or silk sheets placed in the environment are static props. Do not animate scenery, branches, plants, clouds, rocks, or other background props. Only the Avatar, creatures, and water may move. VFX must not make static environment geometry appear to move.

## 6. Audio direction

Use newly authored or properly licensed sounds only: restrained dry leg taps, a soft shell resonance, and a short airy silk cue. No copied game/film sounds and no frightening or graphic audio.

## 7. Validation and evidence

Before marking Step 6 asset-verified, provide:
- Source model and texture inventory with licences/provenance.
- Unity import settings, mesh/UV/normal/bounds report, material map review, and LOD evidence.
- Rig hierarchy, skin-weight review, root-bone evidence, and all ten imported clip names.
- Prefab component/reference audit, Animator/controller parameter audit, and attack-trigger wiring evidence.
- AI profile validation for exact ID `webveil-spider`.
- VFX prefab inventory and mobile shader/particle budget review.
- Unity Editor audit output, successful C# compile, baked-navigation check, and Play Mode encounter test.
- Android build and physical-device evidence for frame pacing, touch controls, memory, and thermal behaviour.

A written brief or source-code audit alone is not proof of a completed creature asset. Keep Step 6 **Not asset-verified** until the full evidence exists.

## 8. Global project restrictions

- No temples, mosques, churches, shrines, worship buildings, religious symbols, or shapes resembling places of worship.
- No guns; fantasy powers only.
- No gore; defeated creatures retreat, dissolve, enter a crystal-rest state, or collapse non-graphically.
- Only the Avatar, creatures, and water may move; background scenery and props remain static.
- Preserve the original creature identity and do not copy proprietary characters, models, animations, effects, sounds, skins, or silhouettes.

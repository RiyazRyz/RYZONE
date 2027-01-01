# MYSTERY WORLDS — Rootbreaker Ram (Step 10) Production Art Brief

**Creature ID:** `rootbreaker-ram`  
**Encounter:** Level 1, Step 10  
**Asset status:** Specification only — no production model or Unity prefab is claimed to exist.

## Original visual identity

Create an original fantasy mountain-woodland ram, not a real-world sheep/ram copy or a recognizable existing game creature. Its signature silhouette is a low, broad, forward-weighted quadruped with a deep chest, compact hindquarters, four powerful split hooves, and two asymmetrical swept-back crown horns. The horns are layered growth structures with broad flattened root sections and narrow faceted ends; they must not form religious or architectural shapes. A shield-like mantle of overlapping bark-ceramic plates protects the shoulders and upper back, with subtle root-vein grooves and restrained moss-green mineral inlays. Keep the face readable and animal-like, with a wide muzzle, small alert eyes, and a distinct brow ridge.

Palette: dark umber, weathered basalt, muted fern green, and warm mineral-gold accents. Avoid excessive glow. The creature must remain visually distinct from Stonehide Bear and Rock Titan through its ram profile, horn geometry, hoof anatomy, and shoulder mantle.

## Model, materials and mobile quality

- Production-quality clean topology; no primitive placeholder geometry.
- UV-unwrapped mesh with authored 2K PBR maps: albedo/base colour, tangent-space normal, metallic-smoothness, and ambient occlusion.
- Physically plausible roughness variation across horn, hide, hoof, and mantle materials.
- Correct scale, pivots, readable silhouette, closed geometry where required, clean normals and non-overlapping UVs.
- LOD0/LOD1/LOD2 with measured triangle budgets and silhouette preservation; mobile URP material/shader compatibility.
- Skinned mesh with a stable root bone and validated weights; no detached or collapsing shoulder plates.

## Rig and animation

Use a humanoid-free quadruped rig with pelvis/spine/chest/neck/head, four articulated legs, hoof controls, tail, and separate horn/mantle secondary-motion bones only where useful. Avoid excessive bone counts.

Required imported clip names (exact spelling):
1. `RR_Idle`
2. `RR_Walk`
3. `RR_Run`
4. `RR_Charge`
5. `RR_HornSweep`
6. `RR_Hit`
7. `RR_Retreat`
8. `RR_Turn_L`
9. `RR_Turn_R`
10. `RR_Stagger`

Clips must be distinct, root-motion policy documented, foot contact stable, and transitions free of visible snapping. Charge and horn-sweep are stylized fantasy encounter actions, not instructions for real-world animal handling or violence.

## Unity encounter integration

The final prefab path is `Assets/MysteryWorlds/Art/Characters/RootbreakerRam/Prefabs/PF_RootbreakerRam.prefab`.

Required root components and contracts:
- `MysteryWorldsCreatureAiProfile` with `creatureId = "rootbreaker-ram"` and successful `IsValidFor("rootbreaker-ram")`.
- `MysteryWorldsCreatureAiController` with profile, Avatar target, Animator, and NavMeshAgent.
- `MysteryWorldsCreatureCombatant` with exact matching ID and accepted-hit/victory authority.
- `MysteryWorldsCreatureAttackContact` on a dedicated trigger collider; contact is enabled only during the authored attack window.
- AI controller, combatant, and attack-contact component should share the prefab root unless an intentional alternate hierarchy is documented and re-audited.
- Animator parameters: `IsMoving` (bool), `Speed` (float), and `Attack` (trigger). Assign the ten exact clips above to a real Animator Controller.
- Avatar target, NavMesh bake, collision, attack timing, victory progression, and scene wiring require explicit Unity validation.

## Encounter VFX

Create separate restrained URP-compatible prefabs for charge dust, horn-sweep energy arc, accepted-hit impact, and non-graphic victory retreat/dissolve. Use original shapes and shaders; no gore, weapon-like props, or copied effects. Keep all scenery and props static. Only Avatar, creatures, and water may move.

## Validation evidence required

1. Source model and texture files inspected.
2. Rig/skin-weight and animation import audits pass.
3. Prefab audit confirms exact ID, required components, references, clips, colliders, and LODs.
4. Encounter integration audit passes with a real Avatar target.
5. NavMesh, attack windows, hit cooldown, three-life player flow, and one-time victory progression verified in Unity Play Mode.
6. Mobile URP visual review, frame pacing, memory, and Android device test recorded.

Do not mark Step 10 verified based on this brief or source code alone. No worship buildings, religious symbols, or worship-place-like shapes may appear anywhere in the creature or its environment.

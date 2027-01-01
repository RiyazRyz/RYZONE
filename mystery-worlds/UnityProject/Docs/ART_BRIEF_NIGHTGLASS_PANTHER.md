# MYSTERY WORLDS — Nightglass Panther (Step 12) Production Art Brief

**Creature ID:** `nightglass-panther`  
**Encounter:** Level 1, Step 12  
**Asset status:** Specification only — no production model, animation, or Unity prefab is claimed to exist.

## Original visual identity

Create an original fantasy nocturnal quadruped with a long, low silhouette, deep chest, compact head, and unusually broad shoulder blades that form two swept, glass-like armor fins. The fins are opaque smoky obsidian with thin internal silver striations; they are not wings and must not resemble blades or religious/architectural shapes. Its short facial whisker fans and split ear tips provide a recognizable head profile. The tail is long and flexible, ending in a flattened two-lobed stabilizer with a faint reflective edge. The body remains clearly panther-like in movement but must not copy any real big cat pattern or an existing game creature.

Use a dark graphite and midnight-slate base, smoky glass shoulder plates, and restrained moon-silver markings arranged in broad broken bands rather than spots or rosettes. No constant neon glow: reflective details should appear only when light catches them. Distinguish this creature from Mistfang Wolf through its lower stalking posture, broad shoulder fins, compact head, and long split stabilizer tail.

## Model, materials and mobile quality

- Original production-quality mesh and clean topology; no primitive/demo geometry.
- UV-unwrapped mesh with authored 2K PBR maps: base colour/albedo, tangent-space normal, metallic-smoothness, and ambient occlusion.
- Separate material response for short coat, smoky glass plates, claws, and eye/sensory surfaces; use mobile-safe URP shaders.
- Correct pivots, clean normals, stable bounds, and no mesh intersections during crouch, turn, pounce, or tail motion.
- LOD0/LOD1/LOD2 preserve the head, shoulder-fins, and tail silhouette with documented triangle budgets.
- Skinned mesh with stable root bone and validated weights; shoulder plates must follow chest deformation without clipping.

## Rig and animation

Use a quadruped rig with root, pelvis, spine, chest, neck, head, four articulated legs, tail chain, two shoulder-fin bones, and split tail-tip bones. Keep bone count mobile-appropriate and avoid unnecessary facial micro-bones.

Required imported clip names (exact spelling):
1. `NP_Idle`
2. `NP_Stalk`
3. `NP_Run`
4. `NP_Pounce`
5. `NP_Shoulder_Sweep`
6. `NP_Hit`
7. `NP_Retreat`
8. `NP_Turn_L`
9. `NP_Turn_R`
10. `NP_Stagger`

All clips must be distinct. Stalk and run require stable paw contacts; pounce and shoulder-sweep must use clear anticipation and recovery poses. Document root-motion policy and ensure transitions do not snap or deform the shoulder plates or tail.

## Unity encounter integration

Final prefab path: `Assets/MysteryWorlds/Art/Characters/NightglassPanther/Prefabs/PF_NightglassPanther.prefab`.

Required root components and contracts:
- `MysteryWorldsCreatureAiProfile` with `creatureId = "nightglass-panther"` and successful `IsValidFor("nightglass-panther")`.
- `MysteryWorldsCreatureAiController` with profile, Avatar target, Animator, and NavMeshAgent.
- `MysteryWorldsCreatureCombatant` with exact matching ID and accepted-hit/victory authority.
- `MysteryWorldsCreatureAttackContact` on a dedicated trigger collider; enable contact only during the authored fantasy attack window.
- Keep AI controller, combatant, and attack-contact component on the same prefab root unless an intentional alternate hierarchy is documented and re-audited.
- Animator parameters: `IsMoving` (bool), `Speed` (float), and `Attack` (trigger). Assign all ten exact clips to a real Animator Controller.
- Validate Avatar target assignment, NavMesh, collision, attack timing, hit cooldown, and one-time victory progression in Unity.

## Encounter VFX

Create separate restrained URP-compatible prefabs for shoulder-fin shimmer, pounce landing ripple, accepted-hit impact, and non-graphic victory retreat/dissolve. Use original shapes and shaders; avoid copied effects, gore, guns, weapon-like props, and excessive screen flash. Only Avatar, creatures, and water may move; scenery and props remain static.

## Validation evidence required

1. Source model and all PBR texture maps inspected.
2. Rig and skin-weight audit passes; all ten animation clips import and play without visible snapping.
3. Prefab audit confirms exact ID, required components, references, clips, colliders, materials, and LODs.
4. Encounter integration audit passes with a real Avatar target.
5. NavMesh, attack windows, hit cooldown, three-life player flow, and one-time victory progression pass Unity Play Mode tests.
6. Mobile URP visual review, frame pacing, memory, and Android device test recorded.

Do not mark Step 12 verified from this brief or source code alone. No temples, mosques, churches, shrines, worship buildings, religious symbols, or worship-place-like shapes may appear in the creature or environment.

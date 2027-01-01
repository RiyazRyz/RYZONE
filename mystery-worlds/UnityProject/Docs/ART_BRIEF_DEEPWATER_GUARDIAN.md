# MYSTERY WORLDS — Deepwater Guardian (Step 11) Production Art Brief

**Creature ID:** `deepwater-guardian`  
**Encounter:** Level 1, Step 11  
**Asset status:** Specification only. No production model, animation, or Unity prefab is claimed to exist.

## Original visual identity

Design an original deep-water fantasy guardian with a broad, manta-inspired but clearly quadrupedal amphibious silhouette: a compact central body, four strong fin-limbs that act as legs on land and paddles in water, a short armored tail, and a distinctive crown of three offset translucent mineral fins along the back. Do not reproduce a real manta ray, turtle, fish, or any existing game creature. Its head has a smooth shielded brow, two small luminous sensory pits, and a wide filter-like muzzle. The underside carries layered flexible plates; the upper body has overlapping dark teal ceramic scales with pale aqua edge accents. The silhouette must read clearly both above and below the waterline and remain distinct from the other Level 1 creatures.

Palette: deep teal, ocean-slate, muted aqua, and small pearl-grey highlights. Glow is limited to the sensory pits and mineral fin edges. Keep anatomy believable within the fantasy design and avoid decorative shapes that resemble religious symbols or worship architecture.

## Model, materials and mobile quality

- Production-quality clean topology and authored silhouette; no primitive placeholders.
- UV-unwrapped mesh with authored 2K PBR maps: base colour/albedo, tangent-space normal, metallic-smoothness, and ambient occlusion.
- Separate material response for ceramic scales, flexible underside plates, mineral fins, and wet skin; control transparency carefully for mobile URP.
- Correct pivots, clean normals, stable bounds, and no visible mesh intersections through the swim cycle.
- LOD0/LOD1/LOD2 preserve head, fin and body silhouette; document triangle budgets and mobile shader choices.
- Skinned mesh with validated root bone and weights. All four fin-limbs must deform smoothly for both ground locomotion and swimming.

## Rig and animation

Use a quadruped/amphibious rig with root, pelvis, spine, chest, neck, head, four fin-limb chains, tail, and three mineral-fin secondary bones. Keep bone count suitable for mobile. The rig must support grounded movement and buoyant swimming without changing the world scenery.

Required imported clip names (exact spelling):
1. `DG_Idle`
2. `DG_Walk`
3. `DG_Run`
4. `DG_Swim`
5. `DG_Water_Entry`
6. `DG_Water_Exit`
7. `DG_Pulse`
8. `DG_Hit`
9. `DG_Retreat`
10. `DG_Turn`

Clips must be distinct, loop cleanly where appropriate, preserve stable foot/fin contacts, and use a documented root-motion policy. Water entry and exit should move only the creature and water; no shoreline props, plants, rocks, or other scenery may animate.

## Unity encounter integration

Final prefab path: `Assets/MysteryWorlds/Art/Characters/DeepwaterGuardian/Prefabs/PF_DeepwaterGuardian.prefab`.

Required root components and contracts:
- `MysteryWorldsCreatureAiProfile` with `creatureId = "deepwater-guardian"` and successful `IsValidFor("deepwater-guardian")`.
- `MysteryWorldsCreatureAiController` with profile, Avatar target, Animator, and NavMeshAgent for grounded encounter navigation.
- `MysteryWorldsCreatureCombatant` with exact matching ID and accepted-hit/victory authority.
- `MysteryWorldsCreatureAttackContact` on a dedicated trigger collider; enable contact only during the authored fantasy pulse/contact window.
- Keep AI controller, combatant, and attack-contact component on the same prefab root unless an intentional alternate hierarchy is documented and re-audited.
- Animator parameters: `IsMoving` (bool), `Speed` (float), and `Attack` (trigger). Assign the ten exact clips to a real Animator Controller.
- Any water-volume transition, Avatar target, NavMesh bake, collision, attack timing, and victory progression must be validated in Unity. Do not assume a standard NavMeshAgent alone provides swimming navigation; document and test the actual water traversal implementation.

## Encounter VFX

Create separate restrained URP-compatible prefabs for mineral-fin pulse, water-surface ripple, accepted-hit impact, and non-graphic victory retreat/dissolve. Use original shapes and shaders. Water may animate; all other environment objects and scenery remain static. No gore, guns, weapon-like props, religious imagery, or copied effects.

## Validation evidence required

1. Source model and all texture maps inspected.
2. Rig, skin weights, fin deformation, and all ten animation imports pass audit.
3. Prefab audit confirms exact ID, components, references, clips, colliders, LODs, and material assignments.
4. Ground and water traversal implementation is documented and tested with a real Avatar target.
5. Encounter integration, attack contact window, hit cooldown, three-life player flow, and one-time victory progression pass Unity Play Mode tests.
6. Mobile URP review confirms water transparency/readability, frame pacing, memory use, and Android device performance.

Do not mark Step 11 verified from this brief or source code alone. No worship buildings, religious symbols, or worship-place-like shapes may appear in the creature or environment.

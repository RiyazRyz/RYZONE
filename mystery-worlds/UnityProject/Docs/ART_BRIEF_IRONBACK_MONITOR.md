# MYSTERY WORLDS — Ironback Monitor (Step 13) Production Art Brief

**Creature ID:** `ironback-monitor`  
**Encounter:** Level 1, Step 13  
**Asset status:** Specification only — no production model, animation, or Unity prefab is claimed to exist.

## Original visual identity

Create an original fantasy ground-dwelling monitor creature with a long, low, powerful quadruped body, broad splayed feet, a thick counterbalancing tail, and a distinctive raised back of overlapping shield-scutes. Its silhouette is defined by three large, offset dorsal armour ridges that slope backward into a flexible tail-base collar. These ridges must look like natural biological plates, not buildings, symbols, or weapon blades. The head is wedge-shaped with a blunt reinforced muzzle, small recessed eyes, and two short sensory whisker-frills. Four legs are muscular and visibly articulated, with broad toes suited to rock and soil.

Use a warm iron-grey and dark basalt base, muted copper-brown seams between scutes, and subtle mineral-ochre accents. Surface detail should suggest layered keratin and weathered stone without turning the creature into a rock golem; keep it clearly distinct from Stonehide Bear and Rock Titan. Avoid copying real monitor lizard species or existing game creatures: exaggerate the dorsal ridge geometry, limb proportions, and tail collar into a new fantasy design.

## Model, materials and mobile quality

- Production-quality original mesh with clean topology; no primitive/demo geometry.
- UV-unwrapped mesh with authored 2K PBR maps: base colour/albedo, tangent-space normal, metallic-smoothness, and ambient occlusion.
- Distinct material response for flexible hide, keratin scutes, claws, and sensory frills; mobile-safe URP shaders.
- Correct pivots, clean normals, stable bounds, and no mesh intersections during crawl, turn, tail sweep, or stagger.
- LOD0/LOD1/LOD2 preserve the head, dorsal ridge silhouette, toes, and tail profile; document triangle budgets.
- Skinned mesh with stable root bone and validated weights. Dorsal plates must follow spine deformation without clipping or floating.

## Rig and animation

Use a quadruped rig with root, pelvis, spine chain, chest, neck, head, four articulated leg chains, tail chain, dorsal-ridge helper bones, and sensory-frill controls where needed. Keep the rig mobile-appropriate and avoid unnecessary secondary bones.

Required imported clip names (exact spelling):
1. `IM_Idle`
2. `IM_Crawl`
3. `IM_Run`
4. `IM_Tail_Sweep`
5. `IM_Scold`
6. `IM_Hit`
7. `IM_Retreat`
8. `IM_Turn_L`
9. `IM_Turn_R`
10. `IM_Stagger`

All clips must be distinct. Crawl and run require stable foot contacts; tail-sweep requires a clear anticipation and recovery pose. Document root-motion policy and ensure dorsal plates and tail deform smoothly through transitions.

## Unity encounter integration

Final prefab path: `Assets/MysteryWorlds/Art/Characters/IronbackMonitor/Prefabs/PF_IronbackMonitor.prefab`.

Required root components and contracts:
- `MysteryWorldsCreatureAiProfile` with `creatureId = "ironback-monitor"` and successful `IsValidFor("ironback-monitor")`.
- `MysteryWorldsCreatureAiController` with profile, Avatar target, Animator, and NavMeshAgent.
- `MysteryWorldsCreatureCombatant` with exact matching ID and accepted-hit/victory authority.
- `MysteryWorldsCreatureAttackContact` on a dedicated trigger collider; enable contact only during the authored fantasy tail/contact window.
- Keep AI controller, combatant, and attack-contact component on the same prefab root unless an intentional alternate hierarchy is documented and re-audited.
- Animator parameters: `IsMoving` (bool), `Speed` (float), and `Attack` (trigger). Assign all ten exact clips to a real Animator Controller.
- Validate Avatar target assignment, NavMesh, collision, attack timing, hit cooldown, and one-time victory progression in Unity.

## Encounter VFX

Create separate restrained URP-compatible prefabs for dorsal-scute shimmer, tail-sweep ground ripple, accepted-hit impact, and non-graphic victory retreat/dissolve. Use original shapes and shaders. No gore, guns, weapon-like props, or copied effects. Only Avatar, creatures, and water may move; all scenery and props remain static.

## Validation evidence required

1. Source model and all PBR texture maps inspected.
2. Rig and skin-weight audit passes; all ten animation clips import and play without visible snapping.
3. Prefab audit confirms exact ID, required components, references, clips, colliders, materials, and LODs.
4. Encounter integration audit passes with a real Avatar target.
5. NavMesh, attack windows, hit cooldown, three-life player flow, and one-time victory progression pass Unity Play Mode tests.
6. Mobile URP visual review, frame pacing, memory, and Android device test recorded.

Do not mark Step 13 verified from this brief or source code alone. No temples, mosques, churches, shrines, worship buildings, religious symbols, or worship-place-like shapes may appear in the creature or environment.

# MYSTERY WORLDS — Mirefang Crocodile Original Design Upgrade

## Design identity
Mirefang Crocodile is an original swamp guardian creature, not a realistic crocodile copy.
Its silhouette combines a low marsh-adapted body with distinctive mineral growths and
sensory structures. Keep the anatomy readable as an original fantasy quadruped.

## Required original additions to the existing blockout
1. **Three crown fins** — three asymmetrical, backward-swept mineral fins on the skull.
   They are broad, blunt, naturally grown plates, not horns or spikes used as weapons.
2. **Bioluminescent dorsal channels** — paired shallow channels between dorsal scutes.
   The channels use muted teal-green emissive accents, kept subtle for gameplay readability.
3. **Brow shield** — a wide split brow plate that shades the eyes and creates a recognizable
   front silhouette.
4. **Marsh-filter cheek frills** — layered, flexible-looking cheek plates behind the jaw hinge.
   They suggest water and silt sensing without copying a known animal or game creature.
5. **Fan-shaped tail paddle** — a broad, flattened terminal tail fin with three rounded lobes.
   It is an original swimming silhouette; keep it connected to the tail and proportionate.
6. **Mud-grip forefeet** — wider forefeet with four short rounded toes and visible webbing.
   Avoid oversized claws or weapon-like talons.
7. **Armor pattern** — irregular, offset mineral scutes across shoulders and back, with
   a few small smooth gaps so the body does not read as a generic crocodile scale pattern.
8. **Color identity** — dark peat-green base, deep blue-green mineral plates, muted amber
   eye accents, and a warm grey underside. No copied palette from another game.
9. **Side silhouette** — slightly raised shoulder ridge, lower rear body, and a gently
   arched tail base to distinguish the creature at a distance.
10. **Face identity** — shorten and widen the snout slightly, add a rounded sensory pad at
    the nose tip, and keep the jaw line broad rather than needle-like.

## Signature tail power — Marshbreaker Combo
The tail is Mirefang's signature power source and its main gameplay identity.

- **Combo 1: Ripple Charge** — the three-lobed tail paddle gathers a muted teal glow.
  A visible water ring forms around the creature as a clear warning; the arena scenery stays still.
- **Combo 2: Twin Current Sweep** — one broad tail sweep sends two low, curved water arcs
  across the ground. The arcs are stylized water effects, not physical blades.
- **Combo 3: Marshbreaker Pulse** — the tail paddle strikes the water and releases a circular
  ripple that briefly pushes players back and interrupts their approach. It causes no gore.
- **Combo chain:** Ripple Charge → Twin Current Sweep → Marshbreaker Pulse. Each stage has
  a readable wind-up, recovery window, and dodge opportunity; do not make it unavoidable.
- The tail paddle's three rounded lobes and central mineral channel visually communicate
  the three-stage combo. The tail itself animates; only water may move in the environment.
- Balance the combo with a cooldown and clear range indicator. It is a gameplay power,
  not a real-world technique or weapon.

## Unity gameplay hookup
- Runtime behaviour: `Assets/Scripts/Runtime/MysteryWorldsMirefangTailCombo.cs`.
- The creature brain detects this component and calls its three-stage combo instead of
  resolving a generic single-hit signature attack.
- Add the component to the actual Mirefang creature root beside
  `MysteryWorldsCreatureBrain` and `MysteryWorldsCombatant`.
- Assign a visible warning object for the charge telegraph and ensure player/ally colliders
  are included in the target layer mask. Rigidbody pushback is optional; damage still works
  without a Rigidbody when colliders are present.
- Optional presentation fields are available on the combo component: tail joint, local swing
  axis, swing angle/duration, charge glow, ripple ring, left/right current arcs, and final pulse.
- Assign artist-authored ParticleSystem objects and the actual tail joint in the Mirefang
  prefab. Keep the water effects low to the ground and avoid moving plants, fog, clouds,
  terrain, or other background scenery.
- The code provides a simple local tail swing and VFX playback hooks; it does not create
  animation clips, particle assets, rig bones, or a finished HD creature.
- The code is committed but has not yet been compiled or tested inside Unity. Prefab
  references, authored particle effects, rigged tail hookup, and Android gameplay test remain pending.

## Animation identity
- Idle: slow breathing, subtle head sensing, gentle tail balance.
- Alert: crown fins lift slightly through a controlled neck/head pose; no environment movement.
- Walk: low, deliberate four-limb gait.
- Swim: tail paddle and body propulsion; only the creature and water may move.
- Warning: cheek frills open slightly and head lowers.
- Attack: short forward lunge with a clear telegraph; no gore.
- Hit: brief recoil and recovery.
- Retreat: turns and moves back into marsh cover.
- Defeat: non-graphic stillness/dissolve/retreat, never gore.

## Art and world constraints
- Must be a fresh, independently designed model; do not trace or imitate a specific game creature.
- No temples, mosques, churches, shrines, religious symbols, or worship-like silhouettes.
- Background props, plants, clouds, hills, and scenery remain static. Only avatar, creatures,
  and water may move.
- These additions are an art brief, not completed geometry, textures, rig, animation, or Unity content.

## Production acceptance
- Create front, side, rear, and three-quarter concept views before sculpting.
- Sculpt and retopologize the new silhouette; do not merely attach primitives and call it HD.
- Build a Generic quadruped rig with deformation tests for jaw, neck, limbs, tail and frills.
- Author PBR base colour, normal, metallic/smoothness and AO maps.
- Test silhouette readability at gameplay camera distance and on target Android hardware.

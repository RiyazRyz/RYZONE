# MYSTERY WORLDS — Veyrwing Rig and Flight Production Plan

Status: technical production plan only. No rig, mesh, animation, prefab, controller or playable flight feature is included in this document.

## Approved direction
Veyrwing is the original rideable aerial companion described in `VEYRWING_FLIGHT_CREATURE_SPEC.md`. The latest concept artwork is a visual direction reference, not a finished model. The final creature must be redesigned and modelled as an original species; do not trace the concept image or copy a recognisable creature from another work.

## Model and rig requirements
- Build a clean, deformable body mesh with believable mass distribution and a clear rider-safe dorsal area.
- Create four independently controlled flight membranes with separate support structures and flexible trailing edges.
- Keep the two compact rear stabilising limbs independently rigged for takeoff, landing and ground contact.
- Rig the sensory crown and feelers for small, restrained reactions.
- Use a consistent scale, forward axis and root pivot near the creature's centre of mass.
- Provide rider seat, hand grip, foot placement and safe dismount anchors.
- Create LOD meshes and mobile-friendly materials. Avoid expensive transparent overdraw on membranes.

## Suggested Unity hierarchy
```
Veyrwing_Root
  Body
  FlightRig
    Membrane_FrontLeft
    Membrane_FrontRight
    Membrane_RearLeft
    Membrane_RearRight
  StabiliserRig
    RearLimb_Left
    RearLimb_Right
  SensoryCrown
  RiderAnchors
    Seat
    LeftGrip
    RightGrip
    LeftFoot
    RightFoot
  Audio
    Breath
    Membrane
    FlightAir
    Landing
  VFX
    DustTakeoff
    Airflow
```

## Animation states
Rest/breathing; alert/sensory response; membrane unfurl; launch preparation; takeoff; stable glide; left/right banking; updraft climb; turbulence correction; descent/air braking; landing/weight settle; folded rest; calm rider bonding. Blend transitions smoothly. Membranes react to airflow without repetitive bird-like flapping.

## Flight behaviour
- Mount only after the creature voluntarily accepts the player.
- Takeoff from suitable launch areas or safe platforms.
- Assisted pitch and roll limits for mobile controls; no sudden spins.
- Tune forward speed, climb rate and turning response together.
- Updrafts assist climbing; vertical flight is limited.
- Clearly signpost severe-weather or thin-air no-flight zones and guide the creature to a safe perch.
- Queue in-flight dismount requests until safe landing.
- Keep all core objectives reachable on foot.

## Player and camera integration
Save player movement and camera state when mounting; align the avatar to seat/grip/foot anchors without snapping; restore movement and camera on safe dismount. Provide third-person follow, adjustable distance, horizon stabilisation and reduced-motion support. Mobile controls need steering, climb/descent and a separate safe-landing/dismount action.

## Audio and scene synchronisation
Use original assets only. Link animation and speed to separate breath, membrane tension, takeoff, glide, updraft, banking and landing emitters. Crossfade flight music with the environment score without masking puzzle clues. Provide positional audio and captions for important cues.

## Production and validation gates
- [ ] Original concept reviewed from front, rear, left, right, top, underside and three-quarter views.
- [ ] Silhouette reviewed for accidental similarity to existing game and film creatures.
- [ ] Mesh, topology, materials and membrane translucency approved.
- [ ] Rig and animation deformation reviewed.
- [ ] Rider anchors and camera alignment tested with the player model.
- [ ] Flight tested with keyboard and mobile controls.
- [ ] Safe landing and no-flight zones tested.
- [ ] Audio mix and accessibility tested.
- [ ] LOD, memory, CPU and frame rate profiled on representative Android devices.

## Current implementation status
This remains a production plan, not a finished rideable creature. An isolated `VeyrwingFlightController.cs` prototype has now been added. It provides mount checks, player attachment, basic steering/climb input methods and a requested safe-landing flow when a creature root and rider seat are assigned. It is not yet wired into a scene, creature acceptance AI, animation rig, mobile flight HUD or audio. No Veyrwing model, rig, prefab or Android test has been created. Do not describe the creature as rideable until these gates are completed and verified.

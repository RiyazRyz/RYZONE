# MYSTERY WORLDS — Veyrwing Rig and Flight Production Plan

Status: technical production plan only. No rig, mesh, animation, prefab, controller or playable flight feature is included in this document.

## Approved direction
Veyrwing is the original rideable aerial companion described in `VEYRWING_FLIGHT_CREATURE_SPEC.md`. The latest concept artwork is a visual direction reference, not a finished model. The final creature must be redesigned and modelled as an original species; do not trace the concept image or copy a recognisable creature from another work.

## Model and rig requirements
- Build a clean, deformable body mesh with believable mass distribution and a clear rider-safe dorsal area.
- Create four independently controlled flight membranes with separate support structures and flexible trailing edges.
- Keep the two compact rear stabilising limbs independently rigged for takeoff, landing and ground contact.
- Rig the sensory crown and feelers for small, restrained reactions; they must not become horns or decorative spikes.
- Use a consistent scale, forward axis and root pivot. The root pivot should sit near the creature's centre of mass.
- Provide a dedicated rider seat anchor, left/right hand grip anchors, foot placement anchors and a safe dismount point.
- Create LOD meshes and mobile-friendly material variants. Avoid expensive transparent overdraw on the membranes.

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

Names are a proposed integration contract; the final rig may use equivalent names if the mapping is documented.

## Animation state contract
Create separate clips or equivalent blend-tree states for:
1. Resting and breathing
2. Alert and sensory response
3. Membrane unfurl
4. Launch preparation
5. Takeoff
6. Stable glide
7. Bank left and bank right
8. Updraft climb
9. Turbulence correction
10. Descent and air braking
11. Landing and weight settle
12. Folded rest
13. Calm rider bonding

Transitions must blend smoothly. Membranes should react to speed and airflow without repetitive bird-like flapping. The body must retain believable weight and centre of gravity.

## Flight control behaviour
- Only allow mounting after the creature has voluntarily accepted the player during the bonding sequence.
- Permit takeoff only from a suitable launch area or a clearly indicated safe platform.
- Use assisted pitch and roll limits for mobile controls; avoid sudden spins.
- Forward speed, climb rate and turning response must be tuned together, with visible airflow cues.
- Updraft corridors provide climb assistance; do not permit unlimited vertical flight.
- Restrict flight in clearly signposted severe-weather or thin-air zones and guide the creature toward a safe perch.
- Dismount only at safe landing locations. If the player requests dismount in flight, queue the request until a safe landing.
- Keep objectives reachable on foot; flying must add exploration options, not block core progression.

## Player and camera integration
- Mounting should save the player's previous movement and camera state, then switch to a rider-follow mode.
- The player avatar must align to the seat and hand/foot anchors without visible snapping.
- On safe dismount, restore the player's movement and camera settings.
- Provide a third-person default camera, adjustable follow distance, horizon stabilisation and reduced-motion option.
- Add mobile touch steering, climb/descent and a clearly separated safe-landing/dismount control. Do not rely on keyboard-only input.

## Audio and scene synchronisation
Use original assets only. Connect the creature's animation and flight speed to separate breath, membrane tension, takeoff, glide, updraft, banking and landing emitters. Crossfade flight music with the environment score; never mask important puzzle clues. Use positional audio and captions for important non-verbal cues.

## Production and validation gates
- [ ] Original concept sheet reviewed from front, rear, left, right, top, underside and three-quarter views.
- [ ] Silhouette reviewed against existing game and film creature references for accidental similarity.
- [ ] Mesh, topology, materials and membrane translucency approved.
- [ ] Rig and animation clips pass deformation review.
- [ ] Rider anchor and camera alignment reviewed with the actual player model.
- [ ] Flight handling tested with keyboard and mobile controls.
- [ ] Safe landing, no-flight zones and dismount behaviour tested.
- [ ] Audio mix and accessibility options tested.
- [ ] LOD, memory, CPU and frame rate profiled on representative Android devices.

## Current implementation status
This is a production plan only. No Veyrwing model, rig, animations, Unity prefab, mount system, flight controller, mobile flight HUD, audio assets or Android test has been created. Do not describe the creature as rideable until these gates have been completed and verified.

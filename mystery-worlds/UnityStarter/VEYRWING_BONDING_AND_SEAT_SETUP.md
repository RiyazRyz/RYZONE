# MYSTERY WORLDS — Veyrwing Bonding and Seat Setup

Status: Unity source prototype and setup instructions. This is not a finished creature asset or a tested playable feature.

## Required hierarchy

Create or import an original Veyrwing creature root, then add:

```
Veyrwing_Root
  Body
  FlightRig
    LeftMembranePivot
    RightMembranePivot
    BodyPivot
    TailPivot
  RiderAnchors
    Seat
```

The `Seat` is an empty Transform positioned where the rider should sit. Align its forward axis with the creature's forward direction. The root must be the moving creature transform.

## Component setup

1. Add `VeyrwingFlightController` to the player object that already has `CharacterController` and `RiyzoneController`.
2. Add `VeyrwingBondingBehaviour` to the Veyrwing root.
3. Assign the Veyrwing root's `RiderAnchors/Seat` Transform to the bonding component's Rider Seat field.
4. Assign the player's `VeyrwingFlightController` to the bonding component.
5. Assign the player's `RiyzoneCameraFollow` to the flight controller's Follow Camera field.
6. Set the bonding range and calm speed threshold for the level.
7. Add `VeyrwingProceduralFlightMotion` to `Veyrwing_Root`.
8. Assign the left/right membrane pivots, body pivot and tail pivot in its Inspector fields. The pivots must be separate transforms whose local rotations can safely drive the attached rig meshes.
9. Ensure the creature has a clear, collision-safe landing area. Configure the flight controller's Ground Layers to the terrain layers only.

## Prototype interaction

- Approach slowly and press E on desktop, or INTERACT on mobile.
- If within range and moving calmly, the bonding component accepts the rider and requests mount.
- While mounted, desktop controls use A/D to steer, W/S for forward/back steering input, Space/Ctrl for climb/descent, and G to request landing.
- When mounted, the mobile HUD shows a steering pad, CLIMB, DESCEND and SAFE LAND controls; the flight controls hide after dismount.
- `VeyrwingProceduralFlightMotion` applies transform-based membrane flaps, body bank/pitch and tail movement while mounted. Assigning the rig pivots is required for visible motion.
- G requests a landing; the prototype uses a downward raycast to detect nearby ground before dismounting.

## Important limitations

- This is a simple acceptance gate, not advanced creature intelligence, emotion simulation or final bonding animation.
- No Veyrwing mesh, completed skeleton/rig, authored animation clips, seat model, sound or flight VFX are included. The procedural motion script only rotates assigned rig pivots.
- The controller is not yet added to a generated scene or prefab.
- Flight steering is prototype-level and has not been validated for terrain avoidance, cliffs, ceilings, weather zones or multiplayer authority.
- Unity compilation, scene play testing and Android device testing have not been performed.
- Do not present this as a finished rideable Veyrwing until those tests pass.

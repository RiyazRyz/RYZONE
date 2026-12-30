# MYSTERY WORLDS — Veyrwing Bonding and Seat Setup

Status: Unity source prototype and setup instructions. This is not a finished creature asset or a tested playable feature.

## Required hierarchy

Create or import an original Veyrwing creature root, then add:

```
Veyrwing_Root
  Body
  FlightRig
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
7. Ensure the creature has a clear, collision-safe landing area. Configure the flight controller's Ground Layers to the terrain layers only.

## Prototype interaction

- Approach slowly and press E on desktop, or INTERACT on mobile.
- If within range and moving calmly, the bonding component accepts the rider and requests mount.
- While mounted, desktop controls use A/D to steer, W/S for forward/back steering input, Space/Ctrl for climb/descent, and G to request landing.
- Mobile integration currently forwards INTERACT to bonding. Dedicated flight steering and climb/descent HUD controls are still pending.
- G requests a landing; the prototype uses a downward raycast to detect nearby ground before dismounting.

## Important limitations

- This is a simple acceptance gate, not advanced creature intelligence, emotion simulation or final bonding animation.
- No Veyrwing mesh, skeleton, animation clips, seat model, sound or flight VFX are included.
- The controller is not yet added to a generated scene or prefab.
- Flight steering is prototype-level and has not been validated for terrain avoidance, cliffs, ceilings, weather zones or multiplayer authority.
- Unity compilation, scene play testing and Android device testing have not been performed.
- Do not present this as a finished rideable Veyrwing until those tests pass.

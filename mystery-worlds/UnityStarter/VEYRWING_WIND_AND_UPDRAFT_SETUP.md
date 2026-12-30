# MYSTERY WORLDS — Veyrwing Wind and Updraft Setup

Status: source-level flight prototype. Unity scene wiring and device testing are still pending.

## What is included

- `VeyrwingWindZone.cs` defines local wind regions using a trigger collider.
- Each region can push horizontally, lift upward, and vary gently with a procedural gust.
- Overlapping regions combine their contribution.
- `VeyrwingFlightController.cs` samples the field while mounted and flying, then applies capped horizontal wind and vertical updraft influence.

## Unity setup

1. Add `VeyrwingWindZone` to an empty GameObject.
2. Add a Box Collider (or another suitable 3D Collider) and enable **Is Trigger**. The script also sets this flag at runtime.
3. Resize the collider to cover the intended wind corridor or rising air column.
4. Set **Local Wind Direction** to define the wind direction relative to the zone transform.
5. Set **Horizontal Strength** for sideways/forward drift and **Upward Strength** for lift.
6. Use modest **Gust Amount** and **Gust Frequency** values for gentle variation.
7. On the player's `VeyrwingFlightController`, tune **Wind Influence**, **Updraft Influence**, **Max Wind Speed**, and **Max Updraft Speed**.
8. Place separate zones near cliffs, canyon passages, and high-altitude routes. Keep the main objectives reachable without depending on a single strong updraft.

## Design constraints

- Wind should assist exploration, not forcibly throw the player into hazards.
- Keep zones away from narrow landing areas unless the design intentionally provides a calm landing pocket.
- Use gentle values first; tune after testing the actual creature size and camera.
- This is not a full aerodynamic simulation and does not include terrain avoidance, collision-safe navigation, weather simulation, or multiplayer-authoritative flight.

## Verification still required

- Assign and size wind colliders in a real Unity scene.
- Compile in the target Unity version.
- Test horizontal drift, lift, overlapping zones, landing and camera behaviour.
- Test performance and touch controls on Android.

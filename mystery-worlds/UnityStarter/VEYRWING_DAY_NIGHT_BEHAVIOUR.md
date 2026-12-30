# MYSTERY WORLDS — Veyrwing Day/Night Behaviour

Status: Unity behaviour source prototype and setup notes. It is not a finished creature AI or a tested scene.

## Intended natural reactions

- **Daylight:** calmer idle breathing and slow environmental observation.
- **Night:** more alert, slower head scans and increased attention to nearby movement.
- **Player nearby:** the Veyrwing notices the player and turns its head gently toward them; it does not automatically attack.
- **Mounted / flying:** head tracking is paused and breathing motion is reduced so the rider's view and flight rig remain stable.
- **Dawn and dusk:** behaviour blends gradually using the sun's elevation, rather than switching abruptly.

## Unity setup

1. Add `VeyrwingAmbientBehaviour` to the Veyrwing root.
2. Assign the level's directional Sun Light to **Sun Light** and leave **Use Sun Light** enabled to derive daylight from its elevation.
3. Assign a separate head-look pivot to **Head Look Pivot**.
4. Assign a separate chest or breathing pivot to **Breathing Pivot**. Do not assign the root or a pivot already driven by another animation script.
5. Assign the player Transform to **Player Target**, or allow the component to find the player's `VeyrwingFlightController`.
6. Adjust awareness range, head turn speed and breathing amount for the creature rig.
7. If the level's day/night system exposes a normalized daylight value (0 = night, 1 = day), call `SetDaylight(value)` instead of using the Sun Light reference.

## Connected systems

- `VeyrwingFlightController` informs this behaviour when the player mounts and dismounts.
- The procedural flight motion script remains responsible for membrane flaps, flight banking and tail movement.
- This ambient script controls only the assigned head-look and breathing pivots to avoid competing with the flight rig.

## Limitations

- No Veyrwing mesh, skeleton, facial animation, final AI, habitat routines or environmental day/night controller is included.
- This script does not create a full day/night cycle; it reads a directional light or accepts a daylight value from a future environment controller.
- Rig pivots must be assigned in Unity.
- Unity compilation, scene testing and Android performance testing are still pending.

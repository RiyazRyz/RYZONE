# MYSTERY WORLDS — Veyrwing Obstacle Awareness

Status: source-level prototype. Scene wiring and physical-device tests are pending.

## Included behaviour

- `VeyrwingObstacleAwareness.cs` uses a forward sphere cast to detect solid colliders.
- When an obstacle is close ahead, it smoothly reduces the flight controller's target forward speed.
- When the path clears, the speed factor smoothly returns to normal.
- The selected obstacle layer mask can exclude the creature, player, trigger volumes and decorative effects.

## Unity setup

1. Add `VeyrwingObstacleAwareness` to the Veyrwing root.
2. Add a child Transform near the creature's forward body/chest and assign it as **Probe Origin**. Keep it ahead of the rider and clear of the creature's own colliders.
3. Set **Obstacle Layers** to layers containing solid terrain and obstacles only. Exclude the Veyrwing and rider layers.
4. Tune **Probe Distance**, **Probe Radius**, **Minimum Speed Factor**, and **Response Speed** after assigning the real creature dimensions.
5. Keep the creature's forward probe clear of decorative trigger volumes.
6. Test near trees, rock faces, canyon walls and landing platforms. Check both forward travel and turning.

## Important limitations

- The system only slows down; it does not steer around obstacles, climb automatically, detect every side/rear collision, or guarantee collision-free flight.
- It is not a replacement for level design, collider setup, terrain navigation or a proper flight physics controller.
- The source has not yet been compiled in Unity or tested on Android.

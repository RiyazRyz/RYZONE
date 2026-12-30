# Companion Creature Animation Setup

## Prefab preparation
1. Add an Animator to the original creature prefab or one of its children.
2. Assign an Animator Controller containing idle, walk and run states.
3. Add two parameters with these exact defaults:
   - `MoveSpeed` — Float, where 0 is idle and values approach 1 while running.
   - `IsMoving` — Bool, true while the creature is moving.
4. Create transitions using those parameters. Keep transitions smooth and avoid abrupt snapping.
5. Add `MatchCreatureAnimationDriver` to the creature root. Assign the Animator if it is nested; otherwise the script finds a child Animator.

## Runtime behaviour
The driver measures actual creature movement and updates the Animator parameters. The existing follow behaviour moves the creature toward its player's follow position. When the player is stationary, the creature settles into idle; when the player moves, it can transition to walk/run according to the Animator Controller thresholds.

## Original creature art
The prefab still needs an original non-cartoon 3D mesh, skeleton, skinning, materials, idle/walk/run animation clips, sounds and tested colliders. This script does not generate those assets.

## Boundaries
This is local animation parameter wiring only. It does not provide navmesh pathfinding, terrain obstacle avoidance, group formations, network animation replication, or final creature AI. Unity compilation and Android/iOS testing remain pending.

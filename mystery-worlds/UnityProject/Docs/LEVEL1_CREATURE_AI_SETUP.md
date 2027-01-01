# Level 1 Creature AI Setup

## Controller added

`MysteryWorldsCreatureAiController` provides a NavMesh-based state loop:

- Idle: waits within its home area.
- Pursue: follows the Avatar after entering detection range.
- AttackWindow: briefly enables the assigned attack-contact trigger, then closes it.
- ReturnHome: returns to its recorded spawn position when the Avatar is outside detection range.

The controller is a reusable foundation. It does not supply creature-specific intelligence, authored animation clips, pathfinding surfaces, or final balancing.

## Per-creature prefab wiring

1. Ensure the creature prefab has a valid NavMeshAgent.
2. Add `MysteryWorldsCreatureAiController` to the creature root.
3. Assign the Avatar Transform at runtime with `SetAvatarTarget(Transform)` after the Avatar is spawned.
4. Assign the dedicated `MysteryWorldsCreatureAttackContact` trigger collider.
5. Keep the trigger disabled outside the AI attack window. The controller enables it only during the short authored window and disables it afterward.
6. Assign the creature Animator if available. The controller uses the bool parameter `IsMoving`; add and test that parameter in the creature's Animator Controller before use.
7. Bake a NavMesh for the walkable encounter floor and ensure the creature spawn point is on or close to the baked NavMesh.
8. Tune detection, attack and return distances per creature rather than assuming one shared final balance.

## Integration notes

- On spawn, set the Avatar target and the Avatar power controller's current combatant target.
- Connect creature combatant victory to the Level 1 Encounter Bridge. Stop/disable the AI when victory is accepted.
- Do not connect animation or VFX events to progression or life loss.
- The Avatar, creatures and water may move; keep all background scenery static.
- Use original fantasy creature designs and non-graphic retreat/crystal-rest presentation. No guns, religious buildings, symbols, or worship-place silhouettes.

## Validation checklist

- Confirm every creature prefab has an assigned NavMeshAgent, attack trigger, and valid target.
- Confirm the NavMesh is baked and reachable.
- Confirm attack trigger opens only during the attack window and closes after it.
- Confirm each accepted contact consumes at most one life per cooldown.
- Confirm the creature returns home when the Avatar leaves detection range.
- Confirm AI stops when the encounter is won.
- Test all 14 unique creature prefabs and profile mobile CPU, navigation and animation cost.

No Unity compile, NavMesh bake, Play Mode, or Android device test has been performed by this commit.

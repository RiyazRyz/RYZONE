# MYSTERY WORLDS — Level 1 Player Life Architecture Findings

Date: 2027-01-01
Branch: mw-level1-ai-20261231

## Verified source facts

### Architecture A — direct accepted-hit life counter
- Type: global `MysteryWorldsPlayerLives` in `Assets/Scripts/Characters/MysteryWorldsPlayerLives.cs`.
- Starts with at most 3 lives.
- `RegisterAcceptedHit()` consumes exactly one life per accepted hit.
- Dodge grants a timed invulnerability window through `GrantInvulnerability()`.
- `MysteryWorldsPlayerDodgeAction` references this global class.
- `MysteryWorldsCreatureAttackContact` resolves this global class with `GetComponentInParent<MysteryWorldsPlayerLives>()`.
- This class does not itself implement checkpoint respawn or re-enable movement.

### Architecture B — health defeat and checkpoint respawn
- Type: `MysteryWorlds.Runtime.MysteryWorldsPlayerLives` in `Assets/Scripts/Runtime/MysteryWorldsPlayerLives.cs`.
- Requires `MysteryWorldsCombatant`.
- Decrements one life when `Combatant.IsAlive` becomes false.
- Respawns at an optional Transform checkpoint, restores health, and re-enables the third-person controller.
- Disables movement and invokes the elimination event after the final life.
- Its movement reference is `MysteryWorldsThirdPersonController` in the Runtime folder.
- This class has no dodge invulnerability API.
- `MysteryWorldsCreatureAttackContact` does not resolve this namespaced class and does not call `MysteryWorldsCombatant.ApplyDamage()`.

## Confirmed integration gap

The two systems are not interchangeable. The current dodge/contact scripts use Architecture A, while the checkpoint/respawn controller is built around Architecture B. If a player uses Architecture B alone, the current creature attack contact does not apply damage to its Combatant. If a player uses Architecture A alone, its life-loss events do not automatically trigger the checkpoint/respawn controller.

The Runtime third-person controller is present in source. The exact path `Assets/Scripts/Characters/MysteryWorldsThirdPersonController.cs` does not exist; its verified path is `Assets/Scripts/Runtime/MysteryWorldsThirdPersonController.cs`.

## Asset and test status

- The current branch tree contains no serialized Unity `.prefab` or `.unity` assets.
- Therefore no actual Avatar component composition, Inspector references, checkpoint Transform, or event listeners can be confirmed from repository assets.
- No Unity Editor compilation, Play Mode test, NavMesh bake, or Android device test has been performed.

## Safe next implementation sequence

1. Keep both existing systems intact until an actual player prefab is available.
2. Select one canonical life model for Level 1. The decision must specify whether a creature contact consumes a life immediately, or whether it damages health and consumes a life only when health reaches zero.
3. Implement the matching contact/damage and dodge integration for that selected model.
4. Add an explicit checkpoint fallback policy and test zero-life elimination, respawn, and dodge overlap cases in Unity Play Mode.
5. Re-run the prefab/scene audit after the real Avatar prefab and Level 1 scene are added.

No runtime behavior was changed by this findings document.

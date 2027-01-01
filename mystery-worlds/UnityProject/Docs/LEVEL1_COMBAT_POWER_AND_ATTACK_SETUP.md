# Level 1 Combat, Avatar Power, and Creature Attack Setup

## Added components

- `MysteryWorldsCreatureCombatant`: creature health and one-time non-graphic victory event.
- `MysteryWorldsAvatarPowerController`: configurable Avatar fantasy power with cooldown.
- `MysteryWorldsCreatureAttackContact`: trigger-window contact that consumes one Avatar life per configured cooldown.
- Existing `MysteryWorldsPlayerLives`: three-life state.
- Existing `MysteryWorldsLevel1EncounterBridge` and `MysteryWorldsLevel1CreatureSpawner`: ordered encounter and prefab spawning.

## Unity Inspector wiring

1. Add `MysteryWorldsCreatureCombatant` to each creature prefab. Set its exact creature ID and health.
2. On the spawned creature's combatant, connect `On Victory(string)` to the Level 1 Encounter Bridge's `NotifyCombatVictory(string)`.
3. Add `MysteryWorldsAvatarPowerController` to the Avatar root. Connect the mobile power button to `TryCastPower()`.
4. When the spawner successfully creates a creature, assign its combatant to the Avatar power controller using `SetCurrentTarget(MysteryWorldsCreatureCombatant)`.
5. Add `MysteryWorldsPlayerLives` to the Avatar root and connect its events to the HUD and non-graphic retreat/recovery flow.
6. Add a dedicated trigger collider and `MysteryWorldsCreatureAttackContact` to the creature attack contact object. Keep the collider disabled outside the authored attack window. Ensure the Avatar's collider hierarchy can reach the lives component via `GetComponentInParent`.
7. Connect accepted encounter victories to the spawner's `DespawnAfterAcceptedVictory(string)` and the next encounter start flow. Do not connect VFX or animation-only events to gameplay victory.

## Important limitations

- These components provide a small single-player combat foundation, not complete creature AI or animation-driven attack choreography.
- The attack contact script relies on the scene/controller enabling the trigger only during a real attack window.
- Tune health, power strength, and cooldowns during playtesting; the defaults are placeholders for balancing, not final design values.
- Multiplayer must validate power casts, creature health, attacks, lives, and victory on a trusted server.
- No guns, graphic defeat visuals, religious structures/symbols, or moving background scenery.
- No monthly cash reward system is included. The Golden Egg remains the ordinary Level 1 final reward.

## Test checklist

- Spawn each creature using the exact ID and assigned prefab.
- Confirm one Avatar power cast affects only the current target and respects cooldown.
- Confirm a creature victory event is raised once and the bridge accepts only the expected current ID.
- Confirm creature attack trigger consumes one life per cooldown, and three accepted hits reach the non-graphic end/recovery state.
- Confirm recovery restores only the intended life count.
- Test all 14 encounters in order, then unlock and claim the Golden Egg once.
- Run Unity compilation, Play Mode tests, Android device testing, and mobile performance profiling.

No Unity compilation or Play Mode test has been run by this commit.

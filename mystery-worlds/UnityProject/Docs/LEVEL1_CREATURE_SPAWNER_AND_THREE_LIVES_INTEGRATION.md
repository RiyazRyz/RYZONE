# Level 1 Creature Spawner and Three-Life Integration

## Added runtime components

- `MysteryWorldsLevel1CreatureSpawner`: instantiates only explicitly assigned creature prefabs by the exact Level 1 creature ID.
- `MysteryWorldsPlayerLives`: tracks the player's three lives and exposes UnityEvents for UI/recovery/retreat presentation.

These are runtime scripts, not finished scenes, creature models, combat AI, or a tested Android build.

## Creature prefab setup

1. Open the Level 1 gameplay scene.
2. Add `MysteryWorldsLevel1CreatureSpawner` to the Level 1 encounter manager.
3. Assign a dedicated `spawnPoint` Transform.
4. Add one prefab entry per creature. IDs must match exactly:
   - `thornmaw-boar`
   - `mirefang-crocodile`
   - `canopy-prowler`
   - `venomcrest-serpent`
   - `stonehide-bear`
   - `webveil-spider`
   - `emberclaw-scorpion`
   - `mistfang-wolf`
   - `cliffstorm-eagle`
   - `rootbreaker-ram`
   - `deepwater-guardian`
   - `nightglass-panther`
   - `ironback-monitor`
   - `rock-titan`
5. Assign original, rigged prefabs only. Empty mappings intentionally fail with a clear error; no cubes or substitute creatures are spawned.
6. In the Level 1 Encounter Bridge Inspector, connect `On Spawn Requested(string)` to the spawner's `SpawnCreature(string)` method.
7. Connect the trusted combat controller's accepted-victory callback to `NotifyCombatVictory(string)`. Do not connect animation events or VFX events to this method.
8. After the bridge accepts a victory, call `DespawnAfterAcceptedVictory(string)` for the matching creature.

## Three-life setup

1. Add `MysteryWorldsPlayerLives` to the player Avatar root.
2. Connect `On Lives Changed(int current, int maximum)` to the HUD.
3. Call `RegisterAcceptedHit()` only after the combat controller validates an incoming gameplay hit.
4. Use `On Player Needs Recovery` for a non-graphic retreat/recovery flow while at least one life remains.
5. Use `On Player All Lives Used` for a non-graphic crystal-rest / match-end flow.
6. A validated in-game recovery action may call `RestoreOneLife()`; do not call it from a cosmetic VFX event.

## Safety and authority boundaries

- The three-life component is local runtime state. Multiplayer must validate hits, recovery, and life changes on a trusted server before production use.
- The spawner does not implement creature AI, combat, damage, rewards, or network replication.
- Keep scenery static; only the Avatar, creatures, and water may move under the current art-direction rule.
- No religious buildings, symbols, or worship-place silhouettes may appear in any scene or asset.
- Use original fantasy effects and non-graphic defeat presentation.

## Validation still required

- Assign and inspect all 14 real creature prefabs.
- Wire the bridge, spawner, combat controller, and Avatar lives in the Unity Inspector.
- Run Play Mode tests for ordered encounters, duplicate victory rejection, three-life transitions, and recovery.
- Profile mobile URP performance and test on a physical Android device.

# Match Party Companion Creature Spawner — Unity Setup

This additive local Unity component creates one companion creature instance for each online player in a `MatchPartyCreatureRoster`.

## Inspector setup

1. Add `MatchPartyCreatureRoster` to the match scene.
2. Add `MatchPartyCreatureSpawner` to a scene object (or the roster object).
3. Assign the same scene's roster component to **Roster**.
4. Assign an original creature prefab to **Creature Prefab**. The prefab must be created/imported separately; this script does not generate creature art, rigging, animation, or AI.
5. Optionally assign up to four distinct Transform objects to **Spawn Points**. If left empty, four spaced fallback positions around the spawner are used.
6. Keep **Parent Creatures To This Object** off unless you intentionally want spawned creatures to inherit the spawner object's transform.

## Runtime behaviour

- A roster player joining while online gets one creature instance.
- Repeated join events for the same player do not create duplicate creatures.
- Marking a player offline despawns that player's creature and frees its spawn position for a later eligible joiner.
- Finishing the match despawns all remaining creatures.
- The spawner reconciles already-online roster entries when enabled.

## Important boundary

This is a local scene integration only. It does not authenticate friends, create online sessions, synchronize creature movement, transfer ownership, reconnect players, or validate roster changes. Only a trusted multiplayer service should call roster join/offline methods after checking identity and eligibility. The Unity Editor compile and Android/iOS runtime have not yet been tested.

# Companion Creature Spawn and Follow Setup

## Scene objects
1. Add one active GameObject named `Match Party Systems`.
2. Add `MatchPartyCreatureRoster` and `MatchPartyCreatureSpawner` to it.
3. Assign the roster field on the spawner.
4. Assign the original creature prefab to `Creature Prefab`. The prefab should contain its own visual model, Animator, colliders and creature-specific behaviour as appropriate.
5. Create four empty child transforms around the party start area and assign them to Spawn Points 0–3. Leave the fallback positions only for a temporary greybox test.
6. Do not place four prefab instances in the scene; the spawner creates one instance per active roster player.

## Connect each player
After the trusted match adapter verifies a player and obtains that player's spawned avatar Transform, call:

```csharp
creatureSpawner.RegisterPlayerTransform(playerId, playerAvatar.transform);
```

Call it after `TryJoinMidMatch` succeeds for a joining friend. Registration can happen before or after the creature instance is created. On disconnect, the roster's `MarkPlayerOffline(playerId)` despawns that player's creature. The adapter should also call `UnregisterPlayerTransform(playerId)` if the player avatar is being removed independently.

## Match lifecycle
- Start the roster with the authenticated host.
- For each verified friend, call `TryJoinMidMatch`; the roster event creates one creature.
- Each active player's registered avatar becomes that creature's follow target.
- On match completion, call `FinishMatch`; all companion instances are despawned.
- Joining must be closed by the server when the match ends.

## Limits
This is local Unity source scaffolding. It does not create a creature model, rig, animation, AI, navigation, networked prefab, friend authentication, online matchmaking, player avatar, server authority, reconnection, or progress sync. The follow component uses a simple smoothed position/rotation target and is not obstacle-aware. Unity compilation, scene wiring and Android/iOS gameplay tests are still required.

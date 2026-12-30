# MYSTERY WORLDS — Dynamic Friends Join, Offline State & Creature Count

Status: gameplay/network integration specification plus local Unity roster-rule component. This is not a live multiplayer implementation.

## Match rules
- A match supports 1–4 players.
- Solo start: one active player and exactly one personal companion creature is requested.
- Two, three, or four active players: request one personal companion creature for each active player. Four active players means four companion creatures.
- A friend who arrives while a match is running may use **JOIN CURRENT GAME** if the room is friends-only, the match is not finished, and an open slot remains.
- The join action must be authorised by the trusted match service. A player cannot join by guessing a room identifier or bypassing friend/block rules.
- A joining friend enters the current level at a safe join point/checkpoint, receives the current objective and synchronised progress, and does not reset the existing players' progress.
- When a friend leaves or disconnects, mark that friend **OFFLINE** in the roster and stop treating them as an active player. Do not silently replace their identity with the arriving friend. A later eligible friend joins as a new roster member in an available slot.
- When the match is completed, close joining, show the result, and send all remaining players back to the game exit/lobby. No player or companion creature remains in the completed match.
- If the host leaves, the trusted service must elect/assign a new host or end the match safely. Do not make host migration a client-only decision.

## Creature rules
- One companion creature per active player.
- Creature ownership is bound to the authenticated player ID, not just the roster slot.
- On join, spawn/assign the joining player's creature at a safe spawn point.
- On offline/leave, despawn or safely park that player's creature and clear its active ownership.
- On match finish, despawn all match companion creatures.
- Creature visuals and abilities must remain fair; no player gains an unfair advantage solely from joining late.

## UI states
- Open slot: show **JOIN CURRENT GAME** to eligible online friends.
- Full room: show **ROOM FULL (4/4)**.
- Left/disconnected friend: show **OFFLINE**.
- Match complete: show results briefly, then **RETURN TO LOBBY** / automatic exit.
- Solo: show one player and one creature.
- Four-player match: show four players and four creatures.

## Security, fairness and recovery
- Only authenticated friends invited to or permitted by the private room can join.
- Enforce the four-player cap on the server, atomically, to prevent two friends taking the last slot at once.
- Server owns join/leave state, current level, progress snapshot, host assignment and match completion.
- Reconnect must verify the same player identity and restore the current checkpoint; do not duplicate their player or creature.
- Handle network timeout as offline after a server-defined grace period. Show reconnecting before final offline status where appropriate.
- Do not expose private room details to blocked or non-friend accounts.

## Local Unity component
`Assets/Scripts/Gameplay/MatchPartyCreatureRoster.cs` implements local roster rules and events for join, offline and match-finished transitions. A game adapter can listen to `PlayerCreatureRequested` and spawn one creature per active player, and listen to `MatchExitRequested` to exit the match.

## Not yet implemented
- No live network matchmaking, friend presence, invite notification or mid-match join transport.
- No server-authoritative atomic slot allocation, host migration, reconnect or progress sync.
- No actual creature prefab spawning, despawning, AI, animation or scene wiring.
- No Unity compilation or Android/iOS test has been performed.

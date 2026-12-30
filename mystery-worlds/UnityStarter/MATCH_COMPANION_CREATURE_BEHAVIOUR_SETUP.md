# MYSTERY WORLDS — Match Companion Creature Behaviour Setup

Status: additive Unity C# source support. This is not a finished creature asset or a tested game build.

## What was added

- `MatchCreatureFollowTarget` now exposes its assigned player target, current distance, and comfort-range state for other components.
- `MatchCreatureAnimationDriver` can drive an optional Animator bool named `NearPlayer` when a follow target is registered.
- The existing spawner still creates one creature per online roster player, and adds the animation driver.

## Animator parameters

Keep the existing parameters:
- `MoveSpeed` — Float, 0 to 1.
- `IsMoving` — Bool.

Optional new parameter:
- `NearPlayer` — Bool; true when the companion is within the configured near-player distance (default 3.5 Unity units).

Create transitions in the Animator Controller as desired:
- Idle / rest state when `IsMoving` is false.
- Walk / run blend driven by `MoveSpeed`.
- Optional attentive or companion-idle variation when `NearPlayer` is true.

The code only supplies parameters. It does not create animation clips, an Animator Controller, rig, mesh, or audio.

## Scene setup

1. Add `MatchPartyCreatureRoster` and `MatchPartyCreatureSpawner` to the match scene.
2. Assign the original creature prefab and up to four spawn points to the spawner.
3. After a trusted match service confirms a player's active slot, call `RegisterPlayerTransform(playerId, avatarTransform)`.
4. Ensure the creature prefab has an Animator with the parameters above. The spawner adds `MatchCreatureAnimationDriver` automatically.
5. Tune follow offset, stop distance, near-player distance, and Animator transitions for the approved creature rig.

## Current limits

- No original companion mesh, skeleton, animation clips, textures, or recorded creature sounds are included.
- No terrain navigation, obstacle avoidance, creature personality AI, or server-authoritative network movement is implemented here.
- Player registration must come from a trusted authenticated multiplayer adapter; do not accept arbitrary client-supplied player IDs.
- Unity compilation, scene wiring, and Android/iOS runtime tests have not been completed.

# Player Progress Save & Update Safety

## Non-negotiable player promise
A normal app/game update must not reset a player's Level 1 progress, completed missions, collected items, achievements, or unlocked level history. New level content is additive. Do not rename or reuse stable mission/item/achievement IDs for different meanings.

## Current local save implementation
- Script: `Assets/Scripts/Gameplay/PlayerProgressSaveSystem.cs`
- Save location: Unity `Application.persistentDataPath` (outside the app's replaceable install files).
- Versioned JSON schema with a backup copy and temporary-write step.
- Stores current level/mission, highest unlocked level, completed levels, completed mission IDs, collected item IDs, achievement IDs, and save timestamp.
- Attempts primary save first and backup if primary cannot be read.
- Rejects a save written by a newer schema instead of overwriting it.
- Save data is local to the device. This is not yet account/cloud sync and does not protect against uninstall, clearing app storage, device loss, or storage failure.

## Unity hookup
1. Add one bootstrap GameObject to the first scene and attach `PlayerProgressSaveSystem`.
2. Keep it alive across scene loads (the component calls `DontDestroyOnLoad`).
3. Ensure only one instance is created by the app bootstrap.
4. On mission start, call `SetCurrentMission(levelNumber, stableMissionId)`.
5. On mission completion, call `CompleteMission(stableMissionId)`.
6. On level completion, call `CompleteLevel(levelNumber)`.
7. Record collectibles/achievements with stable IDs using `AddCollectedItem` and `AddAchievement`.
8. Read the saved state to restore the correct checkpoint and UI; do not restart a completed level after an update.

## Update and migration rules
- Never delete the save file during an ordinary update.
- Never change the save filename or schema fields without a migration plan.
- Increase the schema version only when the data format changes; add explicit migration code before release.
- Keep existing mission/item/achievement IDs stable between Level 1 and later updates.
- Test an upgrade from the previous released build with a completed Level 1 save, a mid-mission save, and an empty/new save.
- Test backup recovery after a deliberately corrupted test copy, not a real player's only save.
- Do not make cloud sync overwrite newer local progress; future account sync needs conflict handling and server validation.

## Release limitation
This is source code only. It has not been compiled in Unity or tested on Android. The game currently has no integrated account/cloud backup, cross-device restore, or verified Level 1 checkpoint wiring. Before Play Store release, test update installation on real Android devices and confirm player progress remains intact.

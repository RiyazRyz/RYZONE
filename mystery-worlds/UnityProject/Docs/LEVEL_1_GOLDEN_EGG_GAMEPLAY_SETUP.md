# MYSTERY WORLDS — Level 1 Golden Egg Gameplay Setup

## Status
Runtime progression foundation added. It is not yet a finished or playable level. The Unity project has not been imported, compiled, or run in Unity, and no production character, terrain, puzzle props, egg model, scene, or Android build is confirmed.

## Intended Level 1 flow
1. Player starts at the authored arrival checkpoint.
2. Player explores the Lost Crystal route and reaches authored puzzle stations.
3. Each puzzle UI/interactor submits an answer to `MysteryWorldsLevel1Director.SubmitPuzzleAnswer(puzzleId, answer)`.
4. Correct answers are recorded once. Incorrect answers do not advance progression.
5. The Golden Egg unlocks only after every configured puzzle is solved.
6. The player reaches the egg and calls `TryCollectGoldenEgg()` from the interaction button after the game has validated player proximity.
7. Successful collection raises the completion event and updates the objective.
8. A fall/death recovery system may call `RespawnAtCheckpoint(player)`; checkpoint triggers may call `SetCheckpoint(transform)`.

## Unity scene wiring
- Create a Level 1 scene and add one GameObject named `Level1Director`.
- Attach `MysteryWorldsLevel1Director`.
- Configure a non-empty list of uniquely named puzzle IDs and their answers in the Inspector. Keep solution strings out of visible UI and logs.
- Assign the start checkpoint Transform.
- Connect `onObjectiveChanged` to the HUD objective label.
- Connect `onPuzzleSolved` to puzzle feedback/audio.
- Connect `onGoldenEggUnlocked` to the egg reveal/door/visual state.
- Connect `onLevelCompleted` to the Level Complete screen and reward flow.
- Connect the player puzzle submit controls to `SubmitPuzzleAnswer` and the egg interaction button to `TryCollectGoldenEgg`.
- Validate player-to-egg distance/trigger state in the interaction layer; the director intentionally does not collect the egg from a remote UI press.
- Keep scenery static. Only the player controller/Animator and configured water surface animation should move, per the approved visual rule.

## Required test cases
- Empty puzzle list never unlocks the egg.
- Unknown puzzle ID is rejected.
- Wrong answer is rejected and does not increment solved count.
- Correct answer increments count once only.
- Re-submitting an already solved puzzle does not duplicate events.
- Egg remains locked until every configured puzzle is solved.
- Egg collection succeeds once after unlock and raises completion once.
- Checkpoint respawn restores player position/rotation.
- Scene reload and Android touch interaction are tested after Unity import.

## Not yet included
This foundation does not create the world scene, 3D assets, puzzle UI, puzzle station trigger volumes, Golden Egg model/animation, enemy/boss encounter, save/cloud progression, audio, final HUD, or Android build. Those must be authored and tested before Level 1 can be called complete.

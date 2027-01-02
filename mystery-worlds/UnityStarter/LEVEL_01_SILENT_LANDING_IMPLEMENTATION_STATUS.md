# MYSTERY WORLDS — Level 1 Implementation Status

## Current milestone

A separate Unity Editor greybox builder and a local mission progression controller have been added for **Level 1 — The Silent Landing**. The existing forest test-scene builder remains unchanged and available.

## Build the Level 1 greybox

1. Open a Unity 3D project on a computer with a supported Unity Editor.
2. Copy the repository's `mystery-worlds/UnityStarter/Assets` folder into the Unity project's `Assets` folder.
3. Wait for Unity to import scripts.
4. Select **Tools > MYSTERY WORLDS > Build Level 1 - The Silent Landing**.
5. Open `Assets/Scenes/Level01_SilentLanding_Test.unity`.
6. Press Play. Use WASD/arrow keys, Shift to run, and E to interact. On a touch device, use the joystick, RUN, and INTERACT controls.

The command creates a separate Mars-inspired greybox scene. It does not overwrite `MysteryForest_Test.unity`.

## Implemented local mission sequence

1. **First Survey:** scan three geological markers.
2. **Broken Beacon:** recover three visible replacement components around the beacon.
3. **Signal Geometry:** interact with three reflector panels in sequence.
4. **The Shelter:** inspect three evidence objects.
5. **Final Discovery:** inspect the sealed route marker to show local Level 1 completion.

The mission controller gates later objective objects until the previous stage is complete. The mobile INTERACT button calls the same mission interaction method as desktop input.

## Important limitations

- All scene geometry is placeholder primitive greybox art. It is not photorealistic final terrain, a finished landing craft, beacon, shelter, or cinematic.
- Survey, component, reflector, and evidence interactions are simple proximity interactions. The final clue-based scanner, beacon assembly, reflector-angle puzzle, and shelter timeline puzzles are not yet implemented.
- No skippable landing cinematic, original scanner/audio effects, dust simulation, final character, creature assets, or final animations are included.
- Mission progress is local only. Save/resume, checkpoint persistence, server validation, rewards, and Level 2 unlock storage are not connected.
- No production multiplayer, purchases, or ad integration is included.
- The code has been committed to GitHub, but Unity Editor compilation, scene generation, gameplay, and Android device testing have not been performed in this environment.

## Definition of Level 1 complete

Do not mark this level complete or Play Store ready until the four missions are implemented as designed, progress saves and resumes correctly, production art/audio/cinematics are approved, controls/accessibility work, and Unity plus representative Android device tests pass.

## Follow-up source correction — 2027-01-02

- Corrected the generated Level 1 player's `CharacterController.center` to `Vector3.zero`. The capsule mesh is centred on its root, so the previous `(0, 1, 0)` controller offset placed the collision capsule too high relative to the visible blockout.
- This is a source-level alignment correction only. The scene builder still needs to be run in a configured Unity Editor project, then compiled and play-tested; no saved scene or Unity test result is claimed.

## Follow-up visual-state correction — 2027-01-02

- Parent each geological survey marker's cyan signal light to its marker object, and each reflector status light to its reflector panel. The mission controller deactivates the collected marker/panel; child indicators now deactivate with the objective instead of remaining visible as detached, misleading cues.
- Verified the updated builder source by fetching it again from GitHub. Unity scene regeneration and play-testing remain pending.

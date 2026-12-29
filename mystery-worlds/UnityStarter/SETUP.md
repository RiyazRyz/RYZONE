# First playable prototype — setup notes

This is the first code milestone for MYSTERY WORLDS, kept inside the existing RYZONE repository. It is a Unity C# starter slice, not a complete Unity project or a compiled game build.

## Included
- `Assets/Scripts/Player/RiyzoneController.cs`: third-person character movement, gravity, jump, run, and hooks for mobile UI controls.
- `Assets/Scripts/Camera/RiyzoneCameraFollow.cs`: smooth follow camera.

## Create the Unity project locally
1. Install a supported Unity Editor version through Unity Hub on a computer.
2. Create a new 3D (URP optional) project named `MysteryWorlds`.
3. Copy the `Assets` folder from this directory into the Unity project's `Assets` folder.
4. Create a capsule or temporary character object named `RIYZONE`; add a `CharacterController` component and `RiyzoneController`.
5. Add `RiyzoneCameraFollow` to the Main Camera and assign the RIYZONE transform as its Target. Assign the camera transform to the player controller.
6. Make a simple test ground with a Plane and a few cubes as obstacles. Press Play and test WASD/arrow keys, Shift to run, and Space to jump.
7. For mobile, create on-screen joystick/run/jump UI and connect its events to `SetMoveInput(Vector2)`, `SetRunHeld(bool)`, and `JumpPressed()`.

## Current limitations
- No final RIYZONE 3D model, rig, animations, forest art, sound, touch UI, or mobile build is included yet.
- The desktop fallback uses Unity's legacy Input Manager axes. If the project is configured for the new Input System only, enable the old Input Manager or replace that input adapter.
- Test movement, slope handling, collisions, camera clipping, and device performance before adding the next feature.

## Next milestone
Add a basic forest greybox scene, then connect a placeholder RIYZONE model and animation controller. Keep the game original and preserve all existing RYZONE app/site files.

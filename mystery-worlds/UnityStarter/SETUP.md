# First playable prototype — setup notes

This is the first code milestone for MYSTERY WORLDS, kept inside the existing RYZONE repository. It is a Unity C# starter slice, not a complete Unity project or a compiled game build.

## Included
- `Assets/Scripts/Player/RiyzoneController.cs`: third-person movement, gravity, jump, run, and mobile input hooks.
- `Assets/Scripts/Camera/RiyzoneCameraFollow.cs`: smooth follow camera.
- `Assets/Editor/MysteryForestSceneBuilder.cs`: creates a placeholder forest test scene from the Unity Editor.
- `Assets/Scripts/UI/MobileControlUI.cs`: creates a touch joystick, Run button and Jump button at runtime.

## Create and test locally
1. Install a supported Unity Editor version through Unity Hub on a computer.
2. Create a new 3D project named `MysteryWorlds`.
3. Copy this folder's `Assets` directory into the Unity project's `Assets` directory.
4. In Unity, select **Tools > MYSTERY WORLDS > Build Forest Test Scene**.
5. Open `Assets/Scenes/MysteryForest_Test.unity` and press Play.
6. Add the `MobileControlUI` component to the RIYZONE placeholder player. It creates the touch HUD at runtime. In the Editor, set **Show In Editor** to test the touch UI with a mouse.
7. For desktop movement, use WASD/arrow keys, Shift to run, and Space to jump. On a touch device, use the joystick, RUN and JUMP buttons.

## Current limitations
- Forest geometry, water, trees and the player capsule are placeholders, not finished art.
- No final RIYZONE model, rig, animations, sound, multiplayer, store, or mobile build is included yet.
- The desktop fallback uses Unity's legacy Input Manager. If the project is configured for the new Input System only, enable the old Input Manager or replace that input adapter.
- Test touch input, collisions, slopes, camera clipping, and device performance in Unity before calling this milestone complete.
- The scripts have not yet been imported into Unity or compiled/tested in the Editor.

## Next milestone
Add basic character animation and replace the capsule with an original RIYZONE model, then test the complete first forest loop on a device.

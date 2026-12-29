# First playable prototype — setup notes

This is the first code milestone for MYSTERY WORLDS, kept inside the existing RYZONE repository. It is a Unity C# starter slice, not a complete Unity project or a compiled game build.

## Included
- `Assets/Scripts/Player/RiyzoneController.cs`: third-person movement, gravity, jump, run, and mobile input hooks.
- `Assets/Scripts/Camera/RiyzoneCameraFollow.cs`: smooth follow camera.
- `Assets/Editor/MysteryForestSceneBuilder.cs`: creates a placeholder forest test scene from the Unity Editor.
- `Assets/Scripts/UI/MobileControlUI.cs`: creates a touch joystick, Run button and Jump button at runtime.
- `Assets/Scripts/Player/RiyzoneAnimationDriver.cs`: sends movement speed, grounded state, vertical speed and jump events to an Animator.
- `Assets/Editor/RiyzonePlaceholderBuilder.cs`: generates a temporary blue/white RIYZONE blockout prefab and basic Idle/Walk/Run/Jump/Fall animation clips/controller.

## Create and test locally
1. Install a supported Unity Editor version through Unity Hub on a computer.
2. Create a new 3D project named `MysteryWorlds`.
3. Copy this folder's `Assets` directory into the Unity project's `Assets` directory.
4. In Unity, select **Tools > MYSTERY WORLDS > Build Forest Test Scene**.
5. Select **Tools > MYSTERY WORLDS > Build RIYZONE Placeholder Character** to generate a temporary character prefab and simple animation assets.
6. Open `Assets/Scenes/MysteryForest_Test.unity` and press Play. To use the generated character, drag `Assets/MysteryWorlds/Characters/RIYZONE_Placeholder.prefab` into the scene, remove the old capsule placeholder, and point the camera follow target to the new character.
7. Add the `MobileControlUI` component to the RIYZONE placeholder player. It creates the touch HUD at runtime. In the Editor, set **Show In Editor** to test the touch UI with a mouse.
8. For desktop movement, use WASD/arrow keys, Shift to run, and Space to jump. On a touch device, use the joystick, RUN and JUMP buttons.
8. When an original RIYZONE rig and animation clips are ready, add an Animator to the character (or its child), create an Animator Controller with float `Speed`, bool `Grounded`, float `VerticalSpeed`, and trigger `Jump`, then add `RiyzoneAnimationDriver` to the player. Connect your own Idle/Walk/Run/Jump/Fall clips in the Animator Controller.

## Current limitations
- Forest geometry, water, trees and the player capsule are placeholders, not finished art.
- The generated RIYZONE prefab is a temporary primitive-shape blockout with simple generated motion clips. It is not the final realistic model, a production humanoid rig, or finished animation. No sound, multiplayer, store, or mobile build is included yet.
- The desktop fallback uses Unity's legacy Input Manager. If the project is configured for the new Input System only, enable the old Input Manager or replace that input adapter.
- Test touch input, collisions, slopes, camera clipping, and device performance in Unity before calling this milestone complete.
- The scripts have not yet been imported into Unity or compiled/tested in the Editor.

## Next milestone
Replace the temporary blockout with an original, properly rigged RIYZONE model and test the complete first forest loop in Unity.

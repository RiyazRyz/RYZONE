# MYSTERY WORLDS — Third-person camera setup

This adds a camera rig script only. It does not include a character model, animation clips, environment art, or a built APK.

## Unity scene setup
1. Create or open the gameplay scene and add a Camera.
2. Add `MysteryWorldsThirdPersonCamera` to that Camera.
3. Assign the player root to **Target**. The player root should contain a `CharacterController` and the `MysteryWorldsThirdPersonController`.
4. Set the camera's **Collision Layers** to include world geometry and exclude the player layer. This prevents the camera from colliding with the player capsule.
5. Keep the player root upright. The camera script controls camera orbit; it does not rotate the player.

## Mobile look input
Connect the right-side touch-look area to `SetLookInput(Vector2 dragDelta)`. Send the drag delta for each touch movement event. The left virtual joystick should continue calling the player controller's `SetMoveInput(Vector2)`; jump calls `RequestJump()`.

## Controller relationship
Assign the gameplay Camera transform to the player's `cameraTransform` field. This makes movement camera-relative. Do not assign the camera rig script to the player.

## Tuning and verification
- Start with the default follow distance and offset, then tune for the actual character rig.
- Test collision around trees, walls, doorways, and narrow passages.
- Test touch-look sensitivity on the target Android device in landscape.
- Unity compilation, scene wiring, touch UI, frame rate, and device behavior remain unverified until opened and tested in Unity on a device.

## Quality gate
A production-quality result still requires a properly licensed humanoid model, humanoid rig, walk/run/jump/idle animation clips, PBR environment materials, authored lighting, and device profiling. This script is camera behavior, not a substitute for those assets.

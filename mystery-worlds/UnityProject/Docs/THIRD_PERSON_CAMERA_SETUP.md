# MYSTERY WORLDS — Third-person camera setup

This is the camera and player-control setup guide. It does not include a character model, animation clips, environment art, or a built APK.

## Unity scene setup
1. Create or open the gameplay scene and add a Camera.
2. Add `MysteryWorldsThirdPersonCamera` to that Camera.
3. Assign the player root to **Target**. The player root should contain a `CharacterController` and the `MysteryWorldsThirdPersonController`.
4. Set **Collision Layers** to the layers containing solid world geometry. The camera script ignores colliders on the assigned target and its child hierarchy, so the player layer does not have to be excluded solely to avoid self-collision. Keep unrelated trigger volumes out of the collision mask where possible.
5. Keep the player root upright. The camera script controls camera orbit; it does not rotate the player.

## Camera collision behavior
The camera uses a non-allocating sphere cast between the focus point and its desired position. It selects the nearest hit outside the target hierarchy and shortens the camera distance by the configured padding. The cast buffer is fixed-size; unusually dense collider layouts should be tested in the actual scene. This is not a guarantee against every possible clipping case.

## Mobile look input
Connect the right-side touch-look area to `SetLookInput(Vector2 dragDelta)`. Send the drag delta for each touch movement event. The left virtual joystick should continue calling the player controller's `SetMoveInput(Vector2)`; jump calls `RequestJump()`; hold-to-run calls `SetRunInput(true)` while pressed and `SetRunInput(false)` on release.

## Controller relationship
Assign the gameplay Camera transform to the player's `cameraTransform` field. This makes movement camera-relative. Do not assign the camera rig script to the player. The controller clamps gravity to a negative value in the Unity Inspector because its jump calculation requires downward gravity.

## Tuning and verification
- Tune follow distance, target offset, collision radius, and padding for the actual character rig and level geometry.
- Fit the CharacterController capsule to the imported character; do not assume the default capsule fits every model.
- Test collision around trees, walls, doorways, and narrow passages.
- Test movement, jump, run, and touch-look sensitivity on the target Android device in landscape.
- Unity compilation, scene wiring, touch UI, frame rate, and device behavior remain unverified until opened and tested in Unity on a device.

## Quality gate
A production-quality result still requires a properly licensed humanoid model, humanoid rig, walk/run/jump/idle animation clips, PBR environment materials, authored lighting, and device profiling. These scripts provide control behavior, not the finished character or visual assets.

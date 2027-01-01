# MYSTERY WORLDS — Mobile Hero Controls Setup

Branch: `mw-level1-ai-20261231`

This setup connects the existing Hero motor, virtual joystick, third-person camera, camera swipe panel, and Jump/Run touch buttons. It is an editor setup guide; it does not create a playable scene or replace missing production art.

## 1. Required scene objects

- Hero GameObject with a `CharacterController`, `MysteryWorldsHeroCharacterMotor`, and the existing Animator driver.
- Main Camera with `MysteryWorldsHeroThirdPersonCamera`.
- Canvas set to **Screen Space - Overlay**.
- EventSystem with an Input System UI Input Module (or the project's compatible UI input module).
- One joystick background with a child handle.
- One transparent camera-look panel on the right half of the screen.
- Two action buttons: Jump and Run.

## 2. Wire the Hero and camera

1. Set the camera script's **Follow Target** to the Hero root (not a moving child bone).
2. Set the Hero motor's **Camera Transform** to the Main Camera transform.
3. Keep Animator **Apply Root Motion** disabled; CharacterController is the movement authority.
4. On the camera script, start with distance 4.2, target offset (0, 1.45, 0), and collision mask excluding the Hero layer.
5. Confirm the camera's collision mask includes environment geometry.

## 3. Wire the movement joystick

1. Add `MysteryWorldsMobileVirtualJoystick` to the joystick background.
2. Assign **Joystick Area** to its background RectTransform.
3. Assign **Handle** to the child handle RectTransform.
4. Assign **Character Motor** to the Hero motor.
5. Ensure the joystick panel does not overlap the camera-look panel or action buttons.

## 4. Wire camera swipe

1. Add `MysteryWorldsMobileCameraSwipe` to a transparent UI Image/panel on the right side.
2. Enable **Raycast Target** on the Image so it receives pointer events.
3. Assign the Main Camera's `MysteryWorldsHeroThirdPersonCamera`.
4. Keep **Require Right Half Of Screen** enabled if the left side is reserved for movement.
5. Keep this panel behind the Jump/Run buttons in Canvas sorting/hierarchy so the buttons receive their own touches.

## 5. Wire Jump and Run

1. Add `MysteryWorldsMobileActionButton` to the Jump button object; set Action = **Jump** and assign the Hero motor.
2. Add another copy to the Run button object; set Action = **Run** and assign the Hero motor.
3. The Jump button queues one jump per press; jumping only occurs while grounded.
4. The Run button stays active while held and returns to walk speed when released.

## 6. Mobile layout suggestion

- Left lower quarter: joystick.
- Right middle/lower area: camera swipe panel.
- Right lower corner: Jump button.
- Above or beside Jump: Run button.
- Keep the camera swipe panel's raycast area clear around both action buttons.

## 7. Acceptance checks (must be run in Unity on device)

- [ ] Joystick moves Hero relative to camera direction.
- [ ] Releasing joystick returns movement input to zero.
- [ ] Right-side drag orbits camera; left-side drag does not.
- [ ] Camera does not pass through walls or rocks.
- [ ] Jump press produces one jump only when grounded.
- [ ] Run remains active while held and stops on release or UI disable.
- [ ] Multi-touch allows movement joystick + camera drag + action button together.
- [ ] No UI panel blocks the other controls.
- [ ] Verify touch behavior and frame rate on the target Android phone.

**Status:** source scripts and setup instructions only. Unity compilation, scene wiring, Android build, and device acceptance are still pending.

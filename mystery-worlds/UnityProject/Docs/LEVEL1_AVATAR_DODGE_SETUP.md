# Level 1 Avatar Dodge Setup

## Added behaviour

- The existing Hero Character Motor now owns dodge movement, preserving CharacterController as the single movement authority.
- Dodge moves in the current camera-relative joystick direction; with no joystick direction it dodges forward.
- A short invulnerability window is granted through MysteryWorldsPlayerLives.
- Creature attack contact ignores a player while that invulnerability window is active.
- The mobile action button supports a new `Dodge` action alongside Jump and Run.
- Dodge start/end UnityEvents are exposed for authored animation and VFX.

## Unity setup

1. Ensure the Avatar root has `CharacterController`, `MysteryWorldsHeroCharacterMotor`, and `MysteryWorldsPlayerLives`.
2. Assign the player lives component to the motor's `Player Lives` field, or allow the motor to find it on the same Avatar root.
3. Create a UI action button and add `MysteryWorldsMobileActionButton`.
4. Set its Action to `Dodge` and assign the Avatar's Hero Character Motor.
5. Connect the motor's `On Dodge Started` and `On Dodge Ended` events to the authored dodge animation/VFX presentation. Keep those effects cosmetic; they must not change lives or combat outcomes.
6. Tune Dodge Distance, Duration, Cooldown, and Invulnerability in the Inspector after device testing.
7. Ensure the creature attack trigger uses `MysteryWorldsCreatureAttackContact`; it checks the Avatar's timed invulnerability before consuming a life.

## Design boundaries

- Dodge is a movement ability, not a damage ability.
- No automatic life restoration occurs during dodge.
- Invulnerability is short and time-limited; it is not permanent immunity.
- Only the Avatar, creatures, and water may move. Background scenery remains static.
- Keep all effects original, mobile URP-friendly, and non-graphic.

## Validation

- Test dodge with joystick directions and with no directional input.
- Confirm cooldown prevents repeated rapid dodge activation.
- Confirm a creature contact during the invulnerability window does not consume a life.
- Confirm a contact after the window expires can consume a life, subject to the attack cooldown.
- Confirm Jump and Run controls still work.
- Run Unity compilation, Play Mode testing, and physical Android device testing.

No Unity compilation or runtime test has been run for these changes.


## Direct runtime integration update — 2027-01-01

`MysteryWorldsPlayerDodgeAction` now resolves the same-root `MysteryWorldsPlayerLives` and `MysteryWorldsThirdPersonController` components, rejects the action if either is absent, grants and verifies invulnerability, and directly calls `RequestDodge()` on the movement controller. The movement controller also rejects dodge requests without a valid continuing life state or positive dodge speed/duration. This removes reliance on an Inspector UnityEvent to start the movement burst. Static source-contract tests were added and source files were fetched back from the feature branch. Unity compile, scene/prefab wiring, Play Mode, and Android device testing remain unverified.

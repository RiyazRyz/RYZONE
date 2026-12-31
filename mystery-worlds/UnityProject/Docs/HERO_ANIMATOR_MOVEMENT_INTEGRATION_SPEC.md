# MYSTERY WORLDS — Hero Animator & Movement Integration Specification

## Status and scope
This is an implementation and validation specification for connecting the original hero's Animator to the existing third-person controller. It does not create a hero mesh, animation clips, Animator Controller, or playable scene. It introduces no external assets and does not replace existing gameplay code.

## Existing project interface reviewed
The current controller file is `Assets/Scripts/Runtime/MysteryWorldsThirdPersonController.cs`. It:
- Owns movement through a Unity `CharacterController`.
- Disables Animator root motion at runtime.
- Sends `Speed` as a normalised horizontal speed value.
- Sends `IsGrounded` from the CharacterController after movement.
- Sends the `Jump` trigger when a queued jump is accepted while grounded.
- Exposes mobile movement, run, and jump methods for the touch-control layer.

The current authoring tool is `Assets/Editor/MysteryWorldsHeroAnimatorAuthoringTool.cs`. It requires real Idle, Walk, Run, and Jump clips, creates a 1D locomotion Blend Tree and uses the parameter names `Speed`, `IsGrounded`, and `Jump`.

## 1. Parameter contract
Parameter names and types must match exactly. Do not silently rename them in the Animator or controller.

| Parameter | Type | Owner / purpose |
|---|---|---|
| Speed | Float | Controller; 0 = idle, approximately 0.45 = walk threshold, 1 = full run |
| IsGrounded | Bool | Controller; current CharacterController grounded result |
| Jump | Trigger | Controller; one accepted jump request |

The controller's current Speed value is horizontal speed divided by runSpeed, clamped by the movement input path. Review the actual values in Play Mode before adjusting Blend Tree thresholds. If walk/run speeds are changed, retune thresholds using observed values rather than assuming the defaults remain correct.

## 2. State and transition requirements
- Default state: Locomotion Blend Tree (Idle / Walk / Run).
- Jump state: entered from Locomotion when the Jump trigger is received.
- Return to Locomotion only after the jump clip has progressed sufficiently and IsGrounded is true.
- Avoid a transition that can immediately re-enter Jump while the trigger or a persistent condition is active.
- Use short, reviewed blend durations; avoid abrupt pose snaps.
- Jump clip loop must be disabled unless the animation is intentionally designed to loop.
- The jump animation must not move the root because the CharacterController owns translation.

The current authoring tool provides a basic Jump state. The generated transition timing and exit behaviour are starting settings only; inspect and tune them with the actual approved clip and controller.

## 3. Clip authoring and import gates
For Idle, Walk, Run, and Jump:
- Use original or properly licensed animation authored for this hero.
- Confirm Humanoid rig compatibility and valid Avatar mapping.
- Set clip loop options deliberately: Idle / Walk / Run loop; Jump normally does not.
- Confirm in-place locomotion because root motion is disabled.
- Check foot contact, stride length, arm swing, facing direction, and pose continuity.
- Check that clothing, hair, accessories, and hands do not intersect the body or environment.
- Confirm clip frame rate and duration are suitable for mobile playback.
- Keep source provenance and licence evidence in the asset register.

Additional clips such as Start, Stop, Turn, Fall, Land, Ability, and Hit Reaction must be added only when real clips and corresponding tested state logic are available. Do not point states at placeholder clips.

## 4. Movement and animation ownership
- CharacterController owns position, gravity, collision, and jump displacement.
- Animator owns visual pose only for the current controller-driven setup.
- Keep `Animator.applyRootMotion = false` unless a separately reviewed movement architecture explicitly changes ownership.
- Do not apply root-motion displacement and CharacterController displacement to the same movement at once.
- Use camera-relative movement direction for facing; verify the visual character forward axis matches the model import settings.
- Ensure the Animator reference is assigned on the player root. Missing Animator must not break movement, but it means animation integration has not passed.

## 5. Required Play Mode test matrix
Run in Unity with the actual approved hero, clips, camera, and controller:
1. Idle for at least 10 seconds: no visible loop pop or unintended rotation.
2. Walk in each cardinal direction: stable foot contact and no skating.
3. Transition Walk ↔ Run repeatedly: no abrupt pose snapping.
4. Release movement: return smoothly to Idle.
5. Turn while moving: body facing follows movement without spinning in place.
6. Jump from standstill and while moving: one accepted jump per press, no repeated trigger.
7. Hold jump while airborne: no unintended second jump.
8. Land on flat and sloped ground: no floor penetration or stuck airborne state.
9. Test camera-relative movement at multiple camera angles.
10. Test mobile joystick and run/jump touch controls with the actual EventSystem/Input System setup.
11. Repeat with animation culling and target graphics tiers to check visible pose updates and performance.

Record Unity version, device model, graphics tier, frame-time, memory, screenshots, and any defects. Do not mark a test passed without evidence.

## 6. Mobile optimisation
- Keep the Humanoid skeleton and helper-bone count purposeful.
- Prefer in-place clips and a compact Animator state graph.
- Avoid unnecessary Animator layers, complex blend trees, and high-frequency secondary simulation.
- Configure culling and update modes only after confirming that off-screen or distant character behaviour remains correct.
- Validate skinning, animation, hair, and cloth together on the target Android device.
- A stable frame rate cannot be inferred from the device specification alone; profile the actual build.

## 7. Acceptance checklist
- [ ] Real original hero model and valid Humanoid Avatar assigned.
- [ ] Real Idle, Walk, Run, and Jump clips assigned.
- [ ] Animator parameter contract matches the controller.
- [ ] Blend Tree thresholds checked against measured Speed values.
- [ ] Root motion and CharacterController ownership verified.
- [ ] Jump trigger and landing transitions tested.
- [ ] Foot contact, clipping, and pose continuity reviewed.
- [ ] Mobile touch controls tested in Play Mode.
- [ ] Android build tested on the target device at all supported graphics tiers.
- [ ] Evidence and unresolved defects recorded.

## Current project reality
The controller and authoring-tool source files exist in the project branch, but this integration has not been compiled or tested in Unity. No production hero model, animation clips, or generated Animator Controller are confirmed. All Play Mode and Android acceptance items remain open.

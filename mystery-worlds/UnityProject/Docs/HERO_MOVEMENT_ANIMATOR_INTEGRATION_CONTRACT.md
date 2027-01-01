# Hero Movement-to-Animator Integration Contract

## Purpose

This document defines the runtime contract between an authored Hero character motor and the Unity Animator Controller created by `MysteryWorldsHeroMovementControllerBuilder`.

This is an integration specification, not a finished playable character controller. The repository does not yet contain a verified production Hero model, authored animation set, or Unity Play Mode test result.

## Required Unity components

- A production Hero prefab with a valid Humanoid Animator Avatar.
- An Animator using `MW_Hero_Full.controller` (or the controller generated at the chosen path).
- `MysteryWorldsHeroAnimatorParameterDriver` on the same GameObject as the Animator.
- A character motor that owns actual movement, collision, ground detection, and input/network authority.
- Optional `MysteryWorldsHeroFacialExpressionDriver` and `MysteryWorldsHeroFacialAnimatorBridge` with authored face blendshapes and configured expression presets.

The animation parameter driver deliberately does not read input, apply forces, move the Transform, or decide whether a jump is physically allowed. The character motor remains the single source of truth for those decisions.

## Animator parameter contract

| Parameter | Type | Meaning |
|---|---|---|
| `Speed` | Float | Normalized locomotion speed: 0 idle, about 0.45 walk, 1 run |
| `IsGrounded` | Bool | Motor's current grounded state |
| `VerticalSpeed` | Float | World vertical velocity in metres per second |
| `MoveStart` | Trigger | Start moving event |
| `MoveStop` | Trigger | Stop moving event |
| `TurnLeft` | Trigger | Authored left-turn event |
| `TurnRight` | Trigger | Authored right-turn event |
| `Jump` | Trigger | Motor-approved jump event |
| `Hit` | Trigger | Non-graphic hit/knockback reaction |

Parameter names and types are validated when the driver starts. If the controller does not match this contract, the driver logs a warning and disables itself.

## Motor integration example

Call the telemetry method after the motor has calculated its actual movement for the frame:

```csharp
// Example integration only; adapt names to the actual character motor.
float normalizedSpeed = Mathf.Clamp01(horizontalSpeed / authoredRunSpeed);
heroAnimatorDriver.SetMovement(
    normalizedSpeed,
    motorIsGrounded,
    verticalVelocity);
```

Call event methods only when the corresponding motor event really occurs:

```csharp
heroAnimatorDriver.NotifyMoveStarted();
heroAnimatorDriver.NotifyMoveStopped();
heroAnimatorDriver.NotifyTurnLeft();
heroAnimatorDriver.NotifyTurnRight();
heroAnimatorDriver.NotifyJump(); // only after the motor approves the jump
heroAnimatorDriver.NotifyHit();  // non-graphic reaction
```

Do not call start/stop every frame. They are edge events. Keep `SetMovement` as the continuous telemetry feed.

## Transition and motion review

Before acceptance, test at minimum:

1. Idle to walk, walk to run, and both transitions back to idle.
2. Start and stop clips at low and high movement speeds.
3. Left and right turns while stationary and while moving.
4. Jump, rising phase, falling phase, landing, and immediate re-jump.
5. Hit reaction while grounded and while airborne; verify it does not trap the character in a state.
6. Facial preset changes during locomotion, jump, hit, and recovery.
7. Root-motion policy: keep it disabled unless the motor is deliberately designed to consume root motion. Never let both the motor and animation move the character simultaneously.
8. Foot sliding, foot penetration, shoulder/hip twisting, hand placement, and full-body silhouette.

## Mobile performance and safety

- Prefer one main Hero Animator and avoid unnecessary Animator layers.
- Keep blendshape channels limited to authored facial needs.
- Avoid per-frame allocations in runtime animation code.
- Use non-graphic hit/recovery animations only.
- The character, creatures, and water are the only world elements intended to move under the current art direction; background foliage, clouds, hills, mountains, and props remain static.
- Do not add religious buildings, symbols, worship-place silhouettes, or similar structures to the Hero or any scene.

## Acceptance status

Current repository work provides the Animator controller builder, facial expression driver/bridge, and parameter driver source code. The required production animation clips and Hero model are not yet supplied. No Unity compilation, controller generation, Play Mode test, Android profiling, or APK validation is claimed by this document.

Acceptance requires the above checks to be run in the declared Unity project using the actual imported Hero assets and a supported Android device.

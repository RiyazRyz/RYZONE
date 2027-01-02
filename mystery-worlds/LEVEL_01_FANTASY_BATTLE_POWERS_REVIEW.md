# Level 1 Fantasy Battle Powers — Static Review

Review target: draft PR #48, branch `mystery-worlds-level1-fantasy-battle-powers-20270102`.

## Scope and limitation
This is a source-level review of the three C# files in the PR. Unity Editor compilation, scene wiring, play-mode tests, Android builds, animation, VFX, and audio were not run. This report does not approve or merge the PR.

## Findings

### 1. Temporary effects can overwrite each other
`FantasyBattleVitals.TemporaryShield`, `TemporarySlow`, and `TemporarySpeedBoost` each start independent coroutines and restore a previously captured value. If effects overlap, an earlier coroutine can restore its old value while a later effect should still be active. For example, two shields can cause the shield to switch off when the first timer ends. Speed slow/boost combinations can also restore stale multipliers.
**Required fix:** use one managed effect state per effect type or an expiry/token system; define how overlapping slow and boost effects combine; ensure only the current effect owner can clear the state.

### 2. `effectRunning` is never set
`Level1FantasyBattlePowers.IsReady` checks `effectRunning`, but no code sets it to true. The property therefore does not represent active effects. `TryBeginPower` currently relies on cooldown only, so the field is misleading rather than an effective lock.
**Required fix:** remove the field and simplify `IsReady`, or implement a deliberate active-cast lifecycle with reliable completion and cancellation.

### 3. Healing Aura only heals explicitly assigned teammates
The component uses the Inspector-assigned `nearbyTeammates` array and checks distance. It does not discover nearby teammates, and it excludes the owner. This is acceptable only if the scene setup explicitly assigns all valid teammates and the intended rule is teammate-only healing.
**Required fix:** document and validate the Inspector wiring, or connect it to the team's authoritative roster/range query. Add a clear test for empty or missing arrays.

### 4. Lightning Dash is a single CharacterController.Move
The dash applies one immediate movement step. It does not check collision path, slope/step behaviour, or whether the dash should be interrupted by obstacles. The fallback direction can also be non-horizontal if the transform forward is nearly vertical.
**Required fix:** use a bounded dash routine with collision-aware movement and a normalized horizontal fallback; test against walls, slopes, and edges.

### 5. Battle rules are not implemented by this prototype
The scripts do not implement the agreed three-life player rule, elimination/spectator state, battle progression, network authority, or a full damage/respawn lifecycle. `ApplyPowerImpact` is only a local health decrement and does not trigger defeat handling.
**Required fix:** keep this PR labelled as a local powers prototype until the battle state machine and agreed life rules are implemented and tested.

### 6. Cinematic feedback needs lifecycle and camera ownership checks
The feedback script assumes it owns the camera's local position while shaking. If another camera system moves the same transform, restoring `cameraBaseLocalPosition` can overwrite that movement. It also does not restore particle/audio state beyond stopping the shake coroutine.
**Required fix:** route shake through the camera rig's additive offset, or isolate a dedicated child transform; test enable/disable and camera switching.

### 7. Unity compatibility remains unverified
`RiyzoneController` uses the legacy Input Manager APIs (`Input.GetAxisRaw`, `Input.GetButtonDown`, `Input.GetKey`). These may be unavailable or disabled if the project is configured for the new Input System only.
**Required fix:** inspect Project Settings → Player → Active Input Handling and confirm the project's intended input backend before accepting the controller.

## Acceptance checklist before merge
- Fix and test overlapping temporary effects.
- Resolve the unused `effectRunning` state.
- Define and test Healing Aura target wiring.
- Make Lightning Dash collision-aware and horizontal.
- Keep three-life/elimination rules explicitly tracked as not implemented until completed.
- Make camera feedback safe with the actual camera rig.
- Confirm Input System configuration and compile in the target Unity version.
- Run Play Mode tests for all six powers and a representative Android build.

## Verdict
**Not ready for production approval.** The PR is a useful local prototype, but the findings above need resolution and Unity validation. No gameplay files were changed by this review.
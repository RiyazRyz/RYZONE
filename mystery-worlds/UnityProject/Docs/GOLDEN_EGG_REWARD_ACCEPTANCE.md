# MYSTERY WORLDS — Step 15 Golden Egg Reward Acceptance

**Reward ID:** `golden-egg`  
**Stage:** Level 1, Step 15 — final reward after the 14 creature encounters  
**Status:** Acceptance/design specification. Existing reward logic has been authored previously, but Unity execution and end-to-end verification are not confirmed.

## 1. Unlock authority

- The Golden Egg must remain locked until all 14 required creature victories have been accepted by the existing progression authority.
- Required ordered creature IDs:
  1. `thornmaw-boar`
  2. `mirefang-crocodile`
  3. `canopy-prowler`
  4. `venomcrest-serpent`
  5. `stonehide-bear`
  6. `webveil-spider`
  7. `emberclaw-scorpion`
  8. `mistfang-wolf`
  9. `cliffstorm-eagle`
  10. `rootbreaker-ram`
  11. `deepwater-guardian`
  12. `nightglass-panther`
  13. `ironback-monitor`
  14. `rock-titan`
- A victory counts only when the existing combat/progression system accepts it; UI animation, client-only button presses, duplicate callbacks, or an unverified creature defeat must not count.
- Keep the ordered completion state authoritative and persistent using the project's existing progression/save architecture. Do not create a second competing progression store.
- Reject missing, duplicated, out-of-order, or mismatched creature IDs safely. A retry must not award duplicate progress.
- The final unlock must be derived from the complete set of 14 accepted victories, not from a manually set UI flag.

## 2. Reward claim rules

- The Golden Egg is a Level 1 in-game reward, not a cash-prize mechanism.
- The reward may be granted/claimed once per valid Level 1 completion profile, according to the existing save/profile identity rules.
- Do not mark the reward claimed before the reward provider confirms the grant.
- If grant confirmation fails or is unavailable, keep the reward pending and allow a safe retry without duplicate grant.
- Duplicate callbacks and repeated taps must not create multiple grants.
- Do not introduce a monthly cash reward, real-money payout, gambling, paid chance, or cash-equivalent promise.

## 3. Reveal and presentation

- Present a clear transition from the accepted Rock Titan victory to the Golden Egg reveal.
- The egg must be a distinct, original, polished 3D reward asset with a readable silhouette and gold PBR finish; do not substitute a primitive placeholder for final art.
- Use a restrained, mobile-friendly reveal: controlled light bloom, a small number of sparkles, and a short celebratory sound cue authored for the project.
- The egg itself may have a small reveal animation. Do not animate unrelated background scenery or props.
- UI must clearly distinguish **Unlocked**, **Claim pending**, and **Claimed** states and provide readable feedback when a grant cannot yet be confirmed.
- Provide a clear Continue/return action after the reward state is resolved; avoid trapping the player in the reveal screen.
- Ensure text contrast, safe-area layout, touch target size, and landscape mobile scaling.

## 4. Failure and replay cases

Validate all of the following:
- Before 14 accepted victories: egg remains locked and cannot be claimed.
- After only 13 accepted victories: egg remains locked.
- After the 14th accepted victory: egg unlocks exactly once.
- A duplicated Rock Titan victory callback does not unlock or grant twice.
- Reopening the game preserves the correct unlocked/claimed state.
- A failed reward-provider response leaves the claim pending and safely retryable.
- Repeated taps while a claim is pending do not create concurrent duplicate grants.
- A successful provider confirmation changes state to Claimed exactly once.
- A reset/new profile follows the project's documented profile rules and does not leak another profile's reward state.

## 5. Asset and technical acceptance

Required inspected evidence:
1. Original production egg mesh, topology, UVs, and front/side/three-quarter views.
2. Artist-authored PBR maps and material configuration compatible with URP.
3. Mesh bounds, collision/interaction setup, and mobile-appropriate LOD or equivalent cost controls.
4. Imported reveal animation and any supporting animation controller.
5. Authored reveal VFX and sound asset references; confirm no missing references.
6. Actual scene UI wiring for Locked, Unlocked, Claim pending, and Claimed states.
7. Progression audit proving all 14 exact creature IDs are required.
8. Reward-flow audit proving one-time grant semantics and retry behavior.
9. Unity Play Mode end-to-end evidence from a clean profile through all 14 victories to the reward claim.
10. Android build and physical-device checks for touch, safe areas, rendering, memory, and frame pacing.

A design document or source-only GitHub check is not proof of a completed reward flow. Keep the reward **Logic authored; Unity run not verified** until actual Unity and device evidence is inspected.

## 6. Global project constraints

- No temples, mosques, churches, shrines, worship buildings, religious symbols, or shapes resembling places of worship.
- No guns; the preceding encounters use fantasy powers only.
- No gore or graphic injury.
- Only the Avatar, creatures, and water may move; background scenery and props remain static.
- Keep the reward original and do not copy proprietary game assets, logos, animation, VFX, or sound.

# MYSTERY WORLDS — Level 1: Golden Egg

## Progress status
The runtime progression script now enforces the agreed 15-step structure:
- Steps 1–14: one distinct dangerous creature encounter per step.
- Step 15: Golden Egg discovery and Level 1 completion.

This is a progression-code milestone, not a claim that the complete playable level is finished. The Unity project has not yet been imported, compiled, or run in Unity. Production creature models/rigs/AI, player character assets, terrain, encounter spaces, egg model, scene, audio, and Android build are not yet confirmed.

## Approved level structure

| Step | Required content | Completion gate |
|---|---|---|
| 01 | Unique dangerous creature 01 | Win encounter 01 |
| 02 | Unique dangerous creature 02 | Win encounter 02 |
| 03 | Unique dangerous creature 03 | Win encounter 03 |
| 04 | Unique dangerous creature 04 | Win encounter 04 |
| 05 | Unique dangerous creature 05 | Win encounter 05 |
| 06 | Unique dangerous creature 06 | Win encounter 06 |
| 07 | Unique dangerous creature 07 | Win encounter 07 |
| 08 | Unique dangerous creature 08 | Win encounter 08 |
| 09 | Unique dangerous creature 09 | Win encounter 09 |
| 10 | Unique dangerous creature 10 | Win encounter 10 |
| 11 | Unique dangerous creature 11 | Win encounter 11 |
| 12 | Unique dangerous creature 12 | Win encounter 12 |
| 13 | Unique dangerous creature 13 | Win encounter 13 |
| 14 | Unique dangerous creature 14 | Win encounter 14 |
| 15 | Golden Egg discovery | Complete the egg interaction |

The 14 creature identities, appearances, abilities, encounter arenas, and animation sets must be designed as original content. Do not copy creature designs or assets from other games. Each encounter should have its own readable challenge and fair counterplay. Exact creature names and gameplay behaviours remain to be authored; the numbered slots above are not final creature designs.

## Runtime progression API

MysteryWorldsLevel1Director requires exactly 14 configured CreatureStepDefinition entries. Each entry needs a unique stable ID, creature display name, and objective text.

- CompleteCreatureStep(creatureStepId) advances only the currently active encounter. Calls for future, previous, unknown, or duplicate IDs are rejected.
- After encounter 14 is completed, onGoldenEggUnlocked fires and the objective changes to Step 15.
- TryCollectGoldenEgg() succeeds only after all 14 creature encounters are complete. The interaction layer must first validate player proximity.
- SetCheckpoint(transform) updates the respawn point.
- RespawnAtCheckpoint(player) restores player position and rotation.

The encounter AI/combat controller must call CompleteCreatureStep only after its own win condition is satisfied. Entering a trigger alone must not award a win.

## Unity scene wiring

1. Create the Level 1 scene and add a Level1Director GameObject.
2. Attach MysteryWorldsLevel1Director.
3. Configure exactly 14 unique creature entries in the Inspector.
4. Assign the starting checkpoint and Golden Egg spawn transform.
5. Create 14 distinct encounter areas and connect each encounter's confirmed win event to CompleteCreatureStep with that entry's ID.
6. Connect onObjectiveChanged to the HUD.
7. Connect onCreatureStepStarted / onCreatureStepCompleted to encounter activation, feedback, and audio.
8. Connect onGoldenEggUnlocked to the egg reveal and crystal-chamber access.
9. Connect the nearby egg interaction to TryCollectGoldenEgg.
10. Connect checkpoint triggers and player recovery to the checkpoint methods.

## Visual and motion rules

- Target realistic, high-detail mobile 3D quality using original/licensed assets and properly authored PBR materials, rigs, animation, lighting, shadows, and LODs.
- Keep mountains, forest, trees, flowers, clouds, buildings, bridges, and other scenery static.
- Only the player character and water surface should animate/move, following the user's motion requirement. Creature encounter animations are gameplay character animations; do not animate background scenery.
- Water animation must use a compatible material/shader and be profiled on target Android hardware.

## Required validation

- Configuration with fewer or more than 14 creature entries is rejected as incomplete.
- Duplicate or blank creature IDs prevent valid configuration.
- Only the current creature ID can advance progression.
- Replaying a completed creature step does not advance the counter again.
- Step 15 cannot unlock before all 14 encounters are won.
- Golden Egg cannot be collected before unlock and can be collected only once.
- Checkpoint respawn restores position and rotation.
- Test all 15 steps in Unity Play Mode, then build and test on the target Android device.

## Not yet complete

No production creature assets or behaviour, finished world scene, 3D hero/rig, encounter arenas, Golden Egg asset, final HUD art, sound, Android build, or device test is confirmed. A local Level 1 save/load code foundation has since been added; it is not yet Unity-tested. Do not report Level 1 as complete until those are implemented and the full 15-step playthrough passes in Unity and on Android.


## Creature victory event bridge

Each of the 14 encounter roots can use `MysteryWorldsCreatureEncounterBridge`:
1. Attach one bridge to the encounter root.
2. Assign the shared `MysteryWorldsLevel1Director`.
3. Enter the same unique creature step ID configured in the director.
4. Connect the creature AI/combat controller's confirmed victory UnityEvent to `NotifyEncounterWon()`.
5. Connect `onAcceptedAsCurrentStep` to the encounter's completed feedback/exit unlock.
6. Optionally connect `onRejectedAsOutOfOrder` to a neutral locked-step response.

The bridge prevents duplicate accepted signals from the same encounter instance. It does not implement creature AI, combat, health, or victory detection; those systems must be authored separately. Do not connect a simple trigger-enter event as the victory event.

## Player three-life rule (runtime foundation)

`MysteryWorldsPlayerLives` is the player-side life controller. Add it to the same player root as `MysteryWorldsCombatant` and `MysteryWorldsThirdPersonController`. Assign a real checkpoint Transform to `Respawn Point` in the Inspector.

- The player starts with exactly 3 lives by default.
- Each defeat consumes one life.
- If at least one life remains, the player respawns after the configured delay and health is restored.
- On the third defeat, movement is disabled and `onPlayerEliminated` fires. Connect this event to a spectator-camera controller and HUD in the scene.
- Connect `onLivesChanged` to a three-heart/three-life HUD display, and `onPlayerRespawned` to any respawn feedback.

This is a code foundation only. Checkpoint placement, full spectator HUD polish, co-op network synchronisation, and Unity Play Mode validation remain outstanding. The script does not create a finished scene or APK.

## Cooperative teammate healing power

Add `MysteryWorldsTeammateHealing` to each player-side character that can provide support. It requires `MysteryWorldsCombatant` on the same root.

- The default heal restores up to 25 health to one nearby teammate within 8 metres.
- A successful heal starts a 12-second cooldown.
- Only living `Player` / `Ally` team members can be healed; enemies, neutral characters, self-targets, defeated teammates, out-of-range targets, and full-health targets are rejected.
- The mobile HUD now includes a HEAL button that calls `TryHealNearestTeammate()`, which selects the nearest eligible living teammate inside the heal range.
- A successful heal starts the cooldown; the HUD displays HEAL READY or the remaining cooldown.
- The targeting helper still relies on local scene objects. Multiplayer/network authority and replicated healing are not implemented.
- Connect `onHealSucceeded`, `onHealRejected`, and `onCooldownStarted` to HUD feedback.

This is a cooperative-healing code foundation, not a completed inventory, targeting UI, network synchronisation, or tested multiplayer feature. Unity Play Mode and co-op validation remain outstanding.

## Three-slot fantasy power system

Add `MysteryWorldsFantasyPowerSlots` to the player root beside `MysteryWorldsCombatant`. The default three slots are:

| Slot | Power | Default effect | Cooldown |
|---|---|---:|---:|
| 1 | Arcane Bolt | 20 damage to an enemy within 12 m | 5 s |
| 2 | Crystal Pulse | 12 damage to an enemy within 7 m | 8 s |
| 3 | Guardian Shield | Adds 30 shield points to the caster | 14 s |

- Mobile HUD buttons call `CastSlot(slotIndex, target)`. Pass the selected enemy combatant for slots 1 and 2; slot 3 does not need a target.
- Offensive powers only affect living `Enemy` combatants. Friendly, neutral, defeated, self, and out-of-range targets are rejected.
- Slot cooldowns are independent. Connect `onCooldownUpdated`, `onSlotReady`, `onPowerApplied`, and `onPowerRejected` to the HUD.
- Power amounts, ranges, and cooldowns are editable per slot in the Unity Inspector.

These are starter tuning values, not final balance. Visual effects, targeting/aim selection, animation, audio, network authority, and Play Mode testing are not yet implemented. The script does not create finished power VFX or a playable build.

## Creature signature abilities — setup

The runtime now includes MysteryWorldsCreatureSignatureAbility. Add it to each creature prefab beside MysteryWorldsCreatureBrain and MysteryWorldsCombatant. The brain automatically finds the component and uses it when the telegraphed attack resolves.

Choose the matching Inspector profile:

1. Thornmaw Boar — Bramble Charge
2. Mirefang Crocodile — Marsh Ring
3. Canopy Prowler — Sky Pounce
4. Venomcrest Serpent — Rune Burst
5. Stonehide Bear — Guard Break
6. Webveil Spider — Crystal Snare
7. Emberclaw Scorpion — Scorch Arc
8. Mistfang Wolf — Echo Pounce
9. Cliffstorm Eagle — Dive Mark
10. Rootbreaker Ram — Barrier Rush
11. Deepwater Guardian — Tide Surge
12. Nightglass Panther — Shadow Strike
13. Ironback Monitor — Tail Sweep
14. Rock Titan — Crystal Quake

The profiles give each encounter different damage, reach, area radius, or temporary shield behaviour. All effects only affect living Player/Ally targets; area profiles use a physics overlap query. Damage Tuning, Reach Tuning, and Extra Area Radius can be adjusted per prefab without changing the signature identity.

This is an AI-combat code foundation. It does not yet provide unique creature locomotion, navigation, status effects, animation/VFX/audio, destructible scenery, or multiplayer authority. Add suitable colliders/layers and test the overlap radius in Unity Play Mode before balancing. No Unity compile or device test has been run.

## Three-power mobile HUD, health and lives

The generated landscape HUD now targets MysteryWorldsFantasyPowerSlots (not the older two-slot component). Attach these components to the player root:

- MysteryWorldsThirdPersonController
- MysteryWorldsThirdPersonCamera (scene camera rig)
- MysteryWorldsCombatant with Team set to Player
- MysteryWorldsPlayerLives with a valid checkpoint assigned
- MysteryWorldsFantasyPowerSlots
- MysteryWorldsMobileTouchControls

The HUD builds three touch power buttons plus a HEAL button. Arcane Bolt and Crystal Pulse automatically select the nearest living Enemy combatant within that power's configured range. Guardian Shield applies to the player. HEAL selects the nearest eligible living Player/Ally teammate within the healing range. A health/shield readout, remaining-lives counter, and healing cooldown label are also shown. The existing move joystick, camera-look area, jump, run, and editable layout controls remain.

Enemy prefabs need MysteryWorldsCombatant with Team set to Enemy. For reliable target detection, ensure the enemy GameObjects are active and the combatant component is on the root or a parent of its collider. Test overlapping touch controls and screen safe areas on the target phone.

This HUD is generated from legacy Unity UI Text/Image components and has not been compiled or visually tested. The HEAL button requires `MysteryWorldsTeammateHealing` on the player root. It is a first integration pass: no final art styling, target lock marker, health bar graphics, accessibility scaling, spectator HUD, or device-specific safe-area validation is included. The three-power controls do not imply that the complete Level 1 scene or APK is ready.


## Spectator camera after final elimination

Add `MysteryWorldsSpectatorCamera` to the same player root as `MysteryWorldsPlayerLives`. It automatically listens for the final-elimination and respawn events and finds the nearest living `Player` or `Ally` combatant in the loaded scene.

- After the third defeat, player movement stays disabled and the gameplay camera follows the nearest living teammate.
- If no living teammate exists (for example, solo play), the camera stays at the eliminated player's position rather than following an enemy.
- If the followed teammate is defeated, the spectator camera searches for another living Player/Ally target.
- On a legitimate respawn event, the camera returns to the player's own transform.
- The mobile HUD changes the life readout to `SPECTATING` while spectator mode is active.

Attach the component to each local player that needs spectator behaviour. The scene must contain one configured `MysteryWorldsThirdPersonCamera` for that player. The spectator component does not implement online player discovery, network replication, a team roster, spectator cycling controls, or a polished post-elimination menu. Test camera switching, teammate defeat, and solo fallback in Unity Play Mode before treating this feature as complete.


## Local Level 1 save / restore foundation

Add `MysteryWorldsLevel1SaveSystem` to one persistent manager GameObject in the Level 1 scene. Assign the scene's `MysteryWorldsLevel1Director` and local player's `MysteryWorldsPlayerLives` references in the Inspector. If left empty, the component attempts to find the first active instance at startup.

- Stores the ordered completed creature-step IDs, Golden Egg completion flag, and remaining lives in one versioned JSON value using Unity PlayerPrefs.
- If the app closes during the short respawn delay, a restored save with lives remaining returns the player to the assigned respawn checkpoint and restores health, preventing the same defeat from consuming another life after reopening.
- A save with zero lives restores the player as defeated and movement-locked.
- Loads after the director and player-life components have initialized.
- Validates the saved creature IDs against the configured 14-step sequence. Out-of-order IDs, unsupported versions, invalid life counts, and early Golden Egg completion are rejected.
- Saves when progression/lives change, and again when the app pauses or quits.
- `DeleteLocalSave()` is an explicit reset hook; do not connect it to ordinary gameplay UI.
- This is local-device persistence only. PlayerPrefs is not tamper-proof, does not sync between devices/accounts, and must not be treated as authoritative for online multiplayer or rewards.

Required Unity tests: complete one encounter, close/reopen and confirm the next step remains active; lose one life, close/reopen and confirm the saved count; complete all 14 and confirm Step 15 remains unlocked; confirm a corrupted/out-of-order save cannot skip encounters. Also test Android pause/resume and force-close behaviour. These tests have not yet been run because no Unity Editor build or Android APK is available.

## Level 1 — 15-step environment and encounter route

This route applies the mandatory global non-religious world-art rule to the actual Level 1 progression. It is a production layout specification, not a claim that these arenas or assets already exist in Unity.

| Step | Encounter / objective | Natural or secular arena | Route and fair-play focus |
|---|---|---|---|
| 01 | Thornmaw Boar | Dense forest trail and broad tree-root clearing | Read the charge warning; use sturdy natural cover; keep a clear retreat lane. |
| 02 | Mirefang Crocodile | Shallow marsh edge with reeds and stable rock crossings | Read water ripples; use visible stepping stones and safe banks. |
| 03 | Canopy Prowler | Forest canopy clearing with grounded tree-root paths | Track sound/light clues; provide clear cover and a readable escape route. |
| 04 | Venomcrest Serpent | Narrow natural ravine with marked stone floor zones | Read the danger pattern; solve the ground-mark puzzle to open the path. |
| 05 | Stonehide Bear | Wide meadow bordered by boulders and ordinary trees | Redirect its attention with environmental switches; avoid narrow dead ends. |
| 06 | Webveil Spider | Natural cave tunnel with web-blocked side passages | Activate crystal nodes; maintain a visible, navigable main route. |
| 07 | Emberclaw Scorpion | Sunlit rocky basin with low boulder cover | Read ground-warning cues; time movement around the marked hazard area. |
| 08 | Mistfang Wolf | Foggy woodland clearing and branching forest paths | Follow tracks and sound clues; keep the correct route distinguishable. |
| 09 | Cliffstorm Eagle | Open cliffside ledges and natural rock shelters | Use stable cover and timed switches; clearly mark safe traversal surfaces. |
| 10 | Rootbreaker Ram | Broad mountain pass with natural breakable rock barriers | Redirect its charge toward the marked barrier; keep the player out of blind corners. |
| 11 | Deepwater Guardian | River bend with shallow banks and a natural gate mechanism | Read current/ripple cues; activate the river controls from safe ground. |
| 12 | Nightglass Panther | Dark crystal gorge with reflective mineral surfaces | Use reflected light clues to reveal the creature; preserve readable silhouettes. |
| 13 | Ironback Monitor | Warm stone shelf and open patrol basin | Observe patrol routes; solve the terrain-switch challenge without hidden traps. |
| 14 | Rock Titan | Large natural rock amphitheatre with green crystal seams | Learn attack tells; use arena power nodes; leave ample space for evasion and co-op later. |
| 15 | Golden Egg discovery | Quiet natural crystal chamber: a recessed rock alcove with a simple crystal-lit floor ring | Reveal only after all 14 encounters; interact with the egg to complete Level 1. No altar, pedestal resembling a shrine, or worship-like architecture. |

### Level 1 environment rejection checklist

- No temple, mosque, church, shrine, chapel, worship place, religious symbol, idol, altar, prayer object, or religiously themed decoration.
- No gopuram-like tiered towers, domes, minarets, steeples, spires, cross-shaped forms, or silhouettes resembling places of worship.
- The Golden Egg chamber must remain a natural cave alcove; do not build a raised altar-like platform or ceremonial entrance around the egg.
- Prefer natural rock, forest, river, waterfall, cliffs, crystal seams, and practical secular structures with simple functional shapes.
- Apply the same review to distant silhouettes, skyboxes, textures, third-party packs, and background assets—not just close-up scene objects.
- Keep background scenery static. Only the player, active creature characters, and water may animate under the current motion rule.
- Review every step from the real third-person gameplay camera before approving the scene.

This route table is a design specification only. It does not create the terrain, creature assets, encounter AI, crystal chamber, or playable Unity scene.

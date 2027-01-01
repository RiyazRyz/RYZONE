# MYSTERY WORLDS — Level 1: 15-Step Progression Integration

Status: code and integration guide added on the feature branch. The Editor audit has not yet been run in Unity.

## Exact Level 1 order

| Step | Required encounter / reward |
|---:|---|
| 1 | Thornmaw Boar |
| 2 | Mirefang Crocodile |
| 3 | Canopy Prowler |
| 4 | Venomcrest Serpent |
| 5 | Stonehide Bear |
| 6 | Webveil Spider |
| 7 | Emberclaw Scorpion |
| 8 | Mistfang Wolf |
| 9 | Cliffstorm Eagle |
| 10 | Rootbreaker Ram |
| 11 | Deepwater Guardian |
| 12 | Nightglass Panther |
| 13 | Ironback Monitor |
| 14 | Rock Titan |
| 15 | Golden Egg — ordinary Level 1 final reward |

The Golden Egg is not a creature. It becomes available only after all 14 creature victories are confirmed in order. No monthly reward, cash prize, or cash tournament is part of this progression.

## Runtime component

Attach one MysteryWorldsLevel1Progression component to the Level 1 progression manager object.

- Set a stable saveSlotId for the local player profile.
- TryBeginCurrentEncounter() starts only the next expected creature.
- ConfirmCurrentCreatureVictory(creatureId) must be called only after the combat system confirms the actual win. The ID must exactly match the active encounter.
- Duplicate starts, duplicate victories, wrong creature IDs, and out-of-order wins are rejected.
- After 14 victories, onGoldenEggUnlocked fires and the current step becomes 15.
- After the ordinary egg reward system has granted the reward, call ConfirmGoldenEggRewardGranted() once. Duplicate claims are rejected.
- IsLevel1Complete becomes true only after that reward confirmation.

The component does not implement creature AI, damage, the three-life combat rule, reward inventory, multiplayer authority, or VFX playback. Those systems must call into this progression component; they must not be replaced by visual animation events.

## Save boundary

This first progression component uses local PlayerPrefs with a versioned key and a save-slot suffix. It is suitable only for offline/development progression. It is not secure against local save editing and is not an authoritative source for online multiplayer. Before online release, move progression authority to the authenticated server/database and validate each encounter victory server-side.

## Editor simulation

After Unity compiles the project, run:

Tools > MYSTERY WORLDS > Test Level 1 15-Step Progression

The temporary audit uses a unique disposable save slot and removes it after the test. It checks:
1. Fresh progress starts at Step 1.
2. A victory cannot be recorded before an encounter starts.
3. All 14 creature IDs must be completed in the specified order.
4. Wrong IDs, duplicate starts, and duplicate victories are rejected.
5. Progress survives a simulated reload after Step 7.
6. The egg remains locked until all 14 wins.
7. Step 15 can be claimed only once.

A passing source file is not a passing Unity test. Record the actual Unity Console result before marking progression integration complete.


## Scene setup and encounter bridge

The feature branch also includes:
- MysteryWorldsLevel1EncounterBridge: asks the encounter spawner to create the expected creature and accepts a victory only when a trusted combat controller calls NotifyCombatVictory with the matching creature ID.
- MysteryWorldsLevel1ProgressionSceneSetup: an idempotent Editor menu utility that adds one progression manager and bridge to the currently open scene. It does not create fake creature objects or a new scene.

After scripts compile, run:

Tools > MYSTERY WORLDS > Setup Level 1 Progression Manager

Then save the open scene. Assign the bridge's onSpawnRequested event to the real encounter spawner's SpawnCreature method. On the spawner, wire onSpawnFailed to the bridge's NotifySpawnFailed method; this releases only the matching active encounter lock when the spawn point/prefab/instantiation fails, so the same step can be retried without losing progress. Assign the trusted combat controller's validated victory event to NotifyCombatVictory. Never wire a VFX or animation-only event to the victory method.

The current bridge is a local scene adapter, not a multiplayer anti-cheat boundary. For online play, the server must validate encounter completion and be the authoritative source of progression.

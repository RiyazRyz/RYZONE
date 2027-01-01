# MYSTERY WORLDS — Level 1 VFX Unity Scene Integration

Status: integration instructions only. No Unity scene or production particle prefab is claimed to exist yet.

## Required scripts

- MysteryWorldsVfxPool: one shared pool host in the Level 1 scene.
- MysteryWorldsCreatureVfxProfile: one ScriptableObject asset per creature.
- MysteryWorldsCreatureVfxPlayer: one component on each creature root.
- MysteryWorldsGoldenEggVfxController: one component on the Golden Egg reward object.
- MysteryWorldsVfxAnimationEventRelay and MysteryWorldsVfxGameplayEventRelay: connect animation/gameplay presentation events without changing game rules.

## Step A — Generate profile assets

1. Open the Unity project using the declared Unity 6000.3.0f1 editor version.
2. Wait for script compilation to finish and resolve any Console errors before proceeding.
3. Run Tools > MYSTERY WORLDS > Build Level 1 Creature VFX Profiles.
4. Confirm 14 assets exist under Assets/MysteryWorlds/VFX/CreatureProfiles.
5. Run Tools > MYSTERY WORLDS > Audit Level 1 Creature VFX Profiles.
6. Do not mark profiles complete unless the audit reports 14/14 with zero missing and invalid entries.

## Step B — Author and register original VFX prefabs

Create original URP ParticleSystem prefabs for every key below. Each prefab must contain one or more ParticleSystem components, use mobile-safe particle counts, and finish naturally. The pool also enforces a maximum playback timeout as a safety net.

Each creature needs four keys: creature-id.charge, creature-id.attack, creature-id.impact, creature-id.victory.

Creature IDs:
- thornmaw-boar
- mirefang-crocodile
- canopy-prowler
- venomcrest-serpent
- stonehide-bear
- webveil-spider
- emberclaw-scorpion
- mistfang-wolf
- cliffstorm-eagle
- rootbreaker-ram
- deepwater-guardian
- nightglass-panther
- ironback-monitor
- rock-titan

Golden Egg keys:
- golden-egg.reveal
- golden-egg.reward-sparkle

Register the 58 keys (56 creature keys + 2 egg keys) in the single shared MysteryWorldsVfxPool. Assign a prefab to every entry, set per-key maxInstances conservatively, and set maxPlaybackSeconds to match the longest intended effect. Do not use placeholder cubes or empty prefabs as finished effects.

## Step C — Connect scene anchors

For each creature root:
- Assign the shared pool and its matching profile to MysteryWorldsCreatureVfxPlayer.
- Create and assign charge, attack, impact, and victory anchors on the actual authored rig.
- Connect animation events only after the creature animation clips exist.
- Keep VFX cosmetic; gameplay hit confirmation and progression must come from the game systems.

For the Golden Egg:
- Assign the shared pool and a dedicated egg VFX anchor.
- Connect PlayReveal only after progression confirms Step 15 is unlocked.
- Connect PlayRewardSparkle only after ordinary Level 1 reward confirmation.
- Do not connect either visual event to currency, cash, monthly prize, or unlock logic.

## Step D — Audit and test

1. Run Tools > MYSTERY WORLDS > Audit Loaded VFX Pool Registrations while the Level 1 scene is loaded.
2. Require 58/58 expected keys, zero missing keys, zero duplicate keys, zero invalid prefabs, and zero timeout errors.
3. Play each creature effect at least once in the scene and confirm it recycles.
4. Test looping and unusually long particle systems; timeout must stop and recycle them.
5. Check low and high mobile quality settings, transparent overdraw, frame pacing, and memory.
6. Test on a real Android device before calling the VFX integration complete.

## Completion definition

A GitHub script or written design is not a completed in-game effect. A VFX key is complete only when its original prefab exists, is registered, has valid anchors/event wiring, plays in the Level 1 scene, recycles correctly, and passes the mobile test. The current repository work provides code and authoring/audit tooling; Unity execution and authored assets remain outstanding.

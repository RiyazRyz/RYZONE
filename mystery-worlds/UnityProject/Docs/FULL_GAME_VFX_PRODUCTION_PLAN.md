# MYSTERY WORLDS — Full-Game VFX Production Plan

Status: implementation contract and effect registry plan. This is not a claim that final art, prefabs, scenes, or Android captures are complete.

## Global art and gameplay rules

- All effects must be original; do not copy another game's recognizable VFX, shapes, timing, sound identity, or assets.
- No temples, mosques, churches, shrines, worship-place silhouettes, religious symbols, or religiously suggestive structures/shapes anywhere in the game.
- Only the Avatar, creatures, water, and authored VFX may move. Background foliage, clouds, hills, mountains, and static props remain still.
- Effects are visual-only. Damage, hit windows, lives, rewards, puzzle state, multiplayer results, and Golden Egg unlocks must remain controlled by gameplay systems.
- Keep silhouettes, targets, UI, and camera readable. No full-screen obstruction, harsh flashes, gore, or lingering defeat effects.
- Use URP-compatible materials, short-lived particles, limited transparent overdraw, no particle lights/collision/trails/noise by default.
- Mobile quality is the baseline: bounded particle counts, pooled prefabs, simple meshes, conservative shader variants, and a tested low-effects fallback.

## Shared runtime

`Assets/Scripts/VFX/MysteryWorldsVfxPool.cs` provides a reusable visual-only pool.

- Register each effect in the Inspector with a unique key and authored ParticleSystem prefab.
- Use `PlayAttached(key, anchor)` for effects that follow a moving Avatar or creature joint.
- Use `PlayAt(key, position, rotation)` for local world-space bursts and puzzle/reward cues.
- Per-effect instance caps and a global active-instance cap prevent unbounded spawning.
- Missing keys, missing prefabs, and exhausted budgets fail safely; gameplay must continue.
- Effects are returned to the pool when all child ParticleSystems finish.
- This runtime script is source code only until imported, configured, compiled, and tested in Unity.

## Level 1 creature VFX identities

Each creature receives its own palette, silhouette language, and attack/puzzle cues. These are distinct authored directions, not assets already produced.

| Creature | Signature VFX direction |
|---|---|
| Thornmaw Boar | Dust-free thorn glints, compact ground-scrape motes, short amber impact pulse |
| Mirefang Crocodile | Marsh-teal tail charge, paired low water currents, expanding water-plane ring |
| Canopy Prowler | Brief leaf-shaped edge glints and a tight green afterimage near the creature only |
| Venomcrest Serpent | Controlled venom-green crest glow and small orbiting motes; no toxic cloud gameplay obstruction |
| Stonehide Bear | Mineral seam illumination and a low stone-dust impact accent |
| Webveil Spider | Fine silk-line glints and a brief geometric web highlight |
| Emberclaw Scorpion | Warm ember pinpoints around the claws and a short heat shimmer localized to the attack |
| Mistfang Wolf | Cool mist ribbon around the moving wolf only; background fog remains static |
| Cliffstorm Eagle | Feather-edge highlights and a short air-pressure ring around the wing beat |
| Rootbreaker Ram | Root-like energy tracers on the ram and a compact impact ring; scenery roots do not animate |
| Deepwater Guardian | Water caustic accents, a contained bubble trail, and a broad but low-opacity water pulse |
| Nightglass Panther | Dark glass edge shimmer and a short moonlit pawprint cue |
| Ironback Monitor | Metallic scale glints and a compact defensive energy shell |
| Rock Titan | Green mineral core pulse, localized stone fragments, and a readable non-flashing stomp ring |

## Avatar and shared systems

- Avatar: restrained movement dust only when gameplay surface warrants it; short jump/landing cues; hit feedback must be non-graphic.
- Fantasy powers: each power gets a unique readable color/shape grammar and clear start/active/end states. Never use firearm-like muzzle flashes or weapon replicas.
- Three-life system: communicate state through clean UI/VFX accents, not injury depiction.
- Co-op support/healing: soft connecting arc and a brief restore pulse around the receiving teammate.
- Puzzle interactions: local glyph-free geometric highlights, switch activation pulse, and success/failure cues. Avoid religious-looking motifs.
- Portals/dimensions: original abstract ring/fragment language, no architecture resembling a worship place.
- Golden Egg: a calm, premium unlock glow and one short celebratory burst. The Egg remains the Level 1 final reward. Any once-a-month special reward concept is future-only and must not be implemented as part of the current Egg reward.

## Production order and acceptance gates

1. Build the shared runtime pool and validate its caps and safe failure behavior.
2. Complete Mirefang's three signature VFX using its existing authoring blueprint as the first creature integration test.
3. Author the remaining 13 creature effect sets one at a time, each with original meshes/materials and joint anchors.
4. Add Avatar, fantasy power, co-op, puzzle, portal, and Golden Egg effect sets.
5. Run Unity compilation and prefab/scene reference audits; resolve all errors.
6. Capture each effect in motion at gameplay camera distance and close-up; review on target Android hardware.
7. Measure frame time, overdraw, memory, and particle counts on device; tune the mobile tier.
8. Only mark a VFX scene complete after assets are imported, references are assigned, Unity validation passes, and device review is recorded.

## Current honest status

- Existing Mirefang VFX builder, ripple shader, mobile optimizer, and scene-by-scene blueprint are present in source control, but the Mirefang prefab is not present and those tools have not been run in Unity.
- The shared pool source has now been added to the feature branch. It has not been Unity-compiled or device-tested.
- The 14 creature VFX sets, Avatar effects, puzzle/portal effects, Golden Egg VFX prefabs, final scenes, and Android performance captures remain pending.

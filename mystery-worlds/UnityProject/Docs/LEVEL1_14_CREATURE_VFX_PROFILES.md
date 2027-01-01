# MYSTERY WORLDS — Level 1: 14 Creature VFX Profiles

Status: authoring specification. This document does not claim that particle prefabs, models, animations, or Unity scenes are already built.

## Global VFX rules

- Original visual language only; do not copy recognizable effects, assets, animations, or silhouettes from other games.
- Mobile-first URP ParticleSystem effects. Prefer short bursts, restrained overdraw, pooled instances, and simple unlit particles.
- VFX are cosmetic only. They never determine damage, hit detection, lives, rewards, unlocks, or progression.
- No gore or graphic injury. Defeat visuals use retreat, soft dissolve, fading motes, or a calm collapse.
- Background scenery remains static. Only the Avatar, creatures, and water may move.
- No temples, mosques, churches, shrines, religious symbols, or worship-place-like silhouettes or props.
- Do not add monthly prize or cash-reward effects. Step 15 is the ordinary Golden Egg reward only.

## Shared event keys

Each creature profile uses four keys: creature-id.charge, creature-id.attack, creature-id.impact, and creature-id.victory. The shared pool must register matching keys before playback. Anchors must be assigned on the creature prefab.

## Creature-by-creature art direction

| Step | Creature | Charge | Attack | Impact | Victory |
|---:|---|---|---|---|---|
| 1 | Thornmaw Boar | Fine amber motes gather around tusk roots | Short ground-hugging dust crescent | Brief leaf-and-soil puff | Warm motes drift upward as it retreats |
| 2 | Mirefang Crocodile | Teal lines pulse along mineral armor | Low twin water-current sweep from tail | Broad water ring and droplets | Teal ripples fade across water |
| 3 | Canopy Prowler | Soft green light gathers at shoulder markings | Narrow leaf-shaped energy arc | Small canopy-pollen burst | Green motes fade behind retreat |
| 4 | Venomcrest Serpent | Cool turquoise crest shimmer | Thin curling mist ribbon | Small mist pop, no toxic cloud | Crest glow dims into harmless motes |
| 5 | Stonehide Bear | Pebble-like light flecks orbit forearms | Compact earthy shock ring | Dust puff with a few glowing stone flecks | Stone flecks settle and fade |
| 6 | Webveil Spider | Fine silver threads glint briefly | Geometric web-line flash | Tiny silk sparkle burst | Web glints dissolve softly |
| 7 | Emberclaw Scorpion | Restrained orange sparks at claw joints | Short ember arc, no flame spread | Brief warm spark burst | Embers cool into dim motes |
| 8 | Mistfang Wolf | Pale blue mist gathers near paws | Fast low mist ribbon | Soft mist ring | Silhouette fades into harmless mist |
| 9 | Cliffstorm Eagle | Wind-like light feathers gather at wings | Short curved air-stream ribbon | Small feather-light burst | A few light motes drift away |
| 10 | Rootbreaker Ram | Earth-green glow along horn ridges | Compact root-pattern pulse | Soil-and-root particle puff | Root motes sink and fade |
| 11 | Deepwater Guardian | Blue bioluminescent dots brighten | Smooth water crescent | Concentric water rings | Blue points dim beneath water |
| 12 | Nightglass Panther | Dark teal glass glints | Thin refractive streak | Tiny glass-like light shards that fade | Glints vanish without debris |
| 13 | Ironback Monitor | Muted gold highlights travel across plates | Low metallic light sweep | Small dust-and-light puff | Plate highlights dim sequentially |
| 14 | Rock Titan | Green mineral seams brighten slowly | Broad but low-count mineral pulse | Ground-level dust ring | Green seams dim; creature calmly settles |

## Step 15 — Golden Egg

- Reveal: warm gold motes orbit the egg; a soft vertical glow rises from the egg only.
- Reward: a brief gold sparkle crown and gentle light pulse.
- Keep the egg as the ordinary Level 1 final reward. Monthly special rewards remain a future, separate idea and are not implemented here.

## Authoring and acceptance checklist

1. Create one ScriptableObject profile per creature with the exact ID and four matching effect keys.
2. Register matching prefabs in MysteryWorldsVfxPool; do not register missing or placeholder prefabs as production-ready.
3. Add a MysteryWorldsCreatureVfxPlayer to each authored creature root and assign charge, attack, impact, and victory anchors.
4. Verify every prefab contains at least one ParticleSystem and uses mobile-safe particle counts and lifetimes.
5. Confirm pooled effects recycle after playback and do not alter gameplay state.
6. Test each effect in Unity Editor at low and high mobile quality settings; record device, frame rate, and visual result.
7. Mark an effect complete only after its prefab exists, references are assigned, and the test passes.

## Current implementation boundary

The repository currently contains the shared VFX pool, event relays, creature profile/player script, and an Editor builder that can create the 14 profile assets when run in Unity. This specification defines their intended visual identity. It is not evidence that the assets have been generated, prefabs authored, or Unity/device tests passed.

# MYSTERY WORLDS — Level 1: 15 Separate Scene & Environment Blueprint

Status: scene production specification only. These are the required separate Unity scenes and environment art briefs; this file does not claim that scene assets have been created.

## Scene contract

Create one Unity scene per step. Each scene must have its own environment layout, spawn/checkpoint placement, lighting setup, encounter boundaries, camera-readable combat space, and scene-specific static set dressing. Reusable materials and technically shared systems are allowed, but the environment layout and visual identity must be distinct. Do not use greybox or primitive placeholder geometry as final art.

## Ordered scene list

| Step | Unity scene | Creature / reward | Environment identity and required original assets |
|---:|---|---|---|
| 1 | L1_01_Thornmaw_Amberwood | Thornmaw Boar | Amberwood forest clearing; layered ground materials, old broadleaf trees, root clusters, mossy stones, static fern beds, warm filtered sunlight. |
| 2 | L1_02_Mirefang_Marsh | Mirefang Crocodile | Shallow marsh basin; authored water plane, mud banks, wet rock, reeds, submerged stones, teal reflected light. |
| 3 | L1_03_Canopy_Ruinsless_Grove | Canopy Prowler | Dense elevated woodland floor; tall trunks, natural fallen logs, layered canopy cards, sun patches, no constructed ruins. |
| 4 | L1_04_Venomcrest_Salt_Cavern | Venomcrest Serpent | Natural mineral cavern; layered rock walls, mineral seams, damp floor, restrained cool bounce lighting. |
| 5 | L1_05_Stonehide_Boulder_Bowl | Stonehide Bear | Wide rocky basin; boulder clusters, fractured cliff faces, gravel, natural stone shelves and broad combat floor. |
| 6 | L1_06_Webveil_Silk_Grotto | Webveil Spider | Natural grotto; rock arches formed by geology only, fine static silk dressing, mineral surfaces, controlled light shafts. |
| 7 | L1_07_Emberclaw_Basalt_Field | Emberclaw Scorpion | Dark basalt field; layered volcanic rock, warm mineral accents, safe non-hazardous ground dressing, static ash-coloured terrain. |
| 8 | L1_08_Mistfang_Frost_Pines | Mistfang Wolf | Cool pine valley; static conifers, pale rock, frozen-ground material, distant static ridgelines and clear encounter sightlines. |
| 9 | L1_09_Cliffstorm_Skyledge | Cliffstorm Eagle | Broad high-altitude natural ledge; cliff meshes, distant static mountain backdrop, wind-worn rock, safe flat combat platform. |
| 10 | L1_10_Rootbreaker_Greenhollow | Rootbreaker Ram | Old-growth hollow; giant natural tree roots, mossy boulders, static ground cover, open arena ring. |
| 11 | L1_11_Deepwater_Blue_Abyss | Deepwater Guardian | Contained deep-water arena; water surface and underwater environment, readable floor, shore/entry platform, blue caustic lighting. |
| 12 | L1_12_Nightglass_Moonfen | Nightglass Panther | Dark moonlit wetland; black stone, shallow water, static reeds, reflective surfaces, clear silhouette separation. |
| 13 | L1_13_Ironback_Copper_Ridge | Ironback Monitor | Copper-coloured canyon; stratified cliffs, mineral ground, static rock formations, high-contrast encounter space. |
| 14 | L1_14_Rock_Titan_Green_Crater | Rock Titan | Large natural crater; monumental stone walls, green mineral deposits, wide boss arena, stable camera framing. |
| 15 | L1_15_Golden_Egg_Crystal_Clearing | Golden Egg | Quiet natural crystal clearing; original egg pedestal-free placement on natural rock, crystal clusters, soft warm key light and reward reveal space. |

## Global environment rules

- No temples, mosques, churches, shrines, altars, religious symbols, worship-place silhouettes, or structures/shapes resembling places of worship.
- No guns or firearm props. Combat uses fantasy powers only.
- No graphic/gory imagery. Creature defeat uses retreat, soft dissolve, or calm non-graphic collapse.
- Background scenery is static: foliage, clouds, hills, mountains, rocks, crystals, and props do not sway, rotate, float, or animate.
- Only Avatar, creatures, water, and authored VFX may move. Do not add wind animation to trees/grass or moving background props.
- Each scene uses URP-compatible materials, static batching where suitable, LODs, occlusion culling, bounded real-time lights, and mobile-safe transparent effects.
- The Golden Egg is a normal Level 1 reward. Do not add monthly cash rewards or cash-prize effects.

## Required scene hierarchy (adapt as needed)

Each scene should contain clearly named roots for:
- Environment_Static
- Environment_Water (only where relevant; water is allowed to move)
- Lighting_BakedAndRealtime
- PlayerSpawn
- CreatureSpawn (Steps 1–14 only)
- EncounterBounds
- Checkpoints
- GameplaySystems
- VFX_Anchors
- Audio
- GoldenEgg (Step 15 only)

The names above are organizational guidance; they do not substitute for assigned components or authored assets.

## Scene acceptance gate

A scene can be marked complete only when:
1. The actual Unity .unity scene file exists and opens without missing references.
2. Original environment meshes/materials/textures are imported and visually reviewed.
3. The correct creature prefab, AI profile, rig, animation clips, spawn points, and combat references are assigned for Steps 1–14.
4. Step 15 has the actual Egg model, interaction, reveal VFX, and validated progression lock.
5. Scene contains no prohibited religious-place shapes or symbols after visual review from gameplay and distant camera angles.
6. Static scenery is confirmed stationary; only permitted actors, water, and VFX move.
7. Unity compile and Play Mode tests pass.
8. Android build and target-device performance review are recorded.

## Current status

All 15 scene names and original environment briefs are specified here. The actual 15 Unity scene files and final environment asset sets are not verified as present. Do not report scene integration as complete until the acceptance gate above passes.
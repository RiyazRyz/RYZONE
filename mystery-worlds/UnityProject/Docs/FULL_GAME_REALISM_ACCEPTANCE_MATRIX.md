# MYSTERY WORLDS — Full-Game Realism Acceptance Matrix

## Purpose

This matrix turns the approved realistic visual direction into trackable production gates for all 1,000 levels. It is a planning and acceptance document; it does not assert that any level or asset is already complete.

## Quality rule

Every level must meet the same minimum production quality. Levels may share optimized, licensed asset families and reusable systems, but each level must have a distinct composition, route, landmark arrangement, puzzle flow, encounter design, and atmosphere. Reuse must not make the world feel like repeated copies.

## Global non-religious architecture rule — mandatory for every level

No level may contain a temple, mosque, church, shrine, chapel, worship place, religious symbol, religious prop, or any building, landmark, silhouette, roofline, tower, entrance, or decorative shape that resembles one. This prohibition applies to close-up assets and distant/background silhouettes alike, including third-party packs and concept art. Renaming a religious-looking structure does not make it acceptable.

Do not use gopuram-like tiered towers, minarets, domes, steeples, spires, cross-shaped forms, bell-tower silhouettes, or combinations/near-imitations of these shapes. When uncertain, reject the asset. Use natural landforms, caves, crystal formations, bridges, waterfalls, and practical low-profile secular buildings instead. Human-made buildings should use simple functional rectangular massing, ordinary windows and doors, and plain flat or gently sloped roofs; no monumental religious-looking skyline.

## A. Shared production standards

| Area | Required evidence before acceptance |
|---|---|
| Player characters | Original/licensed detailed model, valid Humanoid Avatar, finished clothing/materials, clean skinning, tested idle/walk/run/jump/land/turn/interact animations |
| Creatures and bosses | Distinct silhouette and readable scale, finished materials, rig/animation where applicable, functional encounter behaviour, hit feedback and effects |
| Environment | Real terrain and collision, coherent vegetation/rocks/cliffs/buildings, believable scale, no visible placeholder primitives |
| Materials | URP-compatible PBR setup with supplied base colour, normal, metallic/smoothness and AO maps as appropriate; correct import settings |
| Lighting and atmosphere | Consistent sun/sky/ambient lighting, controlled shadows, atmospheric depth, no major light leaks or severe shadow artefacts |
| Water and weather | Functional water surfaces and shoreline transitions; weather effects that remain readable and scalable on mobile |
| Animation and physics | No major clipping, foot sliding, broken transitions, stuck collisions, or camera-through-geometry issues |
| Mobile controls and UI | Multi-touch verified; readable HUD; safe-area and foldable-layout checks; responsive camera, joystick, run, jump and power controls |
| Performance | Measured CPU/GPU frame times, memory, loading, frame pacing, thermal behaviour and battery impact on representative Android devices |
| Progression and saves | Level unlock, checkpoints, rewards, failure/retry, save/load and recovery tested; no lost or duplicated progression |
| Audio and accessibility | Correctly mixed environment, creature, UI and power audio; readable text and usable control feedback |
| Rights and provenance | Asset source, creator, licence, attribution, modification permission and intended distribution rights recorded |

## B. World-region art families

Build a reusable, licensed art library. Combine families differently so each region has a recognisable visual identity.

1. Forest and woodland: multiple tree silhouettes, undergrowth, roots, ground cover, fallen timber, forest paths and varied canopy density.
2. Mountains and cliffs: layered mountain profiles, rock faces, ledges, scree, caves, snow/ice variants and safe traversal collision.
3. Rivers and waterfalls: riverbeds, banks, rocks, shallow/deep water variants, waterfall meshes/effects and mobile-scalable reflections.
4. Settlements and architecture: villages with low-profile secular homes, bridges, practical outposts, interiors, props and believable architectural scale; exclude worship-like silhouettes and monumental rooflines.
5. Caves and underground spaces: rock formations, mineral deposits, pools, tunnels, lighting fixtures and navigable collision.
6. Mystery dimensions: original visual motifs, altered skies, floating landforms, portals and distinctive colour/light language without losing material realism.
7. Weather and time: clear, overcast, rain, mist, dawn, day, dusk and night variants, with gameplay visibility preserved.
8. Encounter spaces: boss arenas, puzzle chambers, safe hubs, traversal challenges and multiplayer gathering areas.

## C. Level-by-level acceptance record

Create one record for every level from 001 through 1000. A level is not accepted until all applicable gates are marked PASS with evidence.

| Gate | PASS condition |
|---|---|
| Identity | Level number, name, region/theme and unique visual identity are documented |
| Layout | Playable route, landmarks, boundaries, navigation and fallback/recovery paths are implemented |
| Art | Production assets are present; no final-scene placeholders; materials and lighting reviewed in motion |
| Character/creatures | All used characters and creatures pass rig, animation, material and scale review |
| Gameplay | Puzzles, triggers, interactions, powers, hazards and encounter logic work as designed |
| Collision | Player, NPC, boss, terrain, water boundaries and traversable objects behave correctly |
| UI/audio | Objective, navigation, status, prompts, feedback and audio are complete and readable |
| Progression/save | Entry, checkpoint, completion, reward and reload flows pass |
| Multiplayer | If applicable, join/leave, synchronisation, team rules, reconnect and exploit checks pass |
| Performance | Target Android test results meet the project's approved frame-time, memory and thermal budgets |
| Licence | Every external asset has a recorded acceptable licence and required attribution |
| Sign-off | Visual, gameplay, technical and release reviewers approve the level |

Suggested record states: NOT STARTED, IN PROGRESS, BLOCKED, READY FOR REVIEW, PASS, FAIL. Never convert a missing test into PASS.

## D. Representative test coverage

Before scaling content production, validate the pipeline against different stress cases:

- Dense forest with many animated foliage instances.
- Mountain route with long sightlines, cliffs and complex collision.
- River/waterfall scene with transparent and reflective surfaces.
- Village and low-profile research-outpost area with practical buildings and interior/exterior transitions.
- Cave with low-light rendering and tight camera spaces.
- Mystery-dimension scene with portals and layered visual effects.
- Boss arena with simultaneous character, creature and power effects.
- Multiplayer encounter with the planned player/team load.

These are internal validation scenes, not user-facing demo deliverables. The intended release remains the complete game.

## E. Android and foldable-device validation

Primary project-owner test device: OPPO Find N3 Flip (CPH2519), MediaTek Dimensity 9200, 12 GB physical RAM. Treat the additional 4 GB virtual RAM as virtual expansion, not physical RAM.

For every performance tier and representative scene, record:
- Device model, OS, Unity version, build identifier and graphics API.
- Unity-reported GPU name and graphics memory data where available.
- CPU/GPU frame-time distribution, frame pacing and sustained FPS.
- Peak and steady-state memory, loading time and scene-transition time.
- Thermal behaviour and performance after a sustained play session.
- Battery use, touch latency, multi-touch reliability and control comfort.
- Folded/unfolded layout, safe areas, aspect ratios and orientation transitions where supported.

Do not choose a graphics tier from RAM alone. Do not claim device compatibility until a real Android build has been tested on the device.

## F. Production sequence

1. Verify asset licences and select the first complete character/environment asset families.
2. Import and validate rig, animation, PBR materials, LODs and URP compatibility in Unity.
3. Produce and test one representative end-to-end world region with real assets.
4. Validate player movement, camera, touch controls, collision, one creature/boss and one fantasy power.
5. Run visual, gameplay, save/progression and Android performance gates.
6. Fix defects and freeze a reusable art/technical pipeline.
7. Expand world regions and level layouts using the validated asset families and shared systems.
8. Maintain the 1,000-level register and require evidence-based sign-off for each level.
9. Complete multiplayer, safety, audio, accessibility, progression and release-wide regression testing.
10. Release only after the full game passes the agreed release gates.

## Current status

This matrix is a production plan and acceptance standard. It is not proof of 1,000 implemented levels, imported production assets, a finished playable scene, a compiled Unity project, an Android APK, or device-tested performance. Those remain separate work items and must be verified before being reported as complete.

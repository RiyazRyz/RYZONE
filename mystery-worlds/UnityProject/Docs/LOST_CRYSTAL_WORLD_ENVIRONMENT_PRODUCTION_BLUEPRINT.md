# MYSTERY WORLDS — Lost Crystal World Environment Production Blueprint

## Global non-religious world-art rule — mandatory

MYSTERY WORLDS must not contain any temple, mosque, church, shrine, chapel, religious gathering place, or other place of worship. Do not include religious symbols, idols, altars, prayer objects, sacred iconography, religious text, or worship-related props.

Do not create buildings, landmarks, props, silhouettes, façades, roofs, towers, entrances, or decorative arrangements that resemble the recognizable shape or architectural language of a temple, mosque, or church. This includes (without limitation) temple-style tiered gopuram towers, mosque-style domes/minarets, church-style steeples/spires/cross forms, and close visual imitations or combinations of these forms.

This rule applies globally to every level, biome, background silhouette, distant landmark, village, research outpost/fort, interior, collectible, texture, decal, skybox, concept image, and third-party asset. A structure is not acceptable merely because it is given a different name or fictional purpose if its shape still resembles a place of worship.

Use clearly secular alternatives only: natural rock formations, cliffs, waterfalls, forests, caves, crystal formations, bridges, practical village homes, secular forts, observatories, research outposts, and original fantasy machinery. Review both close-up views and distant silhouettes before approving any environment asset. Reject or redesign any asset with an ambiguous worship-place resemblance.

## Status
Production blueprint only. It does not create terrain, import assets, generate a Unity scene, or claim a finished HD level. The world must be assembled from approved original or commercially licensed assets and validated in Unity.

## Visual target
A grounded, realistic third-person mystery world: a forested valley framed by layered cliffs and distant mountains, a readable river and waterfall route, a small lived-in village, a bridge crossing, a distant research outpost, and a mysterious floating-island landmark. The player and Rock Titan must remain readable against the environment. The design must feel like one coherent place rather than unrelated scenery placed together.

Do not copy any recognisable map, landmark, character, creature, UI, or signature visual from another game. Use original compositions and licensed assets only.

## 1. World composition and playable zones
Use these zones as a layout guide. Final dimensions must be chosen after terrain scale, camera field of view, player speed, and traversal timing are tested.

| Zone | Purpose | Required authored content | Gameplay / readability gate |
|---|---|---|---|
| A. Arrival overlook | Establish scale and direction | Hero start, valley view, forest edge, distant research outpost silhouette | Objective and first route are obvious without UI clutter |
| B. Woodland approach | Introduce exploration | Multiple tree families, ground cover, roots, rocks, path variation | Clear walkable route; foliage does not block camera or controls |
| C. River crossing | First traversal landmark | Riverbed, banks, bridge, shoreline rocks, water material | Bridge and banks have correct collision; no invisible water barriers |
| D. Waterfall basin | Vertical focal point and puzzle space | Waterfall mesh/effects, wet rock treatment, pool, mist kept scalable | Player route and safe boundaries are clear; no camera clipping |
| E. Village | Human-scale story space | Distinct buildings, paths, props, lights, signs, NPC staging points | Doorways, stairs and interiors have correct scale and collision |
| F. Mountain ascent | Elevation and long sightline | Cliffs, ledges, terrain layers, cave entrance, distant mountain silhouettes | Traversal route is fair; no accidental gaps or snagging colliders |
| G. Research Outpost approach | Major objective landmark | Research Outpost exterior, walls, gate, bridge/path, courtyard | Landmark visible from intended viewpoints; occlusion and route tested |
| H. Crystal mystery arena | Encounter climax | Original crystal formation, arena floor, Rock Titan staging, power VFX space | Boss scale, attack telegraphs and safe areas remain readable |
| I. Floating-island vista | Mystery hook / distant landmark | Original floating landform and atmospheric depth | Visual landmark does not imply inaccessible route or break navigation |

## 2. Terrain and landmark blocking
- Establish a real TerrainData asset with documented world dimensions, height range, terrain layers, and terrain collider.
- Create named empty Transform anchors for the bridge, river/waterfall, village, research outpost, Rock Titan arena, and floating-island vista.
- Place major landmarks intentionally before scattering small props.
- Keep a traversable route between zones and mark intended boundaries.
- Use slope-aware vegetation and rock placement, then manually review every placement near paths, landmarks, water, and gameplay triggers.
- Do not rely on random scatter to create the main composition.
- Use authored splines, paths, or explicit placement markers for roads, riverbanks, bridge alignment, and player routes.
- Keep a separate collision review for terrain, bridge, rocks, buildings, water boundaries, and boss arena.

## 3. Environment asset requirements
### Terrain, cliffs, and rocks
- Use coherent terrain layers with correct tiling and material scale.
- Use authored rock/cliff meshes with reviewed normals, UVs, material response, and collision.
- Use LOD Groups for distant rock and cliff sets where appropriate.
- Avoid repeated obvious silhouettes; vary approved assets, rotation, scale, and composition within sensible limits.
- Do not place rocks so they block the route or create unfair collision snags.

### Trees and foliage
- Use multiple distinct tree silhouettes and undergrowth families.
- Require LODs or a documented alternative for costly vegetation.
- Check alpha clipping, wind shader compatibility, shadows, overdraw, and GPU instancing in the project's URP version.
- Keep foliage away from the camera's critical view and important interaction prompts.
- Validate wind motion at normal gameplay distance and on the target Android device.

### Water and waterfall
- Use an authored water solution compatible with the project's URP version.
- Specify water surface, riverbed, bank transition, waterfall geometry/effects, and collision boundaries separately.
- Use scalable reflections and transparent effects; avoid assuming expensive real-time reflections are suitable on every tier.
- Test shoreline seams, player entry/exit, camera visibility, and waterfall depth cues.
- The water audit is structural evidence only; final visual review remains mandatory.

### Buildings and landmarks
- Use original/licensed building modules with consistent scale, pivots, materials, and collision.
- Create a small visual language for village architecture and a distinct language for the low-profile research outpost.
- Provide interior/exterior transition plans where interiors are playable.
- Keep landmark silhouettes recognisable from the main approach and avoid excessive draw calls from tiny props.

## 4. Lighting and atmosphere
- Establish one authored directional sun and a consistent sky/ambient-light setup.
- Review the world at the intended time of day; do not mix incompatible light directions across assets.
- Use baked lighting for suitable static areas where it improves mobile performance; validate lightmap UVs and seams.
- Use reflection probes and light probes selectively and verify their actual contribution.
- Use fog, mist, particles, and post-processing sparingly with High/Balanced/Low fallbacks.
- Review skin, cloth, stone, bark, leaves, water, and metal under the same reference lighting.
- Inspect shadow acne, light leaks, excessive contrast, overbright VFX, and dark gameplay-critical areas.

## 5. Gameplay integration gates
Before the environment is accepted:
- Player spawn, camera, movement, jump, and mobile controls work in the actual scene.
- All critical routes have tested collision and no unintended holes or invisible walls.
- Interaction anchors and puzzle trigger volumes are correctly positioned.
- River, bridge, waterfall basin, village, mountain route, research outpost and boss arena each have clear navigation.
- Rock Titan arena leaves room for readable movement, power effects, and encounter mechanics.
- Quest objectives and landmarks are visible at the intended camera distance.
- Checkpoints and return paths are defined; the player cannot become permanently trapped.
- The scene can be saved, reopened, and played from a clean launch.

## 6. Mobile budgets and profiling
Do not invent fixed universal triangle, texture, or draw-call limits before the scene is profiled. Record actual values and define budgets from measured device results.

Profile each graphics tier on the OPPO Find N3 Flip (CPH2519) and at least one lower-capability Android device before broad release claims:
- CPU and GPU frame time, average FPS, and 1% low FPS.
- Draw calls, batches, visible renderers, triangles, and overdraw.
- Texture and mesh memory, resident memory, and scene load time.
- LOD transitions, occlusion behaviour, shadow cost, and transparency cost.
- Sustained thermal behaviour and frame pacing.
- Foldable screen safe areas and touch control visibility.

Keep the world visually coherent on Low settings; reduce costly effects and distant detail rather than replacing the art direction with primitive or cartoon objects.

## 7. Scene review checklist
- [ ] TerrainData, terrain layers, terrain collider and world scale reviewed.
- [ ] Main route and all major landmark anchors authored.
- [ ] Forest, cliffs, river, waterfall, village, research outpost and crystal arena use approved production assets.
- [ ] No final-scene placeholder primitives or unlicensed assets.
- [ ] LODs, colliders, materials and shaders reviewed.
- [ ] Lighting, probes, shadows and atmosphere reviewed in motion.
- [ ] Camera, player movement, controls, interactions and boss space tested.
- [ ] Navigation, checkpoints and recovery paths tested.
- [ ] High/Balanced/Low visual fallbacks tested.
- [ ] Sustained Android profiling and evidence recorded.
- [ ] Originality and asset provenance review passed.

## 8. Relationship to the 1,000-level plan
Lost Crystal is the first representative environment blueprint, not a completed level and not the template to duplicate unchanged 1,000 times. Future regions must have their own art families, landmark silhouettes, lighting/weather identity, traversal rhythm, puzzle spaces, and encounter composition while meeting the same technical and visual acceptance gates.

## Current project reality
The project has editor tools for prefab-based forest authoring, landmark placement, and structural audits. Those tools have not been run in Unity in this workflow. No production terrain, approved environment asset set, saved Lost Crystal scene, final water solution, or Android performance evidence is confirmed. All acceptance checks remain open.


## 9. Full-world HD realism requirements — forest, hills, land, mountains, and sky

These requirements apply to every outdoor scene and every camera-facing background. They extend the visual target; they do not mean the assets or scene have already been created.

### Forest and vegetation
- Build the forest from several original tree species with believable trunk taper, bark detail, branch structure, leaf clusters, roots, and varied canopy silhouettes.
- Use layered vegetation: canopy trees, mid-height plants, shrubs, ferns, grasses, fallen leaves, roots, and ground debris, with density controlled around playable routes.
- Ground contact must look natural: roots meet soil, rocks sit into terrain, and vegetation must not visibly float.
- Use detailed PBR bark, leaf, soil, moss, and wet-surface materials. Avoid obvious repeated tiling and identical tree placement.
- Background trees remain static. Do not add wind sway to trees, grass, bushes, hanging vines, flags, or other scenery. Only the player/avatar, creatures, and water may move.

### Hills, plains, soil, and walkable land
- Create natural terrain with broad readable hills, gentle slopes, ridgelines, valleys, plains, paths, exposed soil, stones, and transitions between terrain materials.
- Terrain must have believable large-scale shape as well as close-range surface detail; do not rely on a flat plane with a texture.
- Blend grassland, forest floor, mud, rock, sand, and shoreline materials according to slope and location.
- Provide accurate terrain collision and tested player routes. Decorative ground detail must not create snagging or false collision.
- All landforms and background terrain remain static during gameplay.

### Mountains and distant landscape
- Use layered mountain ranges with distinct near, middle, and far silhouettes, believable erosion, rock strata, ledges, scree, and vegetation zones.
- Use authored meshes or terrain forms for major cliffs and peaks; do not use repeated identical mountain meshes as a visible skyline.
- Add atmospheric perspective so distant mountains become progressively lower-contrast and cooler without disappearing into a flat fog wall.
- Ensure mountain silhouettes are natural and secular; do not shape peaks, ridges, caves, or rock arches to resemble religious buildings or symbols.
- Mountains, cliffs, and distant landscape remain static.

### Sky, clouds, sunlight, and atmosphere
- Use a high-resolution, original or properly licensed sky solution with a natural horizon gradient, physically coherent sun direction, and a consistent world-lighting setup.
- Sky must read as open outdoor atmosphere, not a flat single-colour background. Use a coherent skybox or URP-compatible sky system with appropriate ambient contribution.
- If clouds are used, keep them static as requested; do not animate cloud layers, sky panoramas, stars, birds, leaves, or atmospheric background props.
- Establish one consistent sun direction and tune sky exposure, ambient colour, fog, and shadow direction together.
- Use subtle distance haze to separate terrain layers while preserving visibility of gameplay landmarks. Avoid heavy bloom, oversaturated colours, and artificial HDR glare.
- Keep sky and atmospheric effects scalable for High, Balanced, and Low mobile tiers without changing the world composition.

### Water — only approved moving environment element
- Water surfaces, rivers, pools, and waterfalls may animate with restrained flow, ripples, and foam.
- Keep surrounding banks, rocks, trees, reeds, bridges, and waterfalls' solid geometry static. Do not animate scenery or background objects.
- Any water motion must remain visually coherent with river direction, waterfall flow, and shoreline geometry, and must have a mobile performance fallback.

### Final visual review
- Review the world from ground level, normal third-person camera height, elevated overlooks, and distant approach views.
- Check that forest, hills, plains, mountains, and sky form one continuous believable landscape with no visible seams, floating props, texture stretching, or abrupt low-detail background cut-offs.
- Reject any asset that violates the global non-religious world-art rule, including distant silhouettes and accidental shape resemblance.
- The scene passes only after the actual imported assets are viewed and played in Unity on the target Android device.

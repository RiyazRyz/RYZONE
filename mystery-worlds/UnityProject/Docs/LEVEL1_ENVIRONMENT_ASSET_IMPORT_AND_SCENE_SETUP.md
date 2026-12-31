# MYSTERY WORLDS — Level 1 Environment Asset Import and Scene Setup

Status: production setup specification; no imported art assets or playable scene are claimed by this document.

## 1. Purpose

Prepare the Unity 6000.3.0f1 URP project for a realistic, mobile-friendly Level 1 environment. This document is an implementation checklist, not a substitute for original 3D assets, a Unity scene, or a device build.

## 2. Required environment layout

Create these folders under `Assets/MysteryWorlds/Art/Environment/` when actual approved assets are ready:

- `Terrain/` — terrain height data, terrain layers, cliff and rock meshes.
- `Forest/` — tree and shrub meshes, ground plants, roots, fallen logs.
- `Rocks/` — boulders, cliff faces, stones, gravel.
- `Water/` — water surface material/mesh and shoreline assets. Water is the only moving environment element.
- `Sky/` — skybox material, source textures, lighting reference.
- `Props/` — secular, practical environment props only.
- `Textures/` — source albedo, normal, roughness/smoothness, metallic and ambient-occlusion maps.
- `Materials/` — URP-compatible authored materials.
- `Prefabs/` — validated environment prefabs.

Keep character assets in `Assets/MysteryWorlds/Art/Characters/` and animation assets in `Assets/MysteryWorlds/Art/Animations/`; do not mix environment art with character rigs.

## 3. Level 1 visual zones

Build the first level as connected natural spaces with readable routes:

1. Forest approach — layered tree canopy, natural undergrowth, soil, roots and a clear walkable trail.
2. Rocky hill path — varied slope, exposed strata, erosion, ledges and safe player traversal.
3. Open grassland — broad sightlines, distant hills, grounded grass and natural terrain transitions.
4. Water edge — shoreline, wet/dry material transition and static banks; animate only the water surface.
5. Mountain backdrop — layered ridges, cliffs and atmospheric depth, with no collision geometry required for distant scenery.

Keep the route legible on a phone screen. Avoid dense foliage that blocks creatures or hides hazards unfairly.

## 4. Global art-direction restrictions

- No temples, mosques, churches, shrines, chapels, worship places, religious symbols, or structures/silhouettes resembling places of worship anywhere in any level.
- Do not use religious architecture from third-party asset packs, even as distant scenery.
- Use natural formations and practical secular structures with simple rectangular forms only where gameplay requires them.
- Background trees, grass, hills, mountains, rocks, clouds, and static props must not sway, bob, rotate, or animate.
- Only the player/avatar, creatures, and water may move. Keep all other environment elements static.

## 5. Realism and material checks

For each close or mid-range asset, verify:
- Correct scale against the player character.
- Clean mesh normals and no visible seams or floating geometry.
- URP-compatible physically based material.
- Appropriate albedo and normal maps; add metallic/smoothness and occlusion maps only where physically justified.
- Texture resolution and mipmaps appropriate to the camera distance.
- No stretched UVs, obvious tiling, excessive gloss, or over-saturated colors.
- LODs and colliders for gameplay assets; distant scenery may use simplified meshes and no collider.
- Original or properly licensed asset provenance recorded before import.

Use high-resolution source textures where useful, but profile memory and GPU cost on the target Android device. “HD” must not mean unbounded texture sizes or unoptimized geometry.

## 6. Unity scene setup order

1. Create a dedicated Level 1 gameplay scene; do not overwrite unrelated scenes.
2. Add and validate TerrainData, terrain layers, terrain collider, and player traversal.
3. Add static environment prefabs and verify scale, pivots, and collision.
4. Assign a URP-compatible skybox and set exposure/horizon appearance.
5. Configure one primary directional sun and environment lighting.
6. Add gameplay camera and verify that the player and creature encounters remain visible on a phone aspect ratio.
7. Add water surface; confirm that only its surface animation moves.
8. Add the 14 encounter areas and the step-15 Golden Egg area only after the route and sightlines are validated.
9. Run the Visual Quality Audit, inspect Console warnings, then perform a manual visual review in Play Mode.
10. Build and test on the target Android phone; record frame rate, memory use, heat, and loading time before calling the scene mobile-ready.

## 7. Performance targets to measure

Do not claim a target is achieved until measured on the actual device. Record:
- Average and worst-case frame rate in forest, open terrain, and creature encounters.
- GPU and CPU frame time.
- Texture and mesh memory.
- Scene load time and asset download size.
- Thermal behavior during a sustained play session.
- Visibility and readability on the target phone display.

Use LODs, occlusion culling, static batching where suitable, texture compression supported by the device, and conservative real-time shadow distances.

## 8. Acceptance checklist

- [ ] Original/licensed environment assets are present; no primitive placeholder art is counted as final art.
- [ ] Terrain, forest, hills, grassland, mountain backdrop, and skybox are present in the Level 1 scene.
- [ ] Water is the only animated environment element.
- [ ] All other background/environment objects remain static.
- [ ] No prohibited religious buildings, symbols, props, or worship-like silhouettes appear.
- [ ] Player route and all encounter sightlines are readable on mobile.
- [ ] Materials and lighting are reviewed in the target URP renderer.
- [ ] Visual Quality Audit completes without unresolved errors.
- [ ] Android device performance is measured and documented.

## 9. Honest completion status

This specification alone does not add images, 3D models, terrain data, skybox textures, Unity scenes, or an APK. Those items must be imported/authored, assembled in Unity, visually reviewed, and built/tested before Level 1 can be called complete.

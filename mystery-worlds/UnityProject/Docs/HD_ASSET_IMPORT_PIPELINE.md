# MYSTERY WORLDS — HD Asset Import and Production Pipeline

## Purpose

This document defines the repeatable route from a reviewed asset candidate to a production-ready HD game asset. It applies to the complete 1,000-level plan. It does not claim that any candidate has been acquired, imported, or approved.

## Non-negotiable rules

- Use original work or assets with a verified licence that permits the intended commercial game use.
- Never copy or extract models, textures, sounds, animations, maps, or other assets from PUBG, Free Fire, or another commercial game.
- Keep paid/restricted source packages out of this public repository unless their licence explicitly permits public redistribution.
- Do not use primitive, low-poly, or cartoon placeholders as final art.
- Never approve an asset solely because its store page says "realistic", "HD", "mobile-ready", or "URP".
- Keep a source record and licence evidence for every production asset.

## Recommended project folder structure

Create these folders in Unity only when the relevant approved asset is actually acquired:

```text
Assets/
  MysteryWorlds/
    Art/
      Characters/
        Player/
        NPC/
        Creatures/
        Bosses/
      Environments/
        Forest/
        Mountains/
        Water/
        Village/
        ResearchOutpost/
        FloatingIslands/
      Materials/
      Textures/
      VFX/
      Audio/
    Prefabs/
      Characters/
      Environment/
      Gameplay/
    Scenes/
      Regions/
      Levels/
    Documentation/
      Licences/
```

Do not add empty folders or placeholder assets just to make an audit pass. Keep original package contents in a separate, licence-compliant location; place only approved and permitted production files in the project.

## Character intake gate

For each player, NPC, creature, or boss model:

1. Confirm the exact creator, source URL, package version, licence, permitted commercial use, attribution, and redistribution restrictions.
2. Inspect the actual model and texture files before import. Confirm scale, orientation, mesh integrity, material slots, and texture completeness.
3. Confirm a suitable rig. Human characters intended for humanoid retargeting must have a valid Humanoid skeleton and Avatar; non-human creatures may require a Generic rig.
4. Confirm the required animation coverage: idle, walk, run, start/stop, turn, jump, land, interaction, hit reaction, and any character-specific actions.
5. Inspect deformation at shoulders, elbows, hips, knees, hands, and face. A valid Avatar alone does not prove good deformation.
6. Create or verify LODs. Keep the close-up hero detailed, and reduce mesh/skin/material cost at distance without visible popping.
7. Set sensible mesh compression and read/write options. Disable Read/Write unless runtime code genuinely needs CPU mesh access.
8. Use a project-consistent scale and pivot. Keep the character root aligned with movement and collision.
9. Test the character in the actual third-person camera and lighting setup, including foldable-screen landscape layout.
10. Approve only after Unity validation and sustained Android profiling.

## Environment intake gate

For trees, foliage, rocks, terrain, buildings, bridges, and landmarks:

- Prefer meshes with authored LOD Groups and correct transition distances.
- Check normals, tangents, UVs, pivots, scale, and material slots.
- Confirm foliage shaders work with the project's Unity 6 URP version. Wind and alpha clipping must be tested on the target phone.
- Use colliders appropriate to gameplay. Avoid detailed mesh colliders on large numbers of moving or repeated objects.
- Use GPU instancing where materials and shaders support it.
- Use occlusion culling only after verifying the bake and runtime behaviour; do not assume it improves every open-world layout.
- Keep distant scenery visually convincing without rendering every near-camera detail.
- Validate terrain seams, vegetation placement, water boundaries, and building collision in the complete scene.

## Texture and material import baseline

These are starting points, not universal settings. Adjust after inspecting the source texture and testing on Android.

| Texture role | Import guidance |
|---|---|
| Base colour / albedo | sRGB on; use platform compression appropriate to the Android GPU |
| Normal map | Mark as Normal Map; verify channel format and strength |
| Metallic / smoothness | Usually linear data; confirm the source packing and URP shader channel mapping |
| Ambient occlusion | Linear data; avoid treating it as sRGB colour |
| Masks / ORM | Linear data; verify exact channel packing before connecting |
| UI sprites | Use readable resolution and compression; preserve alpha quality |
| HDR environment | Use only where required; account for memory and lighting cost |

- Enable mipmaps for world textures that are viewed at changing distances.
- Use texture streaming only if configured and profiled; it is not a substitute for sensible texture budgets.
- Avoid blindly importing every source texture at maximum resolution.
- Do not invent missing normal, metallic, or AO maps and describe them as artist-authored. If maps are generated, record the method and review the result.

## URP material and lighting review

- Use URP-compatible shaders and verify material conversion after import.
- Review skin, fabric, leather, metal, stone, bark, leaves, water, and glass under the same reference lighting.
- Check roughness/smoothness response, normal intensity, tiling, and texture seams.
- Use a consistent directional sun and environment-lighting approach across each region.
- Scale shadow distance and cascade quality to the camera and device budget.
- Treat real-time reflections, transparent water, volumetric-looking effects, and post-processing as optional scalable costs; verify the actual visual gain on device.
- Avoid excessive transparent layers and overlapping foliage because of overdraw.

## Scene and level assembly

Every production level must have:
- A deliberate composition and navigation route.
- Real terrain and environment assets, not primitive stand-ins.
- Correct player, enemy, and world collision.
- A working camera and mobile controls.
- Authored lighting and materials.
- Required animation and gameplay interactions.
- Performance-aware LOD, culling, and spawn/streaming decisions.
- Level-specific visual and gameplay acceptance evidence.

Shared assets may be reused across levels, but level composition, encounter design, puzzles, and gameplay validation must be authored per level.

## Android validation matrix

Run each representative scene on the actual target device and record:
- Device model, OS version, Unity build, graphics API, and GPU string reported at runtime.
- Quality tier and actual render scale/MSAA state.
- Average FPS, 1% low FPS, CPU frame time, and GPU frame time.
- RAM use, graphics/texture memory, loading time, and crash logs.
- Sustained session performance and thermal behaviour.
- Image quality at close, medium, and far distances.
- Touch controls, safe areas, and both open/folded display layouts where supported.

Do not infer the GPU model from the chipset name. Record what Unity reports on the device. Do not force High quality using RAM alone.

## Acceptance states

Use only these states in the asset register:

- `candidate`: researched, not acquired.
- `acquired_unverified`: obtained, licence and contents still under review.
- `import_test`: imported in an isolated test; not approved for production.
- `approved`: licence, quality, compatibility, and device gates passed.
- `rejected`: fails licence, visual, compatibility, or performance requirements.

An asset cannot move to `approved` without evidence for its source/licence, Unity import, visual review, and Android profiling.

## Current status

- This pipeline is documentation only.
- Existing candidate list remains a shortlist; no third-party assets have been acquired or imported.
- No Unity Editor compilation or import test has been performed.
- No finished HD scene or Android performance result is claimed.
- The next real production milestone is an approved character + forest asset set, followed by an isolated Unity import and on-device scene validation.

## glTF staging import dependency

The Unity project pins the official Unity glTFast package as `com.unity.cloud.gltfast` version `6.19.0` in `Packages/manifest.json`. Unity glTFast supports Editor import of `.glb`/`.gltf` files into native Unity assets; this is the intended route for reviewing the Level 1 staging exports inside the Editor.

- Keep staging exports under `Assets/MysteryWorlds/Art/BlockoutImports/`; do not move them into production character folders.
- Import one representative creature and the Golden Egg first, inspect mesh hierarchy, scale, material slots, textures, and imported prefab structure, then proceed with the remaining batch.
- Creature rigs must be reviewed as non-humanoid/Generic. The mobile model import processor only chooses Humanoid for explicit `Player` or `Hero` path segments.
- Check glTFast material/shader setup in the actual URP project and include any required shader variants in builds.
- Do not treat successful GLB import as production approval: staging geometry remains blockout-only, and rigging, animation, PBR art quality, licensing, LODs, prefab wiring, and Android profiling remain separate gates.
- The package dependency is committed, but Unity Package Manager resolution, Editor import, and visual inspection have not yet been run in this environment.

Official package documentation: https://github.com/Unity-Technologies/com.unity.cloud.gltfast


## Read-only Unity imported-GLB structural audit

After the staging GLBs have been imported in Unity, run **MYSTERY WORLDS → Level 1 → Audit Imported GLB Assets**. The Editor tool scans GameObject assets under `Assets/MysteryWorlds/Art/BlockoutImports/` and reports mesh/renderer presence, mesh vertex count, finite/non-empty mesh and renderer bounds, root scale, and empty material slots. It logs per-asset PASS/WARN/FAIL results and optionally writes a CSV selected by the user.

- The audit is read-only: it does not import, rename, move, modify, or create Unity assets.
- Empty material slots and other partial issues are warnings; an asset with no mesh renderer/mesh is a failure.
- This is structural intake only. It cannot judge visual quality, textures, UVs, rig deformation, animation, licensing, scene wiring, gameplay, or Android performance.
- The source-contract test in GitHub CI does not execute Unity or prove that any GLB has been imported. Run the menu command in the actual Unity Editor after UPM resolution and import.

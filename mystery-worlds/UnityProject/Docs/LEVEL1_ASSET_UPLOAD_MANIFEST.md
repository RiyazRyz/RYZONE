# MYSTERY WORLDS — Level 1 Asset Upload Manifest

Branch: mw-level1-ai-20261231
Status: directory and intake plan only. No image, model, animation, prefab, or Unity scene is created by this manifest.

## Non-negotiable art direction

- Original, high-detail realistic art; do not copy recognizable assets or designs from other games.
- No temples, mosques, churches, shrines, religious symbols, or silhouettes resembling places of worship anywhere in any scene or asset.
- Natural environments should use believable terrain, vegetation, rock, water, sky, lighting, and material response.
- Keep background scenery static. Only player/avatar, creatures, water, and explicitly authored VFX may move.
- Every imported asset must have a clear source/licence record and pass visual and technical review.

## Recommended Unity asset layout

```text
Assets/MysteryWorlds/Art/
  Characters/
    PlayerAvatar/Models/
    PlayerAvatar/Textures/
    PlayerAvatar/Rig/
    PlayerAvatar/Animations/
    PlayerAvatar/Prefabs/
    Creatures/ThornmawBoar/{Models,Textures,Rig,Animations,Prefabs}/
    Creatures/MirefangCrocodile/{Models,Textures,Rig,Animations,Prefabs}/
    Creatures/CanopyProwler/{Models,Textures,Rig,Animations,Prefabs}/
    Creatures/VenomcrestSerpent/{Models,Textures,Rig,Animations,Prefabs}/
    Creatures/StonehideBear/{Models,Textures,Rig,Animations,Prefabs}/
    Creatures/WebveilSpider/{Models,Textures,Rig,Animations,Prefabs}/
    Creatures/EmberclawScorpion/{Models,Textures,Rig,Animations,Prefabs}/
    Creatures/MistfangWolf/{Models,Textures,Rig,Animations,Prefabs}/
    Creatures/CliffstormEagle/{Models,Textures,Rig,Animations,Prefabs}/
    Creatures/RootbreakerRam/{Models,Textures,Rig,Animations,Prefabs}/
    Creatures/DeepwaterGuardian/{Models,Textures,Rig,Animations,Prefabs}/
    Creatures/NightglassPanther/{Models,Textures,Rig,Animations,Prefabs}/
    Creatures/IronbackMonitor/{Models,Textures,Rig,Animations,Prefabs}/
    Creatures/RockTitan/{Models,Textures,Rig,Animations,Prefabs}/
  Environments/Level1/{Forest,Swamp,RockyPass,Cliffside,DeepWater}/
  VFX/Mirefang/{Charge,Sweep,Pulse,Materials,Textures,Prefabs}/
  Materials/
  Audio/
  Scenes/Level1/
```

Note: braces above are shorthand for separate folders; create the named folders individually in Unity or GitHub.

## Level 1 location and scene intake

| Scene / location | Required original assets | Status |
|---|---|---|
| L1_01 Forest Approach | terrain/ground material, trees, undergrowth, rocks, static landmark props, lighting setup | NOT UPLOADED |
| L1_02 Swamp Basin | swamp water, mud banks, reeds, roots, wet rock, Mirefang staging area | NOT UPLOADED |
| L1_03 Rocky Pass | rock formations, gravel ground, cliff meshes, static props | NOT UPLOADED |
| L1_04 Cliffside | cliff/ledge meshes, distant terrain, static vegetation, sky setup | NOT UPLOADED |
| L1_05 Deep Water | water surface/material, underwater colour treatment, shoreline geometry | NOT UPLOADED |
| L1_06 Golden Egg Clearing | original reward prop and natural clearing; no altar or worship-place-like geometry | NOT UPLOADED |

## Character intake

| Asset | Required evidence | Status |
|---|---|---|
| Player Avatar | original humanoid model, UVs, PBR maps, humanoid rig, idle/walk/run/jump clips, prefab | NOT UPLOADED |
| Mirefang Crocodile | high/low meshes, UVs, PBR maps, tail rig, required clips, prefab | NOT UPLOADED |
| Other 13 creatures | original model, UVs, PBR maps, rig, locomotion/encounter clips, prefab | NOT UPLOADED |

## Mirefang VFX intake

| Scene | Required authored assets | Status |
|---|---|---|
| Ripple Charge | tail glow, water ring, material/shader, optional subtle audio | DESIGN ONLY |
| Twin Current Sweep | left/right current meshes or particles, droplets, materials | DESIGN ONLY |
| Marshbreaker Pulse | expanding ripple, optional local distortion, impact droplets | DESIGN ONLY |

## Image and model upload rules

- Concept images are references only; they are not production 3D models or Unity scene assets.
- For each creature and Avatar, keep reference images separate from final model, texture, rig, animation, and prefab files.
- Preferred exchange formats: FBX or GLB for models; PNG/TGA for texture maps; WAV/OGG for audio. Import and validate inside the declared Unity version before marking accepted.
- Record creator/source, licence, original file name, intended asset path, texture resolution, triangle count, rig type, and review result.
- Do not mark an asset uploaded or accepted until the actual file exists in the repository and has been inspected.

## Current verified repository state

- The Unity Assets tree has editor tooling, runtime scripts, and a Mirefang ripple shader.
- A recursive tree inspection found no image, model, animation, prefab, or Unity scene files in the current Unity Assets tree at the time this manifest was prepared.
- Existing audit scripts and design documents are not substitutes for actual production art or playable scenes.

## Acceptance gate

Mark each row ACCEPTED only after: file is present; licence/source is recorded; import succeeds; visual review passes; required rig/material/texture evidence passes; prefab/scene references are assigned; and Android performance is checked where relevant.
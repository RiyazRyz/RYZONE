# MYSTERY WORLDS — Realistic 3D Asset Intake Standard

## Global non-religious world-art rule — mandatory

MYSTERY WORLDS must not contain any temple, mosque, church, shrine, chapel, religious gathering place, or other place of worship. Do not include religious symbols, idols, altars, prayer objects, sacred iconography, religious text, or worship-related props.

Do not create buildings, landmarks, props, silhouettes, façades, roofs, towers, entrances, or decorative arrangements that resemble the recognizable shape or architectural language of a temple, mosque, or church. This includes (without limitation) temple-style tiered gopuram towers, mosque-style domes/minarets, church-style steeples/spires/cross forms, and close visual imitations or combinations of these forms.

This rule applies globally to every level, biome, background silhouette, distant landmark, village, castle/fort, interior, collectible, texture, decal, skybox, concept image, and third-party asset. A structure is not acceptable merely because it is given a different name or fictional purpose if its shape still resembles a place of worship.

Use clearly secular alternatives only: natural rock formations, cliffs, waterfalls, forests, caves, crystal formations, bridges, practical village homes, secular forts, observatories, research outposts, and original fantasy machinery. Review both close-up views and distant silhouettes before approving any environment asset. Reject or redesign any asset with an ambiguous worship-place resemblance.

## Purpose

This document defines the minimum intake and review standard for original or properly licensed art assets. It is designed for a landscape Android game targeting high-end mobile visuals. It is not a claim that the current repository already contains these assets.

Do not use ripped PUBG, Free Fire, or other commercial-game models, textures, sounds, animations, maps, logos, or character designs. Use original work or assets whose licence explicitly permits the intended game distribution and commercial use.

## Required project structure

Place approved assets under `Assets/MysteryWorlds/Art/`:

- `Characters/Source/` — original FBX/Blender exports and source notes.
- `Characters/Materials/` — character materials and texture maps.
- `Environment/Terrain/` — terrain meshes, terrain layers, foliage.
- `Environment/Props/` — rocks, plants, buildings, puzzle props.
- `Vehicles/` — vehicle meshes, materials, and prefabs.
- `Animations/` — animation clips and controllers.
- `Materials/` — shared materials and surface libraries.
- `Textures/` — source texture maps.
- `Prefabs/` — reviewed, configured gameplay prefabs.

Keep source files and licences alongside the delivery in a clearly named `Licences/` folder or a project-level asset register. Do not commit assets whose licence or provenance is unknown.

## Character acceptance

Each playable humanoid character must include:

1. A clean, named skeleton with a valid Humanoid avatar mapping.
2. A skinned mesh with sensible bone weights and no obvious deformation defects.
3. Original materials and texture maps; avoid relying on a single flat colour.
4. Separate, tested idle, walk, run, and jump clips. Add turn, landing, and interaction clips where needed.
5. Consistent scale, forward axis, root-motion policy, and pivot placement.
6. LODs or a documented mobile reduction plan for high-cost meshes.
7. A prefab with Animator and the required controller references assigned.

Review the model in motion. A rig that imports successfully is not automatically an animation-ready character.

## PBR material acceptance

Where supported by the source asset, include and correctly configure:

- Base colour / albedo (sRGB).
- Normal map (linear; imported as a normal map).
- Metallic and smoothness/roughness data, using the selected shader's expected channel convention.
- Ambient occlusion map where useful.
- Emission only where the material genuinely emits light.

Use URP-compatible shaders and verify materials in the target render pipeline. Do not assume a texture named "roughness" is interpreted correctly by every shader. Check channel packing and smoothness inversion before approval.

## Environment and lighting acceptance

- Use authored terrain, foliage, rocks, and structures with varied silhouettes and believable scale.
- Use LODs, GPU instancing, and occlusion techniques where suitable.
- Avoid excessive transparent foliage and very dense shadow-casting objects.
- Configure a directional sun, ambient/environment lighting, and baked or mixed lighting where appropriate.
- Check shadow acne, light leaks, foliage shimmer, reflection artefacts, and colour consistency.
- Use reflection probes only where they materially improve the scene; mobile reflections must be profiled.

## Vehicle acceptance

Every vehicle asset must have a documented scale, pivot, wheel locations, material set, collision plan, and LOD strategy. A static display mesh is not accepted as a drivable vehicle. Driving behaviour and wheel animation require separate implementation and testing.

## Mobile performance review

Review on representative Android devices, not only in the Unity Editor:

- Frame pacing and sustained performance, not just a short peak FPS.
- GPU/CPU frame time, memory use, thermal behaviour, and loading time.
- Texture memory and texture compression per target device.
- Draw calls, material count, overdraw, shadow cost, and visible polygon count.
- Quality tiers that can reduce resolution, shadows, foliage density, and effects without breaking gameplay.

Do not lock every phone to the highest quality. Provide scalable quality settings and test both lower- and higher-capability devices.

## Asset register

For each delivered asset, record:

| Field | Required information |
|---|---|
| Asset name | Stable descriptive name |
| Category | Character, animation, environment, vehicle, material, texture, audio |
| Source | Creator / vendor / original project |
| Licence | Exact licence name and permitted use |
| Attribution | Required credit text or "not required" |
| Source file | Original file path and format |
| Unity destination | Imported asset path |
| Review | Reviewer, date, and pass/fail notes |

## Release gate

Do not label the game "production-ready" or "PUBG/Free Fire-level graphics" until all of the following are true:

- Real character, environment, and vehicle assets are present.
- Character rigs and required animation clips are tested in an actual scene.
- PBR materials are checked under gameplay lighting.
- A complete gameplay scene is built with camera, terrain, collision, and lighting.
- Android builds run on physical devices and pass performance and visual review.
- Asset provenance and licence records are complete.

The Visual Quality Audit script is only a presence check. Passing it does not replace art review, animation review, or device profiling.


## Level 1 provenance and licence evidence gate

Each of the 14 creature folders and the Golden Egg folder must contain:

`Licences/asset-provenance.json`

The manifest must state the exact asset ID, creator, source project, exact licence/original-work basis, and whether commercial use, in-game redistribution, and modification are permitted. It must include at least one source file and one provenance-evidence file, each with a relative path and SHA-256 digest. Referenced files must exist inside that asset's folder; absolute paths and parent-directory traversal are rejected.

Run the automated audit from the Unity project root:

`python3 Tools/Blender/validate_level1_asset_provenance.py`

The production gate checks all 15 packages. Missing manifests, missing evidence, hash mismatches, or rights not covering the planned game use block the gate. A structurally valid manifest is not legal approval: a human must verify that the creator had authority to grant the stated rights, review the actual licence terms, and supply required attribution. Do not copy a template or invent a licence statement to make the gate green.


## Level 1 exported GLB production-structure gate

Before importing a creature GLB into Unity, run both the strict geometry validator and the production-structure validator:

`python3 Tools/Blender/Level1_GLB_Mesh_Validator.py` (via its unit-tested API) and
`python3 Tools/Blender/Level1_GLB_Production_Validator.py path/to/creature.glb --kind creature`.

The production validator requires triangle primitives, POSITION/NORMAL/TEXCOORD_0 attributes, indexed geometry, valid material references, PBR base-colour/metallic-roughness/normal texture slots, valid texture-image references, skinning attributes, a valid multi-joint skin, and at least five structurally populated animation entries for a creature. For a Golden Egg/reward GLB, use `--kind reward`; it requires the same mesh/PBR structure and at least one structurally populated animation, but does not require a skeleton.

The automated tests use synthetic GLB fixtures. They validate validator behaviour only, not actual production art. A structurally passing file still needs manual review of mesh topology, UV quality, material appearance, rig deformation, animation quality, scale, legal provenance, Unity import, and Android performance. The animation count does not prove that the required idle/walk/run/attack/defeat clips are correctly authored.

# Mirefang Crocodile — UV Unwrap & PBR Bake Workflow

**Status:** Pipeline utility and instructions only. No production mesh, UV set, baked maps, or Unity import is included by this commit.

## 1. Required production mesh pair

Create a matched high/low pair for each independently textured body region. Names must match after the prefix:

- `MF_High_Body` / `MF_Low_Body`
- `MF_High_Head` / `MF_Low_Head`
- `MF_High_Tail` / `MF_Low_Tail`
- `MF_High_Limbs` / `MF_Low_Limbs`
- `MF_High_CrownFins` / `MF_Low_CrownFins`
- `MF_High_Armor` / `MF_Low_Armor`

These must be artist-authored sculpt and retopology meshes. Do not rename the existing blockout primitives to bypass the bake helper's guard.

## 2. UV requirements

1. Apply object scale and confirm consistent normals before unwrap.
2. Keep UVs inside 0–1 for the chosen texture set.
3. Avoid unintended overlap; mirrored overlap is allowed only when the material detail is intentionally symmetrical.
4. Keep consistent texel density across visible body regions.
5. Put seams on concealed or naturally segmented areas where possible.
6. Leave padding between islands; the bake helper uses a 16-pixel bake margin at 4K.
7. Check UV distortion with a checker texture before baking.

## 3. Bake helper

Run `Tools/Blender/MirefangCrocodile_PBR_Bake_Pipeline.py` in Blender 4.x after creating all matched high/low pairs and UV maps.

The helper:
- Refuses to run if no matched high/low production pairs exist.
- Uses selected-to-active projection and creates per-part 4096px PNG maps.
- Exports tangent-space normal, diffuse color-only, roughness, and ambient-occlusion maps.
- Writes maps to the Blender project-relative `Mirefang_Bakes` folder.

The helper is intentionally not a one-click production guarantee. Review ray distance, cage fit, UV seams, material node setup, and every baked image. Blender bake settings can differ between versions; fix any reported API incompatibility in the target Blender version before accepting outputs.

## 4. Map interpretation

| Map | Unity use | Color space |
|---|---|---|
| Base Color | Base Map / Albedo | sRGB |
| Normal | Normal Map | Non-Color; import as Normal Map |
| Roughness | Convert to Smoothness if required by the selected URP shader | Non-Color |
| AO | Occlusion Map | Non-Color |

For URP Lit, Unity commonly expects smoothness rather than roughness. Convert with `smoothness = 1 - roughness`, then pack according to the chosen shader's documented channel convention. Do not blindly place a roughness map into a smoothness slot.

## 5. Validation before Unity

- Inspect normal direction and projection artifacts under neutral lighting.
- Check seams at 100% and at mobile viewing distance.
- Verify no black/empty islands or unintended overlaps.
- Confirm AO is not overly dark and does not bake direct lighting.
- Check base color under neutral color management.
- Record texture memory and reduce resolution only after visual review.
- Keep separate material sets for skin, mineral armor, teal power accents, and amber eye details where needed.

## 6. Mobile target guidance

Start with 4K authoring maps, then create 2K/1K runtime variants after visual and memory profiling. Use mesh LODs and texture mipmaps. Final resolution and compression must be validated on the target Android device; do not assume a texture budget without profiling.

## Acceptance gate

The creature is **not HD-complete** until real high-poly sculpt and retopology meshes exist, UVs are reviewed, maps are baked and inspected, materials are connected in Unity URP, and the imported prefab passes the project validation audits. This document and helper alone do not satisfy that gate.

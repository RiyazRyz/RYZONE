# MYSTERY WORLDS — HD PBR Texture Production & Acceptance Standard

**Scope:** Level 1 production art (14 creatures, Golden Egg, Avatar, environment).
**Status:** Authoring standard only. No texture maps or HD assets are claimed to have been created by this document.
**Engine target:** Unity 6.3 URP; Android-first, scalable quality tiers.

## 1. Source and provenance
- Create or commission original texture work for every asset. Keep editable source files (for example, Substance, Blender, or layered image source) and export settings.
- Record creator, source project, permissions/licence, source-file SHA-256, and evidence hashes in that asset package's `Licences/asset-provenance.json`.
- Never treat a filename, generated preview, AI prompt, or validator pass as proof of authorship, licence, or visual quality.
- Do not use copied game textures, logos, character surfaces, or proprietary texture atlases.

## 2. Texture set and naming
Use stable per-asset prefixes and explicit material suffixes. Thornmaw's established names remain `TB_Albedo`, `TB_Normal`, `TB_MetallicSmoothness`, and `TB_AO`; do not rename them without updating the material setup and audits.

| Map | Content | Unity import |
|---|---|---|
| Base Color / Albedo | Painted surface colour only; no baked lighting, AO, or specular highlights | sRGB on |
| Tangent Normal | OpenGL or DirectX convention explicitly documented and consistent across the package | Texture Type = Normal Map; sRGB off |
| Metallic + Smoothness | Metallic in R; smoothness in A for the current Unity Standard metallic workflow; G/B reserved and documented | sRGB off; no automatic alpha stripping |
| Ambient Occlusion | Contact/cavity occlusion only, not a painted global shadow | sRGB off |
| Optional masks | Clearly documented channel packing for material variation, wetness or detail masks | sRGB off unless the channel is colour data |

If the chosen shader expects a different packing, document it and update the material importer/audit together. Never infer map contents from filenames alone.

## 3. Resolution and texel-density targets
- Hero/close-up creature and Golden Egg: author at 4096 px where the source detail justifies it; ship 2048 px default and 1024 px reduced tier.
- Standard creature parts: author at 2048 px; ship 2048/1024/512 tiers according to screen size and memory budget.
- Small props and secondary masks: 1024 px or lower when adequate.
- Use power-of-two dimensions, consistent map dimensions per material set, clean UV islands, padding/dilation for mipmaps, and no accidental overlaps.
- These are starting targets, not a demand to force every asset to 4K. Validate visual detail at actual mobile camera distance.

## 4. Material separation and visual response
Keep distinct material slots where physically justified:
- Creature hide/scales/fur surfaces: non-metallic dielectric response, controlled roughness variation, subtle pores/scales, no plastic gloss.
- Keratin, horns, claws, shells and thorn plates: layered roughness and restrained highlights; avoid chrome-like metal unless the design is genuinely metallic.
- Tusks, teeth and bone-like surfaces: warm off-white variation, fine wear, mostly dielectric.
- Eyes: dedicated eye material with controlled corneal highlight; avoid opaque painted-on eye dots.
- Hooves/claws: harder, slightly worn surface with dirt at contact areas.
- Golden Egg: original gold-like metallic surface with readable roughness breakup and restrained engraved detail; no religious motifs or worship-like silhouettes.
- Environment: physically plausible soil, rock, bark, leaves and water materials; background scenery remains static.

## 5. Unity URP import and mobile settings
- Albedo: sRGB enabled; normal, AO, metallic/smoothness and masks: sRGB disabled.
- Normal maps use Unity Normal Map texture type and the project's documented green-channel convention.
- Generate mipmaps for 3D world textures; inspect distant shimmer and silhouette stability.
- Use platform overrides and ASTC where supported by target devices; choose block size per visual importance and memory budget, then test on actual Android hardware. Keep a documented fallback format for devices without the selected format.
- Clamp maximum imported size to the approved tier; do not silently upscale low-resolution sources.
- Use anisotropic filtering selectively for oblique ground surfaces; avoid wasteful settings on every texture.
- Avoid unnecessary alpha/transparency, oversized texture atlases, runtime material instantiation, and unbounded shader variants.
- Preserve alpha only when a material genuinely requires it. Metallic/smoothness alpha must not be stripped.
- All material shaders must be URP-compatible and included in the build's shader-variant review.

## 6. Validation checklist (per material set)
1. Source files open and are editable; dimensions and colour profiles recorded.
2. UV coverage, padding, orientation and texel density reviewed.
3. Base Color has no baked shadows/specular; normal map convention verified visually.
4. Metallic and smoothness channel packing inspected with a channel viewer.
5. AO is restrained and does not double-darken baked lighting.
6. Material response inspected under neutral grey studio lighting and the actual level lighting.
7. Close-up, gameplay-distance and low-quality-tier screenshots captured.
8. Unity import settings, mipmaps, compression, memory footprint and shader compatibility recorded.
9. Provenance/licence evidence reviewed by a human.
10. Asset package, material slots, and texture references pass the Unity Editor audit.

## 7. Visual acceptance
- No visible UV seams, stretching, texture swimming, obvious tiling, checkerboard/placeholder surfaces, or incorrect normal orientation.
- Surface detail reads at intended gameplay distance; high-frequency noise must not shimmer on mobile.
- Materials remain distinct under neutral and outdoor lighting without excessive gloss, black crush, or blown highlights.
- No religious buildings, symbols, or worship-place-like shapes; no copied proprietary designs; no gore.
- A texture validator may check dimensions, channels and import settings, but only human visual review can approve texture content and material appearance.

## 8. Performance evidence
For each accepted Android quality tier record texture memory, GPU frame time, CPU frame time, draw calls, shader variants, device model, OS, screen resolution, thermal state and test scene. Test sustained play, not only a short menu capture. Do not claim a target frame rate without measured device evidence.

## 9. Acceptance boundary
A spec, script, synthetic fixture, filename, or CI static test is not an HD texture. A package is HD/PBR accepted only after actual authored maps and source provenance are present, channel content is inspected, Unity imports them correctly, visual review passes, and Android performance evidence is recorded. Until then mark it **Not asset-verified**.

# MYSTERY WORLDS — Realistic Materials, Textures & Lighting Production Pipeline

## Status
This is a production specification only. It does not mean materials, textures, lighting, or finished scenes have been created. It applies to all 1,000 planned levels. The project declares Unity 6.3.0f1 and URP 17.3.0; confirm compatibility in the actual Unity Editor before importing assets. Do not silently upgrade packages.

## 1. Visual consistency
Before authoring a region, approve reference captures for close, gameplay, and far distances; neutral daylight; shadow softness; exposure; and colour response. Maintain consistent scale and colour language across adjacent streaming cells. Concept images are art-direction references, not production assets.

## 2. Material families
Use URP-compatible physically based materials and a small documented set of reusable master materials with controlled instances. Cover skin, hair, cloth, leather, metal, bark, leaves, grass, soil, rock, cliff, snow, water, wood, plaster, roofs, glass, crystal, bosses, and fantasy effects.

For each material record shader, surface/render mode, base-colour texture, normal texture and strength, metallic/smoothness source, AO source, exact packed-channel mapping, tiling, UV scale, alpha mode, platform overrides, and memory cost. Inspect source documentation before connecting ORM maps. Roughness and smoothness are not interchangeable without correct conversion. Never label invented maps as artist-authored source maps.

## 3. Texture import
- Keep untouched licensed source textures and document the source-to-material mapping.
- Use sRGB for colour textures; linear sampling for normal, metallic, smoothness, AO, and mask data as appropriate.
- Mark normal maps as Normal Map and verify channel format/orientation.
- Enable mipmaps for world textures viewed at changing distances.
- Choose Android compression only after checking the actual GPU, graphics API, artefacts, alpha handling, and memory on device.
- Set maximum size by visible use and distance, not source resolution alone.
- Avoid unnecessary Read/Write, duplicate copies, and oversized uncompressed textures.
- Test anisotropic filtering on oblique terrain; inspect mip transitions for blur, shimmer, and seams.
- Keep UI and world texture import profiles separate.

Do not choose a universal compression format based on chipset name. Record the GPU and supported formats reported by Unity on the phone.

## 4. Surface review
### Characters and creatures
Skin, cloth, leather, metal, and hair must remain distinct under shared lighting. Inspect face and joint deformation through the full animation set. Avoid excessive transparent hair overdraw. Check material consistency across LODs.

### Forest and terrain
Bark, leaves, soil, grass, rock, and snow need believable scale and distinct response. Control repetition with reviewed variation, decals, or vertex colour where affordable. Test foliage alpha clipping, wind, two-sided rendering, and shadows on the actual URP renderer. Profile terrain layer count. Wet riverbank materials should use authored masks or variants, not a global gloss boost.

### Water and crystal
Water needs a readable surface, depth cue, shoreline, and scalable reflection approach. Test transparent sorting and overdraw. Crystal should read as faceted and luminous without requiring costly real-time refraction on every device. Preserve effect readability across tiers.

### Buildings
Keep material scale consistent across stone, wood, roofs, and metal. Check modular seams, LOD material changes, glass overdraw, collision, and navigation independently of material settings.

## 5. Lighting workflow
1. Establish one owned directional sun and a consistent sky/environment setup per region.
2. Choose baked, mixed, or real-time lighting based on actual gameplay needs; document the choice.
3. For baked lighting, validate lightmap UVs, resolution, compression, seams, memory, and bake duration.
4. For mixed lighting, review shadow-mask and probe behaviour.
5. Place light probes for moving characters and reflection probes where they materially help.
6. Keep fog, exposure, ambient colour, wind, and time-of-day consistent across additive scene boundaries.
7. Tune shadow cascades and distance for camera height and scene scale.
8. Use post-processing selectively; ensure bloom, depth of field, and grading do not obscure puzzle clues or UI.
9. Prevent duplicate suns, conflicting skyboxes, and exposure jumps between cells.

Do not depend on real-time global illumination, costly volumetrics, or many dynamic lights until compatibility and sustained Android performance are proven.

## 6. Lost Crystal art-direction targets
- Arrival overlook: clear daylight, landmark readability, controlled atmospheric depth.
- Woodland: canopy variation, readable ground path, soft legible shadows.
- River crossing: stable water highlights and visible banks.
- Waterfall basin: scalable mist/spray; traversal edges remain visible.
- Village: warm local accents without breaking world exposure.
- Mountain: cooler distant atmosphere and clear rock/snow separation.
- Castle: strong silhouette and material separation without excessive bloom.
- Crystal arena: readable crystal emission and Rock Titan silhouette; effects never hide encounter cues.
- Floating-island vista: simplified distant LODs while preserving landmark silhouette.

These are art-direction targets, not existing scene settings.

## 7. Mobile quality tiers
Use existing High / Balanced / Low profiles only as starting points and tune after profiling. High may retain close detail and stronger shadows/reflections when sustained performance permits. Balanced reduces distant texture and shadow cost. Low reduces render scale, shadow distance, distant foliage, and optional effects. All tiers must preserve collision, controls, quest clues, and gameplay state.

Prioritise hero, interactable clues, nearby route surfaces, and boss readability. Prefer LODs and distance-based reduction before degrading close-range assets.

## 8. Validation
For each representative material set and region:
- Import in an isolated Unity test scene using the declared project version and URP package.
- Review Console warnings, shader compatibility, neutral daylight, shade, interiors/night where applicable, and VFX.
- Inspect close, medium, and far views at device display scale.
- Check seams, tiling, normal artefacts, mip shimmer, alpha clipping, shadow acne, and LOD transitions.
- Profile CPU/GPU frame time, memory, texture memory, overdraw, loading, and sustained thermal behaviour.
- Test on OPPO Find N3 Flip (CPH2519) and at least one lower-capability Android device.
- Record GPU string and graphics API reported by Unity; do not infer them from the SoC.
- Capture matching camera positions for High, Balanced, and Low.

## 9. Asset approval evidence
Link every production set to its asset-register entry. Record creator, source URL, version, licence and commercial/redistribution permissions, source files, import settings, shader configuration, packed-channel documentation, Unity import evidence, visual review, and Android profiling. Use the register states exactly: candidate, acquired_unverified, import_test, approved, or rejected. Store-page claims alone do not approve assets.

## 10. Completion gates
- [ ] Visible production surfaces use reviewed URP-compatible materials.
- [ ] Colour spaces, normal import, and packed channels are verified.
- [ ] No obvious seams, scale errors, shimmer, or material popping remain.
- [ ] Lighting and additive-cell boundaries are coherent.
- [ ] Character materials remain readable through animation.
- [ ] Water, foliage, crystal, and transparent effects meet visual/performance targets.
- [ ] High / Balanced / Low retain gameplay readability.
- [ ] Unity import, scene review, and Android profiling evidence is recorded.

Apply these gates to all 1,000 levels; shared materials may be reused, but composition and gameplay remain level-specific.

## Current project reality
Documentation only. This file creates no materials, textures, shaders, lightmaps, or scenes. No third-party asset is acquired or approved by this work. Unity import, compilation, visual review, and Android profiling remain pending.

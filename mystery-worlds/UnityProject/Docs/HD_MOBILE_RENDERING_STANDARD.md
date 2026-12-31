# MYSTERY WORLDS — HD Mobile Rendering Standard

## Goal

MYSTERY WORLDS targets a high-detail, realistic 3D presentation across the complete game. The target is not a fixed resolution label alone: model detail, materials, lighting, animation, world composition, texture clarity, and stable frame pacing all matter.

This is a production standard, not a statement that HD assets or finished scenes already exist.

## Rendering baseline

The project uses Universal Render Pipeline (URP). The Android graphics profile now applies these initial scalable settings to the active URP asset:

| Tier | Internal render scale | URP MSAA | Intended use |
|---|---:|---:|---|
| High | 1.00x | 4x | Higher-capability devices after profiling |
| Balanced | 0.90x | 2x | General mobile baseline |
| Low | 0.75x | Off | Thermal or performance fallback |

The render scale affects the internal 3D render resolution; it does not change the Android display's native resolution. MSAA support and cost depend on the active renderer, graphics API, device, and URP configuration. If the active render pipeline is not URP, these URP-specific settings are not applied.

Existing quality-tier settings also adjust target frame rate, shadow distance/resolution, LOD bias, and pixel light count. The High tier is a starting profile, not a guarantee of 60 FPS or sustained Ultra quality.

## HD asset requirements

- Characters, creatures, bosses, buildings, props, and world landmarks must use detailed original or properly licensed models.
- Use URP-compatible PBR materials with correctly imported base-colour, normal, metallic/smoothness, and ambient-occlusion maps where available.
- Use high-quality source textures with mobile-appropriate compression and mipmaps. Avoid excessive texture sizes that cause memory pressure.
- Use authored LOD chains for characters, vegetation, rocks, and buildings. LOD transitions must not cause obvious popping.
- Use GPU instancing and occlusion where suitable; keep transparent foliage and overlapping effects under control.
- Water, reflections, shadows, volumetric-looking atmosphere, and post-processing must have scalable implementations and be checked on device.
- Do not use primitive shapes, low-poly placeholder art, or cartoon assets as final game visuals.

## Visual quality must not be reduced to resolution

A sharp image alone is not a realistic game. Every production level must also pass review for:
- believable object scale and detailed silhouettes;
- coherent material response and lighting;
- natural animation and clean character deformation;
- terrain, foliage, water, and structure integration;
- readable gameplay effects and interface;
- stable frame pacing and acceptable thermal behaviour.

## OPPO Find N3 Flip validation

The OPPO Find N3 Flip (CPH2519, Dimensity 9200, 12 GB physical RAM) is a primary target device supplied by the project owner. Do not assume a particular GPU name: record the actual GPU and graphics API reported by Unity on the device.

For each candidate tier, capture:
- GPU and CPU frame times, average and 1% low frame rate;
- memory use, texture memory, loading time, and crash/thermal behaviour;
- frame pacing during a sustained gameplay session, not just a short benchmark;
- image quality at gameplay distance and close range;
- touch responsiveness and foldable-screen layout behaviour.

Do not automatically force High on the basis of RAM or a GPU-name match alone. Keep a user-accessible quality choice and automatic fallback. A device-specific High preset is approved only after sustained testing.

## Production acceptance gate

A level is not HD-complete because its render scale is 1.0x, because an automated audit passes, or because a concept image looks detailed. Each level must contain its real production assets, materials, lighting, collision, animation, and gameplay, and must pass visual review and Android performance testing.

The HD standard applies to all 1,000 planned levels. Shared optimized assets may be reused, but each level needs distinct authored composition and verified gameplay.

## Current implementation status

- Implemented in source: URP High/Balanced/Low render-scale and MSAA selection in `MysteryWorldsAndroidGraphicsProfile.cs`.
- Existing source also sets tier-specific shadows, LOD bias, and frame-rate targets.
- Not yet verified: Unity compilation, actual active URP asset behaviour, renderer MSAA compatibility, visual output, and sustained Android performance.
- Still required: licensed production assets, complete world scenes, lighting/material authoring, animation, and physical-device validation.

Do not describe the game as HD-complete until those gates pass.

# MYSTERY WORLDS — Thornmaw Boar Production Execution Plan

**Asset ID:** `thornmaw-boar`  
**Branch:** `mw-level1-ai-20261231`  
**Status:** Planning and acceptance workflow only. This document does not claim a production asset exists.

## Current verified baseline

- A blockout-derived editable Blender sculpt starter is generated in CI under the staging `BlockoutImports` folder.
- The starter includes fused core anatomy and selected organic silhouette parts.
- Geometry diagnostics passed in CI for the starter output.
- The source remains explicitly labelled `Thornmaw_SculptBase_NOT_PRODUCTION`.
- No production model, final retopology, UVs, authored PBR maps, rig, animation clips, Unity prefab, or licence evidence has been accepted.

## Non-negotiable art constraints

- Original creature design; do not copy another game's model, silhouette, texture, rig, or animation.
- No religious buildings, symbols, shrines, or worship-place-like shapes anywhere in the game.
- No guns or gore. Creature reactions and defeat states remain non-graphic.
- Preserve the existing Thornmaw gameplay ID and interfaces unless a reviewed compatibility change is required.

## Production destination

Use this package layout once real authored deliverables exist:

```text
Assets/MysteryWorlds/Art/Characters/ThornmawBoar/
  Source/
    ThornmawBoar_Source.blend
  Models/
    ThornmawBoar_LOD0.fbx
    ThornmawBoar_LOD1.fbx
    ThornmawBoar_LOD2.fbx
    ThornmawBoar_Collision.fbx
  Materials/
    M_ThornmawBoar_Hide.mat
    M_ThornmawBoar_Keratin.mat
    M_ThornmawBoar_Eyes.mat
  Textures/
    TB_Albedo.png
    TB_Normal.png
    TB_MetallicSmoothness.png
    TB_AO.png
  Animations/
    TB_Idle.fbx
    TB_Walk.fbx
    TB_Run.fbx
    TB_Charge.fbx
    TB_Attack.fbx
    TB_Hit.fbx
    TB_Retreat.fbx
    TB_Turn_L.fbx
    TB_Turn_R.fbx
    TB_Stagger.fbx
  Prefabs/
    PF_ThornmawBoar.prefab
  Controllers/
    AC_ThornmawBoar.controller
  Licences/
    asset-provenance.json
  Evidence/
    ...
```

Do not create empty placeholder files to satisfy the production gate. Only add files when they contain the real corresponding deliverable.

## Ordered execution gates

### Gate A — Sculpt completion
- Refine anatomy from the staging starter; preserve a readable original boar silhouette.
- Correct proportions, facial planes, tusk roots, ears, legs, hooves, tail, thorn ridge and bristle transitions.
- Inspect symmetry where appropriate and deliberate asymmetry where art-directed.
- Remove remesh artefacts and intersecting surfaces; keep eyes and hooves as intentional separate detail meshes if appropriate.
- Capture neutral front, side, and three-quarter views.
- Deliver editable source scene and a sculpt review record.

**Acceptance:** artist review approves the silhouette and surface form. A watertight geometry audit alone is insufficient.

### Gate B — Retopology, UV and model export
- Create animation-friendly deformation topology around shoulders, hips, neck, jaw and legs.
- Create clean UVs with padding and documented texel density.
- Apply transforms; use metres, Y-up, +Z forward, root scale 1,1,1 and origin at the ground-plane centre between hooves.
- Export LOD0/1/2 and a separate collision mesh.
- Record polygon counts, dimensions, bounds and export settings.

**Acceptance:** topology, UVs, deformation loops, scale and silhouette pass artist review.

### Gate C — PBR material set
- Author editable original source maps and the required TB texture set.
- Base colour contains no baked lighting; normal convention is documented; metallic is in R and smoothness in A for the current material workflow; AO is restrained.
- Import with correct sRGB/linear settings, mipmaps, normal-map type and mobile compression.
- Inspect channel content and materials under neutral studio and level lighting.

**Acceptance:** actual maps, source files, channel evidence, Unity importer settings and visual review are all present.

### Gate D — Rig and ten distinct clips
- Build the documented TB_ bone hierarchy and normalized skin weights, maximum four influences per vertex.
- Validate shoulder, neck, jaw, hips, knees, hooves and thorn-ridge deformation.
- Author ten distinct clips: TB_Idle, TB_Walk, TB_Run, TB_Charge, TB_Attack, TB_Hit, TB_Retreat, TB_Turn_L, TB_Turn_R, TB_Stagger.
- Configure Animator parameters IsMoving, Speed and Attack.
- Keep gameplay health, lives, rewards and progression controlled by gameplay code, not animation events.

**Acceptance:** imported rig report, skin-weight/deformation evidence, and ten distinct imported clips pass.

### Gate E — Unity prefab integration
- Create the real PF_ThornmawBoar prefab with model, SkinnedMeshRenderer, materials, Animator and controller.
- Wire existing AI, combatant and attack-contact components without breaking their current APIs.
- Confirm the creature ID remains `thornmaw-boar`.
- Run Editor import and prefab audits; then test encounter start, movement, attack contact, retreat and reset in Play Mode.

**Acceptance:** Unity Editor logs are clean for the asset; prefab and encounter tests pass.

### Gate F — provenance and Android review
- Record creator, source project, permission/licence, source hashes and evidence hashes in asset-provenance.json.
- Capture close-up and gameplay-distance renders.
- Measure texture memory, draw calls, CPU/GPU frame time and sustained thermal behaviour on real Android devices.
- Review LOD transitions, collision, animation readability and mobile material response.

**Acceptance:** human licence review, visual review, Unity runtime evidence and Android performance report are complete.

## Work tracking

| Stage | Current status | Evidence required to close |
|---|---|---|
| Blockout-derived sculpt starter | Generated in CI; staging only | Existing CI artifact and geometry report |
| Final sculpt | Not started / not accepted | Editable source and artist-approved views |
| Retopology and UV | Not started | Topology and UV review |
| PBR maps and materials | Not started | Real maps, channel and Unity import review |
| Rig and skin weights | Not started | Rig and deformation reports |
| Ten animation clips | Not started | Distinct clip import report |
| Unity prefab and encounter | Not started | Editor audit and Play Mode evidence |
| Provenance/licence | Not complete | Reviewed source/licence manifest |
| Android performance | Not tested | Device test report |

## Definition of done

Thornmaw is production-ready only when Gates A–F are all accepted with real source assets and evidence. CI file-presence checks are necessary but do not replace visual review, Unity import, Play Mode, licence review, or Android device testing.

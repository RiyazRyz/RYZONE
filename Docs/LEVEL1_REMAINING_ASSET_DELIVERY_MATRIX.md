# MYSTERY WORLDS Level 1 — Remaining Asset Delivery Matrix

**Branch:** `mw-level1-ai-20261231`  
**Status:** Planning and artist-intake aid only. No asset is created, licensed, reviewed, or approved by this document.  
**Related:** `Docs/LEVEL1_MISSING_ASSET_REMEDIATION_TRACKER.md`, `Docs/LEVEL1_ART_ASSET_INTAKE_SPEC.md`, `Docs/THORNMAW_BOAR_PRODUCTION_HANDOFF.md`

## Purpose

Track the remaining Level 1 deliverables consistently without treating blockouts, staging GLBs, screenshots, placeholders, or passing source-code tests as production assets. Thornmaw Boar has its own detailed handoff document; this matrix covers the other 13 creatures and Golden Egg.

## Shared creature package — required for every row below

For each creature, the delivery must include:

- [ ] Editable native source project and documented authoring application/version.
- [ ] Final production mesh; reviewed topology, normals, UV0, scale, and origin.
- [ ] LOD0, LOD1, and LOD2, with silhouette and transition review.
- [ ] Gameplay collision mesh or documented collision setup.
- [ ] Artist-authored base-colour, tangent-space normal, metallic/smoothness, and ambient-occlusion maps.
- [ ] Texture source files and Unity-ready exports with correct import/colour-space settings.
- [ ] Production skeleton, rig, and reviewed skin weights.
- [ ] Animator Controller and ten clips named exactly: `Idle`, `Walk`, `Run`, `Charge`, `Attack`, `Hit`, `Retreat`, `Turn_L`, `Turn_R`, `Stagger`.
- [ ] Unity materials and exact creature prefab, colliders, LODGroup, and encounter integration.
- [ ] Artist handoff `manifest.json` with real relative paths and SHA-256 values.
- [ ] Canonical Unity `Licences/asset-provenance.json` populated from verified facts, plus real creator/rights evidence.
- [ ] Technical, rights, Unity Play Mode, and Android target-device reviews recorded independently.

## Remaining creature delivery matrix

Every row below is **NOT_RECEIVED / pending** until real files arrive. The names and IDs identify the planned game assets; they do not imply that production models exist.

| Step | Creature | Asset ID | Distinctive review focus |
|---:|---|---|---|
| 2 | Mirefang Crocodile | `mirefang-crocodile` | Jaw articulation, grounded crawl, tail motion, water-edge encounter readability |
| 3 | Canopy Prowler | `canopy-prowler` | Agile quadruped silhouette, limb deformation, climb/jump animation only if designed into gameplay |
| 4 | Venomcrest Serpent | `venomcrest-serpent` | Full-body deformation, coil/turn motion, stable collision along curved body |
| 5 | Stonehide Bear | `stonehide-bear` | Heavy shoulder/hip deformation, paw contact, readable weight and turn animation |
| 6 | Webveil Spider | `webveil-spider` | Eight-leg rig consistency, foot placement, body stability, non-graphic defeat response |
| 7 | Emberclaw Scorpion | `emberclaw-scorpion` | Leg and tail articulation, collision clearance, readable silhouette at gameplay distance |
| 8 | Mistfang Wolf | `mistfang-wolf` | Quadruped gait, foot contact, head/neck deformation, turn and retreat transitions |
| 9 | Cliffstorm Eagle | `cliffstorm-eagle` | Wing rig/feather deformation, take-off/landing only if required, flight readability and collision |
| 10 | Rootbreaker Ram | `rootbreaker-ram` | Horn attachment, neck/shoulder deformation, charge anticipation and recovery |
| 11 | Deepwater Guardian | `deepwater-guardian` | Original aquatic silhouette, movement readability in water, material readability under water lighting |
| 12 | Nightglass Panther | `nightglass-panther` | Stealth silhouette readability, quadruped gait, dark-material detail retention |
| 13 | Ironback Monitor | `ironback-monitor` | Scale/plate deformation, low-body locomotion, tail collision and turning |
| 14 | Rock Titan | `rock-titan` | Large-scale silhouette, segmented rocky surface, rig deformation strategy, mobile LOD/performance |

The distinctive review focus is guidance, not permission to omit any shared requirement. Keep all creatures original; do not copy commercial game models or character designs. Preserve the established art-direction constraints: no firearms, gore, religious symbols, worship buildings, or architecture resembling places of worship.

## Golden Egg — separate reward package

Asset ID: `golden-egg`. It is the ordinary Level 1 in-game reward after the 14 creature encounters; this document does not define any cash prize or external reward.

- [ ] Editable native source project.
- [ ] Final production model and Unity export.
- [ ] Artist-authored material and texture maps with correct Unity import settings.
- [ ] Reveal animation clip and tested Animator Controller.
- [ ] Exact prefab: `PF_GoldenEgg.prefab`.
- [ ] Exact reveal VFX prefab: `VFX/VFX_GoldenEggReveal.prefab`.
- [ ] Interaction/reveal sequence reviewed in Unity Play Mode.
- [ ] Mobile performance and visual review on target Android device.
- [ ] Artist handoff manifest, real SHA-256 values, canonical provenance record, and actual rights evidence.

## Intake and approval sequence

1. Receive the complete editable delivery and real rights evidence.
2. Mark it `RECEIVED_UNREVIEWED`; do not treat receipt as approval.
3. Run structural/path/hash checks; record any `CHANGES_REQUIRED`.
4. Perform mesh, UV, LOD, collision, texture, rig, and animation review.
5. Independently review authorship, licence scope, attribution, restrictions, and mobile distribution rights.
6. Import into the actual Unity project; validate prefabs, materials, controllers, colliders, and encounter behaviour.
7. Run Android target-device performance and visual review.
8. Change status only when the relevant evidence supports it, using the review-state vocabulary in the intake specification.

## Non-negotiable evidence rules

- Never invent a creator, source project, licence, contract, attribution, permission, reviewer, device result, or checksum.
- A SHA-256 proves byte integrity only; it does not prove ownership or legal permission.
- Do not weaken or bypass the production gate to make incomplete packages pass.
- Do not mark any item `PRODUCTION_APPROVED` based on a staging GLB, blockout, automated inventory, screenshot, or unit-test success.
- Unity Editor import/compile, Play Mode, and Android review remain unverified until actually run and recorded.

## Current status

This matrix is a checklist, not a delivery. All 13 listed creature packages and Golden Egg remain pending until genuine production files and evidence are supplied and independently reviewed. The production gate must remain blocked while required packages are missing.

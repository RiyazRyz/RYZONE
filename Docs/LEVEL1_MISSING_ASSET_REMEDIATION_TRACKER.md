# MYSTERY WORLDS Level 1 — Missing Asset Remediation Tracker

**Branch:** `mw-level1-ai-20261231`  
**Baseline:** Production gate run #446 (2027-01-01)  
**Purpose:** Track real production deliverables. This document is not an asset, licence, or production approval.

## Rules

- Do not mark an item complete because a staging GLB, blockout, sculpt starter, UV preflight, screenshot, or placeholder exists.
- Do not fabricate source/author/licence details. Record the actual creator, source URL or contract, licence name/version, permitted commercial/mobile use, attribution requirements, and proof of permission.
- Do not weaken the production gate to make missing assets pass.
- A delivered file remains **pending review** until imported and validated in the target Unity project. Visual quality and Android performance require human review on target hardware.
- Keep the existing branch; do not merge to the default branch without explicit approval.

## Creature production package acceptance

Each creature needs all of the following, created as original or properly licensed production content:

1. Final production mesh with clean topology, UV0, correct normals, sensible scale/origin, and LOD0/LOD1/LOD2.
2. Collision representation suitable for gameplay.
3. Artist-authored PBR maps: base colour/albedo, normal, metallic/smoothness, and ambient occlusion; correct Unity import settings.
4. Rig, skin weights, and a tested Animator Controller.
5. Required clips: `Idle`, `Walk`, `Run`, `Charge`, `Attack`, `Hit`, `Retreat`, `Turn_L`, `Turn_R`, `Stagger`.
6. Exact Unity prefab, material assignments, colliders, LODGroup, and encounter integration.
7. Provenance/licence evidence and review record.
8. Unity import/validation, Play Mode review, and Android performance review.

| Step | Asset | Asset ID | Production package |
|---:|---|---|---|
| 1 | Thornmaw Boar | `thornmaw-boar` | Pending: final model, PBR maps, rig, 10 clips, controller, prefab, licence evidence, Unity/device review |
| 2 | Mirefang Crocodile | `mirefang-crocodile` | Pending: complete creature package and licence evidence |
| 3 | Canopy Prowler | `canopy-prowler` | Pending: complete creature package and licence evidence |
| 4 | Venomcrest Serpent | `venomcrest-serpent` | Pending: complete creature package and licence evidence |
| 5 | Stonehide Bear | `stonehide-bear` | Pending: complete creature package and licence evidence |
| 6 | Webveil Spider | `webveil-spider` | Pending: complete creature package and licence evidence |
| 7 | Emberclaw Scorpion | `emberclaw-scorpion` | Pending: complete creature package and licence evidence |
| 8 | Mistfang Wolf | `mistfang-wolf` | Pending: complete creature package and licence evidence |
| 9 | Cliffstorm Eagle | `cliffstorm-eagle` | Pending: complete creature package and licence evidence |
| 10 | Rootbreaker Ram | `rootbreaker-ram` | Pending: complete creature package and licence evidence |
| 11 | Deepwater Guardian | `deepwater-guardian` | Pending: complete creature package and licence evidence |
| 12 | Nightglass Panther | `nightglass-panther` | Pending: complete creature package and licence evidence |
| 13 | Ironback Monitor | `ironback-monitor` | Pending: complete creature package and licence evidence |
| 14 | Rock Titan | `rock-titan` | Pending: complete creature package and licence evidence |

## Golden Egg reward package

Asset ID: `golden-egg`

- [ ] Production model
- [ ] Production material and authored textures
- [ ] Reveal animation clip
- [ ] Animator Controller
- [ ] Exact prefab: `PF_GoldenEgg.prefab`
- [ ] Exact reveal VFX prefab: `VFX/VFX_GoldenEggReveal.prefab`
- [ ] Provenance/licence evidence
- [ ] Unity import, interaction/reveal, and Android review

## Provenance record required for each of the 15 assets

Record these facts from the actual creator or rights holder; never guess:

- Asset ID and delivered file list
- Creator/artist or legal rights holder
- Creation method: original work, commissioned work, or third-party licensed work
- Source URL, purchase/commission record, or signed permission reference
- Licence name and version, or contract terms
- Explicit permission for commercial use, modification, redistribution inside the game, and mobile distribution
- Required attribution and any restrictions
- Reviewer, review date, and evidence location

## Verification gates

- [ ] All 14 creature packages pass the existing production validator.
- [ ] Golden Egg exact model/material/texture/animation/controller/prefab/VFX requirements pass.
- [ ] All 15 provenance records are complete and independently checked.
- [ ] Unity Editor import and compile succeed.
- [ ] Prefab, rig, animation, materials, colliders, LODs, and encounter behaviour are reviewed in Play Mode.
- [ ] Android build launches and target-device performance is reviewed.
- [ ] Production gate passes without bypasses.

## Current status

Run #446 confirmed staging GLBs and generator sources exist, but production packages and provenance evidence are still missing. Thornmaw has a sculpt starter and isolated UV preflight only; these are explicitly non-production. No Unity Editor or Blender execution has been performed in this working environment. Therefore every item above remains pending until the real deliverables are supplied and verified.

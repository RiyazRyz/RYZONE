# MYSTERY WORLDS — Level 1 Asset Acceptance Checklist

Status: **PENDING — intake template; no asset is approved by this document.**

This checklist applies to the 14 Level 1 creatures and the Golden Egg reward. A checked item must be backed by an actual repository asset and a recorded review. Do not mark an item complete because a generator script or concept sheet exists.

## Required package gates

For each creature, record evidence for every applicable gate:

- [ ] **Model:** production mesh source exists; correct topology, normals, UVs, scale, pivot, and named parts reviewed.
- [ ] **Rig:** skeleton is present; bone hierarchy and naming reviewed; deform bones and bind pose validated.
- [ ] **Skinning:** mesh is bound to the intended rig; weight painting reviewed for deformation at joints and extreme poses.
- [ ] **Materials:** Unity materials exist; intended render pipeline/shader assigned; material slots map correctly.
- [ ] **Textures:** required texture maps exist, are linked, and have appropriate mobile import settings.
- [ ] **Animation clips:** required idle, locomotion, turn, attack/power, hit-reaction, and non-graphic retreat/defeat clips exist and are reviewed.
- [ ] **Animator Controller:** states, transitions, parameters, and clip references are valid.
- [ ] **Prefab:** exact production prefab exists, references resolve, and scale/collider setup is reviewed.
- [ ] **VFX/audio:** required effects and audio are present, referenced, and mobile-budget reviewed.
- [ ] **Unity validation:** import, console, prefab, animation preview, and Play Mode checks recorded.
- [ ] **Mobile validation:** target-device performance, memory, texture compression, and thermal behavior reviewed.

For the Golden Egg reward, use its reward-specific gates:

- [ ] Production model and materials/textures reviewed.
- [ ] Exact `PF_GoldenEgg.prefab` exists and references resolve.
- [ ] Reveal animation/clip and Animator Controller reviewed, if used.
- [ ] Exact `VFX/VFX_GoldenEggReveal.prefab` exists and is reviewed.
- [ ] Reward trigger, one-time unlock, and Level 1 progression integration tested.
- [ ] Mobile performance and visual readability reviewed.

## Per-asset status register

| Step | Asset ID | Package status | Reviewer / evidence |
|---:|---|---|---|
| 1 | `thornmaw-boar` | PENDING | |
| 2 | `mirefang-crocodile` | PENDING | |
| 3 | `canopy-prowler` | PENDING | |
| 4 | `venomcrest-serpent` | PENDING | |
| 5 | `stonehide-bear` | PENDING | |
| 6 | `webveil-spider` | PENDING | |
| 7 | `emberclaw-scorpion` | PENDING | |
| 8 | `mistfang-wolf` | PENDING | |
| 9 | `cliffstorm-eagle` | PENDING | |
| 10 | `rootbreaker-ram` | PENDING | |
| 11 | `deepwater-guardian` | PENDING | |
| 12 | `nightglass-panther` | PENDING | |
| 13 | `ironback-monitor` | PENDING | |
| 14 | `rock-titan` | PENDING | |
| 15 | `golden-egg` | PENDING | |

## Review record template

For each asset, record:

- Asset ID and package path:
- Source file(s) and SHA-256:
- Unity prefab path:
- Rig / skeleton evidence:
- Animation clip list:
- Material and texture list:
- Unity version and render pipeline:
- Import / console result:
- Play Mode result:
- Target device and performance notes:
- Reviewer and review date:
- Remaining blockers:

## Acceptance rules

1. Keep status **PENDING** until evidence is available and reviewed.
2. A file-presence inventory is not a quality, rigging, animation, or Unity-import pass.
3. Blockout GLBs and Blender generator scripts are not production-ready assets.
4. No placeholder asset may be represented as a final asset.
5. Defeat/retreat presentation must remain non-graphic.
6. Preserve the project art-direction restrictions: no worship buildings, religious symbols, or structures resembling places of worship.
7. Production approval requires all applicable gates, not just a successful CI source test.

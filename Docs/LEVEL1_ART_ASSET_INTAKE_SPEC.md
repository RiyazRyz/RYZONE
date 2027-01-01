# MYSTERY WORLDS Level 1 — Artist Asset Intake Specification

**Branch:** `mw-level1-ai-20261231`  
**Status:** Intake specification only; no asset is approved by this document.  
**Related tracker:** `Docs/LEVEL1_MISSING_ASSET_REMEDIATION_TRACKER.md`

## 1. Delivery rules

- Deliver original work or work with documented rights for commercial mobile-game use.
- Do not submit ripped, extracted, scraped, or copied game assets.
- Do not submit placeholders, greyboxes, blockouts, procedural starter meshes, or AI-generated previews as final production assets.
- Keep source files editable. Include exports for Unity, but do not replace the editable source with an export.
- Do not include credentials, private keys, personal identity documents, or unrelated personal data.
- Keep all assets within the existing game art direction: original fantasy adventure, no firearms, no gore, and no religious buildings, symbols, or worship-place-like architecture.

## 2. Delivery folder convention

Use one folder per asset ID:

```text
Level1_Art_Delivery/
  thornmaw-boar/
    source/
    unity/
    textures/
    animation/
    evidence/
    manifest.json
  mirefang-crocodile/
    source/
    unity/
    textures/
    animation/
    evidence/
    manifest.json
  ...
  golden-egg/
    source/
    unity/
    textures/
    animation/
    evidence/
    manifest.json
```

Use the exact asset IDs in the production tracker. Do not rename required Unity prefab paths.

## 3. File expectations

### Creature packages (14)

- Editable source: native Blender `.blend` or the actual authoring application's native project.
- Unity interchange: preferably FBX `.fbx` with mesh, skeleton, skin weights, and animation take names preserved.
- Textures: PNG or TIFF source maps; provide documented Unity-ready exports. Include base colour, tangent-space normal, metallic/smoothness, and ambient occlusion maps.
- Mesh: final topology, UV0, normals, sensible origin/scale, LOD0/LOD1/LOD2, and collision mesh.
- Animation: source actions and exported clips named exactly `Idle`, `Walk`, `Run`, `Charge`, `Attack`, `Hit`, `Retreat`, `Turn_L`, `Turn_R`, `Stagger`.
- Unity: materials and prefab with colliders and LODGroup. Keep creature-specific assets in a clearly named folder.

### Golden Egg package

- Editable source and Unity model export.
- Authored material and texture maps.
- Reveal animation and Animator Controller.
- Exact prefab path: `PF_GoldenEgg.prefab`.
- Exact reveal effect path: `VFX/VFX_GoldenEggReveal.prefab`.
- Evidence of the reveal sequence in the Unity project after integration.

## 4. Required manifest fields

Create `manifest.json` for each asset using this schema. Replace every example value with verified facts; do not leave invented sample data in a submitted manifest.

```json
{
  "asset_id": "thornmaw-boar",
  "asset_name": "Thornmaw Boar",
  "delivery_version": "1.0.0",
  "creator_or_rights_holder": "",
  "creation_method": "original | commissioned | third_party_licensed",
  "source_or_contract_reference": "",
  "license_name_and_version": "",
  "commercial_use_allowed": false,
  "modification_allowed": false,
  "redistribution_inside_game_allowed": false,
  "mobile_distribution_allowed": false,
  "attribution_required": null,
  "attribution_text": "",
  "restrictions": [],
  "files": [
    {
      "path": "source/asset.blend",
      "role": "editable_source",
      "sha256": ""
    }
  ],
  "evidence_files": [],
  "submitted_by": "",
  "submission_date_utc": ""
}
```

The schema is a blank intake template, not proof of permission. Attach the actual licence, receipt, commission agreement, or signed rights-holder permission in `evidence/`. A boolean set to true must be supported by that evidence.

## 5. Integrity and review

For every delivered file:

1. Preserve the original filename and record its relative path.
2. Calculate SHA-256 from the actual file bytes and place the result in the manifest.
3. Confirm the manifest asset ID matches the folder and tracker.
4. Confirm the source project opens in the stated authoring application.
5. Confirm the exported model imports into the declared Unity version without missing dependencies.
6. Inspect mesh topology, UVs, normals, scale, LODs, materials, texture colour spaces, rig, skin weights, and animation clips.
7. Review visual quality and gameplay behaviour in Unity Play Mode.
8. Review Android performance on target hardware.
9. Record reviewer, date, Unity version, device model, test result, and evidence location.

A checksum proves file integrity only. It does not prove authorship, licence rights, visual quality, or Unity compatibility.

## 6. Review state vocabulary

Use only these states in review records:

- **NOT_RECEIVED** — no delivery received.
- **RECEIVED_UNREVIEWED** — files received; no technical or rights approval.
- **TECHNICAL_REVIEW** — source/import/asset checks in progress.
- **RIGHTS_REVIEW** — provenance and licence evidence being checked.
- **CHANGES_REQUIRED** — one or more acceptance checks failed.
- **APPROVED_FOR_INTEGRATION** — technical and rights reviews passed; integration may begin.
- **INTEGRATED_PENDING_DEVICE_TEST** — imported into the project; device review remains.
- **PRODUCTION_APPROVED** — all required reviews and device checks passed.

Never use **PRODUCTION_APPROVED** based only on a file upload, screenshot, staging GLB, or automated inventory.

## 7. Current project limitations

The working environment previously reported no Blender or Unity Editor executable. Therefore source-file creation, Blender validation, Unity import/compile, Play Mode, Android builds, and target-device checks cannot be claimed as completed from this environment. The existing production gate must remain enabled and must not be weakened to accept missing assets.

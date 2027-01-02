# Thornmaw — Production Asset Acceptance Specification (Level 1)

Status: REQUIRED / NOT YET ACCEPTED  
Asset ID: `THORNMAW`  
Package: `Assets/MysteryWorlds/Art/Characters/ThornmawBoar/`

This is the production acceptance contract. Staging GLBs, sculpt starters, UV previews, review exports, screenshots, and placeholder files do not satisfy it.

## 1. Deliverables

- Editable Blender source: `Thornmaw.blend`
- Unity-ready model: `Thornmaw.fbx`
- 2048×2048 PNG maps:
  - `Thornmaw_BaseColor.png`
  - `Thornmaw_Normal.png`
  - `Thornmaw_Roughness.png`
- One Unity material using the delivered maps.
- Six in-place animation clips: `Idle`, `Walk`, `Run`, `Attack`, `Hit`, `Death`.
- Animator Controller, `Thornmaw.prefab`, and a Unity test-scene spawn.
- Genuine provenance/licence manifest and referenced evidence.

## 2. Model acceptance

- FBX plus editable .blend source are both required.
- Triangle count: 8,000–15,000 maximum (must be measured from the exported production mesh).
- Unity scale: 1 unit = 1 metre.
- Origin: centre between the feet; forward direction: +Z in Unity.
- Exactly one production UV set in the 0–1 range.
- UV overlap is prohibited except deliberately mirrored parts; 2048-map padding must be respected.
- Exactly one material on the production creature mesh.

## 3. Texture acceptance

All three files must be PNG, exactly 2048×2048:
- Base Color
- Tangent-space Normal
- Roughness

The maps must be authored for the final UV layout and visually inspected on the production model. A generated placeholder or blank map is not acceptable.

## 4. Rig and animation decision

Rig type is **Generic**. Thornmaw is a quadruped boar creature; a Generic creature rig avoids forcing a non-human anatomy into Unity's Humanoid retargeting model. The final bone hierarchy and naming must be fixed before final modelling/weighting begins.

Required clips: Idle, Walk, Run, Attack, Hit, Death. All clips must be in-place and the Animator must have root motion disabled.

## 5. Unity integration

- Exact prefab path/name: `Thornmaw.prefab` in this package.
- Prefab must contain a valid Animator, Collider, production mesh renderer, and creature ID `THORNMAW`.
- Animator must reference the delivered controller and all six clips.
- Spawn the prefab in the Level 1 test scene.
- Verify collision, attack/hit reaction, player dodge interaction, and the three-life/recovery contract in Unity Play Mode. Source-code presence alone is not runtime validation.

## 6. Provenance

The package must contain `Licences/asset-provenance.json` with truthful creator, source project, exact licence basis, permitted commercial/mobile distribution rights, source file hashes, and evidence file hashes. Do not invent ownership, creator identity, licence terms, or evidence. Human review of the actual rights evidence is mandatory.

## 7. PASS rule

Thornmaw is counted as one of the 14 production creatures only when every required deliverable above exists in the repository and passes its applicable structural, Blender, Unity import, visual, and Play Mode checks. Missing any required component means **BLOCKED**, not PASS.

A review export is diagnostic only and can never satisfy this production gate.

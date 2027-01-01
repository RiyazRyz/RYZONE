# MYSTERY WORLDS — Thornmaw Boar Production Handoff

**Asset ID:** `thornmaw-boar`  
**Level:** 1, Step 1  
**Status:** Artist handoff checklist only — NOT a production asset or approval.  
**Related files:** `Docs/LEVEL1_ART_ASSET_INTAKE_SPEC.md`, `Docs/LEVEL1_MISSING_ASSET_REMEDIATION_TRACKER.md`

## 1. Existing work and its limits

The repository contains an original Blender blockout generator and sculpt/UV preflight tooling. These are starting references only. The generated blockout is not the final mesh, rig, texture set, animation package, Unity prefab, or production approval. Do not rename or relabel it as production-ready.

The current concept is a large, heavy fantasy boar with a broad barrel torso, muscular shoulders, sloped neck, broad skull, tapered muzzle, natural tusks, sturdy split-looking hooves, coarse bristles, and a distinctive swept-back keratin ridge. The existing generator's dark umber and warm brown materials are visual placeholders, not approved final PBR textures.

## 2. Artist delivery checklist

Deliver the following in the `thornmaw-boar/` handoff folder, preserving editable sources:

- [ ] Native editable sculpt/model project (for example, the actual `.blend` project).
- [ ] Final production mesh with reviewed topology, normals, scale, origin, and UV0.
- [ ] LOD0, LOD1, and LOD2 meshes, with documented reduction and silhouette checks.
- [ ] Separate gameplay collision mesh or documented collision setup.
- [ ] Authored base-colour, tangent-space normal, metallic/smoothness, and ambient-occlusion maps.
- [ ] Texture source files and Unity-ready exports with documented colour-space/import settings.
- [ ] Production rig, skin weights, and tested skeleton hierarchy.
- [ ] Ten named animation clips: `Idle`, `Walk`, `Run`, `Charge`, `Attack`, `Hit`, `Retreat`, `Turn_L`, `Turn_R`, `Stagger`.
- [ ] Unity material assets and exact creature prefab with colliders and LODGroup.
- [ ] Unity encounter integration evidence and a short Play Mode review record.
- [ ] Completed artist `manifest.json`, actual source files, and actual creator/licence evidence.

## 3. Visual and gameplay review

Review the final creature from front, side, rear, and three-quarter views. Check that the boar reads clearly at mobile gameplay distance; tusks, legs, muzzle, ridge, and silhouette remain distinct; deformation does not collapse at shoulders, hips, knees, or jaw; and LOD transitions do not visibly break the silhouette.

Animation review must cover foot contact/sliding, turning, attack anticipation and recovery, hit response, retreat, and transitions between all required clips. Keep reactions non-graphic. The game art direction is original fantasy adventure: no copied game characters/assets, firearms, gore, religious symbols, worship buildings, or architecture resembling places of worship.

## 4. Rights and file integrity

The creator or rights holder must supply truthful authorship/source information and the exact licence or signed permission that explicitly permits commercial use, modification, redistribution inside the game, and mobile distribution. Include attribution requirements and restrictions. Do not infer permission from a marketplace listing or a checksum.

Calculate SHA-256 from each actual delivered file. Record real relative paths and hashes in the handoff manifest. The production Unity provenance record must be created from verified facts and real evidence; never copy example values or fabricate a licence document.

## 5. Review states

Use the intake specification's review-state vocabulary. A file upload or passing automated test can move the item only to a review state; it cannot by itself produce `APPROVED_FOR_INTEGRATION` or `PRODUCTION_APPROVED`.

Required independent reviews:
1. Editable source opens in its authoring application.
2. Mesh, UVs, LODs, collision, textures, rig, weights, and clips pass technical review.
3. Creator/rights and licence evidence pass human review.
4. Unity import, prefab, materials, animation, and Play Mode checks pass.
5. Android target-device performance and visual review pass.

## 6. Current blocker

No genuine final Thornmaw production package or verified rights evidence is present in the currently reviewed tracker. Unity Editor and Android target-device review are also not verified. Keep the production gate blocked until all required deliverables and reviews are complete.

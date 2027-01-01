# Thornmaw Boar — Production Handoff

**Asset ID:** `thornmaw-boar`  
**Level:** 1, encounter 01  
**Status:** ART BRIEF / NOT PRODUCTION APPROVED

This handoff defines the deliverables and review evidence required for the Thornmaw Boar. It does not claim that the production asset exists.

## Visual brief

Create an original, high-quality, realistic fantasy boar with:
- a heavy barrel-shaped torso and muscular shoulders;
- a sloped neck, broad skull, and tapered muzzle;
- natural tusks and sturdy hooves;
- coarse bristles and a swept-back keratin ridge.

Use original design work. Do not reproduce identifiable creature designs from existing games. Any current dark umber or warm-brown blockout material is a placeholder until approved PBR materials and textures are delivered.

## Required source and Unity deliverables

1. Editable Blender source scene (`.blend`) and final exported model (`.fbx` or approved interchange format).
2. Clean final mesh, normals, scale, origin, UV0, and documented topology.
3. LOD0, LOD1, and LOD2 meshes, plus collision geometry.
4. PBR texture set: base colour, tangent-space normal, metallic/smoothness, and ambient occlusion, with source textures and Unity import settings.
5. Production skeleton, skin weights, and validated Unity Avatar.
6. Unity materials and exact creature prefab with Animator Controller, colliders, and LODGroup.
7. Encounter integration evidence from the actual Level 1 scene.

## Required animation clips

Provide and review these named clips:
- `Idle`
- `Walk`
- `Run`
- `Charge`
- `Attack`
- `Hit`
- `Retreat`
- `Turn_L`
- `Turn_R`
- `Stagger`

Review transitions, root motion policy, foot/hoof contact, deformation, and non-graphic defeat/retreat presentation in Unity.

## Review evidence

Attach front, side, rear, and three-quarter views; silhouette and scale comparison; UV/material previews; rig/deformation checks; animation captures; LOD/collider checks; Unity import and prefab validation; encounter Play Mode notes; and Android profiling records.

Android evidence must identify the tested device, OS, GPU, frame time, memory use, loading behaviour, and sustained thermal behaviour. Do not mark device verification complete without an actual device test.

## Creator rights and provenance

Record the actual creator or rights holder, source of every delivered asset, and the exact licence or written permission covering commercial use, modification, inclusion in the game, and mobile distribution. Record SHA-256 hashes for delivered source and export files. Do not invent creator names, licences, signatures, hashes, or review results.

## Acceptance checklist

- [ ] Original concept approved
- [ ] Editable source and export received
- [ ] Creator / commercial-use rights evidence recorded
- [ ] Mesh, topology, scale, normals, and UVs reviewed
- [ ] PBR textures and Unity materials reviewed
- [ ] Rig, Avatar, and deformation verified
- [ ] All ten named animation clips reviewed
- [ ] Prefab, Animator Controller, colliders, and LODGroup verified
- [ ] Level 1 encounter integration reviewed in Play Mode
- [ ] Android performance and device QA recorded
- [ ] Reviewer sign-off recorded

## Current honest status

No production approval is implied by this document. The creature remains blocked until the actual source files, rights evidence, Unity integration, and review evidence above are supplied and accepted. A staging/blockout GLB or generator script is not a substitute for a production-ready creature package.

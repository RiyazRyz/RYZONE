# MYSTERY WORLDS — Original Hero Character LOD & Skinning Pipeline

## Status
This is a production specification only. It does not create a character model, LOD meshes, skin weights, materials, or a playable build. All character designs and assets must be original or correctly licensed.

## 1. Character mesh structure
- Keep the hero organised into named mesh groups: body, head, hair, clothing, footwear, and approved accessories.
- Separate parts only when required for rigging, material control, animation, or safe modular replacement.
- Avoid unnecessary hidden geometry beneath opaque clothing.
- Preserve the approved silhouette and readable facial features at gameplay camera distance.
- Keep the hero's signature navigation instrument and other gameplay-critical items visible without excessive geometry.

## 2. Level-of-detail (LOD) plan
Create and review a deliberate LOD chain for the complete hero:
- LOD0: close camera / inspection quality, full approved silhouette and facial details.
- LOD1: normal gameplay distance, reduced small geometry while retaining face, outfit shape, and key accessories.
- LOD2: far gameplay distance, simplified geometry and materials; retain recognisable silhouette.
- Optional culling: only when the character is outside the useful camera range and not required by gameplay, UI, or network state.

Do not generate LODs by blindly decimating the mesh. Review silhouette, deformation, UVs, normals, material boundaries, and accessories at every level. Keep transitions stable and avoid visible popping.

## 3. Starting budgets — review targets, not promises
Use these as initial authoring targets and profile them on the actual Android device:
| Component | LOD0 starting target | LOD1 / LOD2 direction |
|---|---:|---|
| Main hero body and clothing | 25k–45k triangles | progressively reduce while preserving silhouette |
| Hair | 5k–12k triangles | simplify cards/strands and overdraw |
| Accessories combined | 2k–6k triangles | remove tiny unseen detail |
| Materials | minimise unique slots | share atlases/materials where practical |
| Texture resolution | 2K for key maps where justified | 1K / 512 or shared atlas at distance |

These ranges are not strict caps or device guarantees. Actual budgets depend on shader cost, overdraw, animation, scene complexity, memory, and frame time.

## 4. Humanoid rig and skinning
- Use a clean, consistently named humanoid skeleton and validate the Avatar mapping in Unity.
- Keep joint placement anatomically coherent and avoid unnecessary bones.
- Bind the mesh with reviewed skin weights; avoid sharp volume collapse at shoulders, elbows, hips, knees, wrists, and ankles.
- Limit influences per vertex to a mobile-appropriate count supported by the selected import and render settings.
- Check deformation in neutral pose, extreme but valid poses, and the full gameplay animation set.
- Keep accessory attachment points stable; use dedicated attachment transforms for held items.
- Root motion and in-place movement must follow the controller's documented movement model; do not mix them accidentally.

## 5. LOD rig consistency
- LOD meshes must use compatible skeleton hierarchy and matching bone names where required.
- Confirm each skinned mesh references the intended root bone and valid bone array.
- Ensure facial blendshapes or alternate facial rig behaviour remain supported at the distances where they are needed.
- Validate cloth/hair secondary-motion fallbacks independently for each LOD.
- Do not allow LOD switching to reset pose, detach accessories, or cause sudden material changes.

## 6. Materials, textures, and rendering
- Use physically based material maps where appropriate: base colour, normal, metallic, and occlusion/roughness data.
- Keep skin, hair, cloth, leather, and metal response distinct and restrained.
- Use texture atlases or shared materials when they reduce draw calls without harming texture clarity.
- Set texture import compression and mipmaps for Android; inspect distant texture shimmer and close-up artefacts.
- Avoid excessive transparent hair layers because overdraw can become expensive.
- Check shader compatibility with the project's URP version before approving an asset.

## 7. Runtime and animation validation
Test LOD transitions while the hero is:
- Idle, walking, running, turning, jumping, landing, and using each approved power.
- Viewed from near, normal gameplay, and far camera distances.
- Moving across bright, shaded, and backlit environments.
- Displayed alongside other characters and dense foliage.
- Under variable frame rate and memory pressure.

Record triangle counts, draw calls, material count, texture memory, skinning cost, frame time, and visible defects. Do not infer performance from triangle count alone.

## 8. Quality-tier behaviour
- High: highest suitable LOD thresholds, full approved material detail, validated hair/cloth motion.
- Balanced: earlier LOD transitions, reduced secondary motion, suitable texture mips.
- Low: earlier LOD transitions, simplified materials, minimal secondary motion.
- Every tier must preserve readable gameplay silhouette, correct animation, and fair gameplay visibility.

## 9. Acceptance checklist
- [ ] Originality and asset provenance approved.
- [ ] LOD0, LOD1, and LOD2 meshes reviewed in the target camera.
- [ ] Silhouette and material transitions reviewed for popping.
- [ ] Humanoid Avatar mapping valid.
- [ ] Skin weights reviewed at major joints.
- [ ] All gameplay animations checked at every relevant LOD.
- [ ] Hair, cloth, face, and accessories remain stable across LOD switches.
- [ ] Android texture compression and memory reviewed.
- [ ] High, Balanced, and Low tiers profiled on physical Android hardware.
- [ ] Measurements and visual defects recorded.

## Current project reality
No finished hero mesh, LOD chain, skin weights, or Android profiling evidence is included by this document. All checklist items remain open until assets are implemented and tested in Unity on the target device.
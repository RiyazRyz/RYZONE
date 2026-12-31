# MYSTERY WORLDS — Original Hero 3D Modelling Specification

## Status
Production specification only. It does not mean a 3D model has been created, imported, rigged, or tested. The visual direction remains subject to user approval and the originality review.

## 1. Source design package required
Before sculpting, prepare:
- Front, back, left-side, and right-side orthographic views.
- Front and side head close-ups with neutral expression.
- Three-quarter face and full-body views.
- Silhouette-only views on a plain background.
- Colour/material callouts for each clothing and equipment part.
- Scale reference and neutral A-pose/T-pose.
- A written list of unique features and the exact references checked for similarity.

All views must depict the same approved design. Do not invent conflicting details between views.

## 2. Originality constraints
- Sculpt a new face and body; do not trace a photograph, actor, celebrity, game character, or existing model.
- Do not recreate another franchise's recognisable hairstyle, costume layout, armour silhouette, symbols, signature prop, or colour-feature combination.
- Use real-world anatomy and garment construction as broad references only, with provenance recorded where required.
- Keep dated source files and author/change history.
- If the design resembles a known character, revise the overall silhouette and distinctive feature combination before modelling proceeds.

## 3. Character mesh structure
Recommended independently authored mesh groups:
- Head and face.
- Eyes and brows.
- Hair cap / scalp base and separate hair cards or authored strand meshes.
- Torso and upper garment.
- Shoulder mantle / weather flap.
- Sash and utility pockets.
- Trousers and knee reinforcements.
- Boots and gloves.
- Crystal navigation instrument and small attachments.

Keep moving accessories separate where practical. Avoid excessive tiny geometry that is not visible at gameplay distance. Use clean topology around shoulders, elbows, hips, knees, mouth, eyelids, and neck.

## 4. Face and deformation
- Build facial loops that support jaw opening, blinking, brows, and cheek movement.
- Use a consistent facial rig or blendshape naming scheme.
- Required expression targets: blink, look directions, brow raise/lower, smile, frown, jaw open, and a small set of story expressions.
- Avoid extreme deformation and inspect expressions from gameplay camera distance.
- Check eye alignment, eyelid closure, mouth intersections, and neck transitions.
- Do not claim facial animation quality until clips are reviewed in motion.

## 5. Clothing and secondary motion
- Model clothing with believable thickness, seams, folds, stitching, and layered construction.
- Use skinning for the main garment first; add cloth simulation only to selected loose sections such as the short mantle.
- Keep straps, sash, pockets, and hard accessories from intersecting the body during all core animations.
- Hair should have a stable base mesh and only limited secondary motion on selected sections.
- Provide a deterministic low-cost fallback: baked animation, bones, or static geometry as appropriate.
- Do not rely on expensive simulation for essential gameplay readability.

## 6. Materials and textures
Separate material slots for skin, eyes, hair, cloth, leather, metal, and crystal.
- Skin: base colour, normal detail, roughness variation, restrained subsurface response if supported by the chosen URP shader.
- Cloth: base colour, normal/weave detail, roughness; avoid noisy microdetail.
- Leather: restrained grain and roughness variation.
- Metal: metallic/roughness response with controlled highlights.
- Crystal: authored facets and restrained emission; preserve visible shape under bright and dark lighting.
Use consistent texel density and appropriate texture compression. Verify colour under daylight, shade, and night lighting.

## 7. Rig and animation delivery
- Unity Humanoid-compatible skeleton with a valid Avatar.
- Consistent scale, forward axis, root orientation, and naming.
- Separate clips for Idle, Walk, Run, Start, Stop, Turn, Jump, Fall, Land, and approved ability actions.
- Root motion policy must be explicit per clip; gameplay movement should not be unintentionally doubled.
- Validate retargeting, foot contact, knee/elbow bends, shoulder deformation, and animation transitions.
- Add facial and secondary motion only after core body motion is stable.

## 8. Mobile optimisation gates
- Author LOD0, LOD1, and LOD2 with tested silhouette preservation.
- Use texture sizes appropriate to each graphics tier; do not assume 2K maps are always affordable.
- Limit transparent hair overdraw and expensive layered shaders.
- Test skinned mesh bounds, animation culling, material count, draw calls, GPU skinning, and memory on the actual Android device.
- Profile High, Balanced, and Low tiers; record frame-time, memory, device temperature behaviour, and visual defects.
- Never infer performance success from triangle count or chipset name alone.

## 9. Review checklist
- [ ] User-approved concept and turnaround sheets.
- [ ] Originality review passed.
- [ ] Clean head/body/clothing topology.
- [ ] Facial rig and expressions reviewed.
- [ ] Hair and cloth deformation reviewed.
- [ ] PBR materials reviewed in URP.
- [ ] Humanoid Avatar validates in Unity.
- [ ] Core animation set passes deformation review.
- [ ] LODs and Android performance pass.
- [ ] All external asset/tool licences recorded.

## Current state
No production hero mesh, texture set, rig, animation clip, or Unity prefab is included by this specification. All checkboxes remain open until evidence is produced and reviewed.

# MYSTERY WORLDS — Step 9 Creature Art Brief: Cliffstorm Eagle

**Creature ID:** `cliffstorm-eagle`  
**Level:** 1, Step 9 of 15  
**Asset status:** Design handoff only. No production model, prefab, rig, animation, texture, material, or VFX asset is claimed to exist.

## 1. Original visual identity

Create an original fantasy aerial creature, Cliffstorm Eagle. Avoid a conventional eagle silhouette: its body is compact and streamlined, with a broad kite-shaped chest, a short swept-back crown crest, and four primary wing-finger spars supporting layered flight feathers. The tail is a fan of three long, asymmetrical rudder feathers rather than a standard broad fan. Its legs are sturdy and end in rounded gripping talons with no blade-like exaggeration. The head has a short hooked beak, deep-set eyes, and a distinctive split crown marking.

The design must read clearly in flight and at ground level, with believable avian anatomy and a recognizable silhouette from front, side, rear, and gameplay camera distance. Do not copy any existing game, film, mascot, or franchise creature.

## 2. Materials and color

- Primary plumage: deep storm-charcoal with layered blue-grey feather variation.
- Secondary flight feathers: muted silver-grey edges with subtle warm bronze undertones.
- Crown crest: pale stone-grey with a small restrained amber marking.
- Beak and talons: dark horn with realistic roughness variation.
- Eyes: muted gold, natural scale, no oversized glow.
- Author separate base-color, tangent-space normal, metallic/smoothness, and ambient-occlusion maps. Feather layering should use modeled geometry and restrained cards only where appropriate.
- Use URP-compatible PBR materials and document texture sizes, compression, color space, and mobile variants.

## 3. Modeling, rig, and mobile LOD

- Build a clean production mesh with anatomically plausible torso, shoulder girdle, neck, head, beak, legs, feet, and feather groups.
- Rig root, pelvis, spine, neck, head, jaw, both wing roots, multiple wing-finger joints, tail rudder feathers, and both leg/foot chains.
- Wing deformation must preserve feather layering and avoid intersections during full extension, fold, bank, and landing.
- Provide UVs, consistent normals, sensible bounds, clean skin weights, and non-overlapping material assignments.
- Supply at least three tested LOD levels, simplified collision, and mobile-safe renderer/material settings. Do not use primitive placeholder art as final art.

## 4. Required animation clips

Use these exact clip names:

1. `CE_Idle`
2. `CE_Walk`
3. `CE_Run`
4. `CE_Takeoff`
5. `CE_Fly_Glide`
6. `CE_Fly_Bank`
7. `CE_Dive`
8. `CE_Land`
9. `CE_HitReact`
10. `CE_Retreat`

Flight loops must be seamless and support controlled transitions between glide, bank, dive, and landing. Avoid wing clipping, foot sliding, and abrupt root displacement. Combat remains fantasy-based and non-graphic.

## 5. Unity encounter integration

- Exact profile ID: `cliffstorm-eagle`.
- Follow the shared Level 1 creature integration contract. Reuse the existing AI, combatant, and attack-contact architecture; do not add a second health or victory authority.
- Keep AI controller, combatant, NavMeshAgent, and attack-contact component consistent with the established audited prefab pattern. If aerial navigation requires a different movement adapter, document it and obtain a separate architecture review rather than silently changing the shared contract.
- Animator parameters expected by the shared AI contract: `IsMoving` (bool), `Speed` (float), and `Attack` (trigger).
- Assign the Avatar target at runtime. Contact damage may be enabled only inside the authored, readable attack window.
- Confirm victory advances Level 1 progression exactly once and that the exact creature ID matches across profile, prefab, and combatant.
- Background scenery and props remain static. Only Avatar, creatures, and water may move.

## 6. VFX direction

Create restrained, original air-current effects for takeoff, bank, dive cue, accepted hit response, and non-graphic victory retreat. Use low-overdraw particles, short-lived dust or air ribbons, and subtle highlights. Effects must not obscure the Avatar or imitate real-world weapon effects. Do not animate clouds, trees, rocks, or other scenery.

## 7. Validation evidence required

Before marking Step 9 asset-verified, provide:
- Imported source model and Unity prefab at the agreed creature asset path.
- Mesh, UV, normals, skin-weight, rig, Animator, clip-name, LODGroup, collider, and material audit evidence.
- Verified AI profile and exact creature ID.
- Encounter integration evidence, Avatar target assignment, attack-contact timing, and navigation validation.
- Play Mode evidence for idle, takeoff, flight, landing, attack cue, non-graphic retreat, and exactly-once victory progression.
- Mobile URP performance and physical Android device test evidence.

## 8. Global content restrictions

No temples, mosques, churches, shrines, worship buildings, religious symbols, or shapes resembling places of worship. No guns. No gore. Do not copy existing intellectual property, silhouettes, models, animation, VFX, or sounds. Background scenery and props remain static.

**Acceptance status:** Authored design brief only. Production art and Unity/device validation remain pending.

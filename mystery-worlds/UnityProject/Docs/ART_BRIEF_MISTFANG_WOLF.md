# MYSTERY WORLDS — Step 8 Creature Art Brief: Mistfang Wolf

**Creature ID:** `mistfang-wolf`  
**Level:** 1, Step 8 of 15  
**Asset status:** Design handoff only — no production model, prefab, rig, animation, texture, material, or VFX asset is claimed to exist.

## 1. Original visual identity

Create an original fantasy quadruped called Mistfang Wolf. Avoid the familiar stock-wolf silhouette: its torso is compact and deep-chested, with a raised shoulder mantle formed by overlapping smooth, crescent-shaped keratin fins; its hindquarters are lower and powerful; its long tail ends in a split, leaf-like stabilizer. The head has a broad short muzzle, a pair of swept-back ear-fins, and a narrow luminous brow ridge. It must not resemble any existing game creature, mascot, film character, or recognizable franchise design.

The silhouette must read clearly from front, side, rear, and gameplay camera distance. Keep the creature animal-like and believable rather than humanoid. The fins are anatomical surfaces, not weapons.

## 2. Materials and color

- Main coat: deep slate-grey fur with cool silver tips and subtle directional breakup.
- Shoulder mantle: matte blue-grey keratin with fine pale edge wear.
- Brow ridge and tail markings: restrained frosted-cyan emissive accents; no full-body neon glow.
- Eyes: pale ice-amber, readable but not oversized.
- Author separate high-quality albedo/base-color, tangent-space normal, metallic/smoothness, and ambient-occlusion maps. Fur shading must avoid plastic or wet appearance.
- Use physically based materials compatible with the project's URP pipeline; document texture dimensions, compression, color space, and mobile variants.

## 3. Modeling, rig, and mobile LOD

- Sculpt a clean production mesh with believable shoulder, ribcage, pelvis, paws, jaw, and ear-fin forms.
- Build a quadruped skeleton with root, pelvis, spine chain, neck, head, jaw, four limb chains, tail chain, and independently deforming shoulder fins.
- Skin-test shoulders, elbows, wrists, hips, knees, ankles, jaw, and tail through the full animation range.
- Supply UVs, consistent normals, sensible bounds, and non-overlapping material assignments.
- Provide at least three tested LOD levels, simplified collision, and a mobile-safe renderer/material setup. Do not use a primitive placeholder as final art.

## 4. Required animation clips

Use these exact clip names, with clean loops and no root-motion assumptions unless the gameplay controller explicitly supports them:

1. `MW_Idle`
2. `MW_Walk`
3. `MW_Run`
4. `MW_LowStalk`
5. `MW_Leap`
6. `MW_Swipe`
7. `MW_HitReact`
8. `MW_Retreat`
9. `MW_Turn_L`
10. `MW_Turn_R`

The leap and swipe should communicate readable fantasy combat without graphic impact. Hit reaction and retreat must remain non-graphic. Avoid repeated identical foot-cycle poses and visible foot sliding.

## 5. Unity encounter integration

- Exact profile ID: `mistfang-wolf`.
- Follow the shared Level 1 creature integration contract and reuse the existing AI/combatant/attack-contact architecture; do not invent a second health or victory authority.
- AI controller, combatant, NavMeshAgent, and attack-contact component must be placed and wired consistently with the existing audited creature pattern.
- Animator parameters expected by the shared AI contract: `IsMoving` (bool), `Speed` (float), and `Attack` (trigger).
- Assign the Avatar target at runtime; configure attack contact only during the authored swipe window.
- Confirm victory advances Level 1 progression exactly once, and that the matching creature ID is used throughout profile, prefab, and combatant.
- Use static terrain and scenery anchors. Only Avatar, creatures, and water may move; do not animate foliage, clouds, rocks, props, or background scenery.

## 6. VFX direction

Create restrained, original frost-mist effects for the creature's breath cue, leap trail, accepted hit response, and victory retreat. Use short-lived low-overdraw particles, soft translucent mist cards, and limited cyan emission. Effects must not obscure the Avatar, imply real-world toxic substances, or include gore. Keep scenery and props static.

## 7. Validation evidence required

Before marking Step 8 asset-verified, provide:
- Imported source model and Unity prefab at the agreed creature asset path.
- Screenshots or audit output for mesh, UV, normals, skin weights, root bone, rig, Animator, clip names, LODGroup, colliders, and materials.
- Verified AI profile and exact creature ID.
- Encounter integration audit evidence, Avatar target assignment, attack trigger wiring, and NavMesh validation.
- Play Mode evidence for locomotion, attack window, accepted hit, non-graphic retreat, and exactly-once victory progression.
- Mobile URP performance and Android device test evidence.

## 8. Global content restrictions

No temples, mosques, churches, shrines, worship buildings, religious symbols, or shapes resembling places of worship. No guns. No gore. Do not copy existing intellectual property, silhouettes, models, animation, VFX, or sounds. Background scenery remains static.

**Acceptance status:** Authored design brief only. Production art and Unity/device validation remain pending.

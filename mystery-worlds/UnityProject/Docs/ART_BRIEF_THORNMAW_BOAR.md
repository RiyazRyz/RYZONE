# MYSTERY WORLDS — Creature Art Brief: Thornmaw Boar

**Creature ID:** `thornmaw-boar`  
**Level:** 1, Step 1  
**Unity destination:** `Assets/MysteryWorlds/Art/Characters/ThornmawBoar/`  
**Status:** Design brief only — no model, texture, rig, prefab, or animation is claimed to exist.

## 1. Original visual identity

Create a large, powerful, original wild boar creature with a believable animal anatomy and a distinctive thorn-armour silhouette. It must read clearly as a boar at gameplay camera distance, not as a copied game creature or a generic spiky monster.

- Broad shoulder mass, low forward centre of gravity, strong four-legged stance, compact hindquarters, and a clearly readable head and snout.
- A naturally grown protective ridge of short, thick, backward-swept keratin plates along the upper neck and back. Keep the plates integrated with the anatomy; avoid a crown, religious icon, weapon, or man-made armour silhouette.
- Two asymmetrical but balanced tusks, expressive ears, visible nostrils, layered hide folds, and believable hoof structure.
- Natural forest-earth palette: dark umber and charcoal hide, muted moss/earth variation, and warm ivory tusks. Keep eye and power accents subtle and readable.
- Surface detail should communicate coarse hide, keratin, worn tusk, and damp soil contact without excessive noise or shiny plastic appearance.
- Defeat presentation is non-graphic: the creature retreats or enters a calm crystal-rest/dissolve state. No blood or injury detail.

## 2. Model and material delivery

Deliver original editable source plus Unity-importable files. Do not submit a greybox, primitive stand-in, screenshot-only asset, or unlicensed downloaded model.

Required:
- Clean deformation-ready topology, named meshes, documented real-world scale and forward/up axes.
- UV0 without unintended overlaps; UV seams placed away from prominent camera views.
- PBR maps: Base Color, Normal, Metallic, Smoothness/Roughness workflow documented, and Ambient Occlusion where useful.
- Separate material assignments for hide, keratin plates, tusks, eyes, and hooves where appropriate.
- LOD0, LOD1, and LOD2 with controlled silhouette preservation; a separate simplified collision mesh.
- Mobile texture variants and documented texture import/compression settings.
- No unnecessary transparent materials or expensive shader dependencies.

## 3. Rig and animation package

Rig the creature for four-legged locomotion with stable foot placement and deformation around shoulders, spine, neck, jaw, ears, and tail. Include a root bone and validated skin weights.

Minimum distinct clips:
1. Idle — subtle breathing and natural head/ear motion.
2. Walk — measured quadruped gait.
3. Run/charge — readable acceleration and forward movement.
4. Attack — non-weaponized body/tusk-driven fantasy encounter motion, with a clear anticipation and recovery.
5. Hit reaction — brief readable stagger without graphic injury.
6. Victory/defeat resolution — calm retreat or crystal-rest/dissolve presentation.

Clips must be authored and imported, not just Animator parameter names. Document loop settings, root-motion choice, clip lengths, and transitions. Ensure the creature can return cleanly to locomotion after attack or hit reaction.

## 4. Unity prefab and gameplay hooks

The final prefab must include:
- Render hierarchy, SkinnedMeshRenderer, Animator, assigned runtime Animator Controller, and all required materials.
- Root bone and complete bone array; no missing mesh, material, or controller references.
- LODGroup with all required levels.
- Appropriately sized colliders for body and encounter contact; avoid oversized invisible hit areas.
- Creature combatant and AI components wired to the existing Level 1 systems.
- Explicit attack/contact anchor(s) and VFX anchors, named consistently.
- No movement on scenery or props; only this creature and authored VFX may move.

Do not invent or rename existing gameplay APIs. Integrate with the current controller/combatant interfaces after inspecting their exact source and serialized requirements.

## 5. VFX identity

Author separate URP-compatible, pooled, bounded effects:
- Charge: restrained earth/dust and subtle thorn-ridge energy cue.
- Attack: localized forward motion cue, with no firearm-like flash.
- Impact: readable contact feedback that does not obscure the creature or player.
- Victory: non-graphic retreat/rest resolution cue.

VFX must never own damage, lives, unlocks, or reward logic. Gameplay code remains authoritative. Avoid full-screen flashes, rapid strobing, or camera-obscuring effects.

## 6. Validation evidence required

Attach or record:
- Source asset provenance and licence/ownership confirmation.
- Close-up and gameplay-distance screenshots from Unity.
- Model scale, triangle counts per LOD, texture dimensions, material map list.
- Rig hierarchy, root bone, skin-weight validation, and animation clip list.
- Prefab component/reference audit output.
- Collider and LOD review.
- Unity import and compile result; Play Mode encounter test result.
- Android High/Balanced/Performance profiling evidence when available.

Only mark Thornmaw Boar verified after the real imported assets and all relevant tests have been inspected. File presence alone is not approval.

## 7. Global restrictions

No worship buildings, religious symbols, or structures/shapes resembling places of worship anywhere in the game. No guns, gore, copied proprietary characters, copied silhouettes, or placeholder art as final content. Keep background scenery static; only Avatar, creatures, water, and authored VFX may move.

## 8. Existing Unity integration contract (inspected source)

The following interfaces already exist in the feature branch and must be used rather than replaced with guessed APIs:

- `MysteryWorldsCreatureAiProfile`: set `creatureId` exactly to `thornmaw-boar`; validate movement, detection, attack, cooldown, and return values with `IsValidFor("thornmaw-boar")`.
- `MysteryWorldsCreatureAiController`: assign the matching AI profile, Avatar target, Animator, and dedicated attack-contact trigger. The controller expects a `NavMeshAgent`, exposes `SetAvatarTarget(Transform)`, and can use the Animator parameters `IsMoving` (bool), `Speed` (float), and `Attack` (trigger). Its victory stop is connected only when its colocated combatant ID matches.
- `MysteryWorldsCreatureCombatant`: set exact `creatureId = "thornmaw-boar"`; this is the health/victory authority and exposes `ApplyPowerHit(float)`. It raises `VictoryAccepted` once at accepted zero health.
- `MysteryWorldsCreatureAttackContact`: place on a dedicated trigger collider; it calls the player's existing life system on valid contact and has a per-player cooldown. The AI must open/close this trigger only during the authored attack window.
- The creature AI controller, combatant, and attack-contact component must be on the same root object unless their exact current source is intentionally revised and re-audited.

### Exact clip-name compatibility

The current `ThornmawBoarPrefabValidationAudit` expects these exact imported clip names:

`TB_Idle`, `TB_Walk`, `TB_Run`, `TB_Charge`, `TB_Attack`, `TB_Hit`, `TB_Retreat`, `TB_Turn_L`, `TB_Turn_R`, `TB_Stagger`.

The import audit also searches for the semantic evidence terms idle, walk, run, charge, attack, hit, and retreat. Use the exact TB-prefixed names above so the strict prefab audit can find all ten clips. The earlier six-clip list is a minimum concept brief, not the complete current validator contract.

### Existing builder limitations — do not treat as finished integration

The current `ThornmawBoarPrefabBuilder` creates a prefab only from exactly one imported FBX or GLB model, refuses to overwrite an existing prefab, and may add an Animator without a controller. It does not complete creature AI, combatant, NavMeshAgent, attack trigger, LOD, animation controller, or scene target wiring. After import, those references still require explicit setup and the dedicated audits. Do not run a builder against missing assets or report its source presence as a built prefab.

The material setup expects artist-authored maps named `TB_Albedo`, `TB_Normal`, `TB_MetallicSmoothness`, and `TB_AO`; it does not generate those maps. The texture audit checks their import settings and still requires manual channel-content review.


### Encounter integration audit

After the real prefab, profile, Animator Controller, and trigger wiring are imported and assigned, run the read-only Editor menu:

`MYSTERY WORLDS → Creatures → Run Thornmaw Boar Encounter Integration Audit`

The audit checks the exact creature ID, one AI controller/combatant/NavMeshAgent/contact component, matching root placement, valid matching AI profile, assigned Animator and its three expected parameters, all ten clip names, and attack-trigger references. It does not assign scene Avatar targets, bake a NavMesh, validate attack timing, or replace Play Mode/device testing. A missing prefab is reported as not available; no placeholder is created.


## Non-destructive GLB studio review renders

After an artist supplies an actual Thornmaw GLB, create three neutral studio review views without modifying the source file:

- From the UnityProject folder, run: `blender --background --python Tools/Blender/ThornmawBoar_StudioReview_Render.py -- path/to/Thornmaw.glb path/to/review-output`
- The tool imports the GLB into a fresh Blender scene and writes front, side, and front three-quarter PNG renders.
- It prints approximate imported bounds and explicitly labels the output as review-only.
- It does not create a rig, improve topology, bake maps, author animation, or certify the model. A character artist must still inspect silhouette, anatomy, surface quality, and deformation in the appropriate tools.

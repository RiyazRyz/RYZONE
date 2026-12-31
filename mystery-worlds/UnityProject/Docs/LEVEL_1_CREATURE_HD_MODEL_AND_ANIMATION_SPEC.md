# MYSTERY WORLDS — Level 1 Creature HD Model & Animation Specification

## Status and purpose

This is a production brief for original Level 1 creature art. It is not a set of completed models, rigs, animations, or Unity prefabs. Every creature must be designed from scratch or commissioned under a licence that permits the intended commercial game use. Do not trace, extract, or imitate identifiable creatures, skins, silhouettes, animation sequences, sounds, or signature effects from PUBG, Free Fire, or other games.

The visual target is realistic, high-detail mobile 3D: believable anatomy, natural surface response, clean deformation, grounded movement, readable silhouettes, and consistent cinematic lighting. The final result must be assessed in the actual Unity URP scene on the target Android device; a render or store-page screenshot is not proof of in-game quality.

## Shared art direction

- World: lush, believable adventure environment; grounded natural history with restrained fantasy accents.
- Materials: physically based base colour, normal, and roughness/smoothness response. Use metallic maps only where the material genuinely needs them. Avoid plastic-looking skin, fur, scales, bark, and stone.
- Detail: primary silhouette must read at gameplay distance; secondary detail should survive the selected mobile LOD. Avoid tiny noisy surface details that disappear on a phone.
- Colour: natural earth, forest, stone, and water palettes. Give each creature one controlled identifying accent; do not make every creature neon.
- Anatomy: original proportions and believable weight distribution. Fantasy exaggeration is allowed only when the silhouette remains coherent.
- Rigging: clean deformation at shoulders/hips/joints; suitable root orientation; stable foot placement; consistent scale and pivot.
- Gameplay readability: telegraph animations and warning effects must be visible without relying on colour alone. Give the player a fair reaction window.
- Presentation: no gore, graphic injury, or disturbing anatomical detail. Defeat can use a retreat, dissolve, crystal-rest, or non-graphic collapse.
- Background motion rule: scenery remains static. Only the player/creature actors and water are animated unless a future requirement is explicitly approved.

## Common deliverables for each creature

1. Approved front, side, rear, and three-quarter concept views plus a scale reference beside the player.
2. High-quality production mesh, clean UVs, material slots, and documented texture sources.
3. PBR texture set appropriate to the design: base colour, tangent-space normal, and roughness/smoothness; optional AO or metallic only where justified.
4. Rig with tested deformation and a clear root/pivot convention.
5. Animation clips listed below, with consistent naming and loop settings.
6. LOD0/LOD1/LOD2 (and optional distant billboard/impostor only if visually acceptable); test transitions in motion.
7. Gameplay collider setup separate from the render mesh where practical.
8. Unity URP material setup, prefab, Animator Controller, and an in-scene review capture.
9. Licence/source record and asset-register entry.
10. Review evidence: close, medium, and gameplay-distance views; animation review; Android performance capture.

## Shared animation set

Every creature needs:
- Idle breathing / subtle weight shift (loop).
- Alert / notice player.
- Telegraph / attack warning (clear anticipation).
- Primary attack appropriate to its encounter.
- Recovery / cooldown (readable opening for player counterplay).
- Locomotion appropriate to its anatomy (walk, trot, stalk, slither, crawl, fly, or swim).
- Turn / direction change.
- Hit reaction that remains non-graphic.
- Defeated / retreat animation.
- Optional short victory/territory gesture, only if it does not delay gameplay.

Animation must not slide the feet or body across the ground. Root motion versus in-place movement must be chosen consistently per prefab and tested with the current AI movement code. The current generic creature brain does not yet drive a full Animator state machine; integration is a later Unity task.

## Creature-by-creature original art and animation briefs

| Step | Creature | Visual identity and anatomy | Required signature animation / readable counterplay |
|---|---|---|---|
| 01 | Thornmaw Boar | Heavy forest boar, layered coarse bristles, broad shoulder mass, distinctive naturally grown thorn-like keratin ridge; no copied fantasy armour. | Snort and lower-head telegraph, grounded charge, skid/turn recovery. Player reads the warning and uses sturdy cover. |
| 02 | Mirefang Crocodile | Marsh-adapted crocodilian with wet, muted scales, broad tail, low body, subtle reed/mud staining. | Mostly still waterline idle, ripple/eye warning, short lunge, tail recovery. Player reads ripples and uses safe stepping route. |
| 03 | Canopy Prowler | Original arboreal feline with long balancing tail, compact shoulders, mottled leaf-shadow coat and distinctive ear silhouette. | Branch/perch crouch, visible shoulder coil, controlled pounce, landing recovery. Player follows light/sound clues and avoids marked landing zone. |
| 04 | Venomcrest Serpent | Original forest snake with raised crest scales, clear banding, believable flexible body and restrained warning markings. | Coil-and-raise warning, quick forward strike, recoil and recovery. Player avoids marked zones and solves the arena pattern. |
| 05 | Stonehide Bear | Large bear-like guardian with natural stone-textured patches integrated into fur, heavy forelimbs and believable gait. | Weight shift, ground-braced warning, forceful swipe/charge, brief shielded recovery. Player redirects attention with arena switches. |
| 06 | Webveil Spider | Large but biologically coherent spider with distinctive veil-like dorsal pattern, varied leg joints and readable eye cluster. | Leg spread warning, controlled forward movement, web gesture represented by non-graphic VFX, recovery. Player activates crystal nodes to clear routes. |
| 07 | Emberclaw Scorpion | Desert/volcanic scorpion with layered dark chitin, ember-coloured joints and articulated tail; no metal weapon styling. | Tail rise warning, sweeping attack arc, grounded recoil and recovery. Player times movement around the visible ground warning. |
| 08 | Mistfang Wolf | Original mountain wolf with dense weathered coat, pale mist-catching markings and lean, believable quadruped anatomy. | Ear/shoulder alert, low stalking approach, pounce, landing recovery. Player reads tracks and outmanoeuvres its route. |
| 09 | Cliffstorm Eagle | Large original eagle with broad flight surfaces, wind-worn feather layering and distinctive head profile. | Perch scan, wing-spread warning, dive/landing attack, take-off recovery. Player uses cover and timed switches. |
| 10 | Rootbreaker Ram | Mountain ram with curled asymmetrical horn silhouette, thick neck, rough coat and strong hoof stance. | Hoof scrape and head dip, committed charge, barrier impact reaction, recovery. Player redirects the charge toward arena barriers. |
| 11 | Deepwater Guardian | Original large river predator with smooth aquatic skin, fin-like ridges and subtle bioluminescent markings; no direct mythological character copy. | Surface/submerged idle, ripple warning, water surge, settle/recovery. Player reads current cues and activates river gates. |
| 12 | Nightglass Panther | Sleek original panther with dark coat, subtle glass-like natural markings and reflective eyes that remain readable without glowing excessively. | Low stalk, silhouette reveal cue, pounce, silent landing and recovery. Player uses reflected light clues. |
| 13 | Ironback Monitor | Giant monitor-lizard concept with rugged overlapping scales, strong tail, low centre of gravity and original dorsal pattern. | Head turn, tail-load warning, lateral sweep, recovery. Player solves terrain switches while avoiding its patrol zone. |
| 14 | Rock Titan | Original towering rocky guardian with layered geological plates, green crystal seams, heavy readable joints and a unique asymmetrical silhouette. | Slow weight shift, crystal pulse warning, heavy arm/ground attack, visible stagger/recovery. Player uses arena power nodes; final encounter must remain fair and readable. |

## Step 15 — Golden Egg

The Golden Egg is a separate reward prop, not a creature. It must have a unique authored mesh, believable gold material, controlled reflections, a clear interaction highlight, and a short discovery/collection animation or effect. It must remain locked until all 14 creature encounters have been accepted in order. Do not place a collectible egg in earlier steps.

## Starter technical budgets (must be profiled, not treated as guarantees)

These are initial planning ranges for a mobile project, not mandatory universal limits:
- Hero creature LOD0: roughly 25k–60k triangles for large/close encounters; smaller creatures may need less.
- LOD1: roughly 40–60% of LOD0 triangle count; LOD2: roughly 15–30% of LOD0.
- Keep material slots and draw calls lean; combine texture sets where visual quality allows.
- Start with 2K textures for the largest hero creature only when justified; use 1K or lower for many secondary assets and distant LODs after visual review.
- Use compressed Android texture formats selected for the actual device GPU; verify normal-map quality and alpha handling.
- Limit simultaneous high-cost transparent effects, real-time shadows, and skinned mesh renderers in view.
- Do not lower texture quality or triangle counts blindly. Measure GPU time, CPU time, memory, thermals, and visual readability on the target phone.

## Unity integration acceptance gate

A creature is not production-ready until all checks pass:
- Model imports without errors in the project's declared Unity 6 / URP setup.
- Rig type, Avatar (where applicable), root orientation, scale, and colliders are correct.
- All required clips play with no visible mesh tearing, foot sliding, or unexpected root drift.
- Animator transitions match the encounter warning/attack/recovery sequence.
- AI movement and animation do not fight each other.
- Signature attack has clear telegraph, valid range, fair cooldown, and correct player/ally targeting.
- Encounter bridge reports victory only after actual gameplay success; duplicate/out-of-order step events are rejected.
- LOD transitions, materials, shadows, and effects are reviewed in the actual level scene.
- Android profiling records device, OS, GPU string, graphics API, frame-time metrics, memory, loading, and sustained thermal behaviour.
- Source and commercial-use licence evidence are recorded before production approval.

## Current implementation boundary

The repository currently has a proposed creature roster, generic AI/combat foundations, signature-ability profiles, encounter progression logic, and technical asset-intake documentation. These are not finished creature art. There are no approved creature meshes, rigs, animation clips, finished Level 1 scene, Unity compilation results, or playable Android build yet. Do not mark any creature complete until its art, rig, animation, scene integration, and device checks are evidenced.

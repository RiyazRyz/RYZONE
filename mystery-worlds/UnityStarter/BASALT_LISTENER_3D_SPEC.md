# MYSTERY WORLDS — Basalt Listener 3D Production Specification

Status: original creature concept specification. This document is not a finished model, rig, animation, or Unity implementation.

## 1. Creative target
Create a completely original, realistic, non-cartoon creature for a Mars-inspired mystery level. It must feel like a plausible unfamiliar lifeform shaped by a harsh rocky environment. Do not copy or closely imitate any creature from an existing game, film, book, comic, or franchise.

## 2. Identity
- Working name: Basalt Listener
- Narrative role: cautious environmental lifeform and keeper of a hidden route
- Temperament: curious, alert, defensive only when crowded; not a default enemy
- Player fantasy: understand and safely observe an unfamiliar creature rather than defeat it

## 3. Original anatomy
- Six weight-bearing limbs arranged around a low, asymmetrical central body. Avoid a familiar spider silhouette: limb lengths, joints, and resting angles must be deliberately uneven and species-specific.
- Broad, low central body with a raised rear mineral ridge and a flexible forward sensory mantle.
- No humanoid torso, hands, face, or familiar mammal head.
- Sensory system consists of several short vibration-sensitive ridges beneath the forward mantle. They flex and settle in response to ground vibration.
- Protective surface is a set of irregular, overlapping basalt-like plates with visible flexible tissue at joints. Plates are biological growth, not manufactured armour.
- Use muted mineral charcoal, oxidised rust, and dusty brown tones. Any warm internal glow should be subtle and limited to narrow seams; avoid bright neon eyes or generic glowing spikes.

## 4. Required model deliverables
1. High-detail sculpt with a clear, original silhouette.
2. Game-ready retopologised mesh with clean deformation loops around all six limb joints and the sensory mantle.
3. UV layout and physically based material maps: base colour, normal, roughness, and ambient-occlusion. Add displacement only where the target platform budget allows.
4. Separate material masks for mineral plates, flexible tissue, dust deposits, and subtle seam response.
5. Skeleton with six independently controlled limbs, central body controls, and sensory-ridge controls.
6. LOD0, LOD1, and LOD2 meshes, plus a mobile-friendly texture and shader budget.
7. Neutral turntable renders: front, rear, left, right, top, underside, and three-quarter views. Include a scale reference beside the player character.
8. A Unity prefab only after the model, rig, materials, and animation clips are reviewed and approved.

## 5. Animation set
- Idle: slow body settling, subtle sensory-ridge movement, occasional plate shift.
- Listen: lower the body, extend sensory ridges, pause to read ground vibration.
- Cautious approach: coordinated but uneven six-limb gait with believable weight transfer.
- Retreat: quick controlled repositioning, dust displacement, no cartoon hopping.
- Startled response: brief body compression and sensory-ridge retraction, then observe from a safer distance.
- Rest: limbs folded into a stable, asymmetrical posture.
- Turn: body rotates with sequential foot placement; no sliding.
- Every animation must preserve ground contact and body mass. No exaggerated squash-and-stretch.

## 6. Behaviour and puzzle interaction
The creature reacts to vibration patterns, not to a combat health bar.
- The player first observes from a safe distance.
- Environmental devices and loose stones produce different vibration rhythms.
- The player discovers the correct rhythm from environmental clues.
- Reproducing the rhythm causes the creature to settle and reveal a concealed passage or clue.
- Rushing toward it or making repeated loud disturbances causes it to retreat temporarily; the puzzle remains recoverable.
- The encounter must not require harming, trapping, or attacking the creature.

## 7. Audio direction
Create original low-frequency ground-contact sounds, dry mineral plate movement, and soft sensory clicks. Avoid recognisable sounds from existing creatures or franchises. Audio should communicate distance and direction without overwhelming mobile players.

## 8. Cinematic introduction
A short in-engine sequence:
1. Wide establishing shot of a wind-carved Martian-like canyon.
2. Dust shifts across the ground; faint vibrations ripple through loose stones.
3. The camera reveals the creature's silhouette partially obscured by rock.
4. Close detail on its sensory ridges responding to a distant vibration.
5. Return control to the player with the objective: observe and identify the vibration pattern.

Keep the sequence skippable and avoid long forced interruptions.

## 9. Performance and accessibility
- Target stable mobile performance with LODs, baked or budgeted lighting, limited transparent effects, and pooled dust particles.
- Provide reduced camera shake and subtitle/caption support for audio clues.
- Ensure the puzzle can be solved visually as well as by sound.
- Do not rely on colour alone to communicate clue states.

## 10. Approval gate
Do not call this creature finished until the original concept sheet, silhouette, topology, materials, rig, animation, audio, and mobile performance have been reviewed. Do not substitute primitive Unity shapes and label them as the final creature.

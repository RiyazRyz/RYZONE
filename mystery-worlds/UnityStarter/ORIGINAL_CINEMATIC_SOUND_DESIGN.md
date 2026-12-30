# MYSTERY WORLDS — Original Cinematic Sound Design Bible

Status: audio direction and implementation specification. This is not a recorded sound library, finished soundtrack, or integrated Unity audio system.

## Creative target
Sound must make each place feel alive, large, believable and emotionally memorable. Aim for premium cinematic game audio with clear spatial depth: close details, mid-distance activity, and distant environmental scale. Avoid constant loud music or repetitive sound loops.

## Originality and rights
- All music, creature calls, ambience, UI sounds and effects must be original recordings or newly created synthesis.
- Do not copy, sample, imitate, remix or closely reproduce recognisable music, sound effects, creature calls, themes or audio signatures from any existing game, film, series or artist.
- Keep source files, creator notes and licence/ownership records for every external recording or sound library item. Prefer original recordings and commissioned assets.
- Sound design must be distinctive to MYSTERY WORLDS, not a recognisable franchise imitation.

## Dynamic world ambience
Every level uses the shared natural world-time clock. Sound changes gradually with the environment:
- **Morning:** soft distant air movement, sparse original wildlife calls, subtle settling textures and a slowly opening soundscape.
- **Day:** clearer wind, terrain-specific environmental activity, distant movement and occasional local details.
- **Afternoon:** warmer, slightly denser ambience; wind and local life shift naturally.
- **Sunset:** ambience thins and changes gradually; distant calls become less frequent; wind gains presence.
- **Night:** quieter low-level atmosphere, sparse original nocturnal life, distant wind and carefully placed environmental details. Avoid generic horror drones.
- **Pre-dawn:** subtle tonal and wildlife changes build gradually toward morning.

Do not switch ambience abruptly at phase boundaries. Crossfade layers using the same world-time value as lighting. The scene must remain quiet enough for important clues and dialogue.

## Spatial and material sound
- Use 3D positional audio with believable distance attenuation, occlusion and indoor/outdoor reverb.
- Give each biome its own acoustic identity: open plains, narrow canyon, cave, forest, abandoned shelter, water edge and ancient structure.
- Wind should react to terrain openings and shelter. Canyon gusts can move across the stereo field, but must not become constant noise.
- Footsteps and contact sounds respond to material: dust, rock, metal, wet ground, foliage and interior floors.
- Distant waterfalls, machinery, beacons and creatures should have layered near/far versions rather than simply becoming quieter.
- Avoid excessive bass, sharp high-frequency spikes and ear-fatiguing repetition.

## Veyrwing signature audio
Create an entirely original sound identity. Do not use dragon roars, familiar bird cries or copied fantasy creature calls.
- Resting: quiet breathing and subtle membrane movement.
- Alert: short, soft sensory clicks or air-pressure tones.
- Communication: a small family of original breathy resonant calls with varied pitch and rhythm.
- Membrane movement: fine tension creaks, soft flutter and airflow shaped by speed.
- Takeoff: grounded limb contact, membrane unfurl, a brief pressure change and a strong but natural launch rush.
- Glide: low wind wash that changes with speed, banking and local gusts.
- Updraft: a rising air tone with a gentle increase in membrane tension.
- Landing: air braking, membrane fold, foot contact and settling body weight.
- Bonding: calm close-range breathing and a distinct, gentle acknowledgement call.
Creature sounds must vary naturally and must not repeat on a rigid timer.

## Player and gameplay feedback
- Use short, original, non-intrusive sounds for scanning, puzzle discovery, successful alignment, safe interaction, mission updates and portal activation.
- Wrong puzzle input should give informative but calm feedback, never a harsh alarm.
- Important clues need visual captions or indicators too; no puzzle may depend only on hearing.
- Mobile UI sounds must be brief, quiet and distinguishable. Provide independent volume controls.

## Music direction
- Compose an original adaptive score with a small set of evolving themes, not a continuous wall of music.
- Exploration: spacious, restrained textures that leave room for the environment.
- Discovery: a clear musical lift using original motifs, not a copied heroic fanfare.
- Mystery: subtle tension through rhythm, harmony and silence; avoid constant horror sounds.
- Flight: broad, uplifting orchestration that grows with altitude and speed while keeping creature and wind sounds audible.
- Rest and safe areas: calm, warm, sparse musical material.
- Boss or major reveal scenes may use stronger dynamics, but must preserve headroom and avoid sudden excessive loudness.
- Music should adapt to gameplay state and crossfade smoothly. Do not restart the same cue on every small trigger.

## Mixing and accessibility
- Provide separate sliders for master, music, ambience, creatures, effects and UI.
- Include subtitles/captions for important non-verbal information, visual wind indicators and optional mono audio.
- Support headphones and phone speakers; test on low-cost Android devices.
- Use loudness consistency, gentle peak limiting and no sudden extreme volume changes.
- Respect player settings in cutscenes and gameplay. Do not force loud audio.
- Offer reduced-intensity audio mode for players sensitive to dense soundscapes.

## Production pipeline
1. Record or synthesise original source sounds.
2. Edit and layer them into clean, named assets.
3. Create variations and randomised pitch/timing ranges to reduce repetition without distorting identity.
4. Configure Unity AudioMixer groups and snapshots for world-time, interiors, flight and cinematic states.
5. Add spatial emitters, occlusion, reverb zones and distance layers.
6. Profile memory, CPU and voice count on representative Android devices.
7. Review originality and rights before inclusion in a release.

## Acceptance checklist
- [ ] Every biome has a recognisable original ambience.
- [ ] Morning, day, sunset, night and pre-dawn audio transitions are gradual.
- [ ] Veyrwing has a distinct original sound identity.
- [ ] Footsteps and interactions match their materials.
- [ ] Spatial positioning, distance, occlusion and reverb feel natural.
- [ ] Puzzle feedback is clear without being harsh.
- [ ] Music leaves room for ambience and gameplay cues.
- [ ] Volume controls, captions and accessibility options work.
- [ ] No copied or unlicensed recognisable audio is included.
- [ ] Tested on Android phone speakers and headphones.

## Current implementation status
This document defines the audio direction only. No final sound effects, music, recordings, Unity AudioMixer, spatial audio setup or device-tested audio implementation has been created yet.

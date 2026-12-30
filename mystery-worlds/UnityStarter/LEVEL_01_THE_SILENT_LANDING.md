# MYSTERY WORLDS — Level 1: The Silent Landing
Status: original environment and mission design specification. This is not a finished cinematic, 3D environment, Unity scene, or playable level.

## Creative target
Level 1 must feel like a grounded expedition on a hostile, unfamiliar Mars-like planet. The visual language is photorealistic science-fiction realism: physically believable terrain, atmospheric dust, large-scale geology, restrained technology, and natural camera movement. No cartoon, anime, toy-like, low-poly fantasy, or copied franchise design.

## Originality
All locations, architecture, props, symbols, mission events, audio, and creatures must be designed specifically for MYSTERY WORLDS. Do not recreate a recognisable movie/game landing scene, vehicle, space suit, base, creature, or logo. Use Mars as a broad scientific and environmental reference, not as a template for copying another work.

## Environment and visual direction
- Vast red-brown basalt plain, eroded ridges, distant escarpments, scattered stones, fine windblown dust, and a muted salmon sky.
- Geological variation must feel natural: fractured rock shelves, shallow impact depressions, wind-carved channels, and a narrow canyon visible from the landing site.
- Use physically based rock and soil materials with varied roughness, fine grain, believable scale, and restrained colour variation.
- Lighting: low-angle sun, long shadows, realistic atmospheric haze, and dust that responds to wind. Avoid neon lighting and oversaturated colours.
- Human technology is sparse and functional: a compact landing craft, a damaged field beacon, a portable scanner, and a distant abandoned research shelter. All designs must be original.
- Keep the horizon and landmarks readable on mobile screens; use LODs, baked lighting where suitable, and controlled particle counts.

## Opening cinematic (skippable)
1. Begin above a quiet, immense red landscape; reveal the landing craft as a small object against the terrain.
2. Descend toward the landing area with physically plausible camera acceleration and dust movement.
3. Show the craft settling and the dust cloud gradually clearing; no explosions or action spectacle.
4. Cut to a close view of the player's boot meeting the rocky ground, then a wide view that establishes the canyon and distant shelter.
5. Let the player regain control. Display the mission title: **THE SILENT LANDING** and objective: **Restore the field beacon and investigate the signal.**

The cinematic should be short, skippable, and transition smoothly into gameplay. It must not lock the player out of control for a long period.

## Mission flow and interesting tasks
### Task 1 — First Survey
- Scan three distinct geological markers from a safe exploration area.
- Compare the scanner readings with visible rock layers to identify a route toward the canyon.
- Reward: a map clue, not a random loot drop.

### Task 2 — The Broken Beacon
- Locate the damaged field beacon using intermittent signal direction and environmental landmarks.
- Find three replaceable components in separate nearby micro-locations. Each is found through observation, not hidden behind arbitrary pixel hunting.
- Reassemble the beacon using a clear, tactile interaction sequence.

### Task 3 — Signal Geometry
- The restored beacon receives a repeating signal with three intervals.
- Read the interval pattern from environmental indicators and align three reflector panels to direct the signal toward the distant shelter.
- The puzzle must be solvable through visual clues as well as audio; captions and a low-sound accessibility mode are required.

### Task 4 — The Shelter
- Follow the redirected signal to the abandoned research shelter.
- Reconstruct a short event timeline from a damaged log, a physical clue, and a power-system readout.
- The evidence should raise a new mystery rather than explain everything.

### Level exit
- The shelter reveals a sealed route marker pointing beyond the canyon.
- A final wide cinematic shot reveals a much larger structure partially buried in the distance.
- Unlock Level 2 only after the player completes the required clues. Do not use a surprise combat encounter as the level-ending shortcut.

## Cinematic moments during play
- Short, player-triggered close-ups when a major clue is discovered.
- Environmental reveals when a signal is restored or a route becomes visible.
- Optional inspect views for key objects; player can exit immediately.
- Keep all story moments skippable or interruptible where practical.

## Sound
Create original wind, suit movement, radio interference, scanner feedback, rock contact, and beacon tones. Avoid copied sound effects or recognisable franchise motifs. Important audio clues must also have visual equivalents and captions.

## Creature policy
Do not force a monster into the opening level just to create danger. If a lifeform is introduced later, it must be an original species with habitat-appropriate anatomy and behaviour, not a copied creature. The Basalt Listener is a separate concept and must not be inserted into this level unless the story is deliberately revised.

## Mobile and comfort requirements
- Design for touch-first play, readable objectives, large interaction targets, and adjustable subtitle size.
- Avoid rapid forced camera spins, excessive shake, flashing effects, and tiny text.
- Use scalable geometry, LODs, texture budgets, and pooled particles.
- Include a low-effects mode for weaker phones.

## Acceptance checklist
- [ ] Original concept art approved for landing craft, suit, beacon, shelter, terrain landmarks, and props.
- [ ] Environment blockout reviewed for scale and navigation.
- [ ] PBR materials and lighting pass reviewed for photorealistic direction.
- [ ] Cinematic storyboard and camera timing approved.
- [ ] All four mission tasks are playable, recoverable, and understandable without audio.
- [ ] Mobile performance tested on target Android devices.
- [ ] No copied silhouettes, props, scenes, audio, or signature visual elements.
- [ ] Unity scene, models, animations, and cinematics actually imported and tested before marking the level complete.


## Campaign purpose — the journey to protect Earth
Level 1 must give the player a clear reason to continue beyond collecting ordinary rewards. The long-term campaign objective is to discover why a spreading cosmic disturbance is threatening Earth's protective systems, then find the knowledge and means to stop it.

- The player is part of an expedition sent to investigate an unexplained signal from this Mars-like world.
- The signal contains a fragmented warning: a disturbance is moving across connected galaxies and Earth is on its path. The warning is incomplete; Level 1 must not reveal the full cause or solution.
- The abandoned shelter contains the first verifiable evidence that the signal is linked to an ancient intergalactic network.
- The player discovers an original, incomplete **Golden Egg mark** etched into a sealed alien marker. This is a clue and symbol only; the actual Golden Egg is not found in Level 1.
- The mark's activation reveals a route coordinate and a short encrypted fragment. It establishes that a Golden Egg at the end of the current galaxy journey is the key to opening the passage to the next galaxy.
- Each later galaxy will reveal another part of the larger mystery. Its final challenge contains that galaxy's Golden Egg; completing it opens the next galaxy. The final campaign goal is to use the knowledge gathered across the galaxies to protect Earth.
- Do not imply that collecting an Egg alone automatically saves Earth. The Eggs are galaxy-gate keys and pieces of the larger solution; the final Earth-protection mission happens after the required journey.

## Level 1 ending — first promise
After the player completes the beacon, signal, and shelter tasks:
1. The shelter projector briefly displays an image of Earth with an unfamiliar warning pattern approaching it.
2. The image breaks into fragments, so the source and exact meaning remain unknown.
3. A nearby sealed marker illuminates the first Golden Egg symbol and reveals the next route coordinate.
4. The player receives the mission update: **“The warning reaches Earth. Find the Golden Eggs. Follow the signal beyond this world.”**
5. Level 2 becomes available. The player leaves Level 1 knowing the purpose of the journey, while the first galaxy's actual Golden Egg remains reserved for that galaxy's final level.

The warning is fictional story content. Keep the presentation mysterious and cinematic rather than frightening or graphic.

## Current implementation status
This file records the design only. No Mars environment, cinematic video, original final assets, mission scripts, or playable Level 1 have been created by this document.

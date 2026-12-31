# MYSTERY WORLDS — Level 1 Creature Roster (Proposed)

## Design status
This is an original-content proposal for the 14 creature encounters in Level 1. It is not a claim that creature models, rigs, animations, AI, or encounter arenas have been built. Names and mechanics can be revised before production asset approval.

All encounters use non-graphic fantasy gameplay. Each creature has a distinct silhouette, readable warning cues, and a fair way to evade, outsmart, or overcome it. No creature design, model, animation, sound, or signature move may be copied from another game.

| Step | Original creature concept | Animal identity | Distinct encounter idea |
|---|---|---|---|
| 01 | Thornmaw Boar | Wild boar | Read its charge warning and use sturdy forest cover to make it stop safely. |
| 02 | Mirefang Crocodile | Crocodile | Cross a marsh by reading water ripples and activating safe stepping routes. |
| 03 | Canopy Prowler | Big cat | Track its movement through the canopy and use light/sound clues to reveal a safe route. |
| 04 | Venomcrest Serpent | Snake | Avoid marked danger zones and solve a pattern puzzle to open the path. |
| 05 | Stonehide Bear | Bear | Use environmental switches to redirect its attention and reach the exit. |
| 06 | Webveil Spider | Spider | Navigate web-blocked passages by activating the correct crystal nodes. |
| 07 | Emberclaw Scorpion | Scorpion | Time movement around its ground-warning pattern and disable the arena hazards. |
| 08 | Mistfang Wolf | Wolf | Follow tracks, identify the safe route, and outmanoeuvre the encounter. |
| 09 | Cliffstorm Eagle | Eagle | Use cover and timed switches to cross an exposed cliff route safely. |
| 10 | Rootbreaker Ram | Mountain ram | Bait its charge toward breakable barriers to reveal the passage. |
| 11 | Deepwater Guardian | Large river predator | Read current and ripple cues, then activate the river gates to pass. |
| 12 | Nightglass Panther | Panther | Use reflected light clues to reveal its position and unlock the route. |
| 13 | Ironback Monitor | Giant monitor lizard | Solve a terrain-and-switch challenge while avoiding its patrol zone. |
| 14 | Rock Titan | Original rocky, green-glowing creature | Final creature encounter: learn its attack tells, use arena power nodes, and complete the challenge. |
| 15 | Golden Egg | Level reward/discovery | Unlock only after all 14 creature encounters; collect to complete Level 1. |

## Production requirements for every creature
- Unique approved concept sheet, silhouette, scale reference, colour/material guide, and animation list.
- Original or properly licensed production model; no placeholder primitive in the final scene.
- Rig/animation and collision tested in Unity.
- Distinct AI state flow: idle/patrol, warning, active challenge, recovery, and defeated/retreated state as appropriate.
- Fair counterplay, clear player feedback, and mobile-friendly effects.
- Encounter completion event calls the matching current step ID in MysteryWorldsLevel1Director.
- No graphic injury effects or gore.

## Level progression rule
Steps 1–14 each have exactly one distinct creature encounter. Step 15 is reserved for the Golden Egg. The egg cannot unlock early, and completing an encounter out of order must not advance the level.

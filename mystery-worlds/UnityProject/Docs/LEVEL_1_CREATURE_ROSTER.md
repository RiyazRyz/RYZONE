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


## AI encounter profile mapping (implementation plan)

The shared `MysteryWorldsCreatureBrain` component provides five configurable fantasy encounter patterns. Assign one profile per creature prefab and tune notice range, attack range, movement speed, warning duration, recovery, cooldown, and damage independently.

| Step | Creature | Suggested AI pattern | Encounter emphasis |
|---|---|---|---|
| 01 | Thornmaw Boar | Charge | Read the warning and move behind cover |
| 02 | Mirefang Crocodile | GroundPulse | Watch the marked water-side danger area |
| 03 | Canopy Prowler | Pounce | React to a short, clear leap warning |
| 04 | Venomcrest Serpent | GuardedRush | Wait for its guard opening |
| 05 | Stonehide Bear | Charge | Create distance during its slow wind-up |
| 06 | Webveil Spider | GroundPulse | Move out of the visible warning radius |
| 07 | Emberclaw Scorpion | GuardedRush | Wait for its recovery window |
| 08 | Mistfang Wolf | Pounce | Read the approach and evade its leap |
| 09 | Cliffstorm Eagle | LeapSlam | Leave the marked landing area |
| 10 | Rootbreaker Ram | Charge | Redirect its approach using arena cover |
| 11 | Deepwater Guardian | GroundPulse | Move clear of the marked pulse area |
| 12 | Nightglass Panther | Pounce | React to its distinct warning cue |
| 13 | Ironback Monitor | GuardedRush | Bait the rush and use the recovery window |
| 14 | Rock Titan | LeapSlam | Final encounter with longer warning and recovery windows |

These are proposed tuning assignments, not finished enemy behaviours or final animation directions. The generic brain currently implements simple direct approach movement and range-based damage checks; it does not yet provide navigation around obstacles, actual leap/charge displacement, animation state machines, hit reactions, or unique per-creature abilities. Each prefab still needs authored art, rig, colliders, warning visuals, tuned values, and Unity Play Mode validation.

## Signature ability component (runtime foundation)

MysteryWorldsCreatureSignatureAbility now provides a distinct configurable attack profile for each of the 14 creatures and is called by MysteryWorldsCreatureBrain when its telegraphed attack resolves.

| Step | Creature | Signature profile | Gameplay read |
|---|---|---|---|
| 01 | Thornmaw Boar | Bramble Charge | Longer, stronger single-target rush |
| 02 | Mirefang Crocodile | Marsh Ring | Wider low-strength area pulse |
| 03 | Canopy Prowler | Sky Pounce | Extended single-target reach |
| 04 | Venomcrest Serpent | Rune Burst | Small area burst |
| 05 | Stonehide Bear | Guard Break | Gains a small temporary shield while attacking |
| 06 | Webveil Spider | Crystal Snare | Wider low-strength area effect |
| 07 | Emberclaw Scorpion | Scorch Arc | Medium-radius area attack |
| 08 | Mistfang Wolf | Echo Pounce | Faster-reach pounce profile |
| 09 | Cliffstorm Eagle | Dive Mark | Longest single-target reach profile |
| 10 | Rootbreaker Ram | Barrier Rush | Stronger charge profile |
| 11 | Deepwater Guardian | Tide Surge | Broad area pulse |
| 12 | Nightglass Panther | Shadow Strike | Stronger close single-target hit |
| 13 | Ironback Monitor | Tail Sweep | Wide area sweep |
| 14 | Rock Titan | Crystal Quake | Largest area profile plus a temporary self-shield |

These profiles currently modify attack damage, reach, area radius, and (for two creatures) temporary shield points. They do not yet create status effects such as venom damage-over-time, snares, knockback, actual leaps, or destructible barriers. Those require separate movement/status/VFX systems and authored animation. Values are starter tuning and must be balanced in Unity Play Mode. Attach the signature component beside the creature brain and choose the matching profile in the Inspector.

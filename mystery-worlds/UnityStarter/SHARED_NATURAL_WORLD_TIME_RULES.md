# MYSTERY WORLDS — Shared Natural World-Time Rules

Status: production design requirement. This is a specification, not a completed Unity system.

## Applies to every level
Every level and outdoor scene must have a continuous, natural time-of-day cycle. Morning, daytime, afternoon, sunset, night, and pre-dawn are all part of the same living world. A level must not be permanently locked to one lighting preset unless a specific story scene explicitly requires it.

## Natural progression
- **Morning:** cool atmospheric light slowly warms as the sun rises; long soft shadows shorten naturally; distant terrain emerges from haze.
- **Day:** stable daylight with believable material colours, clear navigation and readable environmental clues.
- **Afternoon:** sunlight warms gradually and shadows lengthen.
- **Sunset:** the sun lowers behind the actual terrain; sky colour changes progressively rather than switching to a preset.
- **Night:** stars emerge gradually as the sky darkens; landscape remains subtly readable through realistic ambient fill and local practical lights.
- **Pre-dawn:** the horizon brightens slowly; stars fade as daylight returns.

## Continuity rules
- Use one shared world-time clock across the level. Sun direction, sky, ambient light, fog, exposure, shadows, stars and environment audio must derive from that clock.
- Blend continuously between phases. No sudden scene-wide colour changes, lighting pops, flicker, or hard cuts.
- Clouds, haze and dust must respond subtly and consistently; avoid random weather changes that obscure objectives without warning.
- Terrain, creature skin, water, structures and player materials retain physically plausible colours in every phase.
- The cycle continues while the player explores, solves puzzles, rides a creature, or visits a safe area. Do not reset time at every task or checkpoint.
- Indoor and sheltered areas respond naturally to the outside time, with believable window light and local lamps.
- Cutscenes should inherit current world time unless a clearly motivated story transition is shown.
- Avoid forced sleep, waiting, or time-gated progression. Every essential objective remains completable at any time.
- Audio ambience transitions gradually: morning activity, daytime wind, evening insects or world-specific life, night ambience and pre-dawn changes. All key information also needs visual support.

## Creature and vehicle integration
- Creature activity follows believable routines: resting, feeding, observing, travelling and seeking shelter.
- Flight creatures use visible and consistent wind/updraft conditions. Do not make them take off in unsafe severe-weather conditions.
- A creature's appearance must be lit by the environment, not by permanent artificial glow unless its biology specifically requires it.
- Mounting, dismounting, landing and navigation remain possible with clear prompts in all phases.

## Mobile performance and accessibility
- Provide scalable shadow distance, fog quality, star rendering and post-processing for Android devices.
- Keep important paths and interaction targets readable at night without making the whole world unnaturally bright.
- Include optional brightness support, captions, reduced camera motion and clear visual navigation cues.

## Acceptance checklist
- [ ] The full morning-to-night-to-morning cycle runs continuously in every outdoor level.
- [ ] Lighting and environmental effects interpolate without visible jumps.
- [ ] The cycle does not reset between missions or checkpoints.
- [ ] All puzzles and objectives remain solvable at every time.
- [ ] Creature routines and flight conditions respond consistently.
- [ ] Indoor scenes respond naturally to outdoor lighting.
- [ ] Tested on representative Android hardware before marking implemented.

## Implementation status
Design rules only. A reusable Unity time-of-day controller, level integration, visual effects, audio transitions and Android performance tests are still required.

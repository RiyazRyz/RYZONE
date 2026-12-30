# MYSTERY WORLDS — Level 1 Day/Night Cycle Specification

Status: design specification only. This is not an implemented Unity lighting system.

## Core requirement
Level 1 must continuously move through a believable day-to-night cycle. The world must never remain permanently in daylight or permanently in darkness. The cycle is part of the environment and exploration atmosphere, not a decorative filter.

## Cycle phases
1. **Early morning:** low warm sun, long shadows, cool dusty atmosphere, distant terrain gradually becoming visible.
2. **Day:** brighter neutral sunlight, clear terrain readability, crisp geological detail, softer short shadows.
3. **Late afternoon:** warmer light, long shadows stretching across the basalt plain, stronger cinematic silhouettes.
4. **Sunset:** sun falls behind the ridge, sky shifts gradually through muted orange, rose and deep rust tones.
5. **Night:** dark red-brown landscape under a realistic star field; distant terrain remains faintly readable. Use restrained starlight and physically motivated ambient fill rather than bright fantasy glow.
6. **Pre-dawn:** horizon slowly brightens and the cycle returns smoothly to morning.

## Technical and visual behaviour
- Drive the directional light, sky/atmosphere, ambient illumination, fog, exposure and shadow direction from one shared time-of-day value.
- Interpolate all lighting and sky changes smoothly; no sudden colour jumps or visible lighting pops.
- Keep materials physically plausible in every phase. Rock and dust must not become neon or overly saturated at night.
- Stars fade in gradually after sunset and fade out before sunrise. Avoid a fake oversized moon or fantasy sky elements.
- Add subtle environmental changes: wind-blown dust visibility, distant beacon visibility, and ambient sound layers may vary by phase.
- Keep key interaction objects readable. Optional player equipment light may assist navigation at night, but must not illuminate the entire map unrealistically.
- Preserve stable mobile performance: use a low-cost sky solution, controlled shadow distance, limited real-time lights, and quality settings for weaker Android devices.
- Do not use rapid day/night transitions. The passage of time should feel gradual and cinematic.

## Gameplay integration
- The player may begin the mission at early morning, but can continue exploring as the world progresses.
- Puzzles remain solvable at every time of day. Any clue that is harder to see at night must have a readable alternative such as scanner feedback, reflective markings, or captions.
- The field beacon and signal puzzle can become visually more dramatic at dusk, but must not require waiting for a specific time unless a clear optional hint explains it.
- Cinematic moments must respect the current world time or deliberately transition with a clear story reason.
- Do not force the player to stop playing or sleep to advance time.

## Acceptance checklist
- [ ] Full morning → day → afternoon → sunset → night → pre-dawn loop works continuously.
- [ ] Sun direction, sky, ambient light, fog and shadows blend smoothly.
- [ ] Night remains atmospheric but navigable and accessible.
- [ ] Stars appear and disappear gradually.
- [ ] All mission clues remain solvable in every phase.
- [ ] No flicker, sudden exposure changes, or large mobile performance drops.
- [ ] Tested in Unity on representative Android devices before marking complete.

## Current implementation status
This specification defines the intended cycle only. No Unity day/night controller, skybox, lighting animation, or device-tested cycle has been implemented yet.

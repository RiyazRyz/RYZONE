# MYSTERY WORLDS — First 10 Minutes: Player Onboarding & Return Value

Status: product/gameplay design specification. This is not a playable level, Unity scene, production art, or tested Android build.

## Product goal

The first ten minutes should make a new player understand the controls, feel capable, discover something surprising, and see a meaningful reason to continue. The goal is genuine enjoyment and clarity—not pressure, artificial timers, manipulative streaks, or forced ads.

The opening must work for a solo player. Friends are an optional enhancement, never a requirement to finish the opening.

## The first ten-minute experience

### 00:00–01:00 — A world worth exploring
- Start with a short cinematic view of the original red-brown landscape and landing craft.
- Provide a visible Skip button immediately; return control promptly.
- Show the mission title: THE SILENT LANDING.
- One clear objective: "Restore the field beacon and investigate the signal."
- Show a simple control hint for movement and looking. Do not display a wall of tutorial text.

### 01:00–02:30 — Learn by doing
- The player walks a short, safe route toward the first geological marker.
- Teach movement, camera look, and interact one at a time using contextual prompts.
- Let the player retry freely. Do not fail the mission for taking extra time.
- Use large touch targets and adjustable sensitivity.

### 02:30–04:00 — First discovery
- The scanner reveals a distinctive geological pattern and a new route clue.
- A short camera emphasis may highlight the discovery, but the player can dismiss it immediately.
- Give a clear visual confirmation and add the clue to a compact journal.
- Reward curiosity with information and a route reveal, not a random paid item.

### 04:00–06:30 — First meaningful mystery
- Introduce a small beacon-repair task with a nearby, readable clue.
- The player finds and fits the first component.
- Show progress in plain language (for example, "Beacon components: 1 of 3").
- If the player is stuck, offer an optional hint after a reasonable pause. Hints must not require payment.

### 06:30–08:30 — A visible payoff
- Completing the repair causes the beacon to emit an original signal and changes the distant environment in a noticeable way.
- Let the player inspect the signal pattern and discover the next direction.
- Use sound and visual indicators together; captions and mute-friendly alternatives are required.
- Make this a memorable reveal, not a long unskippable cutscene.

### 08:30–10:00 — A reason to continue
- Show the next destination and a short story question that creates curiosity without hiding the basic objective.
- Save the player's legitimate progress when the save system exists; show a clear save indicator.
- Offer a natural pause point and a clear "Continue mission" path.
- Optional friend invitation may appear only after the player understands the basic loop. It must not block solo play.
- Preview the next mission's new mechanic or location without pretending it is already playable.

## Core engagement principles

1. **Variety:** alternate exploration, observation, interaction, and story reveals. Avoid repeating the same scan task for every objective.
2. **Fair challenge:** every puzzle has discoverable clues, an optional hint, and a recoverable state.
3. **Agency:** players can explore at their own pace, skip cinematics, pause, and leave safely.
4. **Progress clarity:** show what changed, what is complete, and what comes next.
5. **Social choice:** co-op adds shared discovery but never blocks solo progress.
6. **Respectful return:** no punitive streak loss, forced notifications, energy gates, pay-to-win boosts, or artificial wait timers.
7. **Ads separation:** no ad during the opening ten minutes. Any later sponsor content must be clearly labelled and must not interrupt a puzzle or provide competitive advantage.
8. **Accessibility:** subtitles, visual equivalents for audio clues, readable UI, adjustable sensitivity, and reduced effects.
9. **Performance:** use a low-effects option, scalable resolution/LOD, conservative particles, and fast scene loading on supported Android devices.
10. **Originality:** all art, creatures, sounds, music, story beats, and interface assets must be original or properly licensed.

## Return reasons after the first session

- Each level introduces a genuinely different environment, mystery mechanic, and story reveal.
- Optional side discoveries provide lore, journal entries, or cosmetic recognition—not mandatory grinding.
- Friends can join an eligible open match through the approved invite flow, subject to server validation.
- A rotating selection of optional challenges may be offered, but missed days never remove earned progress.
- Rest & Play mini-games remain optional and separate from the main campaign.
- Give players a clear summary when they return: last objective, saved location, and one next action.

## Metrics to evaluate during a closed test

Measure with consent and privacy-conscious analytics:
- Tutorial completion rate and the step where players stop.
- Time to first successful interaction and first discovery.
- Percentage reaching the first beacon milestone.
- Crash-free sessions, loading time, frame rate, and device temperature on a representative Android range.
- Optional hint usage and puzzle abandonment.
- Voluntary return within 1 day and 7 days, interpreted alongside player feedback.
- Player reports of confusing controls, motion discomfort, or unfair difficulty.

Do not optimise only for session length. A short, satisfying session that players choose to return to is better than forcing them to stay.

## Play Store release readiness gates

Do not publish a production-ready claim until:
- The first ten minutes are implemented in a real Unity scene with final or clearly approved near-final assets.
- Save/resume works across app restarts and interrupted sessions.
- Touch controls, text scaling, subtitles, audio settings, and low-effects mode are tested.
- Performance and crash testing cover a representative range of Android devices.
- Privacy policy, data safety declarations, account/data deletion flows (if accounts exist), content rating, store listing, and licensed asset checks are complete.
- Multiplayer, purchases, and ads are disabled or clearly marked unavailable until their real backend integrations and safety checks pass.
- Closed testing feedback is reviewed and critical issues are fixed before wider release.

## Current implementation status

The existing Level 1 document describes the four larger mission tasks (First Survey, Broken Beacon, Signal Geometry, The Shelter). This document refines the opening ten-minute onboarding and engagement sequence; it does not replace those missions.

At the time of writing, the Unity Starter folder contains code scaffolds and design documents. The first ten-minute flow, production level art, final creature assets, persistence, online matchmaking, billing, ads, and Play Store release pipeline are not complete. Unity compilation and Android device testing remain required.

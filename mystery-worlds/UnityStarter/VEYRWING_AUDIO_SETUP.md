# MYSTERY WORLDS — Veyrwing Original Audio Setup

Status: audio controller source only. No finished audio recordings or sound assets are included yet.

## Audio identity

Create original recordings or commissioned sounds for this creature. Do not imitate a recognisable creature, game, film or franchise sound.

- **Creature call:** a layered, non-verbal biological call with a soft resonant throat tone and airy mineral-like overtones. Keep it distinct and not bird-like or dragon-like.
- **Wing movement:** broad membrane tension and controlled air displacement, with a subtle low-frequency pulse. Avoid repetitive cartoon flaps.
- **Flight wind:** natural air rush that grows gradually with speed and becomes softer during landing.
- Keep the mix clear so the creature call is audible without overpowering environmental ambience or player cues.

## Unity setup

1. Add `VeyrwingFlightAudio` to the Veyrwing root beside `VeyrwingFlightController` and `VeyrwingProceduralFlightMotion`.
2. Assign an original creature-call clip to **Creature Call**.
3. Assign a seamless loop to **Wing Flap Loop**.
4. Assign a seamless loop to **Flight Wind Loop**.
5. Leave the three Audio Source fields empty to let the component create spatial audio sources, or assign dedicated sources.
6. Adjust the volume fields and **Wind Full Speed** for the level's ambience.
7. Keep the creature root's audio sources spatial (3D) so nearby players hear the Veyrwing naturally.

## Connected behaviour

- Successful bonding plays the creature call once.
- While mounted, wing and wind loop volumes fade according to flight speed.
- Wind becomes softer while safe landing is requested.
- After dismount, the flight loops fade down.

## Current limitations

- This commit supplies audio behaviour and setup guidance only.
- No actual call, wing, wind or background music files have been generated or added.
- Sound design must be recorded/created and assigned in Unity.
- Audio balance, spatial falloff, looping and mobile performance still require Unity and Android testing.

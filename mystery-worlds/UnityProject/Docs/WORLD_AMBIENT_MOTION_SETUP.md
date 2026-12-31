# MYSTERY WORLDS — Water Motion Setup

## Motion rule

Only two things are intended to move during ordinary exploration:

- The player character, controlled by the third-person controller and Animator.
- Water surfaces, animated by this component.

Keep all scenery static: terrain, mountains, cliffs, trees, branches, grass, flowers, clouds, rocks, bridges, buildings, castle, and landmarks. Do not assign scenery transforms to animation scripts, drift systems, wind systems, or waypoint movers.

## Water component

`MysteryWorldsWorldMotion.cs` scrolls the UV texture transform for explicitly assigned water Renderers through a MaterialPropertyBlock. It does not create water geometry or simulate fluid physics.

1. Add the component to a scene-level manager.
2. Assign only river and waterfall surface Renderers.
3. Confirm the water shader reads the configured texture transform property (default `_BaseMap_ST`; custom shaders may use another property).
4. Use a seamless/tileable water texture and tune UV speed and scale.
5. Test direction, seams, reflections, transparency, and visual quality in the actual URP scene.

If the shader does not read the configured property block value, the surface will not visibly scroll. A compatible water shader is required. Realistic waterfalls may also need authored mesh flow, foam, spray particles, and sound, but those effects must remain confined to the water itself.

## Character motion

Player movement and character animation stay in the third-person controller and Animator pipeline: Idle, Walk, Run, Jump, and other character-only actions. Do not animate the world scenery to imitate camera or character movement.

## Validation

- Confirm that only the player and water surfaces visibly move.
- Keep all environmental landmark transforms unchanged during Play Mode.
- Test river and waterfall motion at each graphics tier on Android.
- Profile CPU/GPU time, memory, thermals, and frame pacing.

This document and script are implementation guidance only. The script has not been compiled or run in Unity, and no water shader, scene, or Android build has been validated yet.

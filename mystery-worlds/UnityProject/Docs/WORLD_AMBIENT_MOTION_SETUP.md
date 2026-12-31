# MYSTERY WORLDS — World Ambient Motion Setup

## Purpose

`MysteryWorldsWorldMotion.cs` is a lightweight, opt-in runtime component for adding motion to already-authored scene objects. It does not create placeholder meshes, trees, water, birds, clouds, or character models.

It supports four groups:

1. **Wind sway** — subtle local rotation for assigned foliage branches, flower stems, and optional secondary-motion bones.
2. **Ambient drift** — slow local movement for cloud meshes or floating environmental objects. Objects return to their starting position after the configured travel distance; place reset points outside the camera view or use overlapping cloud layers to hide the loop.
3. **Water UV flow** — scrolls a configurable texture transform property through a MaterialPropertyBlock. The assigned water shader must read that property (URP Lit commonly uses `_BaseMap_ST`). Use a seamless/tileable texture. This creates flowing surface detail, not simulated fluid dynamics, foam, splashes, or waterfall geometry.
4. **Flight paths** — moves an assigned original creature/bird transform through a loop of waypoint transforms. A separate rig/Animator is still needed for wing flapping and natural body motion.

## Unity setup

1. Import the script under `Assets/Scripts/Runtime`.
2. Add `MysteryWorldsWorldMotion` to one scene-level manager object.
3. Assign only real scene objects in the Inspector.
4. For wind, add selected branch/stem transforms. Keep angle values small (start around 1–3 degrees); do not assign the entire tree root if it would make the tree visibly pivot.
5. For clouds, assign cloud mesh transforms and tune direction, speed, and wrap distance. Arrange the loop so the reset is not visible from the gameplay camera.
6. For water, assign the river/waterfall Renderer, confirm the shader's texture transform property, and tune UV speed. If the shader does not read the property block value, use a compatible shader or a dedicated water shader before expecting visible flow.
7. For birds/creatures, assign the root transform and at least two waypoint transforms. Add a suitable Animator and original wing/body animation separately.
8. Set `motionScale` to 0 to pause ambient movement, 1 for authored speed, or a lower value for a calmer scene.

## Character animation boundary

This component can add gentle transform sway to selected cape/hair secondary bones, but it does not generate character locomotion, cloth simulation, facial animation, or a humanoid rig. The hero still needs a correctly rigged original model, Idle/Walk/Run/Jump clips, Animator controller, and separately validated cloth/hair secondary motion. Do not assign the character root to the foliage sway list.

## Performance and validation

- Use a small number of grouped targets; avoid assigning every leaf as a separate Transform.
- Prefer shader-based GPU wind for dense forests. This script's transform sway is intended for a modest number of selected objects.
- Use one water renderer/material setup per surface where practical.
- Profile CPU/GPU frame time, memory, thermals, and visual quality on the target Android device.
- Test camera-visible reset points, waypoint loops, scene unload/reload, and all graphics tiers.
- This is an implementation foundation only. It has not been imported, compiled, run in Unity, or tested on Android in this commit. No scene objects or final art assets have been created or animated by this file alone.

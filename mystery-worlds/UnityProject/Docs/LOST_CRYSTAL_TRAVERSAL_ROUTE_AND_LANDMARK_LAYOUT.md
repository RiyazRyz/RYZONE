# MYSTERY WORLDS — Lost Crystal Traversal Route & Landmark Layout

## Global non-religious world-art rule — mandatory

MYSTERY WORLDS must not contain any temple, mosque, church, shrine, chapel, religious gathering place, or other place of worship. Do not include religious symbols, idols, altars, prayer objects, sacred iconography, religious text, or worship-related props.

Do not create buildings, landmarks, props, silhouettes, façades, roofs, towers, entrances, or decorative arrangements that resemble the recognizable shape or architectural language of a temple, mosque, or church. This includes (without limitation) temple-style tiered gopuram towers, mosque-style domes/minarets, church-style steeples/spires/cross forms, and close visual imitations or combinations of these forms.

This rule applies globally to every level, biome, background silhouette, distant landmark, village, research outpost/fort, interior, collectible, texture, decal, skybox, concept image, and third-party asset. A structure is not acceptable merely because it is given a different name or fictional purpose if its shape still resembles a place of worship.

Use clearly secular alternatives only: natural rock formations, cliffs, waterfalls, forests, caves, crystal formations, bridges, practical village homes, secular forts, observatories, research outposts, and original fantasy machinery. Review both close-up views and distant silhouettes before approving any environment asset. Reject or redesign any asset with an ambiguous worship-place resemblance.

## Status
This is a route/layout specification for the first representative world. It is not a saved Unity scene, terrain, spline, or playable level. Exact world coordinates and dimensions must be authored and tested in Unity after the real terrain and licensed assets are available.

## Design intent
The player should understand where to go through terrain shape, landmark visibility, lighting, paths, and environmental storytelling—not by following a line of floating markers. The route must allow exploration while keeping the main objective discoverable.

## Route sequence
1. **Arrival overlook** — safe spawn and first panoramic view. The forest path and distant research outpost should be identifiable. Keep the first movement area open for camera and control familiarisation.
2. **Woodland path** — a gently bending route through varied tree groups. Use natural clearings to reveal the next landmark. Avoid dense foliage directly around the player camera.
3. **River approach** — guide the player toward the river using terrain and vegetation composition. The bridge should be visible before the player reaches the bank.
4. **Bridge crossing** — a readable, collision-tested crossing. Provide a safe approach and exit, with no narrow snag points for the CharacterController.
5. **Waterfall basin** — a side exploration space with a clear return route. Keep water boundaries, rocks, and camera collision reviewed.
6. **Village hub** — a wider navigable area with recognisable buildings, NPC/interactable staging anchors, and a route toward the mountain ascent.
7. **Mountain ascent** — a sequence of broad traversable ledges and turns. Use the research outpost as a distant orientation landmark. Avoid relying on visually convincing but non-traversable rock surfaces.
8. **Research Outpost approach** — a clear transition from natural terrain to authored architecture. Gate, courtyard, and interior routes require explicit collision and navigation review.
9. **Crystal arena** — a distinct encounter space for the Rock Titan. Leave room for player movement, teammate movement if enabled later, readable power effects, and clear escape boundaries.
10. **Floating-island reveal** — a distant mystery landmark used for visual storytelling and later progression. Do not imply a reachable route until one is actually designed.

## Landmark visibility plan
| Landmark | First reveal | Main gameplay purpose | Validation |
|---|---|---|---|
| Research Outpost | Arrival overlook | Long-range orientation and destination | Visible at intended camera distance; not hidden by foliage |
| Bridge | River approach | River crossing | Both ends connect to walkable terrain |
| Waterfall | River approach / basin | Exploration focal point | Waterfall silhouette visible; basin route and boundaries clear |
| Village | After waterfall route | Rest / story / navigation hub | Buildings form a readable space; paths connect |
| Cave or ascent marker | Village edge | Route toward mountain | Entrance not obscured; collision matches visible opening |
| Rock Titan arena | Late mountain route | Encounter | Arena boundary, boss spawn and player movement space reviewed |
| Floating island | Multiple distant views | Mystery hook | Stable horizon placement and no misleading path cue |

## Route authoring requirements
- Use explicit Transform anchors for each major landmark and route transition.
- Use authored path geometry (splines, terrain paths, or mesh paths) for the main route; do not expect random prefab scatter to create a coherent path.
- Keep optional exploration pockets connected to a known return route.
- Define intended player height, slope, jump distance, camera clearance, and CharacterController dimensions before finalising traversal geometry.
- Add invisible blockers only where necessary and ensure they match the visible world boundary.
- Place checkpoints only after the gameplay flow is approved; checkpoint placement must not bypass puzzle or encounter rules.
- Ensure quest triggers are not placed inside walls, water, foliage, or inaccessible terrain.
- Test the route with the actual hero controller, camera, and mobile controls.

## Camera and navigation review
- Review each reveal from the real third-person camera height and follow distance.
- Check whether trees, cliffs, bridges, and building corners unexpectedly block the camera.
- Check that the player can see the next useful landmark from important route junctions.
- Use lighting, path shape, contrast, and composition to guide attention without excessive UI arrows.
- Test the route on the foldable target display in landscape orientation and confirm that the HUD does not cover key landmarks.

## Traversal and collision test cases
- Walk and run the full route in both directions.
- Jump at intended jump points and confirm the landing surface is reachable.
- Test slopes, stairs, bridge edges, rocks, doorways, and narrow passages for snagging.
- Test the riverbank and waterfall basin for unintended entry, invisible walls, or camera clipping.
- Confirm no route segment can trap the player or prevent return to the last safe area.
- Confirm the boss arena has enough clear movement space and no decorative collider interferes with combat.
- Repeat with all graphics tiers; visual LOD changes must not alter collision or route readability.

## Evidence required before sign-off
- Screenshot or capture of each route segment from gameplay camera.
- Scene hierarchy showing named landmark and route anchors.
- Collision review notes for every traversal-critical object.
- Recorded full-route playthrough using the real controller and mobile input.
- Defect list and fixes for camera obstruction, navigation confusion, clipping, and collision snags.
- Device build and sustained performance record.

## Current project reality
The repository contains a Lost Crystal environment blueprint and editor tools for prefab-based forest authoring and landmark placement. This route specification does not instantiate those tools or create the Unity scene. No route playthrough, collision test, or Android validation is currently confirmed. Keep the level in planning / not-started status until real assets and Unity evidence exist.

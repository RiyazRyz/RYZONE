# MYSTERY WORLDS — Unity foundation

This folder is an isolated Unity project foundation. It does not replace the existing browser demo or the RIYZONE Random Chat project.

## Mandatory world-art exclusion rule
No temple, mosque, church, shrine, chapel, worship place, religious symbol, idol, altar, prayer object, or worship-related prop may appear anywhere in MYSTERY WORLDS. No building, landmark, prop, roofline, tower, entrance, or distant silhouette may resemble a place of worship, including gopuram-like tiers, minarets, domes, steeples, spires, or cross-shaped forms. Use natural landforms and simple low-profile secular outposts/homes; reject ambiguous third-party assets. This applies to all 1,000 planned levels.

## Engine target
- Unity 6 LTS
- Universal Render Pipeline (URP)
- Android as the first target; landscape orientation
- Input System for touch controls

## Current status
This is a project foundation only. A complete game is **not** produced by these files. The repository still needs an actual Unity Editor import/build and verified, licensed production assets.

## Required art deliverables
Add original or properly licensed assets under `Assets/Art/`:
- Humanoid character mesh with a valid humanoid skeleton and walk/run/jump/idle clips
- Clothing meshes/materials with base-colour, normal, metallic and roughness/smoothness maps
- Environment: trees, foliage, rocks, terrain, water and props
- Vehicles with meshes, materials and controller-ready pivots
- LOD variants and mobile texture formats (ASTC/ETC2)

Do not use ripped PUBG or Free Fire assets. Their models, textures, sounds and animations are not included.

## Mobile runtime baseline added
`Assets/Scripts/Runtime/MysteryWorldsMobilePerformanceProfile.cs` applies a conservative 60 FPS target, medium shadows, two shadow cascades, a 55 m shadow distance, 2x MSAA and LOD/anisotropic filtering defaults before the first scene loads. These are starting values, not a device-verified optimisation result; profile and tune them on the actual Android devices.

## Character movement code added
`Assets/Scripts/Runtime/MysteryWorldsThirdPersonController.cs` provides camera-relative walking/running, turning toward the travel direction, gravity and jumping. It exposes `SetMoveInput(Vector2)` and `RequestJump()` for future touch joystick/button UI, and reads keyboard input for editor testing. Attach it to a player root with a correctly sized CharacterController; assign a camera and an Animator whose controller uses the parameters `Speed` (float), `IsGrounded` (bool), and `Jump` (trigger). This code has been committed but not compiled or tested in Unity; it does not supply a character mesh, rig, animation clips, camera rig, or touch UI.

## Render and mobile targets
Use URP with baked lighting for static environment geometry, a single controlled real-time sun shadow, reflection probes where useful, GPU instancing for repeated foliage, LOD Groups, occlusion culling, and adaptive render scale. Profile on the target Android device before raising shadow resolution or render scale.

## Existing code
The existing C# gameplay and editor scripts remain in the repository root `Assets/`. They must be reviewed and migrated into this project deliberately; copying them blindly may create compile errors because editor/runtime dependencies and scene references need validation.

## Build gate
Do not call this a playable APK until Unity imports without errors, a real scene and rigged character are present, movement and animation are tested, and an Android APK has been built and installed successfully.

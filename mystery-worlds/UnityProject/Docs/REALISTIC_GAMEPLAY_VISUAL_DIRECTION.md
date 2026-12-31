# MYSTERY WORLDS — Realistic Gameplay Visual Direction

## Global non-religious world-art rule — mandatory

MYSTERY WORLDS must not contain any temple, mosque, church, shrine, chapel, religious gathering place, or other place of worship. Do not include religious symbols, idols, altars, prayer objects, sacred iconography, religious text, or worship-related props.

Do not create buildings, landmarks, props, silhouettes, façades, roofs, towers, entrances, or decorative arrangements that resemble the recognizable shape or architectural language of a temple, mosque, or church. This includes (without limitation) temple-style tiered gopuram towers, mosque-style domes/minarets, church-style steeples/spires/cross forms, and close visual imitations or combinations of these forms.

This rule applies globally to every level, biome, background silhouette, distant landmark, village, castle/fort, interior, collectible, texture, decal, skybox, concept image, and third-party asset. A structure is not acceptable merely because it is given a different name or fictional purpose if its shape still resembles a place of worship.

Use clearly secular alternatives only: natural rock formations, cliffs, waterfalls, forests, caves, crystal formations, bridges, practical village homes, low-profile secular research outposts with simple rectangular forms, ordinary windows, and plain flat or gently sloped roofs; natural rock landmarks and original fantasy machinery. Avoid monumental towers or distinctive rooflines. Review both close-up views and distant silhouettes before approving any environment asset. Reject or redesign any asset with an ambiguous worship-place resemblance.

## Approved direction

The game must use a grounded, realistic 3D visual direction. Do not replace this with cartoon, toy-like, low-poly, flat-colour, or primitive placeholder art for the final game. Temporary greybox assets may be used only for internal layout and collision tests and must never be presented as final visuals.

The visual target is a polished, believable high-end mobile open-world adventure. This is a target specification, not a claim that the current project already meets it.

## 1. Realistic playable character

Required:
- Original or properly licensed, detailed humanoid character model with clean proportions and a valid Humanoid rig.
- Detailed clothing with believable fabric folds, stitching, layered materials, footwear, and accessories where appropriate.
- PBR material maps configured for URP: base colour, normal, metallic/smoothness, and ambient occlusion where supplied.
- Tested idle, walk, run, jump, landing, turning, and interaction animations.
- Natural animation blending, grounded foot placement, and no visible mesh clipping or severe deformation.
- Mobile-ready LODs, texture sizes, skinning settings, and mesh complexity.
- Character identity and costume design must be original; do not copy PUBG, Free Fire, or other commercial game characters.

Acceptance: inspect the character in motion from gameplay camera distance and close range; verify Humanoid Avatar, animation transitions, skinning, materials, and sustained Android performance.

## 2. Realistic open-world environment

Required:
- Natural forest with varied tree silhouettes, believable foliage, undergrowth, and ground cover.
- Mountain ranges with layered distance silhouettes, rock faces, and terrain variation.
- Rocks, cliffs, paths, riverbanks, and water surfaces with appropriate scale and materials.
- Rivers with convincing water appearance and shoreline transitions; water effects must be scalable for mobile.
- Original or licensed buildings and environmental props with coherent architectural scale.
- Terrain materials with appropriate tiling, normal detail, and blending; avoid obvious texture repetition.
- Directional sunlight, ambient/environment lighting, natural shadows, atmospheric depth, and restrained reflections.
- LODs, instancing, occlusion, and density controls for foliage and world props.

Acceptance: review the complete playable area under gameplay lighting on the target phone. Check terrain seams, foliage shimmer, shadow artefacts, water edges, collision, visibility, and frame pacing.

## 3. Mobile gameplay

Required:
- Smooth third-person follow/orbit camera with collision handling.
- Responsive left-side virtual joystick and camera-look touch area.
- Walk/run, jump, landing, and collision against terrain and world objects.
- Reliable mobile multi-touch; UI controls must respect display safe areas and foldable screen layouts.
- Fantasy powers represented with original visual effects and gameplay feedback; no firearms.
- Clear gameplay feedback for power activation, cooldown, hit confirmation, and player state.
- Scalable effects, shadows, foliage density, render scale, and post-processing.

Acceptance: test controls, collision, camera obstruction, animation response, touch behaviour, and sustained performance in a real Android build.

## 4. OPPO Find N3 Flip target device

Primary test device supplied by the project owner:
- Model: CPH2519 / OPPO Find N3 Flip.
- SoC: MediaTek Dimensity 9200.
- RAM: 12 GB physical; 4 GB virtual expansion reported by device settings.
- Display: foldable device; test both folded and unfolded supported layouts if the game supports both.

Use the device's actual Unity-reported GPU name and performance data rather than assuming the GPU string. Profile GPU/CPU frame times, memory, thermal behaviour, battery use, loading, and frame pacing over sustained sessions. Do not infer performance from RAM alone.

## 5. Art and implementation rules

- Use original work or assets with verified licences permitting the intended distribution and commercial use.
- Preserve creator licence files and attribution records.
- Do not rip or reuse assets from PUBG, Free Fire, or other commercial games.
- Do not substitute primitive shapes, cartoon assets, or low-poly packs for final characters or environments.
- Do not claim realistic high-end visuals are complete until the real assets are imported, configured, integrated, reviewed in motion, and tested on the target Android device.
- A source-code commit or asset shortlist is not a playable visual result.

## 6. Delivery stages

1. Select and verify a real humanoid character asset and licence.
2. Import it into Unity, configure the Humanoid Avatar and URP materials, and validate animation clips.
3. Build a small representative forest test scene with realistic terrain, trees, rocks, water, and lighting.
4. Integrate player, camera, joystick, collision, and one original fantasy power effect.
5. Run visual audit and fix rig, material, collision, and animation issues.
6. Build an Android APK and test on OPPO Find N3 Flip for sustained frame pacing, heat, memory, and touch controls.
7. Expand the validated art pipeline to mountains, secular outposts, rivers, more characters, and larger world regions.

## Full-game delivery rule

- The intended user-facing deliverable is the complete MYSTERY WORLDS game, not a demo or a limited showcase build.
- Internal prototypes, test scenes, and test APKs may be used only to validate systems and fix defects; they are not final deliverables and must not be described as the completed game.
- Build the complete game through verified production milestones: all planned levels and world regions, progression, puzzles, bosses, fantasy powers, multiplayer systems, safety and save systems, UI, audio, optimization, and release testing. Do not claim any feature is complete until it is implemented and verified.

## Current status

This document records the requested visual target and acceptance criteria. It does not mean the character, environment, water, buildings, or fantasy power assets have already been created or imported. Unity import, scene authoring, Android build, and device validation remain separate required steps.

## 7. First full-world visual composition — Lost Crystal

Use the latest Lost Crystal scene concept as the visual composition reference for the first production world region:
- Third-person hero in the foreground, with a distinctive original outfit and cape.
- A readable valley layout with forested cliffs, river, waterfall, bridge, village, and a distant low-profile research outpost built into the cliffside.
- Snowy mountain silhouettes and floating-island mystery landmarks in the far distance.
- The Rock Titan appears as a major encounter landmark, with an original green-crystal/stone visual identity.
- Fantasy power effects are bright and readable but must not obscure the player, boss, or environment.
- Mobile HUD includes quest objective, health/mana, minimap, joystick, action/power buttons, inventory, and performance telemetry; adapt safely to foldable screen layouts.
- Keep the scene composition coherent at gameplay camera distance, not just as a static poster.

This is a visual direction for the production scene, not evidence that the scene or assets exist in Unity. Implement the environment with licensed/original assets, real terrain and collision, functional water, a valid animated humanoid, boss gameplay, and responsive mobile controls. Verify it in motion on the OPPO Find N3 Flip before marking it complete.

## 8. Mandatory visual standard for all 1,000 levels

The same realistic visual-quality bar applies to every one of the 1,000 planned levels, not only the Lost Crystal opening region or selected showcase levels.

- Every level must use production-ready realistic environment art, believable scale, detailed materials, coherent lighting, and finished collision.
- Every level must use the same quality standard for playable characters, creatures, bosses, clothing, animation, and fantasy effects wherever those elements appear.
- Levels must have distinct themes, layouts, landmarks, puzzles, encounters, and atmosphere. Reuse of optimized shared assets is allowed, but do not make all levels look like copies of one scene.
- Mobile LODs, texture streaming/compression, occlusion, effects budgets, and lighting scalability must preserve visual coherence while meeting the target device's measured performance.
- No level may be marked complete based only on a concept image, a greybox, a scene name, or an automated presence audit.
- Each level must pass visual review, gameplay/collision checks, save/progression checks, and performance testing on representative Android hardware before release approval.
- Track completion per level with asset/licence evidence and test results. Do not claim all 1,000 levels are complete until each planned level has been implemented and verified.

The 1,000-level requirement is a full-game production target. It is not a claim that 1,000 completed levels currently exist in the Unity project.

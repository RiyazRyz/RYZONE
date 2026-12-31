# MYSTERY WORLDS — Open-World Environment Streaming Pipeline

## Status
Technical production specification only. No streaming system, Addressables content, additive scene setup, or playable open world is claimed as implemented by this document. Implement only after the representative Lost Crystal scene and its assets exist and have been profiled.

## Goals
- Keep the world visually continuous while limiting memory, CPU, GPU, and loading spikes on Android.
- Load and unload environment content predictably around the player.
- Preserve gameplay-critical objects, quest state, checkpoints, and encounter state during cell transitions.
- Support High, Balanced, and Low graphics tiers without changing collision or progression rules.
- Avoid visible popping, missing landmarks, broken shadows, or abrupt audio changes.

## 1. World partitioning
Divide the authored world into named streaming cells based on natural boundaries and traversal time, not arbitrary equal squares alone.

Suggested Lost Crystal cells:
- LC_00_Overlook
- LC_01_Woodland
- LC_02_RiverBridge
- LC_03_WaterfallBasin
- LC_04_Village
- LC_05_MountainAscent
- LC_06_ResearchOutpostApproach
- LC_07_CrystalArena
- LC_08_FloatingIslandVista

These are planning identifiers, not existing scene assets. A cell may contain one additive scene or a documented set of Addressables. Keep shared lighting, navigation, audio, and persistent gameplay services outside short-lived environment cells where practical.

## 2. Cell content rules
Each cell should declare:
- Stable cell ID and version.
- World bounds and pre-load / unload trigger bounds.
- Required dependencies and shared asset references.
- Static environment content and optional distant-detail content.
- Collision and navigation data required before the player can enter.
- Gameplay triggers, quest anchors, and encounter ownership.
- Lighting, reflection, probe, and audio dependencies.
- Memory estimate, texture/mesh references, and target quality-tier variants.
- Failure fallback and recovery route.

Do not unload a cell while the player, an active encounter, a quest-critical interaction, or a required save operation depends on it.

## 3. Streaming state model
Use an explicit lifecycle:
1. UNLOADED — no cell content is resident.
2. REQUESTED — load requested; dependencies are being checked.
3. LOADING — scene or addressable content is loading asynchronously.
4. READY — content loaded and validated but not yet active for traversal.
5. ACTIVE — player may safely enter; collision and gameplay dependencies are ready.
6. UNLOAD_PENDING — outside retention bounds and no gameplay owner requires the cell.
7. UNLOADING — content is being released.
8. FAILED — load or validation failed; retain a safe fallback and show a recoverable state.

Transitions must be idempotent. Duplicate load requests must not create duplicate instances. A failed load must not leave the player in an unbounded void or remove the last safe route.

## 4. Preloading and transition policy
- Begin preloading the next cell using player route direction, distance, and expected traversal time.
- Use hysteresis: pre-load and unload boundaries must differ to prevent rapid load/unload oscillation near a border.
- Keep the current and next critical cells resident during traversal.
- Do not activate a destination until its collision, navigation, and gameplay-critical dependencies are ready.
- For narrow transitions such as a cave or research-outpost entry, use an authored transition point and a tested loading fallback.
- Do not hide a long load behind a door unless the door transition is genuinely part of the level design.
- Keep a safe return cell available until the destination is fully active.

## 5. Memory and asset management
- Reuse approved shared materials, meshes, and textures where appropriate.
- Use LODs and distance-based detail to reduce visible scene cost.
- Avoid loading multiple full-resolution copies of the same texture or mesh.
- Release unused Addressables with correct reference counting; never release a dependency still used by another cell.
- Avoid frequent instantiate/destroy bursts. Use pooling for frequently reused, non-critical effects and props only after profiling.
- Treat texture streaming and mip bias as controlled settings; verify that close-up hero and landmark textures remain sharp.
- Keep a memory budget per cell based on measured Android data, not invented universal limits.
- Record peak memory during cell overlap, because transitions may temporarily hold two cells.

## 6. Lighting, probes, and environment continuity
- Choose and document whether the world uses shared baked lighting, cell-local baked lighting, or a hybrid approach.
- Ensure additive scene lighting settings do not create brightness jumps or duplicate sun lights.
- Manage reflection probes and light probes across cell boundaries; verify blending and probe availability.
- Keep sky, fog, wind, and time-of-day state consistent across adjacent cells.
- Prevent shadow popping at cell boundaries; test shadow distance and caster visibility on all tiers.
- Keep waterfall mist, foliage wind, and ambient particles scalable and deterministic where practical.

## 7. Gameplay and save-state ownership
- Persistent player state, inventory, unlocked levels, quest progression, and checkpoint state must live outside unloadable environment cell objects.
- A cell may own local encounter actors and temporary puzzle state, but must save or hand off state before unloading when required.
- Do not duplicate unique bosses, rewards, or quest triggers when a cell reloads.
- On re-entry, restore the intended state: untouched, active, completed, or reset according to the level design.
- Streaming must not be treated as account/cloud-save implementation; persistence and account recovery are separate systems.

## 8. Android performance and graphics tiers
Profile actual builds on the OPPO Find N3 Flip (CPH2519) and at least one lower-capability Android device.

Record for each representative transition:
- CPU and GPU frame-time spikes.
- Average and 1% low FPS before, during, and after loading.
- Peak resident memory and graphics/texture memory during cell overlap.
- Async load duration, activation duration, and unload duration.
- Garbage collection allocations and hitch frequency.
- Thermal behaviour over a sustained session.
- Visual pop-in, missing textures, shader warm-up, lighting changes, and audio discontinuity.

High / Balanced / Low tiers may vary LOD, texture resolution, shadow distance, effect density, and distant foliage. They must not change collision, route access, puzzle logic, or save progression.

## 9. Validation matrix
- Traverse every cell boundary in both directions.
- Reverse direction repeatedly near a boundary to test hysteresis.
- Sprint and jump across a boundary.
- Trigger a cell load during an active quest and during a boss encounter.
- Pause/resume and background/foreground the app during a transition.
- Simulate a failed or delayed content load and verify safe recovery.
- Re-enter a completed cell and confirm no duplicate reward or boss.
- Verify shared assets remain available until the final reference is released.
- Test folded/unfolded device layout and touch input while cells stream.
- Repeat on all graphics tiers and record profiler captures.

## 10. Acceptance gates
- [ ] Cell boundaries and ownership documented.
- [ ] No duplicate or missing cell instances.
- [ ] Collision and navigation ready before player entry.
- [ ] Safe fallback for failed or delayed load.
- [ ] No quest, boss, or reward duplication after reload.
- [ ] Persistent state survives cell unload/reload.
- [ ] No unacceptable transition hitch or memory spike on target devices.
- [ ] Lighting, probes, audio, and atmosphere remain coherent.
- [ ] High/Balanced/Low tiers preserve gameplay correctness.
- [ ] Full route tested in a real Android build.

## Current project reality
The project has planning documents and editor authoring/audit tools for the Lost Crystal environment. No production streaming cells, Addressables groups, additive scenes, or measured transition data are confirmed. Do not mark streaming implemented or the world complete until the system is built, compiled, and tested in Unity and on Android.

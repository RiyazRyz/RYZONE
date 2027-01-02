# MYSTERY WORLDS V5.20 — Unity NavMesh bake tool

This folder contains the NavMesh editor baker and its runtime data loader source.

## What it does

The editor menu **Tools → MYSTERY WORLDS → Bake V5.20 NavMesh** builds a Unity `NavMeshData` asset from eligible mesh renderers in the currently open scene and saves it under `Assets/MYSTERY_WORLDS/Generated/`. Each bake uses Unity's unique asset-path generator, so an earlier NavMesh asset is not automatically deleted or overwritten.

It uses Unity's built-in `UnityEngine.AI.NavMeshBuilder`; it does not require the third-party AI Navigation package.

## Editor procedure

1. Open a complete MYSTERY WORLDS Unity project in the Unity Editor.
2. Import `MYSTERY_WORLDS_Environment_V5_20.fbx` into the scene, keeping its imported mesh hierarchy.
3. Select **Tools → MYSTERY WORLDS → Bake V5.20 NavMesh**.
4. Inspect the generated NavMesh in the Scene view. Confirm that terrain walkable areas are covered and tree trunks / rocks block movement appropriately.
5. Place a `NavMeshAgent` on a test character and verify it can traverse intended paths without crossing the lake or obstacles.
6. Confirm the baker created a scene object named `MW520_NavMesh_Runtime` with `MW520NavMeshRuntimeLoader` and its NavMesh Data field assigned.
7. Save the scene and commit the generated NavMesh asset and scene only after the visual and agent traversal checks pass.

The runtime loader is assigned to the newly created asset. Previous bake assets are preserved; repeated bakes create uniquely named assets rather than deleting the previous result. Review and clean up older generated assets manually after confirming the new bake. The runtime loader registers its assigned data when enabled during Play mode. Its data setter also registers the new asset if the editor baker assigns it after the component has already been enabled; disabling the component removes the registration.

## Source filtering

The baker includes mesh-renderer geometry except objects whose names identify tree canopies, grass clumps, bushes, the navigation reference plane, the lake, or collision helpers. Tree trunks, rocks, and the terrain remain candidate geometry. The tool uses Unity's default NavMesh build settings (agent type 0); adjust the project agent settings before baking if the game uses a different player capsule.

## Project and verification status

- NavMesh baker and runtime loader source files: **present**.
- Runtime loader lifecycle fix (assignment after component enable): **committed; Unity runtime not yet tested**.
- A complete Unity project was **not confirmed**: `ProjectSettings/ProjectVersion.txt` and `Packages/manifest.json` are absent at this folder path.
- Unity Editor compilation: **not run**.
- Actual scene NavMesh bake and walkability inspection: **not run**.
- Mobile runtime navigation test: **not run**.

The source files alone do not constitute a complete importable Unity project. Add or identify the actual Unity project metadata and scene before attempting editor compilation and baking. A successful menu execution is not, by itself, proof that the navigation layout is suitable for gameplay. Complete the scene inspection and agent traversal steps before treating this NavMesh as production-ready.

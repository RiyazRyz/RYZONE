# MYSTERY WORLDS V5.20 — Unity NavMesh bake tool

This folder contains `Assets/Editor/MW520NavMeshBaker.cs`.

## What it does

The editor menu **Tools → MYSTERY WORLDS → Bake V5.20 NavMesh** builds a real Unity `NavMeshData` asset from eligible mesh renderers in the currently open scene and saves it at:

`Assets/MYSTERY_WORLDS/Generated/MW520_Forest_NavMesh.asset`

It uses Unity's built-in `UnityEngine.AI.NavMeshBuilder`; it does not require the third-party AI Navigation package.

## Editor procedure

1. Open the MYSTERY WORLDS Unity project in the Unity Editor.
2. Import `MYSTERY_WORLDS_Environment_V5_20.fbx` into the scene, keeping its imported mesh hierarchy.
3. Select **Tools → MYSTERY WORLDS → Bake V5.20 NavMesh**.
4. Inspect the generated NavMesh in the Scene view. Confirm that terrain walkable areas are covered and tree trunks / rocks block movement appropriately.
5. Place a `NavMeshAgent` on a test character and verify it can traverse intended paths without crossing the lake or obstacles.
6. Confirm the baker created a scene object named `MW520_NavMesh_Runtime` with `MW520NavMeshRuntimeLoader` and its NavMesh Data field assigned. This loader registers the baked data when the scene starts and removes the registration when disabled.\n7. Save the scene and commit the generated NavMesh asset and scene only after the visual and agent traversal checks pass.

## Source filtering

The baker includes mesh-renderer geometry except objects whose names identify tree canopies, grass clumps, bushes, the navigation reference plane, the lake, or collision helpers. Tree trunks, rocks, and the terrain remain candidate geometry. The tool uses Unity's default NavMesh build settings (agent type 0); adjust the project agent settings before baking if the game uses a different player capsule.

## Verification status

- Source file added to the UnityStarter project: **done**.
- Static source review: **done**.
- Unity Editor compilation: **not run in this environment**.
- Actual scene NavMesh bake and walkability inspection: **not run**.\n- Scene-persistent runtime loader source added and wired by the editor baker: **done; Unity compile/runtime still unverified**.
- Mobile runtime navigation test: **not run**.

A successful menu execution is not, by itself, proof that the navigation layout is suitable for gameplay. Complete the scene inspection and agent traversal steps before treating this NavMesh as production-ready.

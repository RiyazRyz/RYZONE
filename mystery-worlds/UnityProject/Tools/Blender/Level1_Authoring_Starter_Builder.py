"""Create editable Blender authoring starter scenes from the 14 Level 1 staging GLBs.

These .blend files preserve the imported blockout geometry and add a review
camera/light. They are artist handoff workspaces only, NOT production models,
rigs, UVs, PBR texture sets, animations, or Unity prefabs.
Run after Level1_Blockout_Batch_Exporter.py:
  blender --background --python Level1_Authoring_Starter_Builder.py
"""
from pathlib import Path
import math
import bpy
from mathutils import Vector

HERE = Path(__file__).resolve().parent
UNITY_ROOT = HERE.parents[1]
STAGING = UNITY_ROOT / "Assets" / "MysteryWorlds" / "Art" / "BlockoutImports"
NAMES = (
    "ThornmawBoar", "MirefangCrocodile", "CanopyProwler",
    "VenomcrestSerpent", "StonehideBear", "WebveilSpider",
    "EmberclawScorpion", "MistfangWolf", "CliffstormEagle",
    "RootbreakerRam", "DeepwaterGuardian", "NightglassPanther",
    "IronbackMonitor", "RockTitan",
)

def clear_scene():
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete(use_global=False)
    for datablocks in (bpy.data.collections,):
        for block in list(datablocks):
            if block.users == 0:
                datablocks.remove(block)

def make_review_camera(objects, asset_name):
    points = []
    for obj in objects:
        if obj.type != "MESH":
            continue
        points.extend(obj.matrix_world @ Vector(corner) for corner in obj.bound_box)
    if not points:
        raise RuntimeError(f"{asset_name}: imported GLB has no mesh geometry")
    mins = Vector((min(p[i] for p in points) for i in range(3)))
    maxs = Vector((max(p[i] for p in points) for i in range(3)))
    center = (mins + maxs) * 0.5
    extent = max(maxs - mins)
    distance = max(extent * 2.8, 4.0)

    bpy.ops.object.camera_add(location=(center.x + distance, center.y - distance, center.z + distance * 0.48))
    camera = bpy.context.object
    camera.name = f"REVIEW_CAMERA_{asset_name}"
    direction = center - camera.location
    camera.rotation_euler = direction.to_track_quat("-Z", "Y").to_euler()
    camera.data.lens = 52
    bpy.context.scene.camera = camera

    bpy.ops.object.light_add(type="AREA", location=(center.x + extent, center.y - extent, center.z + extent * 1.8))
    key = bpy.context.object
    key.name = f"REVIEW_KEY_{asset_name}"
    key.data.energy = 1800
    key.data.shape = "DISK"
    key.data.size = max(extent * 1.8, 2.0)
    key.rotation_euler = (center - key.location).to_track_quat("-Z", "Y").to_euler()

    scene = bpy.context.scene
    scene.render.engine = "BLENDER_EEVEE_NEXT" if hasattr(bpy.types, "BLENDER_EEVEE_NEXT") else "BLENDER_EEVEE"
    scene.render.resolution_x = 1200
    scene.render.resolution_y = 900
    scene.render.resolution_percentage = 100
    scene.world.color = (0.055, 0.055, 0.055)
    scene["asset_id"] = asset_name
    scene["status"] = "EDITABLE_BLOCKOUT_AUTHORING_STARTER_NOT_PRODUCTION"
    scene["artist_tasks"] = "Sculpt/refine anatomy; retopologize; UV unwrap; bake PBR; rig; animate; create LOD/colliders; import and test in Unity."
    scene["rights_status"] = "NOT_VERIFIED"

def main():
    STAGING.mkdir(parents=True, exist_ok=True)
    failures = []
    created = []
    for name in NAMES:
        source = STAGING / f"{name}_Blockout.glb"
        output = STAGING / f"{name}_AuthoringStarter.blend"
        if not source.is_file() or source.stat().st_size < 20:
            failures.append(f"{name}: missing or empty staging GLB")
            continue
        clear_scene()
        bpy.ops.import_scene.gltf(filepath=str(source))
        imported = list(bpy.context.scene.objects)
        meshes = [obj for obj in imported if obj.type == "MESH"]
        if not meshes:
            failures.append(f"{name}: import produced no mesh objects")
            continue
        collection = bpy.data.collections.new(f"{name}_ARTIST_STARTER")
        bpy.context.scene.collection.children.link(collection)
        for obj in imported:
            for old in list(obj.users_collection):
                old.objects.unlink(obj)
            collection.objects.link(obj)
        make_review_camera(imported, name)
        bpy.ops.wm.save_as_mainfile(filepath=str(output))
        if output.is_file() and output.stat().st_size > 1024:
            created.append((name, output.stat().st_size))
            print(f"CREATED AUTHORING STARTER: {output} ({output.stat().st_size} bytes)")
        else:
            failures.append(f"{name}: .blend output missing or unexpectedly small")
    print(f"AUTHORING STARTERS CREATED: {len(created)}/{len(NAMES)}")
    print("LIMIT: editable imported blockout + review camera/light only; no production rig, animation, UV/PBR, LOD, prefab, licence, or QA approval.")
    if failures:
        for item in failures:
            print("FAIL:", item)
        raise RuntimeError("One or more authoring starter scenes could not be created.")
if __name__ == "__main__":
    main()

"""Build an isolated Thornmaw authoring base in Unity-oriented coordinates.

Run with Blender 4.x:
  blender --background --python Tools/Blender/Thornmaw_Production_Authoring_Base.py

Output:
  Assets/MysteryWorlds/Art/BlockoutImports/
    Thornmaw_ProductionAuthoring_NOT_PRODUCTION.blend

This deliberately reuses the existing original blockout generator, then
reorients the assembled objects so the creature faces +Z (Unity convention).
It preserves the editable multi-object blockout and does not overwrite any
existing .blend, FBX, production textures, prefab, or licence evidence.

NOT A PRODUCTION ASSET:
- primitive/blockout geometry is not final sculpt/retopology
- no production UV approval or PBR texture maps
- no rig, weights, animation clips, Animator, or Unity prefab
- no provenance/licence claim
"""
from pathlib import Path
import tempfile
import bpy
from mathutils import Matrix, Vector

HERE = Path(__file__).resolve().parent
UNITY_ROOT = HERE.parents[1]
GENERATOR = HERE / "ThornmawBoar_Blockout_Generator.py"
OUTPUT_DIR = (
    UNITY_ROOT / "Assets" / "MysteryWorlds" / "Art" /
    "BlockoutImports"
)
OUTPUT = OUTPUT_DIR / "Thornmaw_ProductionAuthoring_NOT_PRODUCTION.blend"
COLLECTION_NAME = "Thornmaw_AuthoringBase_NOT_PRODUCTION"


def main():
    if not GENERATOR.is_file():
        raise FileNotFoundError(
            "Existing Thornmaw blockout generator is missing: " + str(GENERATOR)
        )

    # The established generator creates the original body, legs, muzzle,
    # nose, ears, eyes, tusks, hooves, tail, and thorn/bristle silhouette.
    # Redirect its GLB export to a temporary directory so this authoring run
    # cannot overwrite the existing BlockoutImports GLB.
    with tempfile.TemporaryDirectory(prefix="thornmaw_authoring_") as temp_dir:
        source = GENERATOR.read_text(encoding="utf-8")
        export_line = next(
            line for line in source.splitlines()
            if line.startswith("EXPORT_PATH = ")
        )
        replacement = (
            'EXPORT_PATH = r"' + str(Path(temp_dir) / "blockout_temp.glb") + '"'
        )
        source = source.replace(export_line, replacement, 1)
        namespace = {"__file__": str(GENERATOR), "__name__": "__main__"}
        exec(compile(source, str(GENERATOR), "exec"), namespace)

    objects = [
        obj for obj in bpy.context.scene.objects
        if obj.type == "MESH"
    ]
    if not objects:
        raise RuntimeError("Thornmaw generator produced no mesh objects")

    # Existing generator faces +X. Rotate the full assembly so +X becomes
    # +Z, matching Unity's forward convention. Apply rotation to mesh data
    # and object locations while keeping the world-space assembly intact.
    rotate = Matrix.Rotation(-1.5707963267948966, 4, "Y")
    for obj in objects:
        obj.data.transform(rotate)
        obj.location = rotate.to_3x3() @ obj.location
        obj.rotation_euler = (0.0, 0.0, 0.0)
        obj.scale = (1.0, 1.0, 1.0)

    # Set metric units. The blockout dimensions are interpreted as metres;
    # final artist measurement and scale validation remain required.
    scene = bpy.context.scene
    scene.unit_settings.system = "METRIC"
    scene.unit_settings.scale_length = 1.0

    # Organize only the newly generated scene objects. No existing project
    # files are opened, overwritten, or deleted by this script.
    collection = bpy.data.collections.get(COLLECTION_NAME)
    if collection is None:
        collection = bpy.data.collections.new(COLLECTION_NAME)
        scene.collection.children.link(collection)

    for obj in objects:
        for old_collection in list(obj.users_collection):
            old_collection.objects.unlink(obj)
        collection.objects.link(obj)

    # Put the origin at the centre of the feet on the ground plane.
    # Use the aggregate world-space bounding box; artist must confirm this
    # pivot after final sculpt and retopology.
    points = []
    for obj in objects:
        points.extend(obj.matrix_world @ Vector(corner) for corner in obj.bound_box)
    if not points:
        raise RuntimeError("Could not calculate Thornmaw assembly bounds")

    min_z = min(point.z for point in points)
    foot_points = [point for point in points if point.z <= min_z + 0.16]
    pivot = Vector((
        (min(point.x for point in foot_points) + max(point.x for point in foot_points)) * 0.5,
        (min(point.y for point in foot_points) + max(point.y for point in foot_points)) * 0.5,
        min_z,
    ))
    scene.cursor.location = pivot

    # Create a single assembly root at the feet-centre pivot. Parenting with
    # inverse matrices preserves every mesh's world-space placement.
    root = bpy.data.objects.new("Thornmaw_Root_NOT_PRODUCTION", None)
    collection.objects.link(root)
    root.location = pivot
    root.empty_display_type = "PLAIN_AXES"
    for obj in objects:
        world_matrix = obj.matrix_world.copy()
        obj.parent = root
        obj.matrix_parent_inverse = root.matrix_world.inverted()
        obj.matrix_world = world_matrix

    # Store explicit review metadata on each mesh object.
    for obj in objects:
        obj["asset_id"] = "THORNMAW"
        obj["forward_axis"] = "+Z"
        obj["unit_scale"] = "1 Blender unit = 1 metre"
        obj["status"] = "AUTHORING_BASE_NOT_PRODUCTION"

    OUTPUT_DIR.mkdir(parents=True, exist_ok=True)
    bpy.ops.wm.save_as_mainfile(filepath=str(OUTPUT))
    print("CREATED AUTHORING BASE:", OUTPUT)
    print("MESH OBJECT COUNT:", len(objects))
    print("ROOT PIVOT: feet-centre estimate")
    print("FORWARD AXIS: +Z")
    print("UNIT SYSTEM: METRIC (1.0)")
    print("STATUS: NOT PRODUCTION; no FBX/textures/rig/animations/prefab")


if __name__ == "__main__":
    main()

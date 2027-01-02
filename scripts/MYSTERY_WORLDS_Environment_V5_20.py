"""
MYSTERY WORLDS - Environment Generator V5.20
Blender 5.x procedural forest environment pipeline.

Creates an original forest environment, UVs, LOD variants, collision
helpers, a navigation helper, FBX export attempt, JSON manifest and
validation report. This is a prototype pipeline: successful execution
does not certify final art quality, Unity import, or mobile performance.
"""

import bpy
import json
import math
import os
import random
import traceback
import sys
from mathutils import Vector

VERSION = "5.20"
PROJECT = "MYSTERY WORLDS"
SEED = 520

CONFIG = {
    "terrain_size": 100.0,
    "terrain_resolution": 80,
    "tree_count": 48,
    "rock_count": 32,
    "bush_count": 40,
    "grass_count": 180,
    "lake_radius": 11.0,
    "make_lods": True,
    "make_collision": True,
    "make_navigation_helper": True,
    "export_fbx": True,
    "apply_smart_uv": True,
    "texture_resolution": 2048,
}

random.seed(SEED)

REPORT = {
    "project": PROJECT,
    "version": VERSION,
    "checks": [],
    "warnings": [],
    "errors": [],
    "exports": {},
    "production_ready": False,
}

ROOT = None
COLLECTIONS = {}


def log_check(name, passed, details=""):
    REPORT["checks"].append({
        "name": name,
        "passed": bool(passed),
        "details": str(details),
    })


def get_collection(name, parent=None):
    collection = bpy.data.collections.get(name)
    if collection is None:
        collection = bpy.data.collections.new(name)
    target = parent or bpy.context.scene.collection
    if collection.name not in target.children:
        target.children.link(collection)
    return collection


def setup_collections():
    global ROOT, COLLECTIONS
    ROOT = get_collection("MW_Environment_V520")
    for name in (
        "Terrain", "Vegetation", "Rocks", "Wildlife",
        "LOD0", "LOD1", "LOD2", "Collision",
        "Navigation", "UnityExport", "Lighting"
    ):
        COLLECTIONS[name] = get_collection(name, ROOT)


def link_object(obj, collection):
    for old in list(obj.users_collection):
        old.objects.unlink(obj)
    if obj.name not in collection.objects:
        collection.objects.link(obj)


def material(name, color, roughness=0.8, metallic=0.0):
    mat = bpy.data.materials.get(name)
    if mat is None:
        mat = bpy.data.materials.new(name)
    mat.diffuse_color = (*color, 1.0)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    if bsdf:
        bsdf.inputs["Base Color"].default_value = (*color, 1.0)
        bsdf.inputs["Roughness"].default_value = roughness
        bsdf.inputs["Metallic"].default_value = metallic
    return mat


SOIL = None
LEAF = None
BARK = None
STONE = None
GRASS = None
WATER = None


def initialize_materials():
    """Create materials only after the seed file has been opened."""
    global SOIL, LEAF, BARK, STONE, GRASS, WATER
    SOIL = material("MW520_Muddy_Earth", (0.16, 0.105, 0.055))
    LEAF = material("MW520_Forest_Leaves", (0.025, 0.16, 0.035))
    BARK = material("MW520_Dark_Bark", (0.12, 0.065, 0.03))
    STONE = material("MW520_Rock", (0.22, 0.24, 0.22))
    GRASS = material("MW520_Ground_Green", (0.055, 0.22, 0.045))
    WATER = material("MW520_Lake_Water", (0.025, 0.19, 0.24), 0.22)


def terrain_height(x, y):
    return (
        math.sin(x * 0.09) * 1.4
        + math.cos(y * 0.08) * 1.2
        + math.sin((x + y) * 0.045) * 1.8
    )


def create_terrain():
    size = CONFIG["terrain_size"]
    res = CONFIG["terrain_resolution"]
    verts, faces = [], []
    for row in range(res + 1):
        for col in range(res + 1):
            x = (col / res - 0.5) * size
            y = (row / res - 0.5) * size
            verts.append((x, y, terrain_height(x, y)))
    for row in range(res):
        for col in range(res):
            a = row * (res + 1) + col
            faces.append((a, a + 1, a + res + 2, a + res + 1))
    mesh = bpy.data.meshes.new("MW520_TerrainMesh")
    mesh.from_pydata(verts, [], faces)
    mesh.update()
    obj = bpy.data.objects.new("MW520_Forest_Terrain", mesh)
    COLLECTIONS["Terrain"].objects.link(obj)
    obj.data.materials.append(SOIL)
    for poly in mesh.polygons:
        poly.use_smooth = True
    return obj


def add_cylinder(name, location, radius, depth, mat, collection, vertices=10):
    bpy.ops.mesh.primitive_cylinder_add(
        vertices=vertices, radius=radius, depth=depth, location=location
    )
    obj = bpy.context.object
    obj.name = name
    obj.data.materials.append(mat)
    link_object(obj, collection)
    return obj


def add_cone(name, location, radius, depth, mat, collection, vertices=10):
    bpy.ops.mesh.primitive_cone_add(
        vertices=vertices, radius1=radius, radius2=0.0,
        depth=depth, location=location
    )
    obj = bpy.context.object
    obj.name = name
    obj.data.materials.append(mat)
    link_object(obj, collection)
    return obj


def create_tree(x, y, z, scale):
    trunk = add_cylinder(
        "MW520_TreeTrunk", (x, y, z + 2.1 * scale),
        0.32 * scale, 4.2 * scale, BARK, COLLECTIONS["Vegetation"]
    )
    trunk["mw_asset_type"] = "tree_trunk"
    for level in range(3):
        canopy = add_cone(
            "MW520_TreeCanopy",
            (x, y, z + (4.0 + level * 1.15) * scale),
            (2.0 - level * 0.35) * scale,
            (4.8 + level * 0.5) * scale,
            LEAF, COLLECTIONS["Vegetation"], 12
        )
        canopy["mw_asset_type"] = "tree_canopy"


def generate_trees():
    made = 0
    for _ in range(CONFIG["tree_count"] * 3):
        if made >= CONFIG["tree_count"]:
            break
        x, y = random.uniform(-45, 45), random.uniform(-45, 45)
        if x * x + y * y < 18 * 18:
            continue
        create_tree(x, y, terrain_height(x, y), random.uniform(0.75, 1.3))
        made += 1
    log_check("tree_generation", made > 0, "Trees created: " + str(made))


def generate_rocks():
    for _ in range(CONFIG["rock_count"]):
        x, y = random.uniform(-47, 47), random.uniform(-47, 47)
        z = terrain_height(x, y)
        bpy.ops.mesh.primitive_ico_sphere_add(
            subdivisions=2, radius=random.uniform(0.5, 1.8),
            location=(x, y, z + 0.35)
        )
        obj = bpy.context.object
        obj.name = "MW520_ForestRock"
        obj.scale = (
            random.uniform(0.8, 1.3),
            random.uniform(0.8, 1.3),
            random.uniform(0.6, 1.2)
        )
        # Bake generated rock proportions into mesh data for clean FBX transforms.
        bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
        obj.data.materials.append(STONE)
        link_object(obj, COLLECTIONS["Rocks"])


def generate_bushes_and_grass():
    for _ in range(CONFIG["bush_count"]):
        x, y = random.uniform(-45, 45), random.uniform(-45, 45)
        z = terrain_height(x, y)
        bpy.ops.mesh.primitive_ico_sphere_add(
            subdivisions=1, radius=random.uniform(0.45, 0.9),
            location=(x, y, z + 0.35)
        )
        obj = bpy.context.object
        obj.name = "MW520_ForestBush"
        obj.data.materials.append(GRASS)
        link_object(obj, COLLECTIONS["Vegetation"])

    for _ in range(CONFIG["grass_count"]):
        x, y = random.uniform(-48, 48), random.uniform(-48, 48)
        z = terrain_height(x, y)
        add_cone(
            "MW520_GrassClump", (x, y, z + 0.16),
            0.10, random.uniform(0.2, 0.45),
            GRASS, COLLECTIONS["Vegetation"], 5
        )


def create_lake():
    z = terrain_height(0, 0) - 0.12
    bpy.ops.mesh.primitive_circle_add(
        vertices=64, radius=CONFIG["lake_radius"],
        fill_type="NGON", location=(0, 0, z)
    )
    lake = bpy.context.object
    lake.name = "MW520_ForestLake"
    lake.data.materials.append(WATER)
    link_object(lake, COLLECTIONS["Terrain"])
    return lake


def create_lighting_camera():
    bpy.ops.object.light_add(type="SUN", location=(0, 0, 35))
    sun = bpy.context.object
    sun.name = "MW520_MainSun"
    sun.data.energy = 2.0
    sun.rotation_euler = (
        math.radians(25), math.radians(-20), math.radians(-30)
    )
    link_object(sun, COLLECTIONS["Lighting"])

    world = bpy.context.scene.world
    if world is None:
        world = bpy.data.worlds.new("MW520_World")
        bpy.context.scene.world = world
    world.color = (0.08, 0.08, 0.08)

    bpy.ops.object.camera_add(location=(65, -75, 55))
    camera = bpy.context.object
    camera.name = "MW520_EnvironmentCamera"
    direction = Vector((0, 0, 0)) - camera.location
    camera.rotation_euler = direction.to_track_quat("-Z", "Y").to_euler()
    camera.data.lens = 35
    bpy.context.scene.camera = camera
    link_object(camera, COLLECTIONS["Lighting"])


def mesh_objects():
    result = []
    for name in ("Terrain", "Vegetation", "Rocks"):
        result.extend(
            obj for obj in COLLECTIONS[name].all_objects
            if obj.type == "MESH"
        )
    return list(dict.fromkeys(result))


def smart_uv(obj):
    if obj.type != "MESH" or len(obj.data.polygons) == 0:
        return False
    if obj.data.uv_layers:
        return True
    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj
    try:
        bpy.ops.object.mode_set(mode="EDIT")
        bpy.ops.mesh.select_all(action="SELECT")
        bpy.ops.uv.smart_project(
            angle_limit=math.radians(66),
            island_margin=0.02
        )
        bpy.ops.object.mode_set(mode="OBJECT")
        return bool(obj.data.uv_layers)
    except Exception as exc:
        try:
            bpy.ops.object.mode_set(mode="OBJECT")
        except Exception:
            pass
        REPORT["warnings"].append("UV unwrap failed for " + obj.name + ": " + str(exc))
        return False


def generate_uvs(objects):
    passed = 0
    for obj in objects:
        if smart_uv(obj):
            passed += 1
    log_check("uv0_generated", passed == len(objects),
              str(passed) + "/" + str(len(objects)) + " mesh objects have UV layers")


def duplicate_lod(source, level, ratio):
    duplicate = source.copy()
    duplicate.data = source.data.copy()
    duplicate.name = source.name + "_LOD" + str(level)
    COLLECTIONS["LOD" + str(level)].objects.link(duplicate)

    modifier = duplicate.modifiers.new("MW_Decimate_LOD", "DECIMATE")
    modifier.ratio = ratio
    try:
        depsgraph = bpy.context.evaluated_depsgraph_get()
        evaluated = duplicate.evaluated_get(depsgraph)
        new_mesh = bpy.data.meshes.new_from_object(
            evaluated, depsgraph=depsgraph
        )
        old_mesh = duplicate.data
        duplicate.modifiers.clear()
        duplicate.data = new_mesh
        if old_mesh.users == 0:
            bpy.data.meshes.remove(old_mesh)
        return duplicate
    except Exception as exc:
        REPORT["warnings"].append(
            "LOD generation failed for " + source.name + ": " + str(exc)
        )
        bpy.data.objects.remove(duplicate, do_unlink=True)
        return None


def generate_lods(objects):
    if not CONFIG["make_lods"]:
        log_check("lod_generation", False, "Disabled by configuration")
        return
    made = 0
    for obj in objects:
        if obj.name.startswith("MW520_Forest_Terrain") or obj.name.startswith("MW520_ForestLake"):
            continue
        if duplicate_lod(obj, 1, 0.5):
            made += 1
        if duplicate_lod(obj, 2, 0.22):
            made += 1
    log_check("lod_generation", made > 0, "LOD meshes created: " + str(made))


def create_collision_helpers(objects):
    if not CONFIG["make_collision"]:
        return
    made = 0
    for obj in objects:
        if obj.name.startswith("MW520_Forest_Terrain"):
            continue
        if obj.name.endswith("_LOD1") or obj.name.endswith("_LOD2"):
            continue
        bpy.context.view_layer.update()
        dims = obj.dimensions
        if max(dims) <= 0:
            continue
        bpy.ops.mesh.primitive_cube_add(size=1, location=obj.location)
        collider = bpy.context.object
        collider.name = obj.name + "_COL"
        collider.dimensions = (
            max(dims.x, 0.2), max(dims.y, 0.2), max(dims.z, 0.2)
        )
        bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
        collider.display_type = "WIRE"
        collider.hide_render = True
        collider["mw_collision_helper"] = True
        link_object(collider, COLLECTIONS["Collision"])
        made += 1
    log_check("collision_helpers", made > 0, "Box helpers created: " + str(made))


def create_navigation_helper():
    if not CONFIG["make_navigation_helper"]:
        return
    bpy.ops.mesh.primitive_plane_add(
        size=CONFIG["terrain_size"], location=(0, 0, -5.0)
    )
    nav = bpy.context.object
    nav.name = "MW520_Navigation_Reference"
    nav.display_type = "WIRE"
    nav.hide_render = True
    nav["mw_navigation_helper"] = True
    link_object(nav, COLLECTIONS["Navigation"])
    log_check("navigation_helper", True, "Reference plane created; not a baked navmesh")


def validate_scene(objects):
    mesh_count = len(objects)
    uv_missing = [obj.name for obj in objects if not obj.data.uv_layers]
    uv_out_of_bounds = []
    for obj in objects:
        if obj.type != "MESH" or not obj.data.uv_layers:
            continue
        uv_layer = obj.data.uv_layers.active or obj.data.uv_layers[0]
        if any(
            uv.x < -1e-5 or uv.x > 1.00001
            or uv.y < -1e-5 or uv.y > 1.00001
            for uv in (item.uv for item in uv_layer.data)
        ):
            uv_out_of_bounds.append(obj.name)
    bad_scale = [
        obj.name for obj in objects
        if obj.type == "MESH" and any(abs(v - 1.0) > 0.001 for v in obj.scale)
    ]
    log_check("mesh_objects_present", mesh_count > 0, str(mesh_count) + " mesh objects")
    log_check("uv_layers_present", len(uv_missing) == 0,
              "Missing UV: " + ", ".join(uv_missing[:20]))
    log_check("uv_0_1_bounds", len(uv_out_of_bounds) == 0,
              "UV coordinates outside 0-1: " + ", ".join(uv_out_of_bounds[:20]))
    if bad_scale:
        REPORT["warnings"].append(
            "Non-applied object scale remains on: " + ", ".join(bad_scale[:20])
        )
    REPORT["warnings"].append(
        "Navigation object is a reference plane, not a baked Unity NavMesh."
    )
    REPORT["warnings"].append(
        "Materials are procedural Blender materials; Unity texture baking is not implemented."
    )


def export_fbx(objects, output_dir):
    if not CONFIG["export_fbx"]:
        REPORT["exports"]["fbx"] = "disabled"
        return
    lod_objects = []
    for level in (1, 2):
        lod_objects.extend(COLLECTIONS["LOD" + str(level)].all_objects)
    export_objects = [
        obj for obj in list(objects) + lod_objects
        if obj.type == "MESH" and not obj.get("mw_collision_helper", False)
    ]
    if not export_objects:
        REPORT["errors"].append("No mesh objects available for FBX export.")
        return
    bpy.ops.object.select_all(action="DESELECT")
    for obj in export_objects:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = export_objects[0]
    path = os.path.join(output_dir, "MYSTERY_WORLDS_Environment_V5_20.fbx")
    try:
        bpy.ops.export_scene.fbx(
            filepath=path,
            use_selection=True,
            object_types={"MESH"},
            apply_unit_scale=True,
            bake_space_transform=False,
            mesh_smooth_type="FACE",
            add_leaf_bones=False,
            path_mode="AUTO"
        )
        REPORT["exports"]["fbx"] = path
        log_check("fbx_export", os.path.isfile(path), path)

        helper_objects = []
        for helper_collection in ("Collision", "Navigation"):
            helper_objects.extend(
                obj for obj in COLLECTIONS[helper_collection].all_objects
                if obj.type == "MESH"
            )
        if helper_objects:
            bpy.ops.object.select_all(action="DESELECT")
            for obj in helper_objects:
                obj.select_set(True)
            bpy.context.view_layer.objects.active = helper_objects[0]
            helper_path = os.path.join(
                output_dir, "MYSTERY_WORLDS_V5_20_Collision_Navigation.fbx"
            )
            bpy.ops.export_scene.fbx(
                filepath=helper_path,
                use_selection=True,
                object_types={"MESH"},
                apply_unit_scale=True,
                bake_space_transform=False,
                mesh_smooth_type="OFF",
                add_leaf_bones=False,
                path_mode="AUTO"
            )
            REPORT["exports"]["helper_fbx"] = helper_path
            log_check("helper_fbx_export", os.path.isfile(helper_path), helper_path)
    except Exception as exc:
        REPORT["errors"].append("FBX export failed: " + str(exc))
        REPORT["exports"]["fbx"] = "FAILED"


def save_reports(output_dir, objects):
    total_faces = sum(len(obj.data.polygons) for obj in objects if obj.type == "MESH")
    REPORT["mesh_object_count"] = len(objects)
    REPORT["total_polygon_count"] = total_faces
    REPORT["unit_system"] = "METRIC"
    REPORT["unit_scale_length"] = bpy.context.scene.unit_settings.scale_length
    REPORT["texture_baking"] = "NOT_IMPLEMENTED"
    REPORT["unity_runtime_validation"] = "NOT_PERFORMED"
    REPORT["mobile_performance_validation"] = "NOT_PERFORMED"
    REPORT["production_ready"] = False

    report_path = os.path.join(output_dir, "MYSTERY_WORLDS_V5_20_validation.json")
    manifest_path = os.path.join(output_dir, "MYSTERY_WORLDS_V5_20_manifest.json")
    REPORT["exports"]["validation_report"] = report_path
    REPORT["exports"]["manifest"] = manifest_path
    with open(report_path, "w", encoding="utf-8") as handle:
        json.dump(REPORT, handle, indent=2)

    manifest = {
        "project": PROJECT,
        "version": VERSION,
        "seed": SEED,
        "mesh_objects": len(objects),
        "polygon_count": total_faces,
        "fbx": REPORT["exports"].get("fbx", "not exported"),
        "blend_file": bpy.data.filepath or "unsaved",
        "production_ready": False,
        "limitations": [
            "Texture baking not implemented",
            "Unity import/runtime not tested",
            "Navigation helper is not a baked NavMesh",
            "Mobile performance not measured",
            "Not a Thornmaw production character asset"
        ]
    }
    with open(manifest_path, "w", encoding="utf-8") as handle:
        json.dump(manifest, handle, indent=2)


def configure_scene():
    scene = bpy.context.scene
    scene.unit_settings.system = "METRIC"
    scene.unit_settings.scale_length = 1.0
    engines = {item.identifier for item in scene.bl_rna.properties["render"].fixed_type.properties["engine"].enum_items}
    if "BLENDER_EEVEE_NEXT" in engines:
        scene.render.engine = "BLENDER_EEVEE_NEXT"
    elif "BLENDER_EEVEE" in engines:
        scene.render.engine = "BLENDER_EEVEE"
    else:
        raise RuntimeError("No supported Eevee engine: " + ", ".join(sorted(engines)))
    scene.render.resolution_x = 1280
    scene.render.resolution_y = 720
    scene.render.resolution_percentage = 100
    scene.render.image_settings.file_format = "PNG"


def load_seed_argument():
    """Load the explicit .blend seed passed after Blender's -- separator."""
    args = sys.argv
    if "--" not in args:
        raise RuntimeError("Missing --seed=<path> argument after Blender --")
    script_args = args[args.index("--") + 1:]
    seed_arg = next((arg for arg in script_args if arg.startswith("--seed=")), None)
    if not seed_arg:
        raise RuntimeError("Missing required --seed=<path> argument")
    seed_path = os.path.abspath(seed_arg.split("=", 1)[1])
    if not os.path.isfile(seed_path) or os.path.getsize(seed_path) == 0:
        raise RuntimeError("Seed .blend is missing or empty: " + seed_path)
    print("SEED_BLEND_INPUT:", seed_path)
    bpy.ops.wm.open_mainfile(filepath=seed_path)
    if not bpy.data.filepath or os.path.abspath(bpy.data.filepath) != seed_path:
        raise RuntimeError("Seed .blend did not become the active file")
    print("SEED_BLEND_OPENED:", bpy.data.filepath)


def main():
    print("=" * 60)
    print(PROJECT, "V" + VERSION, "starting")
    print("=" * 60)

    load_seed_argument()
    initialize_materials()
    configure_scene()
    setup_collections()

    terrain = create_terrain()
    generate_trees()
    generate_rocks()
    generate_bushes_and_grass()
    create_lake()
    create_lighting_camera()

    base_objects = mesh_objects()
    if CONFIG["apply_smart_uv"]:
        generate_uvs(base_objects)

    if CONFIG["make_lods"]:
        generate_lods(base_objects)
    if CONFIG["make_collision"]:
        create_collision_helpers(base_objects)
    if CONFIG["make_navigation_helper"]:
        create_navigation_helper()

    validate_scene(base_objects)

    scene = bpy.context.scene
    scene["MW_PROJECT"] = PROJECT
    scene["MW_VERSION"] = VERSION
    scene["MW_PRODUCTION_READY"] = False
    scene["MW_UNITY_VALIDATED"] = False

    blend_dir = os.path.dirname(bpy.data.filepath) if bpy.data.filepath else os.getcwd()
    output_dir = os.path.join(blend_dir, "MW_V520_Output")
    os.makedirs(output_dir, exist_ok=True)

    export_fbx(base_objects, output_dir)

    blend_path = os.path.join(output_dir, "MYSTERY_WORLDS_Environment_V5_20.blend")
    try:
        bpy.ops.wm.save_as_mainfile(filepath=blend_path)
        REPORT["exports"]["blend"] = blend_path
    except Exception as exc:
        REPORT["errors"].append("Blend save failed: " + str(exc))

    save_reports(output_dir, base_objects)

    print("V5.20 generation finished. Review validation JSON and Blender output.")
    print("Production ready:", REPORT["production_ready"])
    print("Warnings:", len(REPORT["warnings"]), "Errors:", len(REPORT["errors"]))


if __name__ == "__main__":
    try:
        main()
    except Exception:
        REPORT["errors"].append(traceback.format_exc())
        print(traceback.format_exc())
        raise

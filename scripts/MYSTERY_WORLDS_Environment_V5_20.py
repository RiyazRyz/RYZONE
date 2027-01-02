

import bpy
import math
import random
from mathutils import Vector

# ============================================================
# MYSTERY WORLDS - Environment Generator V5.20
# Blender 5.x
# Original procedural environment starter
# ============================================================

VERSION = "5.20"
PROJECT = "MYSTERY WORLDS"
SEED = 520

random.seed(SEED)

# ------------------------------------------------------------
# Configuration
# ------------------------------------------------------------

CONFIG = {
    "terrain_size": 100,
    "terrain_resolution": 100,
    "tree_count": 65,
    "rock_count": 45,
    "bush_count": 55,
    "grass_count": 250,
    "lake_radius": 12,
}

# ------------------------------------------------------------
# Collections
# ------------------------------------------------------------

def get_collection(name):
    collection = bpy.data.collections.get(name)

    if collection is None:
        collection = bpy.data.collections.new(name)
        bpy.context.scene.collection.children.link(collection)

    return collection


TERRAIN = get_collection("Terrain")
VEGETATION = get_collection("Vegetation")
ROCKS = get_collection("Rocks")
WILDLIFE = get_collection("Wildlife")
LIGHTING = get_collection("Lighting")
UNITY = get_collection("UnityExport")


def move_to_collection(obj, collection):
    for old_collection in list(obj.users_collection):
        old_collection.objects.unlink(obj)

    collection.objects.link(obj)


# ------------------------------------------------------------
# Materials
# ------------------------------------------------------------

def make_material(name, color, roughness=0.8):
    material = bpy.data.materials.get(name)

    if material is None:
        material = bpy.data.materials.new(name)

    material.diffuse_color = (*color, 1)
    material.use_nodes = True

    bsdf = material.node_tree.nodes.get("Principled BSDF")

    if bsdf:
        bsdf.inputs["Base Color"].default_value = (*color, 1)
        bsdf.inputs["Roughness"].default_value = roughness

    return material


SOIL = make_material(
    "MW_Muddy_Earth",
    (0.16, 0.105, 0.055)
)

GRASS = make_material(
    "MW_Natural_Green",
    (0.055, 0.22, 0.045)
)

LEAF = make_material(
    "MW_Forest_Leaves",
    (0.025, 0.16, 0.035)
)

BARK = make_material(
    "MW_Dark_Bark",
    (0.12, 0.065, 0.03)
)

STONE = make_material(
    "MW_Rock",
    (0.22, 0.24, 0.22)
)

WATER = make_material(
    "MW_Lake_Water",
    (0.025, 0.19, 0.24),
    0.2
)


# ------------------------------------------------------------
# Terrain
# ------------------------------------------------------------

def terrain_height(x, y):
    return (
        math.sin(x * 0.09) * 1.4
        + math.cos(y * 0.08) * 1.2
        + math.sin((x + y) * 0.045) * 1.8
    )


def create_terrain():
    size = CONFIG["terrain_size"]
    resolution = CONFIG["terrain_resolution"]

    vertices = []
    faces = []

    for row in range(resolution + 1):
        for col in range(resolution + 1):

            x = (col / resolution - 0.5) * size
            y = (row / resolution - 0.5) * size

            z = terrain_height(x, y)

            vertices.append((x, y, z))

    for row in range(resolution):
        for col in range(resolution):

            a = row * (resolution + 1) + col
            b = a + 1
            c = a + resolution + 2
            d = a + resolution + 1

            faces.append((a, b, c, d))

    mesh = bpy.data.meshes.new("MW_TerrainMesh")
    mesh.from_pydata(vertices, [], faces)
    mesh.update()

    obj = bpy.data.objects.new("MW_Forest_Terrain", mesh)
    TERRAIN.objects.link(obj)

    obj.data.materials.append(SOIL)

    for polygon in mesh.polygons:
        polygon.use_smooth = True

    return obj


# ------------------------------------------------------------
# Trees
# ------------------------------------------------------------

def create_tree(location, scale=1.0):

    x, y, z = location

    bpy.ops.mesh.primitive_cylinder_add(
        vertices=10,
        radius=0.35 * scale,
        depth=4.5 * scale,
        location=(x, y, z + 2.25 * scale)
    )

    trunk = bpy.context.object
    trunk.name = "MW_Tree_Trunk"
    trunk.data.materials.append(BARK)
    move_to_collection(trunk, VEGETATION)

    for level in range(3):

        radius = (2.2 - level * 0.4) * scale
        height = (5.2 + level * 1.1) * scale

        bpy.ops.mesh.primitive_cone_add(
            vertices=12,
            radius1=radius,
            radius2=0,
            depth=height,
            location=(
                x,
                y,
                z + 4.0 * scale + level * 1.2 * scale
            )
        )

        leaves = bpy.context.object
        leaves.name = "MW_Tree_Canopy"
        leaves.data.materials.append(LEAF)

        move_to_collection(leaves, VEGETATION)


def generate_trees():

    for _ in range(CONFIG["tree_count"]):

        x = random.uniform(-45, 45)
        y = random.uniform(-45, 45)

        if x * x + y * y < 18 * 18:
            continue

        z = terrain_height(x, y)

        create_tree(
            (x, y, z),
            random.uniform(0.75, 1.35)
        )


# ------------------------------------------------------------
# Rocks
# ------------------------------------------------------------

def create_rock(location, scale):

    bpy.ops.mesh.primitive_ico_sphere_add(
        subdivisions=2,
        radius=scale,
        location=location
    )

    rock = bpy.context.object
    rock.name = "MW_Forest_Rock"

    rock.scale.z = random.uniform(0.6, 1.2)
    rock.scale.x = random.uniform(0.8, 1.3)

    rock.data.materials.append(STONE)

    move_to_collection(rock, ROCKS)


def generate_rocks():

    for _ in range(CONFIG["rock_count"]):

        x = random.uniform(-47, 47)
        y = random.uniform(-47, 47)
        z = terrain_height(x, y)

        create_rock(
            (x, y, z + 0.4),
            random.uniform(0.5, 2.0)
        )


# ------------------------------------------------------------
# Bushes and Grass
# ------------------------------------------------------------

def generate_bushes():

    for _ in range(CONFIG["bush_count"]):

        x = random.uniform(-45, 45)
        y = random.uniform(-45, 45)
        z = terrain_height(x, y)

        bpy.ops.mesh.primitive_ico_sphere_add(
            subdivisions=1,
            radius=random.uniform(0.5, 1.1),
            location=(x, y, z + 0.5)
        )

        bush = bpy.context.object
        bush.name = "MW_Forest_Bush"
        bush.data.materials.append(GRASS)

        move_to_collection(bush, VEGETATION)


def generate_grass():

    for _ in range(CONFIG["grass_count"]):

        x = random.uniform(-48, 48)
        y = random.uniform(-48, 48)
        z = terrain_height(x, y)

        bpy.ops.mesh.primitive_cone_add(
            vertices=5,
            radius1=0.12,
            radius2=0,
            depth=random.uniform(0.25, 0.65),
            location=(x, y, z + 0.2)
        )

        grass = bpy.context.object
        grass.name = "MW_Grass"

        grass.data.materials.append(GRASS)

        move_to_collection(grass, VEGETATION)


# ------------------------------------------------------------
# Lake
# ------------------------------------------------------------

def create_lake():

    radius = CONFIG["lake_radius"]

    x = 0
    y = 0
    z = terrain_height(x, y) - 0.15

    bpy.ops.mesh.primitive_circle_add(
        vertices=64,
        radius=radius,
        fill_type="NGON",
        location=(x, y, z)
    )

    lake = bpy.context.object
    lake.name = "MW_Forest_Lake"

    lake.data.materials.append(WATER)

    move_to_collection(lake, TERRAIN)


# ------------------------------------------------------------
# Lighting
# ------------------------------------------------------------

def create_lighting():

    bpy.ops.object.light_add(
        type="SUN",
        location=(0, 0, 35)
    )

    sun = bpy.context.object
    sun.name = "MW_Main_Sun"
    sun.data.energy = 2.0
    sun.rotation_euler = (
        math.radians(25),
        math.radians(-20),
        math.radians(-30)
    )

    move_to_collection(sun, LIGHTING)

    bpy.context.scene.world.color = (
        0.08,
        0.08,
        0.08
    )


# ------------------------------------------------------------
# Camera
# ------------------------------------------------------------

def create_camera():

    bpy.ops.object.camera_add(
        location=(65, -75, 55)
    )

    camera = bpy.context.object
    camera.name = "MW_Environment_Camera"

    direction = Vector((0, 0, 0)) - camera.location
    camera.rotation_euler = direction.to_track_quat(
        "-Z", "Y"
    ).to_euler()

    camera.data.lens = 35

    bpy.context.scene.camera = camera

    move_to_collection(camera, UNITY)


# ------------------------------------------------------------
# Scene setup
# ------------------------------------------------------------

def configure_scene():

    scene = bpy.context.scene

    scene.render.engine = "CYCLES"
    scene.cycles.samples = 16

    scene.render.resolution_x = 1280
    scene.render.resolution_y = 720
    scene.render.resolution_percentage = 100

    scene.unit_settings.system = "METRIC"

    scene.render.image_settings.file_format = "PNG"


# ------------------------------------------------------------
# Main
# ------------------------------------------------------------

def main():

    print("=" * 55)
    print(PROJECT, "VERSION", VERSION)
    print("Starting environment generation")
    print("=" * 55)

    configure_scene()

    create_terrain()
    generate_trees()
    generate_rocks()
    generate_bushes()
    generate_grass()

    create_lake()
    create_lighting()
    create_camera()

    bpy.context.scene["MW_VERSION"] = VERSION
    bpy.context.scene["MW_PROJECT"] = PROJECT
    bpy.context.scene["MW_PRODUCTION_READY"] = False

    print("Environment generation completed.")
    print("This is a procedural starter, not a production asset.")
    print("Unity export and validation are still pending.")


if __name__ == "__main__":
    main()

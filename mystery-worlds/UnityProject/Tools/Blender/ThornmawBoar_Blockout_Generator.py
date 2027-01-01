# Blender Python — Thornmaw Boar original base-mesh generator
# Run in Blender 4.x: blender --background --python this_file.py
# Output: Assets/MysteryWorlds/Art/Characters/ThornmawBoar/ThornmawBoar_Blockout.glb
#
# IMPORTANT: This creates an ORIGINAL, editable greybox/base-mesh assembly.
# It is NOT a finished HD sculpt, retopology, production rig, or animation set.
# A character artist must sculpt/refine anatomy, retopologize, UV unwrap,
# bake PBR maps, rig, animate, and review it in Unity before production use.

import bpy
import math
from pathlib import Path
from mathutils import Vector

# Export into the isolated Unity blockout staging folder by default.
# The batch exporter can override this single path declaration safely.
EXPORT_PATH = str(
    Path(__file__).resolve().parents[2]
    / "Assets" / "MysteryWorlds" / "Art" / "BlockoutImports"
    / "ThornmawBoar_Blockout.glb"
)

# Start clean in this generated Blender scene only.
bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete(use_global=False)

def material(name, color, roughness=0.78, metallic=0.0):
    mat = bpy.data.materials.new(name)
    mat.diffuse_color = (*color, 1.0)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = (*color, 1.0)
    bsdf.inputs["Roughness"].default_value = roughness
    bsdf.inputs["Metallic"].default_value = metallic
    return mat

fur = material("Thornmaw | dark umber bristle base", (0.16, 0.095, 0.055))
fur_light = material("Thornmaw | shoulder bristle variation", (0.28, 0.17, 0.09))
keratin = material("Thornmaw | natural keratin", (0.38, 0.29, 0.17), 0.42)
hoof = material("Thornmaw | hoof", (0.075, 0.065, 0.052), 0.52)
eye = material("Thornmaw | eye", (0.025, 0.018, 0.012), 0.22)

def uv(name, loc, scale, mat, segments=24, rings=16):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=segments, ring_count=rings, location=loc)
    obj = bpy.context.object
    obj.name = name
    obj.scale = scale
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    obj.data.materials.append(mat)
    for p in obj.data.polygons:
        p.use_smooth = True
    return obj

def cone_between(name, start, end, radius1, radius2, mat, vertices=12):
    a, b = Vector(start), Vector(end)
    direction = b - a
    mid = (a + b) * 0.5
    bpy.ops.mesh.primitive_cone_add(vertices=vertices, radius1=radius1, radius2=radius2,
                                   depth=direction.length, location=mid)
    obj = bpy.context.object
    obj.name = name
    obj.rotation_mode = 'QUATERNION'
    obj.rotation_quaternion = direction.to_track_quat('Z', 'Y')
    obj.data.materials.append(mat)
    for p in obj.data.polygons:
        p.use_smooth = True
    return obj

# Coordinates: X = forward, Y = left/right, Z = up. Approx. 2.1 m tall at shoulder.
uv("Body | heavy barrel torso", (-0.12, 0, 1.18), (1.12, 0.48, 0.62), fur, 40, 24)
uv("Chest | muscular shoulder mass", (0.58, 0, 1.27), (0.62, 0.54, 0.68), fur_light, 36, 24)
uv("Neck | sloped head connection", (0.92, 0, 1.40), (0.48, 0.43, 0.48), fur, 32, 20)
uv("Head | broad boar skull", (1.18, 0, 1.43), (0.48, 0.38, 0.39), fur_light, 32, 20)
uv("Muzzle | tapered snout", (1.55, 0, 1.28), (0.38, 0.27, 0.22), fur, 32, 20)
uv("Nose | dark nose pad", (1.84, 0, 1.31), (0.11, 0.22, 0.16), hoof, 24, 16)

# Ears, eyes, and tusks mirrored on both sides.
for side in (-1, 1):
    uv("Ear", (1.02, side*0.31, 1.77), (0.13, 0.09, 0.25), fur_light, 20, 12)
    uv("Eye", (1.36, side*0.335, 1.53), (0.065, 0.035, 0.07), eye, 20, 12)
    cone_between("Tusks | curved keratin base", (1.43, side*0.27, 1.17),
                 (1.62, side*0.30, 1.43), 0.095, 0.018, keratin, 16)

# Four sturdy legs with split-looking hoof blocks.
for x, label in [(-0.78, "rear"), (0.60, "front")]:
    for side in (-1, 1):
        y = side * 0.30
        uv("Leg | " + label, (x, y, 0.52), (0.19, 0.17, 0.48), fur_light, 20, 16)
        uv("Hoof", (x+0.025, y, 0.13), (0.20, 0.18, 0.14), hoof, 20, 12)

# Tail, short and natural.
cone_between("Tail", (-1.12, 0, 1.35), (-1.42, 0, 1.19), 0.055, 0.018, fur_light, 12)

# Distinctive original keratin ridge: a row of swept-back thorn-like growths.
# They are natural keratin forms, not metal armour or weapons.
for i in range(9):
    x = 0.78 - i * 0.22
    z = 1.88 - 0.10 * abs(i-3)
    cone_between("Keratin ridge thorn %02d" % (i+1),
                 (x, 0, z-0.12), (x-0.12, 0, z+0.18),
                 0.105 if i < 5 else 0.075, 0.012, keratin, 10)

# Coarse bristle tufts along upper shoulder/back silhouette.
for i in range(13):
    x = 0.55 - i * 0.17
    z = 1.73 + 0.07 * math.sin(i * 0.7)
    for side in (-1, 1):
        cone_between("Bristle tuft",
                     (x, side*0.20, z), (x-0.10, side*0.22, z+0.17),
                     0.045, 0.008, fur_light, 8)

# Apply transforms and set origin sensibly for later rigging.
for obj in list(bpy.context.scene.objects):
    if obj.type == 'MESH':
        obj.location.x -= 0.15
        obj.select_set(True)
        bpy.context.view_layer.objects.active = obj
        bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
        obj.select_set(False)

# Group objects under a clearly named collection.
collection = bpy.data.collections.new("ThornmawBoar_Blockout")
bpy.context.scene.collection.children.link(collection)
for obj in list(bpy.context.scene.objects):
    if obj.name not in collection.objects:
        for old in list(obj.users_collection):
            old.objects.unlink(obj)
        collection.objects.link(obj)

# Export a GLB base-mesh assembly for inspection/import.
Path(EXPORT_PATH).parent.mkdir(parents=True, exist_ok=True)
out_path = EXPORT_PATH
bpy.ops.object.select_all(action='DESELECT')
for obj in collection.objects:
    obj.select_set(True)
bpy.context.view_layer.objects.active = next(iter(collection.objects))
bpy.ops.export_scene.gltf(filepath=out_path, export_format='GLB', use_selection=True)
print("Exported original Thornmaw Boar blockout:", out_path)

"""MYSTERY WORLDS — Stonehide Bear original Blender blockout generator.

Run in Blender 4.x. Exports StonehideBear_Blockout.glb beside this script.
This is a proportion/silhouette blockout, not a finished sculpt, production
topology, UV/PBR set, rig, animation package, or Unity-ready prefab.
"""
import bpy
from pathlib import Path
import math
from mathutils import Vector

CREATURE = "StonehideBear"
COLLECTION_NAME = "MW_StonehideBear_Blockout"
EXPORT_PATH = str(Path(__file__).resolve().parents[2] / "Assets" / "MysteryWorlds" / "Art" / "BlockoutImports" / "StonehideBear_Blockout.glb")

# Re-runs remove only objects owned by this generator.
for obj in list(bpy.data.objects):
    if obj.get("mw_generator") == CREATURE:
        bpy.data.objects.remove(obj, do_unlink=True)

collection = bpy.data.collections.get(COLLECTION_NAME)
if collection is None:
    collection = bpy.data.collections.new(COLLECTION_NAME)
    bpy.context.scene.collection.children.link(collection)

def finish(obj, name, mat):
    obj.name = name
    obj["mw_generator"] = CREATURE
    for old in list(obj.users_collection):
        old.objects.unlink(obj)
    collection.objects.link(obj)
    if mat:
        obj.data.materials.append(mat)
    return obj

def material(name, color, roughness=0.82):
    mat = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    mat.diffuse_color = (*color, 1)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = (*color, 1)
    bsdf.inputs["Roughness"].default_value = roughness
    return mat

fur = material("SHB_EarthBrown_Fur_Blockout", (0.16, 0.075, 0.035))
fur_light = material("SHB_WarmClay_Muzzle_Blockout", (0.30, 0.16, 0.085))
plate = material("SHB_MutedGranite_Plates_Blockout", (0.24, 0.25, 0.23), 0.9)
plate_edge = material("SHB_WornClayPlateEdges_Blockout", (0.34, 0.23, 0.15))
claw = material("SHB_BluntDarkClaws_Blockout", (0.12, 0.10, 0.075))
eye = material("SHB_SubtleAmberEyes_Blockout", (0.38, 0.19, 0.045), 0.4)

def sphere(name, loc, scale, mat, segments=24, rings=16):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=segments, ring_count=rings, location=loc)
    obj = bpy.context.object
    obj.scale = scale
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    for face in obj.data.polygons:
        face.use_smooth = True
    return finish(obj, name, mat)

def tapered_form(name, a, b, r1, r2, mat, vertices=16):
    start, end = Vector(a), Vector(b)
    delta = end - start
    bpy.ops.mesh.primitive_cone_add(vertices=vertices, radius1=r1, radius2=r2,
                                    depth=delta.length, location=(start + end) * 0.5)
    obj = bpy.context.object
    obj.rotation_mode = "QUATERNION"
    obj.rotation_quaternion = delta.to_track_quat("Z", "Y")
    return finish(obj, name, mat)

# Side view faces +X. Broad chest and shoulder hump, deep barrel torso,
# powerful hindquarters, short neck and low stable centre of mass.
sphere("SHB_BarrelTorso", (-0.05, 0, 1.22), (1.05, 0.55, 0.63), fur, 32, 20)
sphere("SHB_BroadShoulderMass", (0.62, 0, 1.39), (0.72, 0.66, 0.78), fur, 32, 20)
sphere("SHB_HindquarterMass", (-0.78, 0, 1.23), (0.62, 0.58, 0.62), fur, 28, 18)
sphere("SHB_ShortWeightBearingNeck", (1.03, 0, 1.48), (0.46, 0.48, 0.54), fur, 28, 18)

# Broad bear-like head, compact muzzle, rounded ears and readable jaw.
sphere("SHB_BroadHead", (1.35, 0, 1.70), (0.48, 0.43, 0.42), fur, 28, 18)
sphere("SHB_Muzzle", (1.72, 0, 1.54), (0.32, 0.30, 0.23), fur_light, 24, 16)
sphere("SHB_Jaw", (1.62, 0, 1.37), (0.32, 0.29, 0.14), fur, 24, 14)
for side in (-1, 1):
    sphere("SHB_RoundedEar", (1.12, side*0.34, 2.03), (0.15, 0.12, 0.17), fur)
    sphere("SHB_EyeSocket", (1.52, side*0.355, 1.79), (0.10, 0.045, 0.075), claw, 16, 10)
    sphere("SHB_MutedAmberEye", (1.55, side*0.389, 1.80), (0.035, 0.018, 0.032), eye, 16, 10)

# Four weight-bearing limbs, with broad paws and separated toes.
limbs = [
    ("FrontNear", 0.66, -0.40), ("FrontFar", 0.66, 0.40),
    ("RearNear", -0.78, -0.40), ("RearFar", -0.78, 0.40)
]
for label, x, y in limbs:
    front = label.startswith("Front")
    shoulder_z = 1.28 if front else 1.12
    sphere("SHB_" + label + "_Upper", (x, y, shoulder_z), (0.34, 0.25, 0.48 if front else 0.43), fur)
    sphere("SHB_" + label + "_Lower", (x+0.03, y, 0.52), (0.23, 0.20, 0.42), fur)
    sphere("SHB_" + label + "_Paw", (x+0.16, y, 0.22), (0.34, 0.25, 0.18), fur_light)
    for toe in range(3):
        ty = y + (toe-1)*0.135
        sphere("SHB_" + label + "_Toe_%d" % toe, (x+0.39, ty, 0.18),
               (0.13, 0.075, 0.095), fur_light, 16, 10)
        tapered_form("SHB_" + label + "_BluntClaw_%d" % toe,
                     (x+0.46, ty, 0.17), (x+0.58, ty, 0.135),
                     0.055, 0.012, claw, 10)

# Irregular overlapping mineralized keratin plates concentrated on shoulder
# ridge and upper back. Rounded ellipsoids avoid spikes or armour-shell look.
plate_rows = [
    (0.92, 1.93, 0.31), (0.48, 2.02, 0.34), (0.02, 1.98, 0.32),
    (-0.38, 1.88, 0.27), (-0.75, 1.72, 0.22)
]
for row, (x, z, width) in enumerate(plate_rows):
    for side in (-1, 0, 1):
        y = side * width * 0.68
        sphere("SHB_StonehidePlate_R%d_S%d" % (row, side),
               (x, y, z - abs(side)*0.08),
               (0.30 if row < 3 else 0.25, 0.22, 0.12),
               plate, 20, 12)
        # Small rounded worn edge cue; not a separate armour rim.
        if side != 0:
            sphere("SHB_WornPlateEdge", (x-0.08, y*1.05, z-0.13),
                   (0.16, 0.09, 0.045), plate_edge, 16, 10)

# Sparse fur-volume cues on cheeks and flanks; no expensive strand geometry.
for side in (-1, 1):
    for i in range(4):
        sphere("SHB_CheekFurMass", (1.05-i*0.10, side*(0.39+i*0.015), 1.52-i*0.04),
               (0.16, 0.10, 0.12), fur, 16, 10)

# Export only this generator's collection.
bpy.ops.object.select_all(action="DESELECT")
for obj in collection.objects:
    obj.select_set(True)
bpy.context.view_layer.objects.active = next(iter(collection.objects))
Path(EXPORT_PATH).parent.mkdir(parents=True, exist_ok=True)
Path(EXPORT_PATH).parent.mkdir(parents=True, exist_ok=True)
bpy.ops.export_scene.gltf(filepath=EXPORT_PATH, export_format="GLB", use_selection=True)
print("Exported original Stonehide Bear blockout:", EXPORT_PATH)
print("LIMITATION: silhouette blockout only; final continuous sculpt, UV/PBR, rig, ten clips and Unity QA remain.")

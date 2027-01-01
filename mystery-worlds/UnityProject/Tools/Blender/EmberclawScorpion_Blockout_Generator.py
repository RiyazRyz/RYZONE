"""MYSTERY WORLDS — Emberclaw Scorpion original Blender blockout generator.

Run in Blender 4.x. Exports EmberclawScorpion_Blockout.glb beside this script.
This is a proportion/silhouette blockout only, not production topology, UV/PBR
textures, a skinned rig, animation clips, VFX, or a Unity-ready prefab.
"""
import bpy
from pathlib import Path
import math
from mathutils import Vector

CREATURE = "EmberclawScorpion"
COLLECTION_NAME = "MW_EmberclawScorpion_Blockout"
EXPORT_PATH = str(Path(__file__).resolve().parents[2] / "Assets" / "MysteryWorlds" / "Art" / "BlockoutImports" / "EmberclawScorpion_Blockout.glb")

# Remove only objects owned by this generator; leave the user's scene intact.
for obj in list(bpy.data.objects):
    if obj.get("mw_generator") == CREATURE:
        bpy.data.objects.remove(obj, do_unlink=True)

collection = bpy.data.collections.get(COLLECTION_NAME)
if collection is None:
    collection = bpy.data.collections.new(COLLECTION_NAME)
    bpy.context.scene.collection.children.link(collection)

def mat(name, color, roughness=0.72, metallic=0.0, emission=0.0):
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    m.diffuse_color = (*color, 1.0)
    m.use_nodes = True
    bsdf = m.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = (*color, 1.0)
    bsdf.inputs["Roughness"].default_value = roughness
    bsdf.inputs["Metallic"].default_value = metallic
    if emission:
        if "Emission Color" in bsdf.inputs:
            bsdf.inputs["Emission Color"].default_value = (*color, 1.0)
            bsdf.inputs["Emission Strength"].default_value = emission
    return m

basalt = mat("EC_CharcoalBasalt_Blockout", (0.055, 0.075, 0.082), 0.82, 0.12)
plate = mat("EC_VolcanicGlassPlates_Blockout", (0.12, 0.16, 0.17), 0.48, 0.24)
copper = mat("EC_WarmCopperSeams_Blockout", (0.52, 0.19, 0.065), 0.38, 0.72)
amber = mat("EC_AmberCrystal_Blockout", (1.0, 0.24, 0.025), 0.24, 0.18, 1.8)
dark = mat("EC_DeepJoint_Blockout", (0.025, 0.035, 0.04), 0.76, 0.08)

def own(obj, name, material):
    obj.name = name
    obj["mw_generator"] = CREATURE
    for old in list(obj.users_collection):
        old.objects.unlink(obj)
    collection.objects.link(obj)
    if material:
        obj.data.materials.append(material)
    return obj

def ico(name, loc, scale, material, subdivisions=2):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=subdivisions, radius=1, location=loc)
    obj = bpy.context.object
    obj.scale = scale
    return own(obj, name, material)

def joint(name, a, b, radius, material, vertices=10):
    a, b = Vector(a), Vector(b)
    delta = b - a
    bpy.ops.mesh.primitive_cone_add(vertices=vertices, radius1=radius, radius2=radius*0.78,
                                    depth=delta.length, location=(a+b)*0.5)
    obj = bpy.context.object
    obj.rotation_mode = "QUATERNION"
    obj.rotation_quaternion = delta.to_track_quat("Z", "Y")
    return own(obj, name, material)

def curve_tube(name, points, radius, material):
    data = bpy.data.curves.new(name + "_Curve", "CURVE")
    data.dimensions = "3D"
    data.resolution_u = 12
    data.bevel_depth = radius
    data.bevel_resolution = 3
    spline = data.splines.new("BEZIER")
    spline.bezier_points.add(len(points)-1)
    for p, co in zip(spline.bezier_points, points):
        p.co = co
        p.handle_left_type = "AUTO"
        p.handle_right_type = "AUTO"
    obj = bpy.data.objects.new(name, data)
    collection.objects.link(obj)
    obj["mw_generator"] = CREATURE
    obj.data.materials.append(material)
    return obj

# Main axis: head/front is negative Y; tail arches behind the body.
ico("EC_Body_Core", (0, 0, 1.18), (0.88, 1.18, 0.48), basalt, 3)
ico("EC_Forward_Carapace", (0, -0.72, 1.38), (0.96, 0.72, 0.38), plate, 2)
ico("EC_Rear_Abdomen", (0, 0.68, 1.23), (0.72, 0.78, 0.43), basalt, 2)

# Overlapping angular volcanic-glass dorsal plates.
for i, (x, y, sx, sy) in enumerate([
    (-0.48,-0.68,0.42,0.38),(0.0,-0.78,0.46,0.42),(0.48,-0.68,0.42,0.38),
    (-0.43,-0.05,0.40,0.42),(0.0,0.05,0.46,0.48),(0.43,-0.05,0.40,0.42),
    (-0.30,0.62,0.34,0.35),(0.30,0.62,0.34,0.35)]):
    p = ico("EC_Dorsal_Plate_%02d" % i, (x,y,1.66), (sx,sy,0.18), plate, 1)
    p.rotation_euler[1] = -0.16 if x < 0 else 0.16
    curve_tube("EC_Copper_Etch_%02d" % i,
               [(x-sx*0.55,y,1.69),(x,y-sy*0.45,1.82),(x+sx*0.55,y,1.69)],
               0.018, copper)

# Eight walking legs: four pairs, broad faceted joints, compact feet.
for side in (-1, 1):
    for idx, y in enumerate((-0.78, -0.22, 0.38, 0.88)):
        hip = (side*0.62, y, 1.18)
        knee = (side*(1.18 + 0.06*(idx%2)), y-0.16, 0.78)
        foot = (side*(1.48 + 0.05*(idx%2)), y-0.34, 0.16)
        ico("EC_Leg_Hip_%s_%d" % (side,idx), hip, (0.22,0.22,0.20), copper, 1)
        joint("EC_Leg_Upper_%s_%d" % (side,idx), hip, knee, 0.14, basalt)
        ico("EC_Leg_KneeGuard_%s_%d" % (side,idx), knee, (0.19,0.16,0.18), plate, 1)
        joint("EC_Leg_Lower_%s_%d" % (side,idx), knee, foot, 0.095, dark)
        ico("EC_Compact_Foot_%s_%d" % (side,idx), foot, (0.14,0.20,0.10), basalt, 1)

# Distinct front claws: broad shield crusher on left, split-tip precision claw on right.
for side, label in ((-1,"Crusher"),(1,"Precision")):
    shoulder = (side*0.66, -0.92, 1.22)
    elbow = (side*1.18, -1.32, 0.98)
    palm = (side*1.48, -1.65, 0.82)
    joint("EC_%s_Arm" % label, shoulder, elbow, 0.19, basalt)
    ico("EC_%s_Elbow" % label, elbow, (0.22,0.22,0.20), copper, 1)
    joint("EC_%s_Forearm" % label, elbow, palm, 0.22, plate)
    ico("EC_%s_Claw_Palm" % label, palm, (0.34,0.42,0.26), plate, 2)
    if label == "Crusher":
        joint("EC_Crusher_Fixed_Finger", (side*1.50,-1.88,0.80), (side*1.72,-2.20,0.73), 0.16, copper)
        joint("EC_Crusher_Movable_Finger", (side*1.34,-1.90,0.72), (side*1.12,-2.18,0.65), 0.14, basalt)
    else:
        joint("EC_Precision_Finger_A", (side*1.50,-1.88,0.82), (side*1.76,-2.18,0.79), 0.10, copper)
        joint("EC_Precision_Finger_B", (side*1.48,-1.86,0.69), (side*1.68,-2.10,0.52), 0.085, basalt)

# Offset S-curve segmented tail, ending in a blunt faceted crystal lantern.
tail_points = [
    (0.0,0.70,1.48),(0.18,1.18,1.66),(0.48,1.58,1.92),
    (0.62,1.98,2.28),(0.38,2.30,2.66),(-0.05,2.48,2.92),
    (-0.42,2.72,3.02)]
for i in range(len(tail_points)-1):
    a, b = tail_points[i], tail_points[i+1]
    joint("EC_Tail_Segment_%02d" % i, a, b, 0.25 - i*0.018, basalt, 8)
    ico("EC_Tail_Copper_Collar_%02d" % i, a, (0.24-i*0.014,)*3, copper, 1)
ico("EC_Tail_Crystal_Lantern", tail_points[-1], (0.28,0.34,0.30), amber, 2)
ico("EC_Tail_Lantern_Facet", (-0.42,2.72,3.18), (0.16,0.19,0.12), amber, 1)

# Restrained amber eyes and small geometric cheek accents.
for side in (-1,1):
    ico("EC_Eye_%s" % side, (side*0.48,-1.18,1.48), (0.095,0.07,0.075), amber, 2)
    ico("EC_Cheek_Accent_%s" % side, (side*0.73,-1.02,1.25), (0.12,0.16,0.08), copper, 1)

# Apply transforms for predictable GLB proportions; no rig or UV claim is made.
for obj in list(collection.objects):
    if obj.type == "MESH":
        bpy.context.view_layer.objects.active = obj
        obj.select_set(True)
        bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
        obj.select_set(False)

bpy.ops.object.select_all(action="DESELECT")
for obj in collection.objects:
    obj.select_set(True)
bpy.context.view_layer.objects.active = next(iter(collection.objects), None)
Path(EXPORT_PATH).parent.mkdir(parents=True, exist_ok=True)
Path(EXPORT_PATH).parent.mkdir(parents=True, exist_ok=True)
bpy.ops.export_scene.gltf(filepath=EXPORT_PATH, export_format="GLB", use_selection=True)
print("Emberclaw Scorpion blockout exported to:", EXPORT_PATH)
print("BLOCKOUT ONLY: no production sculpt, UV/PBR maps, rig, clips, VFX, prefab, or Unity validation.")

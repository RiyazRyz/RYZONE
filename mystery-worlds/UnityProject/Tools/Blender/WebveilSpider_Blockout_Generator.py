"""MYSTERY WORLDS — Webveil Spider original Blender blockout generator.

Run in Blender 4.x. Exports WebveilSpider_Blockout.glb beside this script.
This is a silhouette/proportion blockout only, not a production sculpt,
UV/PBR texture set, articulated rig, animation package, or Unity prefab.
"""
import bpy
from pathlib import Path
import math
from mathutils import Vector

CREATURE = "WebveilSpider"
COLLECTION_NAME = "MW_WebveilSpider_Blockout"
EXPORT_PATH = str(Path(__file__).resolve().parents[2] / "Assets" / "MysteryWorlds" / "Art" / "BlockoutImports" / "WebveilSpider_Blockout.glb")

# Re-runs remove only objects carrying this generator's ownership marker.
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

def make_mat(name, color, roughness=0.72, metallic=0.0, alpha=1.0):
    mat = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    mat.diffuse_color = (*color, alpha)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = (*color, alpha)
    bsdf.inputs["Roughness"].default_value = roughness
    bsdf.inputs["Metallic"].default_value = metallic
    return mat

shell = make_mat("WV_MineralTeal_Carapace_Blockout", (0.025, 0.20, 0.19), 0.62, 0.12)
shell_edge = make_mat("WV_DeepTeal_JointGuards_Blockout", (0.035, 0.12, 0.13), 0.7)
underside = make_mat("WV_MutedPearlGrey_Underside_Blockout", (0.40, 0.43, 0.40), 0.82)
silk = make_mat("WV_TranslucentMintSilkFins_Blockout", (0.25, 0.62, 0.53), 0.48, 0.0, 0.82)
mark = make_mat("WV_BrokenChevron_MintMarkings_Blockout", (0.18, 0.55, 0.43), 0.68)
eye = make_mat("WV_SoftReflectiveEyes_Blockout", (0.50, 0.72, 0.64), 0.28, 0.08)

def sphere(name, loc, scale, mat, segments=24, rings=16):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=segments, ring_count=rings, location=loc)
    obj = bpy.context.object
    obj.scale = scale
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    for face in obj.data.polygons:
        face.use_smooth = True
    return finish(obj, name, mat)

def link(name, start, end, radius_a, radius_b, mat, vertices=12):
    a, b = Vector(start), Vector(end)
    delta = b - a
    bpy.ops.mesh.primitive_cone_add(vertices=vertices, radius1=radius_a,
                                    radius2=radius_b, depth=delta.length,
                                    location=(a+b)*0.5)
    obj = bpy.context.object
    obj.rotation_mode = "QUATERNION"
    obj.rotation_quaternion = delta.to_track_quat("Z", "Y")
    return finish(obj, name, mat)

# Compact elevated body: shield-like cephalothorax and clearly separated
# abdomen, avoiding the familiar oversized round-abdomen stock silhouette.
sphere("WV_CentralShieldCarapace", (0.18, 0, 1.20), (0.76, 0.60, 0.40), shell, 32, 20)
sphere("WV_PearlUnderside", (0.12, 0, 0.91), (0.68, 0.52, 0.22), underside, 28, 18)
sphere("WV_Abdomen_Core", (-0.88, 0, 1.12), (0.68, 0.47, 0.39), shell, 32, 20)
sphere("WV_Abdomen_Underside", (-0.86, 0, 0.86), (0.54, 0.39, 0.16), underside, 24, 14)

# Distinct faceted shoulder/joint guards.
for side in (-1, 1):
    for i, x in enumerate((0.48, 0.02, -0.38)):
        sphere("WV_Shoulder_Faceted_Guard", (x, side*0.49, 1.35-i*0.025),
               (0.23, 0.15, 0.20), shell_edge, 16, 10)

# Eight articulated legs. Front pair are shorter sensory limbs in a wide
# forward arc; six support limbs have staggered lengths and broad joints.
# Local coordinates: +X is forward, +/-Y are left/right.
leg_specs = [
    ("FrontSensoryL", 0.48, -0.43, 0.70, 0.56, 0.72, 0.26),
    ("FrontSensoryR", 0.48,  0.43, 0.70, 0.56, 0.72, 0.26),
    ("SupportFrontL", 0.25, -0.48, 0.95, 0.82, 1.04, 0.20),
    ("SupportFrontR", 0.25,  0.48, 0.95, 0.82, 1.04, 0.20),
    ("SupportMidL",  -0.20, -0.49, 1.02, 0.92, 1.10, 0.20),
    ("SupportMidR",  -0.20,  0.49, 1.02, 0.92, 1.10, 0.20),
    ("SupportRearL", -0.58, -0.40, 0.86, 0.78, 0.96, 0.20),
    ("SupportRearR", -0.58,  0.40, 0.86, 0.78, 0.96, 0.20),
]
for label, root_x, root_y, upper_len, lower_len, spread, foot_z in leg_specs:
    side = -1 if root_y < 0 else 1
    hip = (root_x, root_y, 1.20)
    knee = (root_x + (0.22 if root_x > 0 else -0.16),
            side*spread, 0.94)
    foot = (root_x + (0.42 if root_x > 0 else -0.36),
            side*(spread+0.20), foot_z)
    sphere("WV_" + label + "_CoxaJoint", hip, (0.19, 0.17, 0.17), shell_edge, 16, 10)
    link("WV_" + label + "_UpperSegment", hip, knee, 0.115, 0.085, shell, 12)
    sphere("WV_" + label + "_FacetedKneeGuard", knee, (0.16, 0.14, 0.15), shell_edge, 12, 8)
    link("WV_" + label + "_LowerSegment", knee, foot, 0.085, 0.045, shell, 12)
    sphere("WV_" + label + "_FootPad", foot, (0.16, 0.095, 0.075), shell_edge, 16, 10)
    # Small paired toe tips provide a readable foot shape without horror detail.
    for toe in (-1, 1):
        sphere("WV_" + label + "_ToeTip", (foot[0]+0.08, foot[1]+toe*0.055, foot[2]-0.015),
               (0.085, 0.035, 0.035), shell, 12, 8)

# Small clustered, softly reflective eyes on the forward shield edge.
for side in (-1, 1):
    for i in range(3):
        sphere("WV_ClusteredEye", (0.78+i*0.055, side*(0.20+i*0.105), 1.42-i*0.035),
               (0.045, 0.035, 0.042), eye, 16, 10)

# Layered translucent-looking fantasy silk fins integrated into the abdomen.
# These are static body details, not animated environment webs.
for side in (-1, 1):
    for i in range(3):
        x = -0.72 - i*0.22
        z = 1.42 - i*0.045
        sphere("WV_AbdomenSilkFin_Base", (x, side*0.20, z),
               (0.19, 0.09, 0.11), shell_edge, 16, 10)
        link("WV_AbdomenSilkFin_Ridge", (x, side*0.20, z),
             (x-0.18, side*(0.42+i*0.025), z+0.24-i*0.035),
             0.055, 0.012, silk, 10)
        sphere("WV_AbdomenSilkFin_Membrane", (x-0.10, side*(0.31+i*0.012), z+0.12-i*0.02),
               (0.18, 0.035, 0.17-i*0.015), silk, 20, 12)

# Broken-chevron markings across the upper shell; restrained mint coverage.
for side in (-1, 1):
    for i in range(3):
        x = 0.36 - i*0.30
        link("WV_BrokenChevronMark", (x+0.10, side*0.25, 1.56-i*0.015),
             (x-0.04, side*0.40, 1.52-i*0.015),
             0.028, 0.018, mark, 8)
        link("WV_BrokenChevronMark", (x-0.04, side*0.40, 1.52-i*0.015),
             (x-0.17, side*0.25, 1.49-i*0.015),
             0.028, 0.018, mark, 8)

# Export only this generator's collection.
bpy.ops.object.select_all(action="DESELECT")
for obj in collection.objects:
    obj.select_set(True)
bpy.context.view_layer.objects.active = next(iter(collection.objects))
Path(EXPORT_PATH).parent.mkdir(parents=True, exist_ok=True)
Path(EXPORT_PATH).parent.mkdir(parents=True, exist_ok=True)
bpy.ops.export_scene.gltf(filepath=EXPORT_PATH, export_format="GLB", use_selection=True)
print("Exported original Webveil Spider blockout:", EXPORT_PATH)
print("LIMITATION: silhouette blockout only; final sculpt, UV/PBR, articulated rig, ten clips, prefab and Unity QA remain.")

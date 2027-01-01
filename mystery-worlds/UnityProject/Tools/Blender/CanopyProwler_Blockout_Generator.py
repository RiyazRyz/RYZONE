"""MYSTERY WORLDS — Canopy Prowler original Blender blockout generator.

Run with Blender 4.x:
  blender --background --python CanopyProwler_Blockout_Generator.py

Exports CanopyProwler_Blockout.glb beside this script. This is an editable
proportion/silhouette blockout only, NOT a finished HD sculpt, retopology,
UV/PBR texture set, production rig, animation set, or approved game asset.
Artist refinement and Unity import/runtime validation remain required.
All forms are original primitive-based geometry. Background scenery is not
generated or animated. No religious imagery, weapons, gore, or copied designs.
"""
import bpy
from pathlib import Path
import math
from mathutils import Vector

CREATURE = "CanopyProwler"
COLLECTION_NAME = "MW_CanopyProwler_Blockout"
EXPORT_PATH = str(Path(__file__).resolve().parents[2] / "Assets" / "MysteryWorlds" / "Art" / "BlockoutImports" / "CanopyProwler_Blockout.glb")

# Re-running this generator removes only its own previously generated objects.
for obj in list(bpy.data.objects):
    if obj.get("mw_generator") == CREATURE:
        bpy.data.objects.remove(obj, do_unlink=True)

collection = bpy.data.collections.get(COLLECTION_NAME)
if collection is None:
    collection = bpy.data.collections.new(COLLECTION_NAME)
    bpy.context.scene.collection.children.link(collection)

def finish(obj, name, material):
    obj.name = name
    obj["mw_generator"] = CREATURE
    for old_collection in list(obj.users_collection):
        old_collection.objects.unlink(obj)
    collection.objects.link(obj)
    if material:
        obj.data.materials.append(material)
    return obj

def material(name, color, roughness=0.78, metallic=0.0, bump=0.0, emission=0.0):
    mat = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    mat.diffuse_color = (*color, 1.0)
    mat.use_nodes = True
    nodes, links = mat.node_tree.nodes, mat.node_tree.links
    nodes.clear()
    out = nodes.new("ShaderNodeOutputMaterial")
    shader = nodes.new("ShaderNodeBsdfPrincipled")
    shader.inputs["Base Color"].default_value = (*color, 1.0)
    shader.inputs["Roughness"].default_value = roughness
    shader.inputs["Metallic"].default_value = metallic
    links.new(shader.outputs["BSDF"], out.inputs["Surface"])
    if bump > 0:
        noise = nodes.new("ShaderNodeTexNoise")
        noise.inputs["Scale"].default_value = 32.0
        noise.inputs["Detail"].default_value = 3.0
        bump_node = nodes.new("ShaderNodeBump")
        bump_node.inputs["Strength"].default_value = bump
        bump_node.inputs["Distance"].default_value = 0.025
        links.new(noise.outputs["Fac"], bump_node.inputs["Height"])
        links.new(bump_node.outputs["Normal"], shader.inputs["Normal"])
    if emission > 0:
        shader.inputs["Emission Color"].default_value = (*color, 1.0)
        shader.inputs["Emission Strength"].default_value = emission
    return mat

coat = material("CP_ForestSlate_Blockout", (0.105, 0.17, 0.16), 0.84, 0.0, 0.12)
mantle = material("CP_CanopyKeratin_Blockout", (0.24, 0.32, 0.22), 0.7, 0.02, 0.10)
underside = material("CP_WarmUnderside_Blockout", (0.34, 0.29, 0.19), 0.9)
claw = material("CP_ClimbingClaw_Blockout", (0.075, 0.085, 0.07), 0.48)
eye = material("CP_AmberEye_Blockout", (0.75, 0.38, 0.07), 0.26, 0.0, 0.0, 0.08)
mark = material("CP_MossMarking_Blockout", (0.20, 0.39, 0.25), 0.82)

def uv(name, loc, scale, mat, segments=28, rings=18):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=segments, ring_count=rings, location=loc)
    obj = bpy.context.object
    obj.scale = scale
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    for face in obj.data.polygons:
        face.use_smooth = True
    return finish(obj, name, mat)

def link_form(name, start, end, radius_a, radius_b, mat, vertices=14):
    a, b = Vector(start), Vector(end)
    direction = b - a
    bpy.ops.mesh.primitive_cone_add(vertices=vertices, radius1=radius_a,
                                    radius2=radius_b, depth=direction.length,
                                    location=(a + b) * 0.5)
    obj = bpy.context.object
    obj.rotation_mode = "QUATERNION"
    obj.rotation_quaternion = direction.to_track_quat("Z", "Y")
    return finish(obj, name, mat)

# Forward is +X, left/right is +/-Y, up is +Z. Low rear body and raised
# climbing shoulders establish a different silhouette from the other creatures.
uv("CP_Body_Core", (-0.28, 0, 1.08), (1.05, 0.48, 0.46), coat, 36, 22)
uv("CP_Deep_Chest", (0.48, 0, 1.24), (0.72, 0.57, 0.65), coat, 36, 22)
uv("CP_Belly_Plane", (0.05, 0, 0.79), (0.92, 0.40, 0.22), underside)
uv("CP_Neck", (0.91, 0, 1.42), (0.43, 0.39, 0.42), coat)
uv("CP_Wedge_Head", (1.20, 0, 1.48), (0.48, 0.37, 0.34), mantle)
uv("CP_Muzzle", (1.53, 0, 1.34), (0.30, 0.25, 0.19), coat)
uv("CP_Nose", (1.78, 0, 1.37), (0.09, 0.16, 0.10), claw)

# Paired brow ridges and cheek plates; eyes sit laterally for a clear silhouette.
for side in (-1, 1):
    uv("CP_Eye", (1.36, side * 0.325, 1.55), (0.055, 0.035, 0.06), eye, 20, 12)
    link_form("CP_Brow_Ridge", (1.18, side*0.30, 1.70),
              (1.43, side*0.28, 1.66), 0.075, 0.025, mantle)
    uv("CP_Cheek_Plate", (1.03, side*0.35, 1.38), (0.25, 0.09, 0.19), mantle)

# Four long, flexible-looking limbs with broad gripping palms and three curved
# blunt climbing digits per foot. These are visual blockout forms, not a rig.
for x, label in [(-0.88, "Hind"), (0.55, "Fore")]:
    for side in (-1, 1):
        y = side * 0.34
        shoulder_z = 1.22 if label == "Fore" else 1.05
        elbow = (x + (0.10 if label == "Fore" else -0.04), y*1.15, 0.68)
        wrist = (x + 0.18, y*1.18, 0.27)
        uv("CP_" + label + "_Shoulder", (x, y, shoulder_z),
           (0.30, 0.22, 0.34), mantle if label == "Fore" else coat)
        link_form("CP_" + label + "_Upper_Limb", (x, y, shoulder_z-0.12),
                  elbow, 0.16, 0.12, coat)
        link_form("CP_" + label + "_Lower_Limb", elbow, wrist, 0.12, 0.085, coat)
        uv("CP_Grip_Palm", wrist, (0.17, 0.15, 0.09), mantle)
        for digit in range(3):
            spread = (digit - 1) * 0.105
            link_form("CP_Climbing_Digit", (wrist[0]+0.04, wrist[1]+spread, wrist[2]),
                      (wrist[0]+0.22, wrist[1]+spread*1.5, wrist[2]-0.04),
                      0.055, 0.035, mantle, 10)
            link_form("CP_Blunt_Claw", (wrist[0]+0.22, wrist[1]+spread*1.5, wrist[2]-0.04),
                      (wrist[0]+0.29, wrist[1]+spread*1.7, wrist[2]+0.01),
                      0.035, 0.008, claw, 10)

# Raised shoulder mantle: overlapping leaf-like keratin plates, not foliage.
for side in (-1, 1):
    for i in range(4):
        x = 0.68 - i * 0.19
        uv("CP_Mantle_Scale", (x, side*0.40, 1.68 - i*0.035),
           (0.20, 0.095, 0.12), mantle, 20, 12)
    for i in range(3):
        uv("CP_Moss_Marking", (0.20-i*0.25, side*0.455, 1.43-i*0.035),
           (0.12, 0.025, 0.035), mark, 16, 10)

# Split stabilizer tail: two tapered side vanes with a flexible central tail.
link_form("CP_Tail_Base", (-1.10, 0, 1.12), (-1.75, 0, 1.02), 0.18, 0.10, coat)
link_form("CP_Tail_Tip", (-1.75, 0, 1.02), (-2.12, 0, 0.91), 0.10, 0.025, mantle)
for side in (-1, 1):
    uv("CP_Split_Tail_Vane", (-1.78, side*0.16, 1.02),
       (0.32, 0.055, 0.10), mantle, 24, 14)

# Save the generated assembly as a clearly labelled GLB blockout.
bpy.ops.object.select_all(action="DESELECT")
for obj in collection.objects:
    obj.select_set(True)
bpy.context.view_layer.objects.active = next(iter(collection.objects))
Path(EXPORT_PATH).parent.mkdir(parents=True, exist_ok=True)
Path(EXPORT_PATH).parent.mkdir(parents=True, exist_ok=True)
bpy.ops.export_scene.gltf(filepath=EXPORT_PATH, export_format="GLB", use_selection=True)
print("Exported original Canopy Prowler blockout:", EXPORT_PATH)
print("LIMITATION: blockout only; sculpt, retopo, UV/PBR, rig, animation and Unity QA remain.")

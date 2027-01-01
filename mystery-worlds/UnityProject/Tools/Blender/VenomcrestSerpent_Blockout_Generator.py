"""MYSTERY WORLDS — Venomcrest Serpent original Blender blockout generator.

Run in Blender 4.x (background or Scripting workspace). Exports
VenomcrestSerpent_Blockout.glb beside this script.

This is an original proportion/silhouette blockout only. It is NOT a finished
HD sculpt, deformation-ready continuous mesh, UV/PBR texture set, production
spine rig, animation package, or Unity-ready prefab. The separate primitive
forms intentionally make silhouette review possible before an artist builds
the final continuous deforming body. No real venom or chemical behaviour.
"""
import bpy
from pathlib import Path
import math
from mathutils import Vector

CREATURE = "VenomcrestSerpent"
COLLECTION_NAME = "MW_VenomcrestSerpent_Blockout"
EXPORT_PATH = str(Path(__file__).resolve().parents[2] / "Assets" / "MysteryWorlds" / "Art" / "BlockoutImports" / "VenomcrestSerpent_Blockout.glb")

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

def make_mat(name, color, roughness=0.8, metallic=0.0):
    mat = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    mat.diffuse_color = (*color, 1.0)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = (*color, 1.0)
    bsdf.inputs["Roughness"].default_value = roughness
    bsdf.inputs["Metallic"].default_value = metallic
    return mat

dorsal = make_mat("VS_DeepPetrolTeal_Blockout", (0.035, 0.19, 0.18), 0.72)
rails = make_mat("VS_MineralJadeRails_Blockout", (0.16, 0.30, 0.23), 0.78)
belly = make_mat("VS_CharcoalGreenUnderside_Blockout", (0.055, 0.095, 0.075), 0.9)
jaw = make_mat("VS_SandstoneJaw_Blockout", (0.39, 0.30, 0.19), 0.82)
sail = make_mat("VS_FlexibleSailMembranes_Blockout", (0.22, 0.38, 0.30), 0.62)
eye = make_mat("VS_MutedAmberEyes_Blockout", (0.48, 0.25, 0.075), 0.32)
pit = make_mat("VS_SensoryPits_Blockout", (0.025, 0.045, 0.035), 0.88)
scale = make_mat("VS_ShallowScalePlates_Blockout", (0.075, 0.25, 0.22), 0.78)

def uv(name, loc, size, mat, seg=20, rings=12):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=seg, ring_count=rings, location=loc)
    obj = bpy.context.object
    obj.scale = size
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    for face in obj.data.polygons:
        face.use_smooth = True
    return finish(obj, name, mat)

def link_form(name, start, end, r1, r2, mat, vertices=12):
    a, b = Vector(start), Vector(end)
    delta = b - a
    bpy.ops.mesh.primitive_cone_add(vertices=vertices, radius1=r1, radius2=r2,
                                    depth=delta.length, location=(a+b)*0.5)
    obj = bpy.context.object
    obj.rotation_mode = "QUATERNION"
    obj.rotation_quaternion = delta.to_track_quat("Z", "Y")
    return finish(obj, name, mat)

# Body centreline travels from tail (-X) to head (+X). Three-ridge section:
# a raised central dorsal plane and two lower, continuous lateral shoulder rails.
body_sections = [
    (-2.55, 0.40, 0.18), (-2.20, 0.43, 0.25), (-1.80, 0.46, 0.31),
    (-1.35, 0.49, 0.37), (-0.90, 0.52, 0.42), (-0.40, 0.56, 0.47),
    ( 0.05, 0.61, 0.50), ( 0.42, 0.66, 0.49), ( 0.72, 0.72, 0.43),
    ( 0.95, 0.78, 0.34), ( 1.16, 0.81, 0.27)
]
for i, (x, z, width) in enumerate(body_sections):
    # Repeated ellipsoids are intentionally blockout segments, not final skin.
    uv("VS_Body_DorsalSegment_%02d" % i, (x, 0, z+0.12),
       (0.30 if i < 8 else 0.24, width*0.70, 0.18 if i < 8 else 0.15),
       dorsal, 24, 14)
    for side in (-1, 1):
        uv("VS_LateralShoulderRail_%02d" % i, (x, side*width*0.72, z-0.025),
           (0.31 if i < 8 else 0.23, width*0.34, 0.125 if i < 8 else 0.09),
           rails, 20, 12)
    uv("VS_UndersideSegment_%02d" % i, (x, 0, z-0.13),
       (0.29 if i < 8 else 0.22, width*0.54, 0.11), belly, 20, 12)

# Broad shallow overlapping plates on the first body third; smaller plates taper
# into diagonal scale cues along the middle and tail.
for i in range(7):
    x = -0.15 + i*0.18
    for side in (-1, 1):
        uv("VS_ShallowShoulderScalePlate", (x, side*0.29, 0.88-i*0.015),
           (0.13, 0.10, 0.045), scale, 16, 10)
for i in range(12):
    x = -0.55 - i*0.16
    for side in (-1, 1):
        link_form("VS_DiagonalTailScaleCue",
                  (x, side*0.20, 0.43-i*0.012),
                  (x-0.10, side*0.31, 0.40-i*0.012),
                  0.025, 0.012, rails, 8)

# Flattened rounded-triangle/glider head built from broad ellipsoids and
# swept cheek flanges; compact jaw, no hood, horns or oversized fangs.
uv("VS_GliderHead_CentralPlane", (1.31, 0, 0.91), (0.42, 0.47, 0.18), dorsal, 32, 18)
uv("VS_CompactLowerJaw", (1.40, 0, 0.75), (0.34, 0.35, 0.10), jaw, 28, 16)
for side in (-1, 1):
    link_form("VS_SweptCheekFlange", (1.20, side*0.28, 0.90),
              (1.53, side*0.62, 0.83), 0.15, 0.055, rails, 16)
    uv("VS_MutedAmberEye", (1.48, side*0.34, 0.99), (0.055, 0.035, 0.045), eye, 20, 12)
    # Three small sensory pits per cheek, clearly distinct from eyes.
    for i in range(3):
        uv("VS_SensoryPit", (1.31+i*0.10, side*(0.43+i*0.055), 0.91-i*0.025),
           (0.022, 0.014, 0.018), pit, 12, 8)

# Paired offset flexible dorsal sail membranes: left is shorter, right longer
# and swept backward. Thin ellipsoids are blockout membranes, not rigid blades.
uv("VS_LeftShortSail_Base", (0.92, -0.12, 1.16), (0.20, 0.08, 0.15), sail)
link_form("VS_LeftShortSail_Ridge", (0.91, -0.12, 1.17),
          (0.70, -0.18, 1.58), 0.075, 0.018, sail, 12)
uv("VS_LeftShortSail_Membrane", (0.81, -0.15, 1.39), (0.18, 0.035, 0.22), sail, 24, 16)

uv("VS_RightLongSail_Base", (0.83, 0.14, 1.17), (0.23, 0.08, 0.15), sail)
link_form("VS_RightLongSail_Ridge", (0.83, 0.14, 1.18),
          (0.34, 0.23, 1.78), 0.085, 0.012, sail, 12)
uv("VS_RightLongSail_Membrane", (0.57, 0.19, 1.48), (0.25, 0.04, 0.30), sail, 24, 16)

# Subtle broken-line shoulder rail markings, kept small for mobile readability.
for side in (-1, 1):
    for i in range(4):
        x = 0.35 - i*0.19
        uv("VS_BrokenRailMark", (x, side*0.39, 0.86-i*0.018),
           (0.07, 0.018, 0.018), scale, 12, 8)

# Export only the named creature collection.
bpy.ops.object.select_all(action="DESELECT")
for obj in collection.objects:
    obj.select_set(True)
bpy.context.view_layer.objects.active = next(iter(collection.objects))
Path(EXPORT_PATH).parent.mkdir(parents=True, exist_ok=True)
Path(EXPORT_PATH).parent.mkdir(parents=True, exist_ok=True)
bpy.ops.export_scene.gltf(filepath=EXPORT_PATH, export_format="GLB", use_selection=True)
print("Exported original Venomcrest Serpent blockout:", EXPORT_PATH)
print("LIMITATION: segmented silhouette blockout only; final continuous mesh, rig, clips, PBR and Unity QA remain.")

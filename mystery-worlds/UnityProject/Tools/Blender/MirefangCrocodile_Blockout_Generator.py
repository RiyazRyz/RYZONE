"""
MYSTERY WORLDS — Mirefang Crocodile original Blender base-mesh generator.

Run inside Blender 4.x: Scripting > Open > Run Script.
Exports a greybox GLB for proportion and import-pipeline review only.

This is NOT a finished HD sculpt, retopology, production rig, texture set,
animation set, or approved in-game creature. All generated parts are original
primitive-based geometry. Replace/refine them with an artist-authored model.
No weapons, gore, religious imagery, or copied game designs.
"""
import bpy
import math
from mathutils import Vector
from pathlib import Path

CREATURE = "MirefangCrocodile"
EXPORT_PATH = str(Path(__file__).resolve().parents[2] / "Assets" / "MysteryWorlds" / "Art" / "BlockoutImports" / "MirefangCrocodile_Blockout.glb")

# Clean only objects created by a previous run of this named generator.
for obj in list(bpy.data.objects):
    if obj.get("mw_generator") == CREATURE:
        bpy.data.objects.remove(obj, do_unlink=True)

collection = bpy.data.collections.get("MW_MirefangCrocodile_Blockout")
if collection is None:
    collection = bpy.data.collections.new("MW_MirefangCrocodile_Blockout")
    bpy.context.scene.collection.children.link(collection)

def finish(obj, name, material):
    obj.name = name
    obj["mw_generator"] = CREATURE
    for c in list(obj.users_collection):
        c.objects.unlink(obj)
    collection.objects.link(obj)
    if material:
        obj.data.materials.append(material)
    return obj

def mat(name, color, roughness=0.82, metallic=0.0, micro_bump=0.0, emission=0.0):
    """Create a restrained procedural preview material; not a baked PBR texture set."""
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    m.diffuse_color = (*color, 1.0)
    m.roughness = roughness
    m.use_nodes = True
    nodes = m.node_tree.nodes
    links = m.node_tree.links
    nodes.clear()
    output = nodes.new("ShaderNodeOutputMaterial")
    output.location = (520, 40)
    shader = nodes.new("ShaderNodeBsdfPrincipled")
    shader.location = (250, 40)
    shader.inputs["Base Color"].default_value = (*color, 1.0)
    shader.inputs["Roughness"].default_value = roughness
    shader.inputs["Metallic"].default_value = metallic
    links.new(shader.outputs["BSDF"], output.inputs["Surface"])

    if micro_bump > 0.0:
        noise = nodes.new("ShaderNodeTexNoise")
        noise.location = (-520, -100)
        noise.inputs["Scale"].default_value = 38.0
        noise.inputs["Detail"].default_value = 3.0
        noise.inputs["Roughness"].default_value = 0.68
        bump = nodes.new("ShaderNodeBump")
        bump.location = (20, -120)
        bump.inputs["Strength"].default_value = micro_bump
        bump.inputs["Distance"].default_value = 0.035
        links.new(noise.outputs["Fac"], bump.inputs["Height"])
        links.new(bump.outputs["Normal"], shader.inputs["Normal"])

    if emission > 0.0:
        shader.inputs["Emission Color"].default_value = (*color, 1.0)
        shader.inputs["Emission Strength"].default_value = emission
    return m

hide = mat("MF_MudOlive_Blockout", (0.16, 0.22, 0.12), 0.88, 0.0, 0.12)
belly = mat("MF_Belly_Blockout", (0.38, 0.34, 0.22), 0.92, 0.0, 0.07)
armor = mat("MF_Osteoderm_Blockout", (0.09, 0.14, 0.08), 0.72, 0.08, 0.10)
power = mat("MF_TailPower_Teal_Blockout", (0.08, 0.42, 0.38), 0.42, 0.05, 0.0, 0.35)
eye = mat("MF_EyeAmber_Blockout", (0.75, 0.42, 0.08), 0.28, 0.05, 0.0, 0.04)
mouth = mat("MF_MouthDark_Blockout", (0.07, 0.055, 0.04), 0.94, 0.0, 0.04)

def uv(name, loc, scale, material, segments=20, rings=12):
    bpy.ops.mesh.primitive_uv_sphere_add(
        segments=segments, ring_count=rings, location=loc)
    obj = bpy.context.object
    obj.scale = scale
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    return finish(obj, name, material)

def cone_between(name, a, b, radius_a, radius_b, material, vertices=12):
    mid = (Vector(a) + Vector(b)) * 0.5
    length = (Vector(b) - Vector(a)).length
    bpy.ops.mesh.primitive_cone_add(
        vertices=vertices, radius1=radius_a, radius2=radius_b,
        depth=length, location=mid)
    obj = bpy.context.object
    obj.rotation_mode = "QUATERNION"
    obj.rotation_quaternion = (Vector(b) - Vector(a)).to_track_quat("Z", "Y")
    return finish(obj, name, material)

# Long, low crocodilian body; forward is +X, up is +Z.
uv("MF_Torso", (0.0, 0.0, 1.05), (1.55, 0.62, 0.48), hide, 32, 20)
uv("MF_Belly", (-0.02, 0.0, 0.78), (1.28, 0.52, 0.25), belly, 28, 16)
uv("MF_Shoulder", (0.95, 0.0, 1.02), (0.62, 0.58, 0.46), hide)
uv("MF_Hip", (-1.0, 0.0, 1.02), (0.58, 0.57, 0.43), hide)

# Broad skull, upper snout and lower jaw.
uv("MF_Neck", (1.42, 0.0, 1.08), (0.48, 0.48, 0.36), hide)
uv("MF_Skull", (1.82, 0.0, 1.12), (0.62, 0.48, 0.34), hide)
uv("MF_UpperSnout", (2.35, 0.0, 1.02), (0.78, 0.34, 0.22), hide, 28, 16)
uv("MF_LowerJaw", (2.32, 0.0, 0.82), (0.72, 0.32, 0.13), mouth, 28, 12)
for side in (-1, 1):
    uv("MF_EyeSocket", (1.91, side * 0.39, 1.34), (0.18, 0.12, 0.15), armor)
    uv("MF_Eye", (1.95, side * 0.475, 1.37), (0.075, 0.045, 0.075), eye, 16, 10)
    # Small visible teeth along the jaw edge; stylized, non-graphic.
    for i in range(4):
        x = 1.95 + i * 0.22
        cone_between("MF_Tooth", (x, side * 0.29, 0.91),
                     (x + 0.015, side * 0.29, 0.82), 0.045, 0.008, belly, 8)

# Three asymmetrical blunt crown fins: broad mineral plates, not weapon spikes.
# Their backward sweep gives Mirefang a recognizable head silhouette.
for idx, (y, height, lean) in enumerate(((-0.23, 0.34, -0.12), (0.0, 0.48, -0.20), (0.23, 0.30, -0.08))):
    fin = uv("MF_CrownFin_%02d" % idx,
             (1.72 + lean, y, 1.52 + height * 0.42),
             (0.20, 0.115, height), armor, 16, 10)
    fin.rotation_euler[1] = math.radians(-18 - idx * 4)
    fin.rotation_euler[0] = math.radians((idx - 1) * 9)

# Wide split brow shield, framing rather than hiding the amber eyes.
for side in (-1, 1):
    brow = uv("MF_BrowShield", (1.91, side * 0.37, 1.49),
              (0.29, 0.19, 0.105), armor, 20, 12)
    brow.rotation_euler[1] = math.radians(-10)
    # Layered marsh-filter cheek frills behind the jaw hinge.
    for layer in range(3):
        frill = uv("MF_MarshFilterFrill",
                   (1.52 - layer * 0.07, side * (0.43 + layer * 0.035),
                    1.08 - layer * 0.12),
                   (0.20, 0.075, 0.105), belly, 16, 10)
        frill.rotation_euler[1] = math.radians(-18 - layer * 8)

# Paired shallow dorsal power channels; restrained teal blockout accents.
for side in (-1, 1):
    for i in range(7):
        x = 0.92 - i * 0.30
        uv("MF_DorsalPowerChannel",
           (x, side * 0.29, 1.505 - abs(x) * 0.025),
           (0.13, 0.025, 0.025), power, 12, 8)

# Four low, muscular legs with broad toes.
for side in (-1, 1):
    for x, label in ((0.88, "Front"), (-1.0, "Rear")):
        y = side * 0.48
        uv("MF_" + label + "LegUpper", (x, y, 0.78), (0.32, 0.25, 0.36), hide)
        uv("MF_" + label + "LegLower", (x + 0.04, y * 1.22, 0.38),
           (0.18, 0.17, 0.30), hide)
        uv("MF_" + label + "Foot", (x + 0.18, y * 1.25, 0.20),
           (0.30, 0.22, 0.12), armor)
        for toe in range(3):
            uv("MF_Toe", (x + 0.34, y * 1.25 + (toe - 1) * 0.12, 0.16),
               (0.13, 0.055, 0.055), belly, 12, 8)

# Tapered segmented tail extending backward.
tail_sections = [
    (-1.25, 0.43, 0.42), (-1.75, 0.34, 0.34),
    (-2.22, 0.25, 0.25), (-2.62, 0.17, 0.18),
    (-2.98, 0.095, 0.11), (-3.25, 0.035, 0.045)
]
for i, (x, ry, rz) in enumerate(tail_sections):
    uv("MF_TailSegment_%02d" % i, (x, 0.0, 0.99 - i * 0.025),
       (0.42 if i == 0 else 0.34, ry, rz), hide, 20, 12)

# Signature three-lobed tail paddle: visual marker for the creature's tail combo power.
# The fan is broad in the Y/Z plane so the silhouette reads clearly from behind.
uv("MF_TailPaddle_Center", (-3.43, 0.0, 0.88),
   (0.24, 0.39, 0.16), armor, 24, 14)
uv("MF_TailPaddle_LeftLobe", (-3.40, -0.39, 0.91),
   (0.20, 0.25, 0.13), hide, 20, 12)
uv("MF_TailPaddle_RightLobe", (-3.40, 0.39, 0.91),
   (0.20, 0.25, 0.13), hide, 20, 12)
uv("MF_TailPaddle_UpperLobe", (-3.45, 0.0, 1.13),
   (0.19, 0.20, 0.12), hide, 20, 12)
uv("MF_TailPower_Channel", (-3.57, 0.0, 0.91),
   (0.045, 0.27, 0.055), power, 16, 10)

# Raised dorsal osteoderm plates in two offset rows.
for i in range(11):
    x = -1.18 + i * 0.24
    z = 1.48 - abs(x) * 0.025
    for side in (-1, 1):
        plate = uv("MF_DorsalScute", (x, side * 0.19, z),
                   (0.14, 0.12, 0.13), armor, 12, 8)
        plate.rotation_euler[1] = math.radians(-12 if side < 0 else 12)

# Small tail ridge plates.
for i in range(8):
    x = -1.48 - i * 0.22
    z = 1.13 - i * 0.022
    uv("MF_TailScute", (x, 0.0, z), (0.11, 0.10, 0.10), armor, 12, 8)

# Set origin near ground and select generated objects for convenient review.
bpy.ops.object.select_all(action="DESELECT")
generated = [o for o in collection.objects if o.get("mw_generator") == CREATURE]
for obj in generated:
    obj.select_set(True)
bpy.context.view_layer.objects.active = generated[0] if generated else None

# Export only this generator's collection objects; never export unrelated scene assets.
Path(EXPORT_PATH).parent.mkdir(parents=True, exist_ok=True)
bpy.ops.export_scene.gltf(
    filepath=EXPORT_PATH,
    export_format="GLB",
    use_selection=True,
    export_apply=True
)
print("MYSTERY WORLDS: exported Mirefang Crocodile greybox to", EXPORT_PATH)
print("Generated objects:", len(generated))
print("SIGNATURE POWER: Marshbreaker combo runtime behaviour is in the Unity Runtime scripts; this export contains creature geometry only.")
print("STATUS: enhanced primitive blockout only; sculpt, retopology, rig, textures, animation and Unity review remain.")

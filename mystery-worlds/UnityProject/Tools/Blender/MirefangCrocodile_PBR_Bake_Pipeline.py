"""
Mirefang Crocodile UV validation and PBR bake helper.
Blender 4.x. This is a production-pipeline utility, not a model generator.

Required objects in the active scene:
  MF_High_* : artist-authored high-poly source meshes
  MF_Low_*  : corresponding retopologized low-poly target meshes

The high/low suffix after the prefix must match exactly, e.g. MF_High_Body
and MF_Low_Body. Each low mesh must have a non-overlapping UV map authored
for the intended bake layout. The script deliberately refuses to bake the
existing primitive blockout collection.
"""
import bpy
import os
from mathutils import Vector

OUTPUT_DIR = bpy.path.abspath("//Mirefang_Bakes")
IMAGE_SIZE = 4096
BAKE_MARGIN = 16
AO_DISTANCE = 0.35
REQUIRED_PREFIX_HIGH = "MF_High_"
REQUIRED_PREFIX_LOW = "MF_Low_"

def fail(message):
    raise RuntimeError("[Mirefang PBR Bake] " + message)

def mesh_objects(prefix):
    return {
        obj.name[len(prefix):]: obj
        for obj in bpy.context.scene.objects
        if obj.type == "MESH" and obj.name.startswith(prefix)
    }

def validate_pair(high, low, key):
    if high.type != "MESH" or low.type != "MESH":
        fail(key + ": source and target must both be meshes.")
    if high == low:
        fail(key + ": source and target cannot be the same object.")
    if not low.data.uv_layers:
        fail(key + ": low mesh has no UV map.")
    if len(low.data.uv_layers) != 1:
        print("WARNING: %s has %d UV layers; active layer will be baked." %
              (low.name, len(low.data.uv_layers)))
    if len(high.data.polygons) < len(low.data.polygons):
        print("WARNING: %s has fewer polygons than target %s." %
              (high.name, low.name))
    if low.dimensions.length == 0 or high.dimensions.length == 0:
        fail(key + ": zero-size mesh detected.")

def make_image(name, path, colorspace):
    image = bpy.data.images.new(
        name=name, width=IMAGE_SIZE, height=IMAGE_SIZE,
        alpha=False, float_buffer=False
    )
    image.file_format = "PNG"
    image.colorspace_settings.name = colorspace
    image.filepath_raw = path
    return image

def ensure_bake_target_material(low, image):
    if not low.data.materials:
        material = bpy.data.materials.new(low.name + "_BakeTarget")
        material.use_nodes = True
        low.data.materials.append(material)
    for material in low.data.materials:
        material.use_nodes = True
        nodes = material.node_tree.nodes
        node = nodes.new("ShaderNodeTexImage")
        node.name = "Mirefang_Bake_Target"
        node.image = image
        for n in nodes:
            n.select = False
        node.select = True
        nodes.active = node

def bake_map(high, low, image, bake_type, normal_space="TANGENT"):
    scene = bpy.context.scene
    scene.render.engine = "CYCLES"
    scene.cycles.samples = 32
    scene.render.bake.use_selected_to_active = True
    scene.render.bake.use_clear = True
    scene.render.bake.margin = BAKE_MARGIN
    scene.render.bake.use_cage = False
    scene.render.bake.max_ray_distance = 0.08
    scene.cycles.bake_type = bake_type
    if bake_type == "NORMAL":
        scene.render.bake.normal_space = normal_space
    ensure_bake_target_material(low, image)

    bpy.ops.object.select_all(action="DESELECT")
    high.select_set(True)
    low.select_set(True)
    bpy.context.view_layer.objects.active = low
    bpy.ops.object.bake(type=bake_type)
    image.save()

def main():
    high_map = mesh_objects(REQUIRED_PREFIX_HIGH)
    low_map = mesh_objects(REQUIRED_PREFIX_LOW)
    if not high_map or not low_map:
        fail("No matched high/low production meshes found. Expected MF_High_* and MF_Low_*; refusing to bake placeholder blockout geometry.")
    keys = sorted(set(high_map) & set(low_map))
    missing_high = sorted(set(low_map) - set(high_map))
    missing_low = sorted(set(high_map) - set(low_map))
    if missing_high or missing_low:
        fail("Unmatched pairs. Missing high for %s; missing low for %s" %
             (missing_high, missing_low))
    if not keys:
        fail("No matching high/low mesh pairs.")
    for key in keys:
        validate_pair(high_map[key], low_map[key], key)

    os.makedirs(OUTPUT_DIR, exist_ok=True)
    scene = bpy.context.scene
    scene.render.engine = "CYCLES"
    scene.cycles.bake_type = "NORMAL"
    scene.render.bake.use_selected_to_active = True
    scene.render.bake.margin = BAKE_MARGIN

    # Per-part bake images keep the workflow deterministic and avoid accidental
    # material/UV overlap between independently authored texture sets.
    for key in keys:
        high, low = high_map[key], low_map[key]
        for bake_type, suffix, color_space in (
            ("NORMAL", "Normal", "Non-Color"),
            ("DIFFUSE", "BaseColor", "sRGB"),
            ("ROUGHNESS", "Roughness", "Non-Color"),
            ("AO", "AO", "Non-Color"),
        ):
            image_path = os.path.join(OUTPUT_DIR, "%s_%s.png" % (key, suffix))
            image = make_image("MF_%s_%s" % (key, suffix), image_path, color_space)
            if bake_type == "DIFFUSE":
                scene.render.bake.use_pass_color = True
                scene.render.bake.use_pass_direct = False
                scene.render.bake.use_pass_indirect = False
            bake_map(high, low, image, bake_type)
            print("BAKED:", image_path)

    print("Mirefang bake pass complete. Inspect every map and verify seams, cage projection, and color management before Unity import.")

if __name__ == "__main__":
    main()

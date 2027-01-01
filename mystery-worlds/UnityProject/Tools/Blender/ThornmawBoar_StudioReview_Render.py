"""Create non-destructive studio review renders from an imported Thornmaw Boar GLB.

Run:
  blender --background --python ThornmawBoar_StudioReview_Render.py -- input.glb output_dir

This imports a copy into a fresh scene and writes review PNGs only. It does not
change the source GLB, create a production rig, or certify visual quality.
"""
import bpy
import math
import sys
from pathlib import Path
from mathutils import Vector


def arguments():
    args = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    if len(args) != 2:
        raise SystemExit("Usage: blender --background --python script.py -- input.glb output_dir")
    source, output = map(Path, args)
    if not source.is_file():
        raise SystemExit("Input GLB does not exist: " + str(source))
    output.mkdir(parents=True, exist_ok=True)
    return source, output


def bounds(objects):
    points = []
    for obj in objects:
        if obj.type != "MESH":
            continue
        points.extend(obj.matrix_world @ Vector(corner) for corner in obj.bound_box)
    if not points:
        raise RuntimeError("Imported GLB contains no mesh objects with bounds")
    minimum = Vector(tuple(min(p[i] for p in points) for i in range(3)))
    maximum = Vector(tuple(max(p[i] for p in points) for i in range(3)))
    return minimum, maximum


def aim(camera, target):
    direction = Vector(target) - camera.location
    camera.rotation_euler = direction.to_track_quat("-Z", "Y").to_euler()


def make_area_light(name, location, energy, size, target):
    data = bpy.data.lights.new(name, "AREA")
    data.energy = energy
    data.shape = "DISK"
    data.size = size
    obj = bpy.data.objects.new(name, data)
    bpy.context.scene.collection.objects.link(obj)
    obj.location = location
    aim(obj, target)
    return obj


def main():
    source, output = arguments()
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete(use_global=False)
    bpy.ops.import_scene.gltf(filepath=str(source))
    imported = list(bpy.context.scene.objects)
    mesh_objects = [obj for obj in imported if obj.type == "MESH"]
    minimum, maximum = bounds(mesh_objects)
    center = (minimum + maximum) * 0.5
    dimensions = maximum - minimum
    radius = max(dimensions.length * 1.8, 3.0)

    scene = bpy.context.scene
    scene.render.engine = "BLENDER_EEVEE_NEXT"
    scene.render.resolution_x = 1400
    scene.render.resolution_y = 1400
    scene.render.resolution_percentage = 100
    scene.render.image_settings.file_format = "PNG"
    scene.render.film_transparent = False
    scene.view_settings.view_transform = "AgX"

    world = bpy.data.worlds.new("Thornmaw Studio World") if not bpy.data.worlds else bpy.data.worlds[0]
    scene.world = world
    world.use_nodes = True
    background = world.node_tree.nodes.get("Background")
    background.inputs["Color"].default_value = (0.055, 0.065, 0.08, 1.0)
    background.inputs["Strength"].default_value = 0.45

    target = (center.x, center.y, center.z)
    make_area_light("Key Softbox", (center.x + radius, center.y - radius, center.z + radius), 1800, radius * 0.8, target)
    make_area_light("Fill Softbox", (center.x + radius * 0.3, center.y + radius, center.z + radius * 0.25), 950, radius, target)
    make_area_light("Rim Softbox", (center.x - radius, center.y + radius * 0.4, center.z + radius * 0.7), 1500, radius * 0.65, target)

    camera_data = bpy.data.cameras.new("Thornmaw Review Camera")
    camera = bpy.data.objects.new("Thornmaw Review Camera", camera_data)
    scene.collection.objects.link(camera)
    scene.camera = camera
    camera_data.type = "ORTHO"
    camera_data.ortho_scale = max(dimensions.x, dimensions.y, dimensions.z) * 1.55

    # Thornmaw faces +X: front must look from +X; side profile from -Y.
    # Keep the three-quarter view from +X/-Y for a useful silhouette overview.
    views = {
        "front_3quarter": (center.x + radius, center.y - radius, center.z + dimensions.z * 0.22),
        "side": (center.x, center.y - radius, center.z + dimensions.z * 0.10),
        "front": (center.x + radius, center.y, center.z + dimensions.z * 0.10),
    }
    for name, location in views.items():
        camera.location = location
        aim(camera, target)
        scene.render.filepath = str(output / ("Thornmaw_" + name + ".png"))
        bpy.ops.render.render(write_still=True)
        print("REVIEW_RENDER:", scene.render.filepath)

    print("REVIEW_ONLY: source GLB was imported into a fresh scene; no source asset was overwritten.")
    print("BOUNDS_METERS_APPROX:", tuple(round(v, 4) for v in dimensions))
    print("LIMIT: studio renders support silhouette review only; topology, materials, rig, animation, provenance, Unity import, and device performance need separate acceptance.")


if __name__ == "__main__":
    main()

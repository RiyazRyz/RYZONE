"""Read-only geometry audit and three-view render for the staged Thornmaw sculpt starter.

Run after opening the .blend:
  blender --background ThornmawBoar_SculptStarter.blend --python ThornmawBoar_SculptReview_Audit.py -- --output-dir <folder>

This script adds temporary cameras/lights in memory for review renders, writes a JSON
geometry report and PNGs, and never saves changes back to the source .blend.
The output is diagnostic evidence only, not production acceptance.
"""
from pathlib import Path
import json
import math
import sys

import bpy
import bmesh
from mathutils import Vector

args = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
if "--output-dir" not in args:
    raise SystemExit("Required argument: --output-dir <folder>")
out_dir = Path(args[args.index("--output-dir") + 1]).resolve()
out_dir.mkdir(parents=True, exist_ok=True)

target = bpy.data.objects.get("Thornmaw_SculptBase_NOT_PRODUCTION")
if target is None or target.type != "MESH":
    raise RuntimeError("Expected Thornmaw_SculptBase_NOT_PRODUCTION mesh in the opened .blend")

mesh = target.data
bm = bmesh.new()
bm.from_mesh(mesh)
bm.edges.ensure_lookup_table()
bm.verts.ensure_lookup_table()
bm.faces.ensure_lookup_table()
non_manifold_edges = sum(1 for edge in bm.edges if not edge.is_manifold)
boundary_edges = sum(1 for edge in bm.edges if edge.is_boundary)
loose_vertices = sum(1 for vert in bm.verts if not vert.link_edges)
zero_area_faces = sum(1 for face in bm.faces if face.calc_area() <= 1e-12)
bm.free()

world_corners = [target.matrix_world @ Vector(corner) for corner in target.bound_box]
mins = [min(v[i] for v in world_corners) for i in range(3)]
maxs = [max(v[i] for v in world_corners) for i in range(3)]
dimensions = [maxs[i] - mins[i] for i in range(3)]
center = Vector([(mins[i] + maxs[i]) * 0.5 for i in range(3)])
radius = max(max(dimensions) * 1.9, 2.0)

report = {
    "scope": "read-only geometry diagnostics; not production approval",
    "asset_id": target.get("asset_id", ""),
    "status_tag": target.get("status", ""),
    "blender_version": bpy.app.version_string,
    "blend_file": bpy.data.filepath,
    "mesh_object": target.name,
    "vertices": len(mesh.vertices),
    "edges": len(mesh.edges),
    "polygons": len(mesh.polygons),
    "materials_assigned": sum(1 for slot in target.material_slots if slot.material),
    "modifiers": [{"name": m.name, "type": m.type, "show_viewport": m.show_viewport} for m in target.modifiers],
    "bounds_world_units": {"min": mins, "max": maxs, "dimensions": dimensions},
    "topology_diagnostics": {
        "non_manifold_edges": non_manifold_edges,
        "boundary_edges": boundary_edges,
        "loose_vertices": loose_vertices,
        "zero_or_near_zero_area_faces": zero_area_faces,
    },
    "limitations": [
        "Topology counts are diagnostics, not a retopology or deformation acceptance test.",
        "No UV, texture, PBR, rig, skin weights, animation, licence, Unity import, or Android runtime validation is performed.",
        "Three rendered views are visual-review aids only and do not establish production quality.",
    ],
}
report_path = out_dir / "Thornmaw_SculptGeometry_Audit.json"
report_path.write_text(json.dumps(report, indent=2), encoding="utf-8")

# Temporary studio setup: no save operation is performed.
scene = bpy.context.scene
available_engines = {
    item.identifier
    for item in scene.render.bl_rna.properties["engine"].enum_items
}
if "BLENDER_EEVEE_NEXT" in available_engines:
    scene.render.engine = "BLENDER_EEVEE_NEXT"
elif "BLENDER_EEVEE" in available_engines:
    scene.render.engine = "BLENDER_EEVEE"
elif "BLENDER_WORKBENCH" in available_engines:
    scene.render.engine = "BLENDER_WORKBENCH"
else:
    raise RuntimeError(f"No supported render engine available: {sorted(available_engines)}")
scene.render.resolution_x = 1024
scene.render.resolution_y = 1024
scene.render.resolution_percentage = 75
scene.render.image_settings.file_format = "PNG"
scene.render.film_transparent = False
scene.world.color = (0.035, 0.035, 0.035)

def aim(obj, point):
    obj.rotation_euler = (Vector(point) - obj.location).to_track_quat("-Z", "Y").to_euler()

camera_data = bpy.data.cameras.new("TEMP_ThornmawReviewCamera")
camera = bpy.data.objects.new("TEMP_ThornmawReviewCamera", camera_data)
scene.collection.objects.link(camera)
camera.data.type = "ORTHO"
camera.data.ortho_scale = max(max(dimensions) * 1.65, 2.5)
scene.camera = camera

def add_area(name, location, energy, size):
    data = bpy.data.lights.new(name, "AREA")
    data.energy = energy
    data.shape = "DISK"
    data.size = size
    obj = bpy.data.objects.new(name, data)
    scene.collection.objects.link(obj)
    obj.location = Vector(location)
    aim(obj, center)
    return obj

add_area("TEMP_Key", center + Vector((radius, -radius, radius)), 1800, radius * 0.9)
add_area("TEMP_Fill", center + Vector((-radius, -radius * 0.25, radius * 0.35)), 900, radius)
add_area("TEMP_Rim", center + Vector((0, radius, radius * 0.65)), 1400, radius * 0.8)

views = {
    "front": Vector((radius, -radius * 0.08, radius * 0.12)),
    "side": Vector((radius * 0.08, -radius, radius * 0.12)),
    "three_quarter": Vector((radius, -radius, radius * 0.35)),
}
for label, direction in views.items():
    camera.location = center + direction
    aim(camera, center)
    scene.render.filepath = str(out_dir / f"Thornmaw_Sculpt_{label}.png")
    bpy.ops.render.render(write_still=True)

print("THORNMAW GEOMETRY AUDIT:", report_path)
print("TOPOLOGY:", json.dumps(report["topology_diagnostics"], sort_keys=True))
print("RENDERED REVIEW VIEWS:", ", ".join(views))
print("LIMIT: diagnostic geometry and render evidence only; not production acceptance.")

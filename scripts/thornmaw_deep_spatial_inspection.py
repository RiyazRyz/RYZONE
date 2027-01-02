import bpy
import csv
import json
import math
import os
from mathutils import Vector
from mathutils.bvhtree import BVHTree

# READ-ONLY inspection. This script never saves the source Blend file.
OUTDIR = os.path.abspath("thornmaw_inspection")
os.makedirs(OUTDIR, exist_ok=True)
scene = bpy.context.scene
factor = float(scene.unit_settings.scale_length or 1.0)
depsgraph = bpy.context.evaluated_depsgraph_get()
objects = sorted((o for o in bpy.data.objects if o.type == "MESH"), key=lambda o: o.name)
if len(objects) != 56:
    raise RuntimeError("Expected 56 mesh objects; found %d" % len(objects))

def metres(value):
    return round(float(value) * factor, 6)

def vec_metres(values):
    return [metres(v) for v in values]

def aabb_distance(a, b):
    return math.sqrt(sum(
        max(0.0, a["bbox_min_raw"][i] - b["bbox_max_raw"][i],
            b["bbox_min_raw"][i] - a["bbox_max_raw"][i]) ** 2
        for i in range(3)
    ))

# Copy evaluated geometry into ordinary Python-owned data before to_mesh_clear().
rows = []
geometry = {}
all_points = []
invalid_polygon_total = 0
for obj in objects:
    evaluated = obj.evaluated_get(depsgraph)
    mesh = evaluated.to_mesh()
    try:
        mesh.calc_loop_triangles()
        matrix = evaluated.matrix_world.copy()
        points = [matrix @ vertex.co.copy() for vertex in mesh.vertices]
        polygons = []
        invalid_count = 0
        for polygon in mesh.polygons:
            indices = tuple(int(index) for index in polygon.vertices)
            if len(indices) < 3:
                invalid_count += 1
                continue
            polygons.append(indices)
        invalid_polygon_total += invalid_count
        triangle_count = len(mesh.loop_triangles)
        materials = [slot.material.name if slot.material else None for slot in obj.material_slots]
        uv_layers = [layer.name for layer in mesh.uv_layers]
        # All values below are detached copies; no evaluated mesh references escape.
        geometry[obj.name] = {
            "points": points[:],
            "polygons": polygons[:],
            "triangle_count": int(triangle_count),
            "vertex_count": len(points),
            "invalid_polygon_count": invalid_count,
            "materials": materials[:],
            "uv_layers": uv_layers[:],
        }
    finally:
        evaluated.to_mesh_clear()

    points = geometry[obj.name]["points"]
    all_points.extend(points)
    if points:
        lo = [min(point[i] for point in points) for i in range(3)]
        hi = [max(point[i] for point in points) for i in range(3)]
        centre = [(lo[i] + hi[i]) / 2.0 for i in range(3)]
        size = [hi[i] - lo[i] for i in range(3)]
    else:
        lo = hi = centre = size = [0.0, 0.0, 0.0]
    valid_surface = bool(points and geometry[obj.name]["polygons"])
    rows.append({
        "name": obj.name,
        "triangles": geometry[obj.name]["triangle_count"],
        "vertices": geometry[obj.name]["vertex_count"],
        "polygons": len(geometry[obj.name]["polygons"]),
        "invalid_polygon_count": geometry[obj.name]["invalid_polygon_count"],
        "bbox_min_raw": lo,
        "bbox_max_raw": hi,
        "bbox_min_m": vec_metres(lo),
        "bbox_max_m": vec_metres(hi),
        "size_xyz_m": vec_metres(size),
        "centre_xyz_m": vec_metres(centre),
        "relative_centre_xyz": [0.0, 0.0, 0.0],
        "material": geometry[obj.name]["materials"],
        "uv_layer": geometry[obj.name]["uv_layers"],
        "classification": "NOT_CLASSIFIED",
        "status": "READY" if valid_surface else "EMPTY_MESH",
    })

if not all_points:
    raise RuntimeError("All evaluated mesh objects are empty")
overall_min = [min(point[i] for point in all_points) for i in range(3)]
overall_max = [max(point[i] for point in all_points) for i in range(3)]
overall_size = [overall_max[i] - overall_min[i] for i in range(3)]
for row in rows:
    centre_raw = [(row["bbox_min_raw"][i] + row["bbox_max_raw"][i]) / 2.0 for i in range(3)]
    row["relative_centre_xyz"] = [
        round((centre_raw[i] - overall_min[i]) / overall_size[i], 6) if overall_size[i] else 0.0
        for i in range(3)
    ]

# Construct BVH trees only from copied evaluated world-space geometry.
trees = {}
for row in rows:
    name = row["name"]
    data = geometry[name]
    if data["vertex_count"] == 0 or not data["polygons"]:
        row["status"] = "EMPTY_MESH"
        continue
    try:
        trees[name] = BVHTree.FromPolygons(data["points"], data["polygons"], all_triangles=False)
    except Exception as exc:
        row["status"] = "EMPTY_MESH"
        row["bvh_error"] = "%s: %s" % (type(exc).__name__, str(exc))

# Evaluate all 1,540 unordered pairs. AABB is a lower bound for surface distance.
pair_records = []
pair_lookup = {}
nearest_aabb = {row["name"]: [] for row in rows}
for i, a in enumerate(rows):
    for b in rows[i + 1:]:
        d = aabb_distance(a, b)
        pair = {"mesh_a": a["name"], "mesh_b": b["name"],
                "aabb_distance_m": metres(d), "aabb_distance_raw": d}
        pair_records.append(pair)
        pair_lookup[(a["name"], b["name"])] = pair
        nearest_aabb[a["name"]].append((d, b["name"]))
        nearest_aabb[b["name"]].append((d, a["name"]))

for name in nearest_aabb:
    nearest_aabb[name].sort(key=lambda item: item[0])

# Candidate pairs within 5 cm, plus each mesh's nearest AABB neighbour.
query_pairs = set()
for pair in pair_records:
    if pair["aabb_distance_raw"] <= (0.05 / factor):
        query_pairs.add((pair["mesh_a"], pair["mesh_b"]))
for row in rows:
    name = row["name"]
    if nearest_aabb[name]:
        other = nearest_aabb[name][0][1]
        query_pairs.add(tuple(sorted((name, other))))

def directed_vertex_surface_min(points, tree):
    best = float("inf")
    for point in points:
        hit = tree.find_nearest(point)
        if hit and hit[3] is not None:
            best = min(best, float(hit[3]))
    return best

for pair in pair_records:
    a_name, b_name = pair["mesh_a"], pair["mesh_b"]
    a_tree, b_tree = trees.get(a_name), trees.get(b_name)
    pair["bvh_overlap_pair_count"] = 0
    pair["vertex_to_surface_distance_m"] = None
    pair["distance_method"] = (
        "Bidirectional evaluated mesh-vertex to opposing BVHTree triangle surface; "
        "not exact triangle-to-triangle minimum distance."
    )
    pair["query_performed"] = False
    if not a_tree or not b_tree:
        pair["status"] = "EMPTY_MESH"
        continue
    aabb_raw = pair["aabb_distance_raw"]
    # Overlap candidates are tested only where AABBs touch or overlap.
    if aabb_raw <= 1e-9:
        try:
            pair["bvh_overlap_pair_count"] = len(a_tree.overlap(b_tree))
        except Exception as exc:
            pair["bvh_overlap_error"] = "%s: %s" % (type(exc).__name__, str(exc))
    if (a_name, b_name) not in query_pairs:
        pair["status"] = "NOT_QUERIED_AABB_FAR"
        continue
    distance_ab = directed_vertex_surface_min(geometry[a_name]["points"], b_tree)
    distance_ba = directed_vertex_surface_min(geometry[b_name]["points"], a_tree)
    best = min(distance_ab, distance_ba)
    pair["query_performed"] = True
    pair["vertex_to_surface_distance_m"] = metres(best) if math.isfinite(best) else None
    if pair["bvh_overlap_pair_count"] > 0:
        pair["status"] = "INTERSECTING_CANDIDATE"
    elif not math.isfinite(best):
        pair["status"] = "EMPTY_MESH"
    elif (best * factor) <= 0.001:
        pair["status"] = "TOUCHING_NEAR"
    elif (best * factor) <= 0.01:
        pair["status"] = "NEAR_GAP"
    else:
        pair["status"] = "SEPARATED"

# Per-mesh nearest result is guaranteed: every mesh's nearest AABB neighbour was queried.
per_mesh = []
for row in rows:
    name = row["name"]
    if row["status"] == "EMPTY_MESH" or not nearest_aabb[name]:
        per_mesh.append({"mesh": name, "status": "EMPTY_MESH",
                         "classification": "NOT_CLASSIFIED"})
        continue
    other = nearest_aabb[name][0][1]
    key = tuple(sorted((name, other)))
    pair = pair_lookup[key]
    per_mesh.append({
        "mesh": name,
        "nearest_aabb_mesh": other,
        "nearest_aabb_distance_m": pair["aabb_distance_m"],
        "nearest_surface_distance_m": pair["vertex_to_surface_distance_m"],
        "bvh_overlap_pair_count": pair["bvh_overlap_pair_count"],
        "status": pair["status"],
        "classification": "NOT_CLASSIFIED",
        "distance_method": pair["distance_method"],
    })

# Preserve the previously defined accessory grouping; no object is renamed or classified.
def is_accessory(name):
    return (name.startswith("Bristle tuft") or name.startswith("Keratin ridge thorn")
            or name.startswith("Tusks") or name == "Tail")

main18 = [row for row in rows if not is_accessory(row["name"])]
triangle_total = sum(row["triangles"] for row in rows)
remaining_triangles = sum(row["triangles"] for row in main18)
if len(main18) != 18 or remaining_triangles != 13784 or triangle_total != 15000:
    raise RuntimeError(
        "Baseline count mismatch: meshes=%d triangles=%d remaining_meshes=%d remaining_triangles=%d"
        % (len(rows), triangle_total, len(main18), remaining_triangles)
    )

def subset(prefix):
    return [row for row in rows if row["name"].startswith(prefix)]

bristles = subset("Bristle tuft")
thorns = subset("Keratin ridge thorn")
tusks = subset("Tusks")
tail = next((row for row in rows if row["name"] == "Tail"), None)
body = next((row for row in rows if row["name"].startswith("Body")), None)
tail_check = {
    "tail_centre_xyz_m": tail["centre_xyz_m"] if tail else None,
    "body_centre_xyz_m": body["centre_xyz_m"] if body else None,
    "delta_x_tail_minus_body_m": round(tail["centre_xyz_m"][0] - body["centre_xyz_m"][0], 6)
        if tail and body else None,
    "attachment": "NOT_CONFIRMED",
}
tusk_checks = [{"tusk": row["name"], "attachment": "NOT_CONFIRMED",
                "classification": "NOT_CLASSIFIED"} for row in tusks]

report = {
    "report_status": "GENERATED",
    "production_status": "NOT_APPROVED",
    "inspection_scope": "READ_ONLY; evaluated mesh copies only; source Blend is not saved",
    "classification_all": "NOT_CLASSIFIED",
    "source_blend": bpy.data.filepath,
    "blender_version": bpy.app.version_string,
    "scene_units": {"system": scene.unit_settings.system,
                    "scale_length": scene.unit_settings.scale_length,
                    "length_unit": scene.unit_settings.length_unit},
    "mesh_count": len(rows),
    "triangle_total": triangle_total,
    "invalid_polygon_total": invalid_polygon_total,
    "empty_mesh_count": sum(1 for row in rows if row["status"] == "EMPTY_MESH"),
    "overall_model_size_xyz_m": vec_metres(overall_size),
    "ground_z_min_m": metres(overall_min[2]),
    "pair_count_expected": 1540,
    "pair_count_reported": len(pair_records),
    "pair_count_full_surface_queries": sum(1 for pair in pair_records if pair["query_performed"]),
    "aabb_candidate_threshold_m": 0.05,
    "aabb_candidate_threshold_raw_units": 0.05 / factor,
    "pairs": pair_records,
    "per_mesh_nearest": per_mesh,
    "remaining_18": {"mesh_count": len(main18), "triangle_total": remaining_triangles,
                     "classification": "NOT_CLASSIFIED", "meshes": main18},
    "meshes": rows,
    "bristle_positions": bristles,
    "thorn_positions": thorns,
    "tusk_checks": tusk_checks,
    "tail_check": tail_check,
    "distance_limitations": (
        "Distance is the minimum of the two directed mesh-vertex-to-opposing-BVHTree-surface "
        "queries. It is not exact triangle-to-triangle minimum distance. AABB distance is a "
        "lower bound; pairs farther than 0.05 m are not fully queried unless they are the "
        "nearest AABB neighbour of a mesh."
    ),
    "intersection_limitations": (
        "BVHTree.overlap polygon-pair results are INTERSECTING_CANDIDATE only and do not prove "
        "physical attachment."
    ),
}
with open(os.path.join(OUTDIR, "Thornmaw_Deep_Spatial_Inspection.json"), "w", encoding="utf-8") as handle:
    json.dump(report, handle, indent=2, ensure_ascii=False)

fields = ["name", "triangles", "vertices", "polygons", "invalid_polygon_count",
          "size_xyz_m", "centre_xyz_m", "relative_centre_xyz", "material", "uv_layer",
          "classification", "status"]
with open(os.path.join(OUTDIR, "Thornmaw_56_Mesh_Spatial_Table.csv"), "w",
          newline="", encoding="utf-8-sig") as handle:
    writer = csv.DictWriter(handle, fieldnames=fields)
    writer.writeheader()
    for row in rows:
        writer.writerow({key: json.dumps(row[key], ensure_ascii=False)
                         if isinstance(row[key], (list, dict)) else row[key]
                         for key in fields})

outputs = {
    "Thornmaw_Remaining_18_Meshes.json": {
        "classification": "NOT_CLASSIFIED", "mesh_count": len(main18),
        "triangle_total": remaining_triangles, "meshes": main18},
    "Thornmaw_Surface_Proximity.json": {
        "method": "bidirectional vertex-to-BVHTree-surface",
        "per_mesh_nearest": per_mesh, "pairs": pair_records},
    "Thornmaw_Intersection_Report.json": {
        "method": "BVHTree.overlap polygon-pair candidates; not attachment proof",
        "pairs": [pair for pair in pair_records if pair["bvh_overlap_pair_count"] > 0]},
    "Thornmaw_Disconnected_Candidates.json": {
        "candidates": [pair for pair in pair_records
                       if pair["status"] in ("SEPARATED", "NEAR_GAP")]},
    "Thornmaw_Tusk_Tail_Bristle_Thorn_Verification.json": {
        "tusks": tusk_checks, "tail": tail_check, "bristles": bristles, "thorns": thorns},
}
for filename, data in outputs.items():
    with open(os.path.join(OUTDIR, filename), "w", encoding="utf-8") as handle:
        json.dump(data, handle, indent=2, ensure_ascii=False)

print("SUMMARY meshes=%d triangles=%d pairs=%d full_surface_queries=%d remaining=%d/%d"
      % (len(rows), triangle_total, len(pair_records),
         sum(1 for pair in pair_records if pair["query_performed"]),
         len(main18), remaining_triangles))
print("CLASSIFICATION=NOT_CLASSIFIED PRODUCTION_STATUS=NOT_APPROVED")
for filename in ["Thornmaw_Deep_Spatial_Inspection.json",
                 "Thornmaw_56_Mesh_Spatial_Table.csv"] + list(outputs):
    path = os.path.join(OUTDIR, filename)
    if not os.path.isfile(path) or os.path.getsize(path) == 0:
        raise RuntimeError("Missing or empty report: " + filename)
    print("REPORT", filename, os.path.getsize(path))

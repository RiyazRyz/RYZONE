import bpy, os, json, csv, math
from mathutils import Vector
from mathutils.bvhtree import BVHTree

# READ-ONLY proposal generation. Never move objects or save the source Blend.
OUT = os.path.abspath("thornmaw_proposal")
os.makedirs(OUT, exist_ok=True)
scene = bpy.context.scene
deps = bpy.context.evaluated_depsgraph_get()
scale = float(scene.unit_settings.scale_length or 1.0)
def m(v): return round(float(v) * scale, 6)
def vec(v): return [m(v.x), m(v.y), m(v.z)]

def evaluated(obj):
    ev = obj.evaluated_get(deps)
    me = ev.to_mesh()
    try:
        vs = [ev.matrix_world @ v.co.copy() for v in me.vertices]
        fs = [tuple(p.vertices) for p in me.polygons if len(p.vertices) >= 3]
        tree = BVHTree.FromPolygons(vs, fs, all_triangles=False) if vs and fs else None
        centre = sum(vs, Vector((0,0,0))) / len(vs) if vs else Vector((0,0,0))
        return {"name": obj.name, "vertices": vs, "faces": fs, "tree": tree,
                "centre": centre, "triangles": sum(max(0, len(p.vertices)-2) for p in me.polygons),
                "origin": obj.matrix_world.translation.copy()}
    finally:
        ev.to_mesh_clear()

meshes = {o.name: evaluated(o) for o in bpy.data.objects if o.type == "MESH"}
def pick(prefix):
    return next((v for k,v in meshes.items() if k.startswith(prefix)), None)
body, chest, neck = pick("Body"), pick("Chest"), pick("Neck")
if not all((body, chest, neck)):
    raise RuntimeError("Body/Chest/Neck surface mesh missing")
targets = [body, chest, neck]
bristle_names = ["Bristle tuft"] + ["Bristle tuft.%03d" % i for i in range(1,26)]
thorn_names = sorted(k for k in meshes if k.startswith("Keratin ridge thorn"))
if len(bristle_names) != 26 or any(n not in meshes for n in bristle_names):
    raise RuntimeError("Expected all 26 bristle meshes")
if len(thorn_names) != 9:
    raise RuntimeError("Expected 9 thorn meshes")

def nearest_surface(source, target_list):
    best = None
    for target in target_list:
        tree = target["tree"]
        if not tree: continue
        for p in source["vertices"]:
            hit = tree.find_nearest(p)
            if hit and hit[0] is not None and hit[3] is not None:
                d = float(hit[3])
                if best is None or d < best["distance"]:
                    best = {"distance": d, "source_point": p.copy(),
                            "surface_point": hit[0].copy(), "normal": hit[1].copy(),
                            "target": target["name"], "polygon_index": hit[2]}
    return best

def overlap_count(a, b):
    # Fail closed: missing BVH trees or query errors are unknown, never zero.
    if not a["tree"] or not b["tree"]:
        return None
    try:
        return len(a["tree"].overlap(b["tree"]))
    except Exception:
        return None

# Bristle evidence and proposal. A bristle is proposed only when no overlap candidate exists.
bristle_rows = []
separated = []
for name in bristle_names:
    src = meshes[name]
    nearest = nearest_surface(src, targets)
    if nearest is None: raise RuntimeError("No target surface query for " + name)
    overlaps = {t["name"]: overlap_count(src, t) for t in targets}
    overlap_verified = all(v is not None for v in overlaps.values())
    overlap_total = sum(overlaps.values()) if overlap_verified else None
    is_separated = overlap_verified and overlap_total == 0
    if not overlap_verified:
        row = {
          "mesh": name, "action": "NOT_VERIFIED_OVERLAP_QUERY",
          "current_centroid_xyz_m": vec(src["centre"]),
          "current_object_origin_xyz_m": vec(src["origin"]),
          "current_nearest_target": nearest["target"],
          "current_surface_distance_m": m(nearest["distance"]),
          "overlap_candidates_by_target": overlaps,
          "note": "At least one overlap query was unavailable or failed; do not classify as separated or propose movement."
        }
    elif is_separated:
        direction = nearest["source_point"] - nearest["surface_point"]
        if direction.length < 1e-9:
            direction = nearest["normal"].copy()
        direction.normalize()
        penetration = 0.006  # 6 mm shallow embed; proposal only
        proposed_root = nearest["surface_point"] - direction * (penetration / scale)
        delta = proposed_root - nearest["source_point"]
        proposed_origin = src["origin"] + delta
        proposed_centre = src["centre"] + delta
        row = {
          "mesh": name, "action": "PROPOSE_TRANSLATION_ONLY_NOT_APPLIED",
          "current_centroid_xyz_m": vec(src["centre"]),
          "current_object_origin_xyz_m": vec(src["origin"]),
          "current_nearest_target": nearest["target"],
          "current_surface_distance_m": m(nearest["distance"]),
          "closest_bristle_vertex_xyz_m": vec(nearest["source_point"]),
          "target_surface_point_xyz_m": vec(nearest["surface_point"]),
          "proposed_root_point_xyz_m": vec(proposed_root),
          "proposed_translation_xyz_m": vec(delta),
          "proposed_object_origin_xyz_m": vec(proposed_origin),
          "proposed_centroid_xyz_m": vec(proposed_centre),
          "proposed_embed_depth_m": penetration,
          "overlap_candidates_by_target": overlaps,
          "note": "Nearest evaluated vertex-to-surface proposal; not a geometry edit or attachment proof."
        }
        separated.append(row)
    else:
        row = {
          "mesh": name, "action": "KEEP_CURRENT_POSITION_OVERLAP_CANDIDATE",
          "current_centroid_xyz_m": vec(src["centre"]),
          "current_nearest_target": nearest["target"],
          "current_surface_distance_m": m(nearest["distance"]),
          "overlap_candidates_by_target": overlaps,
          "note": "Existing overlap candidate; no movement proposed."
        }
    bristle_rows.append(row)

# Option A arithmetic: remove only separated bristles; calculate exact mesh triangle total.
separated_names = {r["mesh"] for r in separated}
removed_triangles = sum(meshes[n]["triangles"] for n in separated_names)
bristle_triangle_total = sum(meshes[n]["triangles"] for n in bristle_names)
all_triangle_total = sum(v["triangles"] for v in meshes.values())

# Thorn root distances to Body/Chest/Neck; overlap candidates are not proof of attachment.
thorn_rows = []
for name in thorn_names:
    src = meshes[name]
    nearest = nearest_surface(src, targets)
    overlaps = {t["name"]: overlap_count(src, t) for t in targets}
    thorn_rows.append({
      "thorn": name,
      "nearest_target": nearest["target"] if nearest else None,
      "nearest_vertex_to_surface_distance_m": m(nearest["distance"]) if nearest else None,
      "closest_thorn_vertex_xyz_m": vec(nearest["source_point"]) if nearest else None,
      "target_surface_point_xyz_m": vec(nearest["surface_point"]) if nearest else None,
      "overlap_candidates_by_target": overlaps,
      "overlap_candidate_total": sum(overlaps.values()) if all(v is not None for v in overlaps.values()) else None,
      "status": ("NOT_VERIFIED_OVERLAP_QUERY" if not all(v is not None for v in overlaps.values()) else
                 ("INTERSECTING_CANDIDATE_NOT_ATTACHMENT_PROOF" if sum(overlaps.values()) else "ROOT_GAP_CANDIDATE")),
      "measurement_limit": "Bidirectional or nearest evaluated vertex-to-BVHTree surface approximation; not exact triangle-to-triangle minimum."
    })

# Extra oblique tusk-root renders: temporary camera only; no mesh/material/transform edits.
muzzle = pick("Muzzle")
tusks = [meshes[k] for k in sorted(k for k in meshes if k.startswith("Tusks"))]
def closest_midpoint(a, b):
    best = None
    for p in a["vertices"]:
        hit = b["tree"].find_nearest(p) if b["tree"] else None
        if hit and hit[0] is not None and hit[3] is not None and (best is None or hit[3] < best[0]):
            best = (float(hit[3]), (p + hit[0]) * .5)
    return best[1] if best else (a["centre"] + b["centre"]) * .5
old_camera = scene.camera
old_engine = scene.render.engine
old_res = (scene.render.resolution_x, scene.render.resolution_y, scene.render.resolution_percentage)
old_path = scene.render.filepath
old_format = scene.render.image_settings.file_format
old_shading = scene.display.shading.type
created = []
cam_data = bpy.data.cameras.new("TEMP_Tusk_Oblique_Camera")
cam = bpy.data.objects.new("TEMP_Tusk_Oblique_Camera", cam_data)
scene.collection.objects.link(cam); created.append(cam)
scene.camera = cam; cam_data.type = "ORTHO"; cam_data.ortho_scale = 0.72
scene.render.engine = "BLENDER_WORKBENCH"
scene.display.shading.light = "STUDIO"; scene.display.shading.color_type = "MATERIAL"
scene.display.shading.show_shadows = True; scene.display.shading.show_cavity = True
scene.render.resolution_x = 1400; scene.render.resolution_y = 1200; scene.render.resolution_percentage = 100
scene.render.image_settings.file_format = "PNG"
allv = [p for g in meshes.values() for p in g["vertices"]]
extent = max((max(p.x for p in allv)-min(p.x for p in allv)), (max(p.y for p in allv)-min(p.y for p in allv)), (max(p.z for p in allv)-min(p.z for p in allv)), 1.0)
for i, tusk in enumerate(tusks):
    focus = closest_midpoint(tusk, muzzle)
    for suffix, direction in [("ObliqueA", Vector((1.0,-0.65,0.45))), ("ObliqueB", Vector((-1.0,0.65,0.45)))]:
        cam.location = focus + direction.normalized() * extent * 2.2
        cam.rotation_euler = (focus-cam.location).to_track_quat("-Z","Y").to_euler()
        scene.render.filepath = os.path.join(OUT, "Thornmaw_Tusk_%s_%02d.png" % (suffix, i+1))
        bpy.ops.render.render(write_still=True)
for ob in created:
    bpy.data.objects.remove(ob, do_unlink=True)
bpy.data.cameras.remove(cam_data)
scene.camera = old_camera; scene.render.engine = old_engine
scene.render.resolution_x, scene.render.resolution_y, scene.render.resolution_percentage = old_res
scene.render.filepath = old_path; scene.render.image_settings.file_format = old_format
scene.display.shading.type = old_shading

proposal = {
 "status": "PROPOSAL_ONLY_NOT_APPLIED",
 "classification": "NOT_CLASSIFIED",
 "production_approval": "NOT_APPROVED",
 "source_blend_read_only": True,
 "source_blend_saved": False,
 "object_geometry_or_transforms_modified": False,
 "bristle_count": len(bristle_names),
 "bristle_separated_count": len(separated),
 "bristle_existing_overlap_candidate_count": sum(1 for r in bristle_rows if r["action"] == "KEEP_CURRENT_POSITION_OVERLAP_CANDIDATE"),
 "bristle_not_verified_count": sum(1 for r in bristle_rows if r["action"] == "NOT_VERIFIED_OVERLAP_QUERY"),
 "option_A": {
   "action": "DELETE_SEPARATED_BRISTLES_ONLY",
   "bristles_to_delete": sorted(separated_names),
   "bristle_meshes_removed": len(separated),
   "triangles_removed": removed_triangles,
   "bristle_triangles_before": bristle_triangle_total,
   "bristle_triangles_remaining": bristle_triangle_total-removed_triangles,
   "whole_model_triangles_before": all_triangle_total,
   "whole_model_triangles_after": all_triangle_total-removed_triangles,
   "status": "CALCULATED_ONLY_NOT_APPLIED"
 },
 "option_B": {
   "action": "MOVE_SEPARATED_BRISTLES_TO_NEAREST_BODY_CHEST_NECK_SURFACE",
   "proposed_shallow_embed_m": 0.006,
   "proposed_count": len(separated),
   "existing_overlap_candidates_unchanged": sum(1 for r in bristle_rows if r["action"] == "KEEP_CURRENT_POSITION_OVERLAP_CANDIDATE"),
   "not_verified_queries_unchanged": sum(1 for r in bristle_rows if r["action"] == "NOT_VERIFIED_OVERLAP_QUERY"),
   "items": bristle_rows,
   "status": "COORDINATE_PROPOSAL_ONLY_NOT_APPLIED",
   "limitation": "Rigid translation based on nearest bristle vertex and nearest target surface point. Requires visual review and approval before any working-copy edit."
 },
 "option_C": {
   "action": "KEEP_ALL_CURRENT_POSITIONS",
   "expected_visual": "Existing distal bristles remain visibly detached from the rear torso; the gaps may read as floating tufts or an intentionally exaggerated dorsal trail.",
   "status": "VISUAL_INTERPRETATION_NOT_RENDERED_AS_NEW_OPTION"
 },
 "thorn_root_review": {
   "thorn_count": len(thorn_rows),
   "items": thorn_rows,
   "overlap_candidate_count": sum(1 for r in thorn_rows if r["overlap_candidate_total"] is not None and r["overlap_candidate_total"] > 0),
   "gap_candidate_count": sum(1 for r in thorn_rows if r["overlap_candidate_total"] == 0),
   "not_verified_query_count": sum(1 for r in thorn_rows if r["overlap_candidate_total"] is None),
   "classification": "NOT_CLASSIFIED",
   "note": "Overlap candidates are not proof of attachment; zero overlap with vertex-surface distance is a gap candidate."
 },
 "tusk_oblique_images": ["Thornmaw_Tusk_ObliqueA_01.png","Thornmaw_Tusk_ObliqueB_01.png","Thornmaw_Tusk_ObliqueA_02.png","Thornmaw_Tusk_ObliqueB_02.png"],
 "other_validation": {"non_manifold":"NOT_VERIFIED","normals":"NOT_VERIFIED","uv_overlap":"NOT_VERIFIED","self_intersection":"NOT_VERIFIED"},
 "rigging": "NOT_STARTED"
}
with open(os.path.join(OUT,"Thornmaw_Bristle_Options_And_Surface_Proposal.json"),"w",encoding="utf8") as f:
    json.dump(proposal,f,indent=2,ensure_ascii=False)
with open(os.path.join(OUT,"Thornmaw_Bristle_Position_Proposal.csv"),"w",newline="",encoding="utf-8-sig") as f:
    fields = sorted({k for row in bristle_rows for k in row})
    writer = csv.DictWriter(f,fieldnames=fields); writer.writeheader(); writer.writerows(bristle_rows)
with open(os.path.join(OUT,"Thornmaw_Thorn_Root_Distance_Review.json"),"w",encoding="utf8") as f:
    json.dump(proposal["thorn_root_review"],f,indent=2,ensure_ascii=False)
print("PROPOSAL_ONLY bristles=%d separated_verified=%d overlap_candidates=%d not_verified=%d optionA_removed_triangles=%d thorns=%d thorn_overlap=%d thorn_gap_candidates=%d thorn_not_verified=%d"
      % (len(bristle_names),len(separated),
         proposal["bristle_existing_overlap_candidate_count"],
         proposal["bristle_not_verified_count"],removed_triangles,len(thorn_rows),
         proposal["thorn_root_review"]["overlap_candidate_count"],
         proposal["thorn_root_review"]["gap_candidate_count"],
         proposal["thorn_root_review"]["not_verified_query_count"]))
print("SOURCE_BLEND_SAVED=False GEOMETRY_TRANSFORMS_MODIFIED=False CLASSIFICATION=NOT_CLASSIFIED PRODUCTION=NOT_APPROVED")

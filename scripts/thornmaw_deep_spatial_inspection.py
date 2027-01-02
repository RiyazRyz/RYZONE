import bpy, csv, json, math, os, re
from mathutils import Vector, Quaternion
from mathutils.kdtree import KDTree

args = __import__("sys").argv
outdir = os.path.abspath("thornmaw_inspection")
os.makedirs(outdir, exist_ok=True)
scene = bpy.context.scene
factor = float(scene.unit_settings.scale_length or 1.0)
objects = sorted([o for o in bpy.data.objects if o.type == "MESH"], key=lambda o:o.name)
if not objects:
    raise RuntimeError("No mesh objects found")

def r(v): return round(float(v)*factor, 6)
def rv(v): return [r(x) for x in v]
def dist_aabb(a,b):
    return math.sqrt(sum(max(0.0, a["bbox_min"][i]-b["bbox_max"][i], b["bbox_min"][i]-a["bbox_max"][i])**2 for i in range(3)))
rows=[]
worldverts={}
allpts=[]
for obj in objects:
    me=obj.data
    me.calc_loop_triangles()
    pts=[obj.matrix_world @ v.co for v in me.vertices]
    worldverts[obj.name]=pts
    allpts.extend(pts)
    if pts:
        lo=[min(p[i] for p in pts) for i in range(3)]
        hi=[max(p[i] for p in pts) for i in range(3)]
        centre=[(lo[i]+hi[i])/2 for i in range(3)]
        size=[hi[i]-lo[i] for i in range(3)]
    else:
        lo=hi=centre=size=[0.0,0.0,0.0]
    rows.append({
      "name":obj.name,"triangles":len(me.loop_triangles),"vertices":len(me.vertices),
      "bbox_min":rv(lo),"bbox_max":rv(hi),"size_xyz_m":rv(size),
      "centre_xyz_m":rv(centre),"relative_centre_xyz":[0,0,0],
      "material": [s.material.name if s.material else None for s in obj.material_slots],
      "uv_layer": [u.name for u in me.uv_layers],
      "classification":"NOT_CLASSIFIED"
    })
overall_min=[min(p[i] for p in allpts) for i in range(3)]
overall_max=[max(p[i] for p in allpts) for i in range(3)]
overall_size=[overall_max[i]-overall_min[i] for i in range(3)]
for row in rows:
    c=[x/factor for x in row["centre_xyz_m"]]
    row["relative_centre_xyz"]=[round((c[i]-overall_min[i])/overall_size[i],6) if overall_size[i] else 0 for i in range(3)]

# Exact 0-1 normalized coordinates are relative to the model's world-space bounds.
# AABB separation and vertex proximity are kept as separate evidence.
trees={}
for row in rows:
    pts=worldverts[row["name"]]
    if pts:
        tree=KDTree(len(pts))
        for idx,p in enumerate(pts): tree.insert(p,idx)
        tree.balance()
        trees[row["name"]]=tree

connections=[]
for a in rows:
    best_box=None; best_box_d=float("inf")
    best_vert=None; best_vert_d=float("inf")
    for b in rows:
        if a["name"]==b["name"]: continue
        d=dist_aabb(a,b)
        if d<best_box_d: best_box_d=d; best_box=b["name"]
        ta=trees.get(b["name"])
        if ta and worldverts[a["name"]]:
            # Directed vertex-to-vertex nearest distance; not a surface-intersection proof.
            for p in worldverts[a["name"]]:
                co, index, vd=ta.find(p)
                if vd<best_vert_d: best_vert_d=vd; best_vert=b["name"]
    sp=surface_by_mesh.get(a["name"],[])
    nearest_surface=min(sp,key=lambda x:x[0]) if sp else (float("inf"),None,0)
    any_intersection=[x for x in sp if x[2]>0]
    sd=nearest_surface[0]
    status="INTERSECTING" if any_intersection else ("TOUCHING_NEAR" if sd<=0.001 else ("SEPARATED" if sd>0.01 else "NEAR_GAP"))
    connections.append({
      "mesh":a["name"],"nearest_aabb_mesh":best_box,
      "aabb_distance_m":round(best_box_d*factor,6),
      "aabb_relation":"OVERLAP_OR_TOUCH" if best_box_d<=1e-8 else "SEPARATED",
      "nearest_vertex_mesh":best_vert,
      "nearest_vertex_distance_m":round(best_vert_d*factor,6) if best_vert else None,
      "nearest_surface_mesh":nearest_surface[1],
      "nearest_vertex_to_surface_distance_m":round(sd*factor,6) if math.isfinite(sd) else None,
      "bvh_intersection_pair_count_total":sum(x[2] for x in sp),
      "intersecting_meshes":[x[1] for x in any_intersection],
      "status":status,
      "distance_method":"Bidirectional mesh-vertex to opposing BVHTree triangle surface; not exact triangle-to-triangle distance."
    })

# BVHTree triangle-surface overlap and vertex-to-surface proximity.
from mathutils.bvhtree import BVHTree
bvh_trees={}
for row in rows:
    obj=next(o for o in objects if o.name==row["name"])
    verts=worldverts[row["name"]]
    polys=[tuple(poly.vertices) for poly in obj.data.polygons]
    if verts and polys:
        bvh_trees[row["name"]]=BVHTree.FromPolygons(verts,polys,all_triangles=False)

surface_pairs=[]
surface_by_mesh={row["name"]:[] for row in rows}
for i,a in enumerate(rows):
    for b in rows[i+1:]:
        ta=bvh_trees.get(a["name"]); tb=bvh_trees.get(b["name"])
        if not ta or not tb: continue
        overlap_pairs=ta.overlap(tb)
        # Bidirectional vertex-to-triangle-surface distance. This is not exact
        # triangle-to-triangle minimum distance when closest points are edge-edge.
        best=float("inf")
        for point in worldverts[a["name"]]:
            hit=tb.find_nearest(point)
            if hit and hit[3] is not None: best=min(best,float(hit[3]))
        for point in worldverts[b["name"]]:
            hit=ta.find_nearest(point)
            if hit and hit[3] is not None: best=min(best,float(hit[3]))
        item={"mesh_a":a["name"],"mesh_b":b["name"],
              "bvh_overlap_pair_count":len(overlap_pairs),
              "bvh_result":"INTERSECTING" if overlap_pairs else "NO_BVH_OVERLAP",
              "vertex_to_surface_distance_m":round(best*factor,6) if math.isfinite(best) else None,
              "distance_method":"Bidirectional mesh-vertex to opposing BVHTree triangle surface; not exact triangle-to-triangle distance."}
        surface_pairs.append(item)
        surface_by_mesh[a["name"]].append((best,b["name"],len(overlap_pairs)))
        surface_by_mesh[b["name"]].append((best,a["name"],len(overlap_pairs)))

# Symmetry candidate pairing: opposite Y centres; same X, dimensions and triangle count.
used=set(); pairs=[]; unmatched=[]
tol=0.002
for a in rows:
    if a["name"] in used: continue
    ca=a["centre_xyz_m"]; match=None
    if abs(ca[1])>tol:
        for b in rows:
            if b["name"]==a["name"] or b["name"] in used: continue
            cb=b["centre_xyz_m"]
            same=(abs(ca[0]-cb[0])<=tol and abs(ca[1]+cb[1])<=tol and abs(ca[2]-cb[2])<=tol
                  and all(abs(a["size_xyz_m"][i]-b["size_xyz_m"][i])<=tol for i in range(3))
                  and a["triangles"]==b["triangles"])
            if same: match=b; break
    if match:
        pairs.append({"mesh_a":a["name"],"mesh_b":match["name"],"centre_x_m":ca[0],
          "centre_y_a_m":ca[1],"centre_y_b_m":match["centre_xyz_m"][1],
          "size_xyz_m":a["size_xyz_m"],"triangles_each":a["triangles"],
          "result":"BOUNDS_AND_COUNTS_MATCH; NOT PROOF OF GEOMETRIC SYMMETRY"})
        used.add(a["name"]); used.add(match["name"])
    else:
        unmatched.append(a["name"]); used.add(a["name"])

# Remaining 18 meshes are computed by excluding the named accessory sets.
def accessory(n):
    return n.startswith("Bristle tuft") or n.startswith("Keratin ridge thorn") or n.startswith("Tusks") or n=="Tail"
main18=[x for x in rows if not accessory(x["name"])]
if len(rows)!=56: raise RuntimeError("Expected 56 meshes, found %d"%len(rows))
if len(main18)!=18: raise RuntimeError("Expected 18 remaining meshes, found %d"%len(main18))
if sum(x["triangles"] for x in rows)!=15000: raise RuntimeError("Triangle total mismatch")
if sum(x["triangles"] for x in main18)!=13784: raise RuntimeError("Remaining 18 triangle total mismatch")

# Axis evidence uses mirrored Y pairs plus named muzzle/nose and tail coordinates.
axis_evidence={
 "left_right_axis":"Y",
 "y_axis_evidence":{"matched_opposite_y_pairs":len(pairs),"pair_rule":"opposite Y centres with same X centre, XYZ size and triangle count"},
 "front_back_axis":"X",
 "x_axis_evidence":{
   "positive_x_named_front_reference":[{"name":x["name"],"centre_x_m":x["centre_xyz_m"][0]} for x in rows if x["name"].startswith(("Muzzle","Nose"))],
   "negative_x_named_rear_reference":[{"name":x["name"],"centre_x_m":x["centre_xyz_m"][0]} for x in rows if x["name"]=="Tail"],
   "interpretation":"Coordinate evidence plus existing object labels supports +X toward muzzle/nose and -X toward tail; this is not inferred from coordinates alone."
 }
}

bristles=[x for x in rows if x["name"].startswith("Bristle tuft")]
thorns=[x for x in rows if x["name"].startswith("Keratin ridge thorn")]
tusks=[x for x in rows if x["name"].startswith("Tusks")]
head=next((x for x in rows if x["name"].startswith("Head")),None)
body=next((x for x in rows if x["name"].startswith("Body")),None)
tail=next((x for x in rows if x["name"]=="Tail"),None)
def bbox_overlap(a,b): return dist_aabb(a,b)<=1e-8
tusk_checks=[]
head_tree=trees.get(head["name"]) if head else None
for t in tusks:
    nearest_head_vertex=float("inf")
    if head_tree:
        for point in worldverts[t["name"]]:
            _, _, vd=head_tree.find(point)
            if vd<nearest_head_vertex: nearest_head_vertex=vd
    tusk_checks.append({"tusk":t["name"],"head_bbox_overlap":bbox_overlap(t,head) if head else None,
      "nearest_vertex_mesh":next((c["nearest_vertex_mesh"] for c in connections if c["mesh"]==t["name"]),None),
      "nearest_vertex_distance_m":next((c["nearest_vertex_distance_m"] for c in connections if c["mesh"]==t["name"]),None),
      "nearest_head_vertex_distance_m":round(nearest_head_vertex*factor,6) if head_tree else None,
      "head_vertex_test":"Tusk vertices queried against Head mesh KDTree; vertex-to-vertex only, not surface intersection.",
      "attachment":"NOT_CONFIRMED"})
tail_check={"tail_centre_xyz_m":tail["centre_xyz_m"] if tail else None,
 "body_centre_xyz_m":body["centre_xyz_m"] if body else None,
 "delta_x_tail_minus_body_m":round(tail["centre_xyz_m"][0]-body["centre_xyz_m"][0],6) if tail and body else None,
 "coordinate_interpretation":"Tail centre is at lower X than Body centre." if tail and body and tail["centre_xyz_m"][0]<body["centre_xyz_m"][0] else "NOT_ESTABLISHED"}

report={
 "report_status":"GENERATED","inspection_scope":"READ_ONLY; source Blend is not saved",
 "production_status":"NOT_APPROVED","classification_all":"NOT_CLASSIFIED",
 "model_size_review_flag":"SIZE_REVIEW_REQUIRED; no intended monster-size decision made",
 "source_blend":bpy.data.filepath,"blender_version":bpy.app.version_string,
 "scene_units":{"system":scene.unit_settings.system,"scale_length":scene.unit_settings.scale_length,"length_unit":scene.unit_settings.length_unit},
 "overall_model_size_xyz_m":rv(overall_size),"ground_z_min_m":r(overall_min[2]),
 "mesh_count":len(rows),"triangle_total":sum(x["triangles"] for x in rows),
 "surface_intersections":surface_pairs,
 "surface_intersection_summary":{"mesh_pair_count":len(surface_pairs),"intersecting_pair_count":sum(1 for x in surface_pairs if x["bvh_overlap_pair_count"]>0),"method":"BVHTree.overlap polygon-pair candidates; vertex-to-surface distance is bidirectional and is not exact triangle-to-triangle distance."},
 "remaining_18":{"mesh_count":len(main18),"triangle_total":sum(x["triangles"] for x in main18),"meshes":main18},
 "meshes":rows,"symmetry":{"pairs":pairs,"unmatched_meshes":unmatched,"tolerance_m":tol},
 "axis_evidence":axis_evidence,"connections":connections,
 "floating_candidates":[{"mesh":c["mesh"],"nearest_aabb_mesh":c["nearest_aabb_mesh"],"aabb_distance_m":c["aabb_distance_m"],"nearest_vertex_mesh":c["nearest_vertex_mesh"],"nearest_vertex_distance_m":c["nearest_vertex_distance_m"]} for c in connections if c["aabb_distance_m"]>0.00001],
 "bristle_positions":bristles,"thorn_positions":thorns,"tusk_checks":tusk_checks,"tail_check":tail_check,
 "connection_limitations":"BVHTree.overlap reports triangle polygon overlap candidates. Vertex-to-surface distance uses mesh vertices queried against opposing BVHTree surfaces in both directions; it is not exact triangle-to-triangle minimum distance. No attachment is asserted."
}
json_path=os.path.join(outdir,"Thornmaw_Deep_Spatial_Inspection.json")
with open(json_path,"w",encoding="utf-8") as f: json.dump(report,f,indent=2,ensure_ascii=False)
csv_path=os.path.join(outdir,"Thornmaw_56_Mesh_Spatial_Table.csv")
fields=["name","triangles","size_xyz_m","centre_xyz_m","relative_centre_xyz","material","uv_layer","classification"]
with open(csv_path,"w",newline="",encoding="utf-8-sig") as f:
    w=csv.DictWriter(f,fieldnames=fields); w.writeheader()
    for x in rows: w.writerow({k:json.dumps(x[k],ensure_ascii=False) if isinstance(x[k],(list,dict)) else x[k] for k in fields})
main_path=os.path.join(outdir,"Thornmaw_Remaining_18_Meshes.json")
with open(main_path,"w",encoding="utf-8") as f: json.dump({"classification":"NOT_CLASSIFIED","meshes":main18,"triangle_total":13784},f,indent=2)


// Separate machine-readable specialist reports.
with open(os.path.join(outdir,"Thornmaw_Surface_Proximity.json"),"w",encoding="utf-8") as f:
    json.dump({"method":"bidirectional vertex-to-BVHTree-surface","connections":connections},f,indent=2)
with open(os.path.join(outdir,"Thornmaw_Intersection_Report.json"),"w",encoding="utf-8") as f:
    json.dump({"method":"BVHTree.overlap polygon-pair candidates","pairs":surface_pairs},f,indent=2)
with open(os.path.join(outdir,"Thornmaw_Disconnected_Candidates.json"),"w",encoding="utf-8") as f:
    json.dump({"candidates":[x for x in connections if x["status"] in ("SEPARATED","NEAR_GAP")]},f,indent=2)
with open(os.path.join(outdir,"Thornmaw_Tusk_Tail_Bristle_Thorn_Verification.json"),"w",encoding="utf-8") as f:
    json.dump({"tusks":tusk_checks,"tail":tail_check,"bristles":bristles,"thorns":thorns},f,indent=2)

# Temporary orthographic camera + Workbench render. These objects exist only in memory.
old_engine=scene.render.engine
old_camera=scene.camera
old_res=(scene.render.resolution_x,scene.render.resolution_y,scene.render.resolution_percentage)
old_format=scene.render.image_settings.file_format
old_filepath=scene.render.filepath
try:
    scene.render.engine="BLENDER_WORKBENCH"
    scene.render.resolution_x=1400; scene.render.resolution_y=1000; scene.render.resolution_percentage=100
    scene.render.image_settings.file_format="PNG"
    scene.display.shading.light="STUDIO"
    scene.display.shading.color_type="MATERIAL"
    scene.display.shading.show_shadows=True
    scene.display.shading.show_cavity=True
    scene.display.shading.cavity_type="BOTH"
    centre=Vector([(overall_min[i]+overall_max[i])/2 for i in range(3)])
    span=max(overall_size)*2.8+1.0
    cam_data=bpy.data.cameras.new("TEMP_InspectionCamera")
    cam=bpy.data.objects.new("TEMP_InspectionCamera",cam_data)
    scene.collection.objects.link(cam); scene.camera=cam
    cam_data.type="ORTHO"; cam_data.ortho_scale=max(overall_size[0],overall_size[1],overall_size[2])*1.25
    views=[
      ("Side_XZ",centre+Vector((0,-span,0)),Vector((0,0,1))),
      ("Front_YZ",centre+Vector((span,0,0)),Vector((0,0,1))),
      ("Top_XY",centre+Vector((0,0,span)),Vector((0,1,0)))
    ]
    for name,loc,up in views:
        cam.location=loc
        direction=centre-cam.location
        cam.rotation_euler=direction.to_track_quat("-Z","Y").to_euler()
        # Set a view-specific roll reference by recalculating camera up orientation.
        scene.render.filepath=os.path.join(outdir,name+".png")
        bpy.ops.render.render(write_still=True)
    bpy.data.objects.remove(cam,do_unlink=True)
    bpy.data.cameras.remove(cam_data)
finally:
    scene.camera=old_camera
    scene.render.engine=old_engine
    scene.render.resolution_x,scene.render.resolution_y=old_res[0],old_res[1]
    scene.render.resolution_percentage=old_res[2]
    scene.render.image_settings.file_format=old_format
    scene.render.filepath=old_filepath

for fn in os.listdir(outdir):
    p=os.path.join(outdir,fn)
    if os.path.isfile(p): print("ARTIFACT",fn,os.path.getsize(p))
print("SUMMARY meshes",len(rows),"triangles",sum(x["triangles"] for x in rows),"remaining",len(main18),sum(x["triangles"] for x in main18))

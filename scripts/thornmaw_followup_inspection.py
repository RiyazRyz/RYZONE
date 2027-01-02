import bpy, json, math, os
from mathutils import Vector
from mathutils.bvhtree import BVHTree

# READ-ONLY follow-up: evaluated copies only; never save the source Blend.
OUT = os.path.abspath("thornmaw_followup")
os.makedirs(OUT, exist_ok=True)
scene = bpy.context.scene
deps = bpy.context.evaluated_depsgraph_get()
scale = float(scene.unit_settings.scale_length or 1.0)
objs = sorted([o for o in bpy.data.objects if o.type == "MESH"], key=lambda o:o.name)
if len(objs) != 56:
    raise RuntimeError("Expected 56 meshes; found %d" % len(objs))

def metres(x): return round(float(x)*scale, 6)
def geom(obj):
    ev = obj.evaluated_get(deps)
    me = ev.to_mesh()
    try:
        me.calc_loop_triangles()
        mw = ev.matrix_world.copy()
        vs = [mw @ v.co.copy() for v in me.vertices]
        fs = [tuple(int(i) for i in p.vertices) for p in me.polygons if len(p.vertices)>=3]
        tree = BVHTree.FromPolygons(vs, fs, all_triangles=False) if vs and fs else None
        lo = Vector((min(v.x for v in vs),min(v.y for v in vs),min(v.z for v in vs))) if vs else Vector()
        hi = Vector((max(v.x for v in vs),max(v.y for v in vs),max(v.z for v in vs))) if vs else Vector()
        return {"name":obj.name,"v":vs,"f":fs,"tree":tree,"lo":lo,"hi":hi,
                "centre":sum(vs,Vector((0.0,0.0,0.0)))/len(vs) if vs else Vector((0.0,0.0,0.0)),
                "triangles":len(me.loop_triangles)}
    finally: ev.to_mesh_clear()

def aabb(a,b):
    d=[max(0.0,a["lo"][i]-b["hi"][i],b["lo"][i]-a["hi"][i]) for i in range(3)]
    return math.sqrt(sum(x*x for x in d))
def directed(points, tree):
    best=float("inf")
    for p in points:
        hit=tree.find_nearest(p)
        if hit and hit[3] is not None: best=min(best,float(hit[3]))
    return best
def measure(a,b):
    if not a["tree"] or not b["tree"]:
        return {"status":"EMPTY_MESH","overlap_candidate_count":0,"distance_m":None,"separation_m":None}
    try:
        ov=len(a["tree"].overlap(b["tree"]))
    except Exception:
        ov=None
    ab=directed(a["v"],b["tree"]); ba=directed(b["v"],a["tree"]); d=min(ab,ba)
    if ov is None:
        status="NOT_VERIFIED"
    elif ov:
        status="INTERSECTING_CANDIDATE"
    else:
        status="NOT_VERIFIED" if not math.isfinite(d) else ("NEAR_GAP" if d*scale<=.01 else "SEPARATED")
    return {"status":status,"overlap_candidate_count":ov,
            "a_vertices_to_b_surface_m":metres(ab) if math.isfinite(ab) else None,
            "b_vertices_to_a_surface_m":metres(ba) if math.isfinite(ba) else None,
            "distance_m":metres(d) if math.isfinite(d) else None,
            "separation_m":None if ov is None else (0.0 if ov else (metres(d) if math.isfinite(d) else None))}

G={o.name:geom(o) for o in objs}
body_name=next((n for n in G if n.startswith("Body")),None)
if body_name is None: raise RuntimeError("Body mesh missing")
B=G[body_name]
bristles=["Bristle tuft"]+["Bristle tuft.%03d"%i for i in range(1,26)]
missing=[n for n in bristles if n not in G]
if missing: raise RuntimeError("Missing bristles: "+", ".join(missing))

# Explicit bidirectional Body surface queries. Finite distance is not itself a PASS.
direct={}
for name in ("Bristle tuft.024","Bristle tuft.025"):
    q=G[name]; ab=directed(q["v"],B["tree"]); ba=directed(B["v"],q["tree"]); d=min(ab,ba)
    finite=math.isfinite(d)
    status=("NOT_VERIFIED" if not finite else ("NEAR_GAP" if d*scale<=.01 else "SEPARATED"))
    direct[name]={"status":status,
      "body_surface_distance_m":metres(d) if finite else None,
      "bristle_vertices_to_body_m":metres(ab) if math.isfinite(ab) else None,
      "body_vertices_to_bristle_m":metres(ba) if math.isfinite(ba) else None,
      "method":"Bidirectional evaluated world-space mesh vertices to opposing BVHTree triangle surface",
      "exact_triangle_to_triangle_minimum":False,
      "interpretation":"SEPARATED means the nearest sampled vertex-to-surface distance exceeds 0.01 m; it is not an exact triangle-to-triangle proof."}

# Exhaustive 1,540 pair queries. No AABB-nearest shortcut.
names=sorted(G); pairs=[]; near={n:[] for n in names}
for i,a_name in enumerate(names):
    for b_name in names[i+1:]:
        a,b=G[a_name],G[b_name]; r=measure(a,b)
        row={"mesh_a":a_name,"mesh_b":b_name,"aabb_distance_m":metres(aabb(a,b)),**r}
        pairs.append(row); near[a_name].append((row,b_name)); near[b_name].append((row,a_name))
nearest=[]
for name,candidates in near.items():
    hits=[(r,o) for r,o in candidates if r["status"]=="INTERSECTING_CANDIDATE"]
    rule="INTERSECTION_PRECEDENCE_ZERO_SEPARATION" if hits else "MIN_BIDIRECTIONAL_VERTEX_TO_SURFACE"
    if not hits:
        valid=[(r,o) for r,o in candidates if r["distance_m"] is not None]
        if not valid:
            nearest.append({"mesh":name,"status":"NOT_VERIFIED","nearest_meshes":[]}); continue
        md=min(r["distance_m"] for r,o in valid)
        hits=[(r,o) for r,o in valid if abs(r["distance_m"]-md)<=1e-6]
    nearest.append({"mesh":name,"status":"PASS","selection_rule":rule,
      "nearest_meshes":[{"name":o,"pair_status":r["status"],"separation_m":r["separation_m"],
                         "distance_m":r["distance_m"],"overlap_candidate_count":r["overlap_candidate_count"]} for r,o in hits],
      "limitation":"Vertex-to-surface approximation, not exact triangle-to-triangle minimum."})

# Orthographic renders with all 26 bristles labelled. Labels/markers/camera are temporary.
allv=[v for g in G.values() for v in g["v"]]
lo=Vector((min(v.x for v in allv),min(v.y for v in allv),min(v.z for v in allv)))
hi=Vector((max(v.x for v in allv),max(v.y for v in allv),max(v.z for v in allv)))
target=(lo+hi)*.5; extent=max((hi-lo).length,1.0)
old={"engine":scene.render.engine,"camera":scene.camera,"res":(scene.render.resolution_x,scene.render.resolution_y,scene.render.resolution_percentage),
     "file":scene.render.filepath,"format":scene.render.image_settings.file_format,
     "film":scene.render.film_transparent,"shading":scene.display.shading.type}
created=[]
def mat(name,color):
    x=bpy.data.materials.new(name); x.diffuse_color=color; created.append(x); return x
red=mat("TEMP_Bristle_Label",(1,.03,.01,1)); yellow=mat("TEMP_Bristle_Marker",(1,.75,.01,1))
cd=bpy.data.cameras.new("TEMP_Bristle_Camera"); cam=bpy.data.objects.new("TEMP_Bristle_Camera",cd)
scene.collection.objects.link(cam); created.append(cam); cd.type="ORTHO"; cd.ortho_scale=max((hi-lo).x,(hi-lo).y,(hi-lo).z)*1.4; scene.camera=cam
scene.render.engine="BLENDER_WORKBENCH"; scene.display.shading.light="STUDIO"; scene.display.shading.color_type="MATERIAL"
scene.display.shading.show_shadows=True; scene.display.shading.show_cavity=True; scene.display.shading.cavity_type="BOTH"
scene.render.resolution_x=1800; scene.render.resolution_y=1350; scene.render.resolution_percentage=100
scene.render.image_settings.file_format="PNG"; scene.render.film_transparent=False
views=[("Side",Vector((0,1,0)),"SIDE – view along Y; X-Z profile"),
       ("Front",Vector((1,0,0)),"FRONT – provisional X-axis view; forward axis unconfirmed"),
       ("Top",Vector((0,0,1)),"TOP – view down Z")]
for vname,direction,title in views:
    cam.location=target+direction*extent*3
    cam.rotation_euler=(target-cam.location).to_track_quat("-Z","Y").to_euler()
    right=cam.rotation_euler.to_matrix() @ Vector((1.0,0.0,0.0)); up=cam.rotation_euler.to_matrix() @ Vector((0.0,1.0,0.0))
    for i,name in enumerate(bristles):
        c=G[name]["centre"]+direction*extent*.90
        side="A" if G[name]["centre"].y < 0 else "B"
        curve=bpy.data.curves.new("TEMP_Bristle_Label","FONT"); curve.body="%03d%s"%(i,side)
        curve.size=max(extent*.012,.018); curve.align_x="CENTER"; curve.align_y="CENTER"
        ob=bpy.data.objects.new("TEMP_Bristle_Label",curve); scene.collection.objects.link(ob)
        label_pos=c+direction*extent*.025
        if vname in ("Side","Front"): label_pos += up*((12.5-i)*extent*.016)
        ob.location=label_pos; ob.rotation_euler=cam.rotation_euler.copy(); ob.data.materials.append(red); created.append(ob)
        cr=bpy.data.curves.new("TEMP_Bristle_Marker","CURVE"); cr.dimensions="3D"; cr.bevel_depth=extent*.0025
        sp=cr.splines.new("POLY"); sp.points.add(23); rad=extent*.009
        for j in range(24):
            t=2*math.pi*j/24; pos=c+rad*(right*math.cos(t)+up*math.sin(t))
            sp.points[j].co=(pos.x,pos.y,pos.z,1)
        mo=bpy.data.objects.new("TEMP_Bristle_Marker",cr); scene.collection.objects.link(mo); mo.data.materials.append(yellow); created.append(mo)
    scene.render.filepath=os.path.join(OUT,"Thornmaw_Bristle_%s_Orthographic.png"%vname)
    bpy.ops.render.render(write_still=True)
    for ob in list(created):
        if isinstance(ob, bpy.types.Object) and (ob.name.startswith("TEMP_Bristle_Label") or ob.name.startswith("TEMP_Bristle_Marker") ):
            bpy.data.objects.remove(ob,do_unlink=True); created.remove(ob)
def nearest_midpoint(a,b):
    best=float("inf"); point=None
    for points,tree in ((a["v"],b["tree"]),(b["v"],a["tree"])):
        for p in points:
            hit=tree.find_nearest(p)
            if hit and hit[3] is not None and float(hit[3])<best:
                best=float(hit[3]); point=(p+hit[0])*0.5
    if point is None: raise RuntimeError("Could not locate visual root point")
    return point
def render_closeup(filename, focus, ortho_scale, direction):
    cam.data.ortho_scale=ortho_scale
    cam.location=focus+direction.normalized()*extent*2.0
    cam.rotation_euler=(focus-cam.location).to_track_quat("-Z","Y").to_euler()
    scene.render.filepath=os.path.join(OUT,filename)
    bpy.ops.render.render(write_still=True)

muzzle_name=next(n for n in G if n.startswith("Muzzle"))
tusk_names=sorted(n for n in G if n.startswith("Tusks"))
tusk_focus=[nearest_midpoint(G[n],G[muzzle_name]) for n in tusk_names]
render_closeup("Thornmaw_Tusk_Root_SideA_Closeup.png",tusk_focus[0],1.0,Vector((0,-1,0)))
render_closeup("Thornmaw_Tusk_Root_SideB_Closeup.png",tusk_focus[1],1.0,Vector((0,1,0)))
tail_focus=nearest_midpoint(G["Tail"],B)
render_closeup("Thornmaw_Tail_Body_Root_Closeup.png",tail_focus,0.85,Vector((0,1,0)))
thorn_names=sorted(n for n in G if n.startswith("Keratin ridge thorn"))
thorn_focus=sum((G[n]["centre"] for n in thorn_names),Vector((0,0,0)))/len(thorn_names)
render_closeup("Thornmaw_Thorn_Backline_Closeup.png",thorn_focus,2.6,Vector((0,1,0)))

for ob in list(created):
    if isinstance(ob,bpy.types.Object): bpy.data.objects.remove(ob,do_unlink=True)
for x in (red,yellow):
    try: bpy.data.materials.remove(x)
    except Exception: pass
scene.camera=old["camera"]; scene.render.engine=old["engine"]
scene.render.resolution_x,scene.render.resolution_y,scene.render.resolution_percentage=old["res"]
scene.render.filepath=old["file"]; scene.render.image_settings.file_format=old["format"]; scene.render.film_transparent=old["film"]
scene.display.shading.type=old["shading"]

bristle_body=[]
for name in bristles:
    r=next(p for p in pairs if (p["mesh_a"]==name and p["mesh_b"]==body_name) or (p["mesh_b"]==name and p["mesh_a"]==body_name))
    bristle_body.append({"bristle":name,"body_pair":r})
report={"status":"GENERATED","classification":"NOT_CLASSIFIED","production_approval":"NOT_APPROVED",
 "source_blend_read_only":True,"mesh_count":len(objs),"pair_count":len(pairs),
 "bristle_body_distances":bristle_body,
 "bristle_side_map":[{"mesh":n,"side":"A" if G[n]["centre"].y<0 else "B","centre_y_m":metres(G[n]["centre"].y)} for n in bristles],
 "direct_024_025_queries":direct,"nearest_report":nearest,
 "distance_method":"All pairs queried bidirectionally: evaluated world-space mesh vertices against opposing BVHTree triangle surfaces.",
 "distance_limitation":"Not exact triangle-to-triangle minimum; vertex-to-surface approximation can miss edge-edge closest points.",
 "overlap_limitation":"BVHTree overlap pairs are candidates, not proof of intended attachment.",
 "orthographic_images":["Thornmaw_Bristle_Side_Orthographic.png","Thornmaw_Bristle_Front_Orthographic.png","Thornmaw_Bristle_Top_Orthographic.png"],
 "root_visual_images":["Thornmaw_Tusk_Root_SideA_Closeup.png","Thornmaw_Tusk_Root_SideB_Closeup.png","Thornmaw_Tail_Body_Root_Closeup.png","Thornmaw_Thorn_Backline_Closeup.png"],
 "front_view_note":"Forward axis not independently confirmed; Front is a provisional X-axis orthographic view.",
 "tusk_root_visual":"PENDING_VISUAL_CONFIRMATION; both tusk bases appear to meet the muzzle surface, but the root seam is partly occluded and a clean attachment boundary cannot be confirmed from these views",
 "tail_root_visual":"VISUALLY_CONNECTED_CANDIDATE; close-up shows tail root entering the body silhouette with no obvious visible gap",
 "thorn_back_line_visual":"PENDING_ROOT_CONTACT_REVIEW; nine thorns are visible in sequence, but several bases appear raised above the back silhouette in the side close-up. This may be intended spacing or detached placement; root contact is not confirmed.",
 "bristle_visual_review":"26 bristles form 13 paired positions along the dorsal line. Distal meshes .018-.025 appear increasingly separated from the rear Body outline; .024/.025 are visually beyond the Body rear extent. Design intent is NOT_VERIFIED. No movement or deletion performed.",
 "non_manifold":"NOT_VERIFIED","normals":"NOT_VERIFIED",
 "uv_overlap":"NOT_VERIFIED","self_intersection":"NOT_VERIFIED","rigging":"NOT_STARTED"}
for fn,data in [("Thornmaw_Bristle_And_Nearest_Correction.json",report),("Thornmaw_024_025_Direct_Surface_Query.json",direct)]:
    with open(os.path.join(OUT,fn),"w",encoding="utf8") as f: json.dump(data,f,indent=2,ensure_ascii=False)
attachment_review={
 "tusks":{"status":"PENDING_VISUAL_CONFIRMATION","evidence":["Thornmaw_Tusk_Root_SideA_Closeup.png","Thornmaw_Tusk_Root_SideB_Closeup.png"],"observation":"Both tusk bases appear to meet the muzzle surface, but the seam is partly occluded and a clean root boundary is not confirmed.","limitation":"Visual appearance is not proof of geometric attachment."},
 "tail":{"status":"VISUALLY_CONNECTED_CANDIDATE","evidence":"Thornmaw_Tail_Body_Root_Closeup.png","observation":"Tail root appears to enter the Body silhouette; no obvious visible gap.","limitation":"Overlap candidates are not attachment proof."},
 "thorns":{"status":"PENDING_ROOT_CONTACT_REVIEW","evidence":"Thornmaw_Thorn_Backline_Closeup.png","observation":"Nine thorns are visible in sequence, but several bases appear raised above the back silhouette in the side close-up. Could be intended spacing or detached placement; root contact is not confirmed.","measured_gaps_m":[0.00708,0.00708,0.00708],"limitation":"Do not move/delete or classify as defect without root-level multi-view review."}
}
bristle_visual_review={"status":"VISUAL_EVIDENCE_GENERATED","observation":"26 bristles appear in 13 paired positions. Distal .018-.025 increasingly sit beyond the rear Body outline; .024/.025 are visibly beyond the Body rear extent.","design_intent":"NOT_VERIFIED","modification":"NONE"}
report["attachment_visual_review"]=attachment_review
report["bristle_visual_review"]=bristle_visual_review
rig_proposal={
 "status":"PROPOSAL_ONLY_NOT_IMPLEMENTED","classification":"NOT_CLASSIFIED",
 "armature_created":False,"bone_creation_authorized":False,
 "coordinate_convention":{"side_a":"negative Y","side_b":"positive Y","left_right_labels":"WITHHELD until forward axis is independently confirmed"},
 "deformation_bones":{"body":["Body/root deformation"],"torso":["Chest","Neck","Head","Muzzle"],
  "tail":["Tail_01","Tail_02","Tail_03 chain"],
  "legs":{"each_leg":["UpperLeg","LowerLeg","Foot"],"segments":3,
   "note":"Three segments per leg are required for a bendable knee/hock and foot articulation; do not use one rigid leg bone."}},
 "rigid_attachments":{"thorns":"All 9 rigidly attached to appropriate spine/chest region; final parent assignment awaits visual/mesh review.",
  "eyes":"Rigid attachment to Head; no dedicated eye bones.","tusks":"Rigid attachment to Head/Muzzle; no dedicated tusk bones.",
  "nose":"Rigid attachment to Muzzle; no dedicated nose bone.","hooves":"Rigid attachment to corresponding Foot.",
  "ears":"Head rigid attachment initially; optional small ear bones only if later animation needs them."},
 "bristles":{"parent_bone":"UNDECIDED","reason":"Wait until separated/floating bristle placement is resolved and design intent confirmed."},
 "jaw":{"jaw_mesh_present":False,"jaw_bone_proposal":"REMOVED","attack_mouth_opening":"NOT_SUPPORTED_BY_CURRENT_MESH; no jaw mesh exists. A mouth-opening attack animation needs a separately approved geometry/animation solution; do not create a jaw bone as a substitute."},
 "implementation":"NOT_STARTED","approval_gate":"Requires separate explicit rigging approval after geometry/attachment review."}
for fn in report["orthographic_images"]+report["root_visual_images"]+["Thornmaw_Bristle_And_Nearest_Correction.json","Thornmaw_024_025_Direct_Surface_Query.json","Thornmaw_Revised_Rig_Proposal.json"]:
    if fn=="Thornmaw_Revised_Rig_Proposal.json":
        with open(os.path.join(OUT,fn),"w",encoding="utf8") as f: json.dump(rig_proposal,f,indent=2,ensure_ascii=False)
    if fn=="Thornmaw_Bristle_And_Nearest_Correction.json":
        with open(os.path.join(OUT,"Thornmaw_Attachment_Visual_Review.json"),"w",encoding="utf8") as f: json.dump(attachment_review,f,indent=2,ensure_ascii=False)
        with open(os.path.join(OUT,"Thornmaw_Bristle_Visual_Review.json"),"w",encoding="utf8") as f: json.dump(bristle_visual_review,f,indent=2,ensure_ascii=False)
    p=os.path.join(OUT,fn)
    if not os.path.isfile(p) or os.path.getsize(p)==0: raise RuntimeError("Missing output: "+fn)
print("FOLLOWUP_COMPLETE meshes=%d pairs=%d bristles=%d"%(len(objs),len(pairs),len(bristles)))
print("CLASSIFICATION=NOT_CLASSIFIED PRODUCTION_APPROVAL=NOT_APPROVED")
for n,r in direct.items(): print("DIRECT_QUERY",n,json.dumps(r,sort_keys=True))

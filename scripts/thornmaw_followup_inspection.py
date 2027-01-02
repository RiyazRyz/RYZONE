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
        return {"status":"EMPTY_MESH","overlap_candidate_count":None,"distance_m":None,"separation_m":None}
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

direct={}
for name in ("Bristle tuft.024","Bristle tuft.025"):
    q=G[name]; ab=directed(q["v"],B["tree"]); ba=directed(B["v"],q["tree"]); d=min(ab,ba)
    direct[name]={"status":"PASS" if math.isfinite(d) else "NOT_VERIFIED",
      "body_surface_distance_m":metres(d) if math.isfinite(d) else None,
      "bristle_vertices_to_body_m":metres(ab) if math.isfinite(ab) else None,
      "body_vertices_to_bristle_m":metres(ba) if math.isfinite(ba) else None,
      "method":"Bidirectional evaluated world-space mesh vertices to opposing BVHTree triangle surface",
      "exact_triangle_to_triangle_minimum":False}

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
        valid=[(r,o) for r,o in candidates if r["distance_m"] is not None and r["status"]!="NOT_VERIFIED"]
        if not valid:
            nearest.append({"mesh":name,"status":"NOT_VERIFIED","nearest_meshes":[]}); continue
        md=min(r["distance_m"] for r,o in valid)
        hits=[(r,o) for r,o in valid if abs(r["distance_m"]-md)<=1e-6]
    nearest.append({"mesh":name,"status":"PASS","selection_rule":rule,
      "nearest_meshes":[{"name":o,"pair_status":r["status"],"separation_m":r["separation_m"],
                         "distance_m":r["distance_m"],"overlap_candidate_count":r["overlap_candidate_count"]} for r,o in hits],
      "limitation":"Vertex-to-surface approximation, not exact triangle-to-triangle minimum."})

# Preserve all existing visual/report generation below this safety-checked geometry section.

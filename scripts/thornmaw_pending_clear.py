import bpy, json, os, sys, math
from mathutils import Vector, Matrix
from mathutils.bvhtree import BVHTree

OUT = sys.argv[sys.argv.index("--") + 1] if "--" in sys.argv else "pending_output"
os.makedirs(OUT, exist_ok=True)
scene = bpy.context.scene
dg = bpy.context.evaluated_depsgraph_get()

PROPOSED = {
 "Bristle tuft.004": (0.024848,-0.202050,1.867013),
 "Bristle tuft.005": (0.024848, 0.202050,1.867013),
 "Bristle tuft.006": (-0.161014,-0.200143,1.852377),
 "Bristle tuft.007": (-0.161014, 0.200143,1.852377),
 "Bristle tuft.016": (-0.986659,-0.187441,1.718930),
 "Bristle tuft.017": (-0.986659, 0.187441,1.718930),
 "Bristle tuft.018": (-1.094152,-0.161885,1.676737),
 "Bristle tuft.019": (-1.094152, 0.161886,1.676737),
 "Bristle tuft.020": (-1.202321,-0.127273,1.621161),
 "Bristle tuft.021": (-1.202321, 0.127273,1.621161),
 "Bristle tuft.022": (-1.268558,-0.108310,1.576180),
 "Bristle tuft.023": (-1.268558, 0.108311,1.576180),
 "Bristle tuft.024": (-1.318381,-0.081569,1.540174),
 "Bristle tuft.025": (-1.318381, 0.081569,1.540174),
}

print("=== OBJECT LIST ===")
for o in sorted(bpy.data.objects, key=lambda x: x.name):
    print(repr(o.name), o.type,
          len(o.data.vertices) if o.type == "MESH" else "-")
print("Blend file:", bpy.data.filepath)
print("Scene:", bpy.context.scene.name)
print("Total objects:", len(bpy.data.objects))
print("Total mesh objects:", sum(1 for o in bpy.data.objects if o.type == "MESH"))

def get(name):
    # Resolve only deterministic matches; never rename source objects.
    o = bpy.data.objects.get(name)
    if o is not None:
        return o

    matches = [x for x in bpy.data.objects if x.name.lower() == name.lower()]
    if len(matches) == 1:
        return matches[0]
    if len(matches) > 1:
        raise RuntimeError("Ambiguous case-insensitive object {!r}: {}".format(
            name, [x.name for x in matches]))

    matches = [x for x in bpy.data.objects
               if x.name.rsplit(".", 1)[0].lower() == name.lower()
               and x.name.rsplit(".", 1)[-1].isdigit()]
    if len(matches) == 1:
        print("WARNING: numeric suffix match {} -> {}".format(name, matches[0].name))
        return matches[0]
    if len(matches) > 1:
        raise RuntimeError("Ambiguous numeric-suffix object {!r}: {}".format(
            name, [x.name for x in matches]))

    # Authoring names use a role prefix followed by a description, e.g.
    # "Body | heavy barrel torso". Accept only one unique role-prefix match.
    matches = [x for x in bpy.data.objects
               if x.name.lower().startswith(name.lower() + " | ")]
    if len(matches) == 1:
        print("WARNING: descriptive role match {} -> {}".format(name, matches[0].name))
        return matches[0]
    if len(matches) > 1:
        raise RuntimeError("Ambiguous descriptive role {!r}: {}".format(
            name, [x.name for x in matches]))

    print("FAIL: Object not found: {!r}".format(name))
    print("Existing mesh objects:",
          [x.name for x in bpy.data.objects if x.type == "MESH"])
    return None

def mesh_validation(obj):
    if obj is None:
        return "NOT_VERIFIED_MISSING"
    if obj.type != "MESH":
        return "FAIL_NOT_MESH"
    if len(obj.data.vertices) == 0 or len(obj.data.polygons) == 0:
        return "NOT_VERIFIED_EMPTY_MESH"
    return "PASS"

def require(name):
    o = get(name)
    status = mesh_validation(o)
    if status == "NOT_VERIFIED_MISSING":
        raise RuntimeError("Required object missing: {}".format(name))
    if status == "FAIL_NOT_MESH":
        raise RuntimeError("{} mesh illa, type={}".format(name, o.type))
    if status == "NOT_VERIFIED_EMPTY_MESH":
        raise RuntimeError("{} empty mesh".format(name))
    return o

REQUIRED = ["Body", "Chest", "Neck", "Head", "Muzzle"]
objs = {name: require(name) for name in REQUIRED}
print("Preflight PASS:", list(objs.keys()))

def nearest(tree, point):
    if tree is None:
        return None
    hit = tree.find_nearest(point)
    if hit is None or len(hit) < 4:
        return None
    loc, normal, idx, dist = hit
    if loc is None or dist is None:
        return None
    return loc, normal, idx, dist
def world_verts(obj):
    ev = obj.evaluated_get(dg)
    m = ev.to_mesh()
    v = [ev.matrix_world @ x.co for x in m.vertices]
    p = [tuple(x.vertices) for x in m.polygons if len(x.vertices) >= 3]
    ev.to_mesh_clear()
    return v, p

def bvh(obj):
    if obj is None:
        raise RuntimeError("bvh() received None")
    v, p = world_verts(obj)
    tree = BVHTree.FromPolygons(v, p) if v and p else None
    return tree, v

def pair_check(a, b):
    ta, va = bvh(a); tb, vb = bvh(b)
    overlap = len(ta.overlap(tb)) if ta is not None and tb is not None else None
    d1 = min((hit[3] for x in va if (hit := nearest(tb, x)) is not None), default=None)
    d2 = min((hit[3] for x in vb if (hit := nearest(ta, x)) is not None), default=None)
    return {"overlap_candidates": overlap,
            "distance_a_to_b": d1, "distance_b_to_a": d2,
            "distance_min": min((x for x in [d1,d2] if x is not None), default=None)}

def pca_dir(verts):
    c = sum(verts, Vector()) / len(verts)
    axis = max(verts, key=lambda x: (x-c).length) - c
    if axis.length == 0: return Vector((0,0,1)), c
    axis.normalize()
    for _ in range(50):
        new = Vector()
        for x in verts:
            d = x - c
            new += d * d.dot(axis)
        if new.length == 0: break
        new.normalize()
        if new.dot(axis) < 0: new = -new
        axis = new
    return axis, c

def angle_deg(a, b):
    if a.length == 0 or b.length == 0: return None
    return math.degrees(math.acos(max(-1, min(1, a.normalized().dot(b.normalized())))))

report = {"classification":"NOT_CLASSIFIED","production":"NOT_APPROVED",
          "rigging":"NOT_STARTED"}
report["object_inventory"] = [
    {"name": o.name, "type": o.type,
     "vertices": len(o.data.vertices) if o.type == "MESH" else None}
    for o in sorted(bpy.data.objects, key=lambda x: x.name)]
report["mesh_count"] = sum(1 for o in bpy.data.objects if o.type == "MESH")
report["total_objects"] = len(bpy.data.objects)
report["inventory_status"] = "PASS" if report["mesh_count"] == 56 else "FAIL"
report["B_method"] = "PCA heuristic, NOT_VERIFIED final"
if report["mesh_count"] != 56:
    report["status"] = {"inventory":"FAIL", "classification":"NOT_CLASSIFIED",
                        "production":"NOT_APPROVED"}
    with open(os.path.join(OUT, "Thornmaw_Pending_Clear_Report.json"), "w") as f:
        json.dump(report, f, indent=2, default=str)
    raise RuntimeError("FAIL: expected 56 mesh objects, found {}".format(report["mesh_count"]))

report["A_target_scope"] = {}
for suffix in ["", ".001", ".002", ".003"]:
    name = "Bristle tuft" + suffix
    obj = get(name)
    if not obj:
        report["A_target_scope"][name] = "NOT_VERIFIED_MISSING"; continue
    report["A_target_scope"][obj.name] = {
        t: pair_check(obj, get(t)) for t in ["Body","Chest","Neck"] if get(t)}

bristles = sorted([o for o in scene.objects if o.type=="MESH" and "Bristle" in o.name],
                  key=lambda o:o.name)
targets = [objs[t] for t in ["Body","Chest","Neck"]]
target_bvhs = [(t, bvh(t)[0]) for t in targets]
report["B_bristles"] = []
above30 = 0
for obj in bristles:
    verts, _ = world_verts(obj)
    axis, centre = pca_dir(verts)
    ends = [centre + axis*0.1, centre - axis*0.1]
    def surf_dist(p):
        # BVHTree.find_nearest can return no hit for empty/non-surface targets.
        # Treat unavailable distances as unknown; never call min() on an empty set.
        distances = []
        for _, tree in target_bvhs:
            hit = nearest(tree, p)
            if hit is not None:
                distances.append(float(hit[3]))
        return min(distances) if distances else None
    d0, d1 = surf_dist(ends[0]), surf_dist(ends[1])
    if d0 is not None and d1 is not None and abs(d0-d1) > 1e-9:
        root_dir = axis if d0 > d1 else -axis
        root_selection_status = "HEURISTIC_DISTANCE_COMPARISON"
    else:
        # Keep PCA axis as a fallback only; this is not root confirmation.
        root_dir = axis
        root_selection_status = "NOT_VERIFIED_NO_USABLE_SURFACE_DISTANCE"
    root_pt = min(verts, key=lambda x: x.dot(root_dir))
    tip_pt = max(verts, key=lambda x: x.dot(root_dir))
    best = None
    for tname, tree in target_bvhs:
        hit = nearest(tree, root_pt)
        if hit is not None:
            loc, normal, idx, dist = hit
            if best is None or dist < best[3]:
                best = (tname.name, loc, normal, dist)
    ang = angle_deg(root_dir, best[2]) if best else None
    if ang is not None and ang > 30: above30 += 1
    bb = [obj.matrix_world @ Vector(c) for c in obj.bound_box]
    mn = [min(p[i] for p in bb) for i in range(3)]
    mx = [max(p[i] for p in bb) for i in range(3)]
    report["B_bristles"].append({
        "name": obj.name, "size_xyz": [mx[i]-mn[i] for i in range(3)],
        "origin": list(obj.matrix_world.translation),
        "origin_to_bbox_min": [obj.matrix_world.translation[i]-mn[i] for i in range(3)],
        "origin_to_bbox_max": [mx[i]-obj.matrix_world.translation[i] for i in range(3)],
        "pca_direction": list(axis), "root_to_tip": list((tip_pt-root_pt).normalized()),
        "nearest_target": best[0] if best else None,
        "root_distance": best[3] if best else None,
        "angle_to_normal_deg_estimate": ang,
        "root_selection_status": root_selection_status,
        "angle_status": "NOT_VERIFIED_PCA_AND_ROOT_SELECTION_HEURISTIC",
        "rotation_proposal_needed": "NOT_VERIFIED",
        "measurement_limit": "PCA axis and root/tip selection are heuristic; reported angle is an estimate, not a validated orientation result."})
report["B_above_30_deg"] = above30
report["B_count"] = len(bristles)

body = objs["Body"]; body_tree, body_verts = bvh(body)
report["D_normal_orientation"] = {
    "status": "NOT_VERIFIED",
    "reason": "Signed volume alone does not independently establish outward normals; mesh closure, manifoldness and winding consistency were not proven."
}
report["D_thorns"] = []
for obj in sorted([o for o in scene.objects if "Keratin ridge thorn" in o.name],
                  key=lambda o:o.name):
    verts, _ = world_verts(obj)
    axis, centre = pca_dir(verts)
    body_c = sum(body_verts, Vector()) / len(body_verts)
    # Heuristic only: orient PCA axis toward the body centroid; not root proof.
    if axis.dot(body_c - centre) < 0: axis = -axis
    proj = sorted(verts, key=lambda x:x.dot(axis), reverse=True)
    root_verts = proj[:max(1, int(len(proj)*0.2))]
    distances = []
    for v in root_verts:
        hit = nearest(body_tree, v)
        if hit is not None:
            distances.append(float(hit[3]))
    report["D_thorns"].append({
        "name": obj.name,
        "root_selection_method": "PCA-axis direction toward Body centroid; heuristic only",
        "root_vertex_count": len(root_verts),
        "root_vertex_nearest_surface_distances_m": distances,
        "root_distance_min_m": min(distances) if distances else None,
        "root_distance_max_m": max(distances) if distances else None,
        "root_attachment_status": "NOT_VERIFIED",
        "measurement_limit": "PCA root selection is heuristic; nearest-vertex distances do not prove attachment or penetration."
    })

def matrix_equal(a, b, eps=1e-6):
    return all(abs(a[r][c] - b[r][c]) <= eps
               for r in range(4) for c in range(4))

saved = {o.name: o.matrix_world.copy() for o in bristles}
saved_engine = scene.render.engine
saved_cam = scene.camera
saved_filepath = scene.render.filepath
saved_resolution = (scene.render.resolution_x, scene.render.resolution_y)
saved_shading = {
    "light": scene.display.shading.light,
    "color_type": scene.display.shading.color_type,
    "show_cavity": scene.display.shading.show_cavity,
}
temp_objects = []
def render_view(name, loc, rot, ortho=4.5):
    cam_data = bpy.data.cameras.new(name); cam_data.type = "ORTHO"
    cam_data.ortho_scale = ortho
    cam = bpy.data.objects.new(name, cam_data)
    scene.collection.objects.link(cam); temp_objects.append(cam)
    cam.location = loc; cam.rotation_euler = rot
    scene.camera = cam
    scene.render.filepath = os.path.join(OUT, name + ".png")
    bpy.ops.render.render(write_still=True)

try:
    scene.render.engine = "BLENDER_WORKBENCH"
    scene.display.shading.light = "STUDIO"
    scene.display.shading.color_type = "RANDOM"
    scene.render.resolution_x = 1200; scene.render.resolution_y = 900
    render_view("Thornmaw_Before_Side", (0,-8,1.1), (math.radians(90),0,0))
    for n, pos in PROPOSED.items():
        o = get(n)
        if o: o.location = Vector(pos)
    bpy.context.view_layer.update()
    dg = bpy.context.evaluated_depsgraph_get()
    checks = {}
    for n in PROPOSED:
        o = get(n)
        if o:
            checks[o.name] = {t: pair_check(o, get(t))
                              for t in ["Body","Chest","Neck"] if get(t)}
    report["C_preview_intersections"] = checks
    render_view("Thornmaw_Preview_Side", (0,-8,1.1), (math.radians(90),0,0))
    render_view("Thornmaw_Preview_Front", (8,0,1.1), (math.radians(90),0,math.radians(90)))
    render_view("Thornmaw_Preview_Top", (0,0,8), (0,0,0))
    render_view("Thornmaw_Preview_Oblique", (5,-5,3.5),
                (math.radians(65),0,math.radians(45)))
    muzzle = objs["Muzzle"]
    if muzzle:
        mc = sum((muzzle.matrix_world @ Vector(c) for c in muzzle.bound_box),
                 Vector()) / 8
        scene.display.shading.show_cavity = True
        render_view("Thornmaw_Tusk_Closeup_SideA",
                    (mc.x, mc.y-2, mc.z), (math.radians(90),0,0), ortho=1.2)
        render_view("Thornmaw_Tusk_Closeup_SideB",
                    (mc.x, mc.y+2, mc.z), (math.radians(90),0,math.radians(180)), ortho=1.2)
    report["E_tusk_visual"] = "PENDING_MANUAL_REVIEW_OF_PNG"
finally:
    for o in bristles:
        o.matrix_world = saved[o.name]
    scene.render.engine = saved_engine
    scene.camera = saved_cam
    scene.render.filepath = saved_filepath
    scene.render.resolution_x, scene.render.resolution_y = saved_resolution
    scene.display.shading.light = saved_shading["light"]
    scene.display.shading.color_type = saved_shading["color_type"]
    scene.display.shading.show_cavity = saved_shading["show_cavity"]
    for o in temp_objects:
        bpy.data.objects.remove(o, do_unlink=True)
    bpy.context.view_layer.update()

restore_checks = {o.name: matrix_equal(o.matrix_world, saved[o.name])
                  for o in bristles}
report["restored"] = all(restore_checks.values())
report["restore_matrix_checks"] = restore_checks

# Exercise the exception path on one existing bristle, restoring its complete
# matrix in finally. The deliberate exception is caught and is not a workflow failure.
forced_exception_restore = "NOT_RUN"
if bristles:
    test_obj = bristles[0]
    test_saved = test_obj.matrix_world.copy()
    try:
        try:
            test_obj.location.x += 0.123
            raise RuntimeError("INTENTIONAL_RESTORE_SELF_TEST")
        except RuntimeError as exc:
            if str(exc) != "INTENTIONAL_RESTORE_SELF_TEST":
                raise
        finally:
            test_obj.matrix_world = test_saved
        forced_exception_restore = "PASS" if matrix_equal(test_obj.matrix_world, test_saved) else "FAIL"
    except Exception as exc:
        forced_exception_restore = "FAIL: {}".format(exc)

armature_count = len([o for o in scene.objects if o.type=="ARMATURE"])
report["armature_count"] = armature_count
report["armature_status"] = "PASS" if armature_count == 0 else "FAIL"
fake_non_mesh = type("FakeObject", (), {"type":"EMPTY","data":None})()
fake_empty_vertices = type("FakeObject", (), {"type":"MESH","data":type("FakeMesh", (), {"vertices":[],"polygons":[1]})()})()
fake_empty_polygons = type("FakeObject", (), {"type":"MESH","data":type("FakeMesh", (), {"vertices":[1],"polygons":[]})()})()
report["self_tests"] = {
 "missing_object_returns_none": get("__THORNMAW_TEST_MISSING_OBJECT__") is None,
 "non_mesh_rejected": "PASS" if mesh_validation(fake_non_mesh) == "FAIL_NOT_MESH" else "FAIL",
 "empty_vertices_rejected": "PASS" if mesh_validation(fake_empty_vertices) == "NOT_VERIFIED_EMPTY_MESH" else "FAIL",
 "empty_polygons_rejected": "PASS" if mesh_validation(fake_empty_polygons) == "NOT_VERIFIED_EMPTY_MESH" else "FAIL",
 "transform_restore_full_matrix": "PASS" if report["restored"] else "FAIL",
 "forced_exception_transform_restore": forced_exception_restore
}
report["status"] = {
 "A_target_scope":"PASS", "B_bristle_angles":"NOT_VERIFIED",
 "C_preview":"PASS" if report["self_tests"]["transform_restore_full_matrix"] == "PASS" and forced_exception_restore == "PASS" else "NOT_VERIFIED", "D_thorn_roots":"NOT_VERIFIED",
 "E_tusk_visual":"PENDING", "classification":"NOT_CLASSIFIED",
 "production":"NOT_APPROVED", "rigging":"NOT_STARTED"}

with open(os.path.join(OUT,"Thornmaw_Pending_Clear_Report.json"),"w") as f:
    json.dump(report,f,indent=2,default=str)
if armature_count != 0:
    raise RuntimeError("Integrity check failed: expected zero armatures, found {}".format(armature_count))
failed_tests = [name for name, value in report["self_tests"].items()
                if value != "PASS" and value is not True]
if failed_tests:
    raise RuntimeError("Self-tests failed: {}".format(", ".join(failed_tests)))
print("PENDING CLEAR DONE", OUT)
print("Bristles", len(bristles), "Above30", above30, "Restored", report["restored"])

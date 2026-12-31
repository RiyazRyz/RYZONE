"""
Mirefang Crocodile production mesh preflight audit — Blender 4.x.

Checks artist-authored MF_Low_* and MF_High_* mesh pairs before UV/PBR baking.
This does not create a sculpt, repair topology, or certify visual quality.
It deliberately ignores the primitive blockout collection.
"""
import bpy
import bmesh

LOW_PREFIX = "MF_Low_"
HIGH_PREFIX = "MF_High_"
LOW_FACE_BUDGET = 18000  # per independently authored low-poly mesh part
MIN_UV_AREA = 1e-8

def collect(prefix):
    return {
        obj.name[len(prefix):]: obj
        for obj in bpy.context.scene.objects
        if obj.type == "MESH" and obj.name.startswith(prefix)
    }

def mesh_metrics(obj):
    bm = bmesh.new()
    bm.from_mesh(obj.data)
    bm.normal_update()
    non_manifold = sum(1 for edge in bm.edges if not edge.is_manifold)
    loose_edges = sum(1 for edge in bm.edges if not edge.link_faces)
    loose_verts = sum(1 for vert in bm.verts if not vert.link_edges)
    zero_area = sum(1 for face in bm.faces if face.calc_area() <= 1e-12)
    inverted_candidates = sum(1 for face in bm.faces if face.normal.length < 0.5)
    result = {
        "verts": len(bm.verts),
        "edges": len(bm.edges),
        "faces": len(bm.faces),
        "non_manifold_edges": non_manifold,
        "loose_edges": loose_edges,
        "loose_vertices": loose_verts,
        "zero_area_faces": zero_area,
        "normal_anomalies": inverted_candidates,
    }
    bm.free()
    return result

def uv_metrics(obj):
    if not obj.data.uv_layers:
        return {"has_uv": False, "outside_uv_faces": None, "zero_uv_faces": None}
    layer = obj.data.uv_layers.active
    outside = 0
    zero_area = 0
    for poly in obj.data.polygons:
        coords = [layer.data[i].uv.copy() for i in poly.loop_indices]
        if any(uv.x < -1e-5 or uv.x > 1.00001 or uv.y < -1e-5 or uv.y > 1.00001 for uv in coords):
            outside += 1
        if len(coords) >= 3:
            area = 0.0
            for i in range(len(coords)):
                a = coords[i]
                b = coords[(i + 1) % len(coords)]
                area += a.x * b.y - b.x * a.y
            if abs(area) * 0.5 <= MIN_UV_AREA:
                zero_area += 1
    return {"has_uv": True, "outside_uv_faces": outside, "zero_uv_faces": zero_area}

def audit():
    lows = collect(LOW_PREFIX)
    highs = collect(HIGH_PREFIX)
    if not lows or not highs:
        print("BLOCKED: expected artist-authored MF_Low_* and MF_High_* meshes. Primitive blockout is not accepted.")
        return False

    missing_high = sorted(set(lows) - set(highs))
    missing_low = sorted(set(highs) - set(lows))
    if missing_high or missing_low:
        print("BLOCKED: unmatched pairs | missing high:", missing_high, "| missing low:", missing_low)
        return False

    failures = []
    print("\n=== MIRE FANG CROCODILE PRODUCTION MESH AUDIT ===")
    for key in sorted(lows):
        low, high = lows[key], highs[key]
        lm = mesh_metrics(low)
        hm = mesh_metrics(high)
        uv = uv_metrics(low)
        print("\nPART:", key)
        print("LOW:", lm)
        print("HIGH:", hm)
        print("UV:", uv)

        if lm["faces"] > LOW_FACE_BUDGET:
            failures.append(key + ": low-poly face budget exceeded")
        for metric in ("non_manifold_edges", "loose_edges", "loose_vertices", "zero_area_faces"):
            if lm[metric] > 0:
                failures.append(key + ": low mesh has " + metric)
        if not uv["has_uv"]:
            failures.append(key + ": missing UV map")
        elif uv["outside_uv_faces"] or uv["zero_uv_faces"]:
            failures.append(key + ": UVs outside 0-1 or zero-area UV faces")
        if len(high.data.polygons) <= len(low.data.polygons):
            failures.append(key + ": high-poly source is not denser than low-poly target")

    if failures:
        print("\nAUDIT RESULT: FAIL")
        for item in failures:
            print(" -", item)
        return False
    print("\nAUDIT RESULT: STRUCTURAL PREFLIGHT PASS")
    print("Manual review still required: silhouette, deformation loops, UV overlap policy, texel density, shading, bake projection, and mobile profiling.")
    return True

if __name__ == "__main__":
    audit()

"""Audit GLB node hierarchy transforms and world-space mesh bounds."""
from pathlib import Path
import json
import math
import struct

JSON_CHUNK = 0x4E4F534A
BIN_CHUNK = 0x004E4942

def _read_glb(path):
    data = Path(path).read_bytes()
    if len(data) < 20:
        raise ValueError("GLB file is too small")
    magic, version, total = struct.unpack_from("<4sII", data, 0)
    if magic != b"glTF" or version != 2 or total != len(data):
        raise ValueError("invalid GLB v2 header or declared length")
    offset = 12
    document = None
    binary = None
    while offset < len(data):
        if offset + 8 > len(data):
            raise ValueError("truncated GLB chunk header")
        length, kind = struct.unpack_from("<II", data, offset)
        offset += 8
        if length % 4 or offset + length > len(data):
            raise ValueError("invalid GLB chunk length")
        payload = data[offset:offset + length]
        offset += length
        if kind == JSON_CHUNK and document is None:
            document = json.loads(payload.decode("utf-8").rstrip(" \t\r\n\0"))
        elif kind == BIN_CHUNK:
            binary = payload
    if document is None:
        raise ValueError("GLB JSON chunk is missing")
    return document, binary

def _identity():
    return ((1.0, 0.0, 0.0, 0.0),
            (0.0, 1.0, 0.0, 0.0),
            (0.0, 0.0, 1.0, 0.0),
            (0.0, 0.0, 0.0, 1.0))

def _multiply(a, b):
    return tuple(tuple(sum(a[r][k] * b[k][c] for k in range(4))
                       for c in range(4)) for r in range(4))

def _node_matrix(node):
    if not isinstance(node, dict):
        raise ValueError("node entry must be an object")
    if "matrix" in node:
        values = node["matrix"]
        if not isinstance(values, list) or len(values) != 16:
            raise ValueError("node matrix must contain 16 finite values")
        if any(isinstance(v, bool) or not isinstance(v, (int, float)) or not math.isfinite(v) for v in values):
            raise ValueError("node matrix must contain 16 finite values")
        return tuple(tuple(float(values[c * 4 + r]) for c in range(4)) for r in range(4))
    t = node.get("translation", (0.0, 0.0, 0.0))
    s = node.get("scale", (1.0, 1.0, 1.0))
    q = node.get("rotation", (0.0, 0.0, 0.0, 1.0))
    if not all(isinstance(v, list) for v in (t, s, q)):
        raise ValueError("node TRS has an invalid component type")
    if len(t) != 3 or len(s) != 3 or len(q) != 4:
        raise ValueError("node TRS has an invalid component count")
    if any(isinstance(v, bool) or not isinstance(v, (int, float)) or not math.isfinite(v) for v in (*t, *s, *q)):
        raise ValueError("node TRS contains non-finite values")
    x, y, z, w = map(float, q)
    norm = math.sqrt(x*x + y*y + z*z + w*w)
    if norm == 0:
        raise ValueError("node quaternion has zero length")
    x, y, z, w = x/norm, y/norm, z/norm, w/norm
    sx, sy, sz = map(float, s)
    tx, ty, tz = map(float, t)
    return (
        ((1-2*(y*y+z*z))*sx, (2*(x*y-z*w))*sy, (2*(x*z+y*w))*sz, tx),
        ((2*(x*y+z*w))*sx, (1-2*(x*x+z*z))*sy, (2*(y*z-x*w))*sz, ty),
        ((2*(x*z-y*w))*sx, (2*(y*z+x*w))*sy, (1-2*(x*x+y*y))*sz, tz),
        (0.0, 0.0, 0.0, 1.0),
    )

def _position_values(document, binary, accessor_index):
    accessors = document.get("accessors", [])
    views = document.get("bufferViews", [])
    if not isinstance(accessor_index, int) or not 0 <= accessor_index < len(accessors):
        raise ValueError("invalid POSITION accessor index")
    accessor = accessors[accessor_index]
    if not isinstance(accessor, dict):
        raise ValueError("POSITION accessor must be an object")
    if accessor.get("componentType") != 5126 or accessor.get("type") != "VEC3":
        raise ValueError("POSITION accessor must be float VEC3")
    view_index = accessor.get("bufferView")
    if not isinstance(view_index, int) or not 0 <= view_index < len(views):
        raise ValueError("POSITION accessor bufferView is invalid")
    view = views[view_index]
    if not isinstance(view, dict):
        raise ValueError("POSITION accessor bufferView must be an object")
    if view.get("buffer", 0) != 0 or binary is None:
        raise ValueError("POSITION accessor must use the GLB BIN buffer")
    count = accessor.get("count", 0)
    stride = view.get("byteStride", 12)
    start = view.get("byteOffset", 0) + accessor.get("byteOffset", 0)
    if not isinstance(count, int) or count < 1 or not isinstance(stride, int) or stride < 12:
        raise ValueError("POSITION accessor count or stride is invalid")
    end = start + (count - 1) * stride + 12
    view_end = view.get("byteOffset", 0) + view.get("byteLength", 0)
    if start < 0 or end > len(binary) or end > view_end:
        raise ValueError("POSITION accessor exceeds its bufferView")
    for index in range(count):
        point = struct.unpack_from("<3f", binary, start + index * stride)
        if not all(math.isfinite(v) for v in point):
            raise ValueError("POSITION accessor contains non-finite coordinates")
        yield point

def inspect_world_bounds(path):
    """Return world-space AABB and node/mesh counts, respecting node hierarchy."""
    document, binary = _read_glb(path)
    if not isinstance(document, dict):
        raise ValueError("GLB JSON document must be an object")
    nodes = document.get("nodes", [])
    meshes = document.get("meshes", [])
    scenes = document.get("scenes", [])
    if not all(isinstance(value, list) for value in (nodes, meshes, scenes)):
        raise ValueError("GLB nodes, meshes, and scenes must be arrays")
    if not nodes or not meshes or not scenes:
        raise ValueError("GLB must contain nodes, meshes, and scenes for world-space audit")
    scene_index = document.get("scene", 0)
    if not isinstance(scene_index, int) or not 0 <= scene_index < len(scenes):
        raise ValueError("default scene index is invalid")
    minimum = [float("inf")] * 3
    maximum = [float("-inf")] * 3
    visited = set()
    mesh_instances = 0
    vertices = 0

    def visit(node_index, parent_matrix):
        nonlocal mesh_instances, vertices
        if isinstance(node_index, bool) or not isinstance(node_index, int) or not 0 <= node_index < len(nodes):
            raise ValueError("scene references an invalid node")
        if node_index in visited:
            raise ValueError("node hierarchy contains a cycle or repeated node reference")
        visited.add(node_index)
        node = nodes[node_index]
        if not isinstance(node, dict):
            raise ValueError("node entry must be an object")
        world = _multiply(parent_matrix, _node_matrix(node))
        mesh_index = node.get("mesh")
        if mesh_index is not None:
            if not isinstance(mesh_index, int) or not 0 <= mesh_index < len(meshes):
                raise ValueError("node references an invalid mesh")
            mesh = meshes[mesh_index]
            if not isinstance(mesh, dict):
                raise ValueError("mesh entry must be an object")
            primitives = mesh.get("primitives", [])
            if not isinstance(primitives, list) or not primitives:
                raise ValueError("mesh primitives must be a non-empty array")
            mesh_instances += 1
            for primitive in primitives:
                if not isinstance(primitive, dict):
                    raise ValueError("mesh primitive must be an object")
                attributes = primitive.get("attributes", {})
                if not isinstance(attributes, dict):
                    raise ValueError("mesh primitive attributes must be an object")
                if "POSITION" not in attributes:
                    raise ValueError("mesh primitive has no POSITION attribute")
                for point in _position_values(document, binary, attributes["POSITION"]):
                    transformed = tuple(sum(world[r][c] * point[c] for c in range(3)) + world[r][3]
                                        for r in range(3))
                    for axis, value in enumerate(transformed):
                        minimum[axis] = min(minimum[axis], value)
                        maximum[axis] = max(maximum[axis], value)
                    vertices += 1
        children = node.get("children", [])
        if not isinstance(children, list):
            raise ValueError("node children must be an array")
        for child in children:
            visit(child, world)

    active_scene = scenes[scene_index]
    if not isinstance(active_scene, dict):
        raise ValueError("active scene must be an object")
    roots = active_scene.get("nodes", [])
    if not isinstance(roots, list):
        raise ValueError("active scene nodes must be an array")
    for root in roots:
        visit(root, _identity())
    if vertices == 0:
        raise ValueError("active scene contains no mesh vertices")
    extent = tuple(maximum[i] - minimum[i] for i in range(3))
    if not all(math.isfinite(v) and v > 0 for v in extent):
        raise ValueError("world-space mesh bounds are empty or non-finite")
    return {
        "minimum": tuple(minimum),
        "maximum": tuple(maximum),
        "extent": extent,
        "mesh_instances": mesh_instances,
        "vertices": vertices,
        "space": "active-scene world space after node hierarchy transforms",
    }

"""Pure-Python GLB mesh validator; intentionally independent of Blender APIs."""

from pathlib import Path
import json
import math
import struct

def validate_glb(path: Path) -> tuple[bool, str]:
    if not path.is_file():
        return False, "export file was not created"

    file_size = path.stat().st_size
    if file_size < 20:
        return False, "file is too small to be a valid GLB"

    try:
        with path.open("rb") as stream:
            header = stream.read(12)
            if len(header) != 12:
                return False, "truncated GLB header"

            magic, version, declared_length = struct.unpack("<4sII", header)
            if magic != b"glTF":
                return False, "GLB magic header is missing"
            if version != 2:
                return False, "expected GLB version 2"
            if declared_length != file_size:
                return False, "GLB declared length does not match file size"

            remaining = declared_length - 12
            json_document = None
            binary_chunk = None
            chunk_index = 0
            while remaining:
                chunk_header = stream.read(8)
                if len(chunk_header) != 8:
                    return False, "truncated GLB chunk header"

                chunk_length, chunk_type = struct.unpack("<II", chunk_header)
                remaining -= 8
                if chunk_length > remaining or chunk_length % 4:
                    return False, "invalid GLB chunk length or alignment"

                payload = stream.read(chunk_length)
                if len(payload) != chunk_length:
                    return False, "truncated GLB chunk payload"
                remaining -= chunk_length

                if chunk_index == 0:
                    if chunk_type != 0x4E4F534A:
                        return False, "first GLB chunk is not JSON"
                    try:
                        json_document = json.loads(payload.decode("utf-8").rstrip(" \t\r\n\0"))
                    except (UnicodeDecodeError, json.JSONDecodeError):
                        return False, "GLB JSON chunk is invalid"
                elif chunk_type == 0x004E4942:
                    if binary_chunk is not None:
                        return False, "GLB contains multiple BIN chunks"
                    binary_chunk = payload

                chunk_index += 1

            if not isinstance(json_document, dict):
                return False, "GLB JSON document must be an object"
            asset = json_document.get("asset", {})
            if not isinstance(asset, dict):
                return False, "GLB asset metadata is invalid"
            if asset.get("version") != "2.0":
                return False, "GLB JSON asset version is not 2.0"

            meshes = json_document.get("meshes", [])
            accessors = json_document.get("accessors", [])
            buffer_views = json_document.get("bufferViews", [])
            buffers = json_document.get("buffers", [])
            if not isinstance(meshes, list) or not meshes:
                return False, "GLB contains no mesh definitions"
            if not all(isinstance(item, dict) for item in meshes):
                return False, "GLB mesh definition is invalid"
            if not isinstance(accessors, list) or not all(isinstance(item, dict) for item in accessors):
                return False, "GLB accessor definitions are invalid"
            if not isinstance(buffer_views, list) or not all(isinstance(item, dict) for item in buffer_views):
                return False, "GLB bufferView definitions are invalid"
            if not isinstance(buffers, list) or not buffers or not all(isinstance(item, dict) for item in buffers):
                return False, "GLB buffer definitions are invalid"
            if not accessors or not buffer_views or binary_chunk is None:
                return False, "GLB mesh buffer or accessor data is missing"
            declared_buffer_length = buffers[0].get("byteLength", -1)
            if not isinstance(declared_buffer_length, int) or declared_buffer_length < 0:
                return False, "GLB declared buffer length is invalid"
            if declared_buffer_length > len(binary_chunk):
                return False, "GLB binary chunk is shorter than declared buffer length"

            mesh_count = 0
            primitive_count = 0
            vertex_count = 0
            overall_min = [float("inf")] * 3
            overall_max = [float("-inf")] * 3

            for mesh in meshes:
                mesh_count += 1
                primitives = mesh.get("primitives", [])
                if not isinstance(primitives, list) or not primitives:
                    return False, "GLB mesh has no valid primitives"
                if not all(isinstance(item, dict) for item in primitives):
                    return False, "GLB mesh primitive definition is invalid"

                for primitive in primitives:
                    primitive_count += 1
                    attributes = primitive.get("attributes", {})
                    if not isinstance(attributes, dict):
                        return False, "mesh primitive attributes are invalid"
                    position_index = attributes.get("POSITION")
                    if not isinstance(position_index, int) or position_index < 0 or position_index >= len(accessors):
                        return False, "mesh primitive has an invalid POSITION accessor"

                    accessor = accessors[position_index]
                    if accessor.get("componentType") != 5126 or accessor.get("type") != "VEC3":
                        return False, "POSITION accessor must contain float VEC3 values"
                    count = accessor.get("count", 0)
                    if not isinstance(count, int) or count <= 0:
                        return False, "POSITION accessor has no vertices"

                    view_index = accessor.get("bufferView")
                    if not isinstance(view_index, int) or view_index < 0 or view_index >= len(buffer_views):
                        return False, "POSITION accessor has an invalid bufferView"
                    view = buffer_views[view_index]
                    if view.get("buffer") != 0:
                        return False, "POSITION accessor references an unsupported buffer"
                    view_offset = view.get("byteOffset", 0)
                    view_length = view.get("byteLength")
                    accessor_offset = accessor.get("byteOffset", 0)
                    stride = view.get("byteStride", 12)
                    if not all(isinstance(v, int) and not isinstance(v, bool) and v >= 0
                               for v in (view_offset, accessor_offset, stride)):
                        return False, "POSITION accessor has invalid byte offsets or stride"
                    if not isinstance(view_length, int) or isinstance(view_length, bool) or view_length < 0:
                        return False, "POSITION bufferView has an invalid byteLength"
                    if stride < 12:
                        return False, "POSITION accessor byteStride is smaller than one VEC3"
                    first = view_offset + accessor_offset
                    last_end = first + (count - 1) * stride + 12
                    view_end = view_offset + view_length
                    if view_end > declared_buffer_length:
                        return False, "POSITION bufferView exceeds the declared buffer length"
                    if last_end > len(binary_chunk) or last_end > view_end:
                        return False, "POSITION accessor exceeds its binary bufferView"

                    local_min = [float("inf")] * 3
                    local_max = [float("-inf")] * 3
                    for vertex_index in range(count):
                        offset = first + vertex_index * stride
                        position = struct.unpack_from("<3f", binary_chunk, offset)
                        for axis, value in enumerate(position):
                            if not math.isfinite(value):
                                return False, "mesh contains a non-finite vertex position"
                            local_min[axis] = min(local_min[axis], value)
                            local_max[axis] = max(local_max[axis], value)

                    if any(local_max[i] < local_min[i] for i in range(3)):
                        return False, "mesh has invalid vertex bounds"
                    for axis in range(3):
                        overall_min[axis] = min(overall_min[axis], local_min[axis])
                        overall_max[axis] = max(overall_max[axis], local_max[axis])
                    vertex_count += count

            if vertex_count == 0 or primitive_count == 0:
                return False, "GLB contains no usable mesh vertices"
            extent = [overall_max[i] - overall_min[i] for i in range(3)]
            if not all(math.isfinite(value) and value > 0 for value in extent):
                return False, "combined mesh bounds are empty or non-finite"

            return True, (
                f"GLB v2 mesh audit passed: {mesh_count} meshes, "
                f"{primitive_count} primitives, {vertex_count} vertices; "
                f"bounds {extent[0]:.3f} x {extent[1]:.3f} x {extent[2]:.3f} m"
            )

    except (OSError, KeyError, TypeError, ValueError, struct.error) as exc:
        return False, "could not validate GLB mesh data: " + str(exc)

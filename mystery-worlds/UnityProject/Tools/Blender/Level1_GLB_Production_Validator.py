"""Structural production-readiness checks for exported Level 1 GLB files.

This is not a visual-quality, legal, rig-deformation, or device-performance approval.
The existing strict GLB mesh validator should also be run on every exported file.
"""
from pathlib import Path
import json
import struct


def read_glb_document(path):
    data = Path(path).read_bytes()
    if len(data) < 20:
        raise ValueError("GLB is too small")
    magic, version, declared = struct.unpack_from("<4sII", data, 0)
    if magic != b"glTF" or version != 2 or declared != len(data):
        raise ValueError("invalid GLB v2 header or declared length")
    offset = 12
    document = None
    has_bin = False
    while offset < len(data):
        if offset + 8 > len(data):
            raise ValueError("truncated GLB chunk header")
        length, kind = struct.unpack_from("<II", data, offset)
        offset += 8
        end = offset + length
        if end > len(data) or length % 4:
            raise ValueError("invalid GLB chunk boundary or alignment")
        payload = data[offset:end]
        if document is None:
            if kind != 0x4E4F534A:
                raise ValueError("first GLB chunk must be JSON")
            document = json.loads(payload.decode("utf-8").rstrip(" \t\r\n\0"))
        elif kind == 0x004E4942:
            if has_bin:
                raise ValueError("multiple BIN chunks are not supported")
            has_bin = True
        offset = end
    if not isinstance(document, dict) or not has_bin:
        raise ValueError("GLB JSON document or BIN chunk is missing")
    if document.get("asset", {}).get("version") != "2.0":
        raise ValueError("GLB asset version must be 2.0")
    return document


def _list(document, key):
    value = document.get(key, [])
    if not isinstance(value, list):
        raise ValueError(f"{key} must be an array")
    return value


def _valid_index(value, items, label):
    if not isinstance(value, int) or isinstance(value, bool) or value < 0 or value >= len(items):
        raise ValueError(f"{label} references an invalid index")
    return items[value]


def validate_production_glb(path, asset_kind="creature"):
    if asset_kind not in ("creature", "reward"):
        return False, "asset_kind must be creature or reward"
    try:
        doc = read_glb_document(path)
        meshes = _list(doc, "meshes")
        accessors = _list(doc, "accessors")
        views = _list(doc, "bufferViews")
        materials = _list(doc, "materials")
        textures = _list(doc, "textures")
        images = _list(doc, "images")
        skins = _list(doc, "skins")
        animations = _list(doc, "animations")
        nodes = _list(doc, "nodes")
        if not meshes:
            raise ValueError("no mesh definitions")
        if not materials:
            raise ValueError("no PBR materials")
        if not textures or not images:
            raise ValueError("texture or image data is missing")

        for image_index, image in enumerate(images):
            if not isinstance(image, dict) or not (
                isinstance(image.get("uri"), str) or
                isinstance(image.get("bufferView"), int)
            ):
                raise ValueError(f"image {image_index} has no URI or bufferView")
            if "bufferView" in image:
                _valid_index(image["bufferView"], views, f"image {image_index} bufferView")

        for texture_index, texture in enumerate(textures):
            if not isinstance(texture, dict):
                raise ValueError(f"texture {texture_index} is invalid")
            _valid_index(texture.get("source"), images, f"texture {texture_index} source")

        for material_index, material in enumerate(materials):
            if not isinstance(material, dict):
                raise ValueError(f"material {material_index} is invalid")
            pbr = material.get("pbrMetallicRoughness")
            if not isinstance(pbr, dict):
                raise ValueError(f"material {material_index} has no PBR metallic-roughness block")
            for slot in ("baseColorTexture", "metallicRoughnessTexture"):
                texture_info = pbr.get(slot)
                if not isinstance(texture_info, dict):
                    raise ValueError(f"material {material_index} is missing {slot}")
                _valid_index(texture_info.get("index"), textures,
                             f"material {material_index} {slot}")
            normal = material.get("normalTexture")
            if not isinstance(normal, dict):
                raise ValueError(f"material {material_index} is missing normalTexture")
            _valid_index(normal.get("index"), textures,
                         f"material {material_index} normalTexture")

        primitive_count = 0
        total_vertices = 0
        for mesh_index, mesh in enumerate(meshes):
            if not isinstance(mesh, dict) or not isinstance(mesh.get("primitives"), list):
                raise ValueError(f"mesh {mesh_index} has no primitives")
            for primitive in mesh["primitives"]:
                if not isinstance(primitive, dict):
                    raise ValueError(f"mesh {mesh_index} has an invalid primitive")
                if primitive.get("mode", 4) != 4:
                    raise ValueError("production mesh primitives must use triangle mode")
                attrs = primitive.get("attributes")
                if not isinstance(attrs, dict):
                    raise ValueError("mesh primitive attributes are invalid")
                for semantic in ("POSITION", "NORMAL", "TEXCOORD_0"):
                    accessor = _valid_index(attrs.get(semantic), accessors, semantic)
                    if not isinstance(accessor, dict) or accessor.get("count", 0) <= 0:
                        raise ValueError(f"{semantic} accessor is empty or invalid")
                    total_vertices += accessor["count"] if semantic == "POSITION" else 0
                if primitive.get("indices") is not None:
                    _valid_index(primitive["indices"], accessors, "indices")
                else:
                    raise ValueError("indexed triangle mesh is required")
                _valid_index(primitive.get("material"), materials, "primitive material")
                if asset_kind == "creature":
                    for semantic in ("JOINTS_0", "WEIGHTS_0"):
                        accessor = _valid_index(attrs.get(semantic), accessors, semantic)
                        if not isinstance(accessor, dict) or accessor.get("count", 0) <= 0:
                            raise ValueError(f"{semantic} accessor is empty or invalid")
                primitive_count += 1

        if primitive_count == 0 or total_vertices == 0:
            raise ValueError("mesh primitives contain no vertices")
        if asset_kind == "creature":
            if not skins:
                raise ValueError("creature GLB has no skin/skeleton")
            valid_skin = False
            for skin in skins:
                if not isinstance(skin, dict) or not isinstance(skin.get("joints"), list):
                    continue
                joints = skin["joints"]
                if len(joints) >= 2 and all(
                    isinstance(index, int) and 0 <= index < len(nodes) for index in joints
                ):
                    valid_skin = True
                    break
            if not valid_skin:
                raise ValueError("creature GLB has no valid skin with at least two joint nodes")
            minimum_animations = 5
        else:
            minimum_animations = 1
        if len(animations) < minimum_animations:
            raise ValueError(
                f"{asset_kind} GLB needs at least {minimum_animations} animation(s); found {len(animations)}"
            )
        for index, animation in enumerate(animations):
            if not isinstance(animation, dict) or not animation.get("samplers") or not animation.get("channels"):
                raise ValueError(f"animation {index} has no samplers or channels")

        return True, (
            f"{asset_kind} GLB production structure passed: {len(meshes)} meshes, "
            f"{primitive_count} primitives, {total_vertices} POSITION vertices, "
            f"{len(materials)} PBR materials, {len(textures)} textures, "
            f"{len(skins)} skins, {len(animations)} animations"
        )
    except (OSError, UnicodeError, json.JSONDecodeError, ValueError, TypeError, struct.error) as exc:
        return False, str(exc)


def main():
    import argparse
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("glb", type=Path, help="Path to the exported GLB file")
    parser.add_argument("--kind", choices=("creature", "reward"), default="creature")
    args = parser.parse_args()
    ok, message = validate_production_glb(args.glb, args.kind)
    print(("PASS: " if ok else "BLOCKED: ") + message)
    print("LIMIT: structural GLB checks only; visual quality, deformation, licence, and device performance need separate review.")
    return 0 if ok else 1


if __name__ == "__main__":
    raise SystemExit(main())

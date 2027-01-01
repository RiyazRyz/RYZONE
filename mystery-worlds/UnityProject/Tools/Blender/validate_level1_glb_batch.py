#!/usr/bin/env python3
"""Validate the generated MYSTERY WORLDS Level 1 staging GLB batch.

This is a structural GLB check only. It does not certify visual quality,
animation quality, licensing, Unity import compatibility, or production readiness.
"""
from __future__ import annotations

import json
import struct
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2] / "Assets/MysteryWorlds/Art/BlockoutImports"
EXPECTED = (
    "ThornmawBoar", "MirefangCrocodile", "CanopyProwler",
    "VenomcrestSerpent", "StonehideBear", "WebveilSpider",
    "EmberclawScorpion", "MistfangWolf", "CliffstormEagle",
    "RootbreakerRam", "DeepwaterGuardian", "NightglassPanther",
    "IronbackMonitor", "RockTitan", "GoldenEgg",
)
JSON_CHUNK = b"JSON"
BIN_CHUNK = bytes((0x42, 0x49, 0x4E, 0x00))


def validate(path: Path) -> list[str]:
    errors: list[str] = []
    data = path.read_bytes()
    if len(data) < 20:
        return [f"{path.name}: shorter than a GLB header and JSON chunk header"]

    magic, version, declared_length = struct.unpack_from("<4sII", data, 0)
    if magic != b"glTF":
        errors.append(f"{path.name}: invalid GLB magic")
    if version != 2:
        errors.append(f"{path.name}: expected GLB version 2, got {version}")
    if declared_length != len(data):
        errors.append(f"{path.name}: declared length {declared_length} != actual {len(data)}")

    json_length, chunk_type = struct.unpack_from("<I4s", data, 12)
    if chunk_type != JSON_CHUNK:
        return errors + [f"{path.name}: first chunk is not JSON"]
    json_end = 20 + json_length
    if json_end > len(data):
        return errors + [f"{path.name}: JSON chunk extends beyond file"]
    try:
        document = json.loads(data[20:json_end].decode("utf-8"))
    except (UnicodeDecodeError, json.JSONDecodeError) as exc:
        return errors + [f"{path.name}: invalid JSON chunk: {exc}"]

    if document.get("asset", {}).get("version") != "2.0":
        errors.append(f"{path.name}: asset.version must be 2.0")
    meshes = document.get("meshes", [])
    accessors = document.get("accessors", [])
    if not meshes:
        errors.append(f"{path.name}: no meshes")
    position_primitives = 0
    for mesh_index, mesh in enumerate(meshes):
        for primitive_index, primitive in enumerate(mesh.get("primitives", [])):
            attributes = primitive.get("attributes", {})
            accessor_index = attributes.get("POSITION")
            if accessor_index is None:
                errors.append(f"{path.name}: mesh {mesh_index} primitive {primitive_index} has no POSITION")
                continue
            if not isinstance(accessor_index, int) or not 0 <= accessor_index < len(accessors):
                errors.append(f"{path.name}: mesh {mesh_index} primitive {primitive_index} has invalid POSITION accessor")
                continue
            accessor = accessors[accessor_index]
            if accessor.get("type") != "VEC3" or accessor.get("count", 0) <= 0:
                errors.append(f"{path.name}: POSITION accessor {accessor_index} must be non-empty VEC3")
                continue
            position_primitives += 1
    if position_primitives == 0:
        errors.append(f"{path.name}: no usable POSITION primitives")

    # Validate the required binary chunk and all chunk boundaries.
    offset = json_end
    chunk_types = []
    while offset < len(data):
        if offset + 8 > len(data):
            errors.append(f"{path.name}: truncated chunk header at byte {offset}")
            break
        chunk_length, chunk_type = struct.unpack_from("<I4s", data, offset)
        chunk_types.append(chunk_type)
        offset += 8
        if chunk_length % 4:
            errors.append(f"{path.name}: chunk length {chunk_length} is not 4-byte aligned")
        offset += chunk_length
        if offset > len(data):
            errors.append(f"{path.name}: chunk extends beyond file")
            break
    if offset != len(data):
        errors.append(f"{path.name}: chunk boundaries do not end at file length")
    if chunk_types != [BIN_CHUNK]:
        errors.append(f"{path.name}: expected exactly one BIN chunk, found {chunk_types}")
    buffer_views = document.get("bufferViews", [])
    for accessor_index, accessor in enumerate(accessors):
        view_index = accessor.get("bufferView")
        if view_index is None or not isinstance(view_index, int) or not 0 <= view_index < len(buffer_views):
            errors.append(f"{path.name}: accessor {accessor_index} has invalid bufferView")
    return errors


def main() -> int:
    errors: list[str] = []
    missing = [name for name in EXPECTED if not (ROOT / f"{name}_Blockout.glb").is_file()]
    if missing:
        errors.append("Missing expected GLBs: " + ", ".join(missing))
    unexpected = sorted(
        path.name for path in ROOT.glob("*.glb")
        if path.stem.removesuffix("_Blockout") not in EXPECTED
    )
    if unexpected:
        errors.append("Unexpected GLB files in staging folder: " + ", ".join(unexpected))

    for name in EXPECTED:
        path = ROOT / f"{name}_Blockout.glb"
        if path.is_file():
            errors.extend(validate(path))

    if errors:
        print("STAGING GLB VALIDATION FAILED")
        for error in errors:
            print(" - " + error)
        return 1

    print(f"STAGING GLB STRUCTURE PASSED: {len(EXPECTED)}/15 files")
    print("Validated GLB v2 headers, declared lengths, JSON chunks, mesh POSITION accessors, and chunk boundaries.")
    print("BLOCKOUT ONLY: no claim of production art quality or Unity runtime acceptance.")
    return 0


if __name__ == "__main__":
    sys.exit(main())

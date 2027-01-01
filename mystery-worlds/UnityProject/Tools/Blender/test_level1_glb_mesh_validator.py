"""Unit tests for the standalone Level 1 GLB mesh validator."""

import json
from pathlib import Path
import struct
import tempfile
import unittest

from Level1_GLB_Mesh_Validator import validate_glb


def make_glb(positions, document_override=None):
    binary = b"".join(struct.pack("<3f", *point) for point in positions)
    binary += b"\0" * ((4 - len(binary) % 4) % 4)
    document = {
        "asset": {"version": "2.0"},
        "buffers": [{"byteLength": len(binary)}],
        "bufferViews": [{"buffer": 0, "byteOffset": 0,
                         "byteLength": len(positions) * 12}],
        "accessors": [{"bufferView": 0, "byteOffset": 0,
                       "componentType": 5126, "count": len(positions),
                       "type": "VEC3"}],
        "meshes": [{"primitives": [{"attributes": {"POSITION": 0}}]}],
    }
    if document_override is not None:
        document = document_override
    json_bytes = json.dumps(document, separators=(",", ":")).encode("utf-8")
    json_bytes += b" " * ((4 - len(json_bytes) % 4) % 4)
    total = 12 + 8 + len(json_bytes) + 8 + len(binary)
    return (struct.pack("<4sII", b"glTF", 2, total)
            + struct.pack("<II", len(json_bytes), 0x4E4F534A) + json_bytes
            + struct.pack("<II", len(binary), 0x004E4942) + binary)


class GLBMeshValidatorTests(unittest.TestCase):
    def validate_bytes(self, data):
        with tempfile.TemporaryDirectory() as folder:
            path = Path(folder) / "sample.glb"
            path.write_bytes(data)
            return validate_glb(path)

    def test_accepts_valid_triangle_and_reports_bounds(self):
        valid, message = self.validate_bytes(make_glb([
            (0.0, 0.0, 0.0), (2.0, 0.0, 0.0), (0.0, 3.0, 4.0)
        ]))
        self.assertTrue(valid, message)
        self.assertIn("1 meshes", message)
        self.assertIn("3 vertices", message)
        self.assertIn("2.000 x 3.000 x 4.000", message)

    def test_rejects_non_finite_vertex(self):
        valid, message = self.validate_bytes(make_glb([
            (0.0, 0.0, 0.0), (float("nan"), 1.0, 0.0), (0.0, 1.0, 1.0)
        ]))
        self.assertFalse(valid)
        self.assertIn("non-finite vertex position", message)

    def test_rejects_zero_extent_mesh(self):
        valid, message = self.validate_bytes(make_glb([
            (1.0, 1.0, 1.0), (1.0, 1.0, 1.0), (1.0, 1.0, 1.0)
        ]))
        self.assertFalse(valid)
        self.assertIn("bounds are empty", message)

    def test_rejects_json_root_that_is_not_an_object(self):
        valid, message = self.validate_bytes(make_glb(
            [(0.0, 0.0, 0.0), (1.0, 0.0, 0.0), (0.0, 1.0, 0.0)],
            document_override=["not", "an", "object"],
        ))
        self.assertFalse(valid)
        self.assertIn("JSON document must be an object", message)

    def test_rejects_malformed_mesh_collection_without_exception(self):
        document = {
            "asset": {"version": "2.0"},
            "buffers": [{"byteLength": 0}],
            "bufferViews": [],
            "accessors": [],
            "meshes": {"unexpected": "object"},
        }
        valid, message = self.validate_bytes(make_glb([], document_override=document))
        self.assertFalse(valid)
        self.assertIn("no mesh definitions", message)

    def test_rejects_non_object_primitive_without_exception(self):
        document = {
            "asset": {"version": "2.0"},
            "buffers": [{"byteLength": 0}],
            "bufferViews": [{"buffer": 0, "byteOffset": 0, "byteLength": 0}],
            "accessors": [{"bufferView": 0, "componentType": 5126,
                           "count": 1, "type": "VEC3"}],
            "meshes": [{"primitives": ["invalid"]}],
        }
        valid, message = self.validate_bytes(make_glb([], document_override=document))
        self.assertFalse(valid)
        self.assertIn("primitive definition is invalid", message)

    def test_rejects_non_object_primitive_attributes(self):
        document = {
            "asset": {"version": "2.0"},
            "buffers": [{"byteLength": 0}],
            "bufferViews": [{"buffer": 0, "byteOffset": 0, "byteLength": 0}],
            "accessors": [{"bufferView": 0, "componentType": 5126,
                           "count": 1, "type": "VEC3"}],
            "meshes": [{"primitives": [{"attributes": ["invalid"]}]}],
        }
        valid, message = self.validate_bytes(make_glb([], document_override=document))
        self.assertFalse(valid)
        self.assertIn("primitive attributes are invalid", message)

    def test_rejects_invalid_buffer_view_byte_length(self):
        document = {
            "asset": {"version": "2.0"},
            "buffers": [{"byteLength": 0}],
            "bufferViews": [{"buffer": 0, "byteOffset": 0, "byteLength": "zero"}],
            "accessors": [{"bufferView": 0, "componentType": 5126,
                           "count": 1, "type": "VEC3"}],
            "meshes": [{"primitives": [{"attributes": {"POSITION": 0}}]}],
        }
        valid, message = self.validate_bytes(make_glb([], document_override=document))
        self.assertFalse(valid)
        self.assertIn("invalid byteLength", message)

    def test_rejects_buffer_view_beyond_declared_buffer_length(self):
        positions = [(0.0, 0.0, 0.0), (1.0, 0.0, 0.0), (0.0, 1.0, 0.0)]
        document = {
            "asset": {"version": "2.0"},
            "buffers": [{"byteLength": 36}],
            "bufferViews": [{"buffer": 0, "byteOffset": 0, "byteLength": 40}],
            "accessors": [{"bufferView": 0, "componentType": 5126,
                           "count": 3, "type": "VEC3"}],
            "meshes": [{"primitives": [{"attributes": {"POSITION": 0}}]}],
        }
        valid, message = self.validate_bytes(make_glb(positions, document_override=document))
        self.assertFalse(valid)
        self.assertIn("exceeds the declared buffer length", message)

    def test_rejects_truncated_file(self):
        valid, message = self.validate_bytes(b"glTF")
        self.assertFalse(valid)
        self.assertIn("too small", message)


if __name__ == "__main__":
    unittest.main(verbosity=2)

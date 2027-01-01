"""Synthetic tests for GLB world-space node transform auditing."""
import json
from pathlib import Path
import struct
import tempfile
import unittest

from Level1_GLB_Node_Transform_Audit import inspect_world_bounds


def make_glb(document, positions):
    binary = b"".join(struct.pack("<3f", *p) for p in positions)
    binary += b"\\0" * ((4 - len(binary) % 4) % 4)
    document = dict(document)
    document["buffers"] = [{"byteLength": len(binary)}]
    document["bufferViews"] = [{"buffer": 0, "byteOffset": 0, "byteLength": len(binary)}]
    document["accessors"] = [{"bufferView": 0, "byteOffset": 0,
                              "componentType": 5126, "count": len(positions), "type": "VEC3"}]
    raw = json.dumps(document, separators=(",", ":")).encode("utf-8")
    raw += b" " * ((4 - len(raw) % 4) % 4)
    total = 12 + 8 + len(raw) + 8 + len(binary)
    return (struct.pack("<4sII", b"glTF", 2, total)
            + struct.pack("<II", len(raw), 0x4E4F534A) + raw
            + struct.pack("<II", len(binary), 0x004E4942) + binary)


class WorldBoundsTests(unittest.TestCase):
    def inspect(self, document, positions):
        with tempfile.TemporaryDirectory() as folder:
            path = Path(folder) / "fixture.glb"
            path.write_bytes(make_glb(document, positions))
            return inspect_world_bounds(path)

    def base(self, nodes):
        return {
            "asset": {"version": "2.0"},
            "meshes": [{"primitives": [{"attributes": {"POSITION": 0}}]}],
            "nodes": nodes,
            "scenes": [{"nodes": [0]}],
            "scene": 0,
        }

    def test_applies_parent_translation_and_child_scale(self):
        doc = self.base([
            {"translation": [10, 0, 0], "children": [1]},
            {"mesh": 0, "scale": [2, 2, 2]},
        ])
        result = self.inspect(doc, [(0, 0, 0), (1, 2, 3)])
        self.assertEqual(result["minimum"], (10.0, 0.0, 0.0))
        self.assertEqual(result["extent"], (2.0, 4.0, 6.0))
        self.assertEqual(result["mesh_instances"], 1)

    def test_applies_column_major_matrix_translation(self):
        doc = self.base([
            {"mesh": 0, "matrix": [1, 0, 0, 0, 0, 1, 0, 0,
                                  0, 0, 1, 0, 4, 5, 6, 1]}
        ])
        result = self.inspect(doc, [(0, 0, 0), (1, 1, 1)])
        self.assertEqual(result["minimum"], (4.0, 5.0, 6.0))
        self.assertEqual(result["extent"], (1.0, 1.0, 1.0))

    def test_applies_quaternion_rotation(self):
        # A 90-degree rotation around Z maps (1, 0, 0) to (0, 1, 0).
        doc = self.base([{"mesh": 0, "rotation": [0, 0, 0.7071067811865476, 0.7071067811865476]}])
        result = self.inspect(doc, [(0, 0, 0), (1, 0, 0), (0, 1, 0), (0, 0, 1)])
        self.assertAlmostEqual(result["extent"][0], 1.0, places=6)
        self.assertAlmostEqual(result["extent"][1], 1.0, places=6)
        self.assertAlmostEqual(result["extent"][2], 1.0, places=6)

    def test_rejects_non_object_node(self):
        doc = self.base([None])
        with self.assertRaisesRegex(ValueError, "node entry must be an object"):
            self.inspect(doc, [(0, 0, 0), (1, 1, 1)])

    def test_rejects_non_array_node_children(self):
        doc = self.base([{"mesh": 0, "children": "not-an-array"}])
        with self.assertRaisesRegex(ValueError, "children must be an array"):
            self.inspect(doc, [(0, 0, 0), (1, 1, 1)])

    def test_rejects_non_object_mesh_primitive(self):
        doc = self.base([{"mesh": 0}])
        doc["meshes"][0]["primitives"] = [None]
        with self.assertRaisesRegex(ValueError, "primitive must be an object"):
            self.inspect(doc, [(0, 0, 0), (1, 1, 1)])

    def test_rejects_non_array_node_matrix(self):
        doc = self.base([{"mesh": 0, "matrix": "bad"}])
        with self.assertRaisesRegex(ValueError, "matrix must contain 16"):
            self.inspect(doc, [(0, 0, 0), (1, 1, 1)])

    def test_rejects_zero_length_quaternion(self):
        doc = self.base([{"mesh": 0, "rotation": [0, 0, 0, 0]}])
        with self.assertRaisesRegex(ValueError, "zero length"):
            self.inspect(doc, [(0, 0, 0), (1, 1, 1)])

    def test_rejects_invalid_scene_node_reference(self):
        doc = self.base([{"mesh": 0}])
        doc["scenes"] = [{"nodes": [4]}]
        with self.assertRaisesRegex(ValueError, "invalid node"):
            self.inspect(doc, [(0, 0, 0), (1, 1, 1)])

    def test_rejects_cycle(self):
        doc = self.base([{"children": [1]}, {"mesh": 0, "children": [0]}])
        with self.assertRaisesRegex(ValueError, "cycle"):
            self.inspect(doc, [(0, 0, 0), (1, 1, 1)])


if __name__ == "__main__":
    unittest.main(verbosity=2)

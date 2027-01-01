"""Synthetic GLB fixtures for the Level 1 production structure validator."""
import json
from pathlib import Path
import struct
import tempfile
import unittest

from Level1_GLB_Production_Validator import validate_production_glb


def make_glb(doc):
    payload = json.dumps(doc, separators=(",", ":")).encode("utf-8")
    payload += b" " * ((4 - len(payload) % 4) % 4)
    binary = b"\0\0\0\0"
    total = 12 + 8 + len(payload) + 8 + len(binary)
    return (struct.pack("<4sII", b"glTF", 2, total)
            + struct.pack("<II", len(payload), 0x4E4F534A) + payload
            + struct.pack("<II", len(binary), 0x004E4942) + binary)


def fixture(creature=True):
    attributes = {"POSITION": 0, "NORMAL": 1, "TEXCOORD_0": 2}
    if creature:
        attributes.update({"JOINTS_0": 3, "WEIGHTS_0": 4})
    doc = {
        "asset": {"version": "2.0"},
        "buffers": [{"byteLength": 4}],
        "bufferViews": [{"buffer": 0, "byteOffset": 0, "byteLength": 4}],
        "accessors": [
            {"bufferView": 0, "count": 3, "type": "VEC3"},
            {"bufferView": 0, "count": 3, "type": "VEC3"},
            {"bufferView": 0, "count": 3, "type": "VEC2"},
            {"bufferView": 0, "count": 3, "type": "VEC4"},
            {"bufferView": 0, "count": 3, "type": "VEC4"},
            {"bufferView": 0, "count": 3, "type": "SCALAR"},
        ],
        "images": [{"uri": "base.png"}],
        "textures": [{"source": 0}],
        "materials": [{
            "pbrMetallicRoughness": {
                "baseColorTexture": {"index": 0},
                "metallicRoughnessTexture": {"index": 0}
            },
            "normalTexture": {"index": 0}
        }],
        "meshes": [{"primitives": [{
            "attributes": attributes, "indices": 5, "material": 0, "mode": 4
        }]}],
        "nodes": [{"name": "root"}, {"name": "spine"}],
        "skins": [{"joints": [0, 1]}] if creature else [],
        "animations": [
            {"samplers": [{}], "channels": [{}]}
            for _ in range(5 if creature else 1)
        ],
    }
    return doc


class ProductionValidatorTests(unittest.TestCase):
    def validate(self, doc, kind="creature"):
        with tempfile.TemporaryDirectory() as folder:
            path = Path(folder) / "asset.glb"
            path.write_bytes(make_glb(doc))
            return validate_production_glb(path, kind)

    def test_accepts_structurally_complete_creature(self):
        ok, message = self.validate(fixture(True))
        self.assertTrue(ok, message)
        self.assertIn("5 animations", message)

    def test_accepts_structurally_complete_reward(self):
        ok, message = self.validate(fixture(False), "reward")
        self.assertTrue(ok, message)

    def test_rejects_creature_without_skin(self):
        doc = fixture(True)
        doc["skins"] = []
        ok, message = self.validate(doc)
        self.assertFalse(ok)
        self.assertIn("no skin/skeleton", message)

    def test_rejects_missing_uvs(self):
        doc = fixture(True)
        del doc["meshes"][0]["primitives"][0]["attributes"]["TEXCOORD_0"]
        ok, message = self.validate(doc)
        self.assertFalse(ok)
        self.assertIn("TEXCOORD_0", message)

    def test_rejects_missing_normal_map(self):
        doc = fixture(True)
        del doc["materials"][0]["normalTexture"]
        ok, message = self.validate(doc)
        self.assertFalse(ok)
        self.assertIn("normalTexture", message)

    def test_rejects_missing_animation_evidence(self):
        doc = fixture(True)
        doc["animations"] = []
        ok, message = self.validate(doc)
        self.assertFalse(ok)
        self.assertIn("at least 5 animation", message)

    def test_rejects_bad_material_reference(self):
        doc = fixture(True)
        doc["meshes"][0]["primitives"][0]["material"] = 9
        ok, message = self.validate(doc)
        self.assertFalse(ok)
        self.assertIn("material references an invalid index", message)

    def test_rejects_unknown_asset_kind(self):
        ok, message = self.validate(fixture(False), "other")
        self.assertFalse(ok)
        self.assertIn("asset_kind must be creature or reward", message)


if __name__ == "__main__":
    unittest.main(verbosity=2)

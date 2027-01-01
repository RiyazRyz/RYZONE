"""Unit tests for validate_level1_art_manifests.py.

Run from repository root:
    python -m unittest discover -s Tools/Python/tests -v
"""
import hashlib
import importlib.util
import json
import tempfile
import unittest
from pathlib import Path

SCRIPT = Path(__file__).resolve().parents[1] / "validate_level1_art_manifests.py"
SPEC = importlib.util.spec_from_file_location("level1_manifest_validator", SCRIPT)
VALIDATOR = importlib.util.module_from_spec(SPEC)
assert SPEC and SPEC.loader
SPEC.loader.exec_module(VALIDATOR)


def digest(path: Path) -> str:
    return hashlib.sha256(path.read_bytes()).hexdigest()


class ManifestValidatorTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.root = Path(self.temp.name)
        self.asset = self.root / "thornmaw-boar"
        self.asset.mkdir()
        (self.asset / "source").mkdir()
        (self.asset / "evidence").mkdir()
        source = self.asset / "source" / "creature.blend"
        source.write_bytes(b"original-source-test-bytes")
        licence = self.asset / "evidence" / "permission.txt"
        licence.write_text("Test fixture only; not a real licence.", encoding="utf-8")
        self.manifest = {
            "asset_id": "thornmaw-boar",
            "asset_name": "Thornmaw Boar",
            "delivery_version": "1.0.0",
            "creator_or_rights_holder": "Test Fixture Creator",
            "creation_method": "original",
            "source_or_contract_reference": "TEST-FIXTURE-ONLY",
            "license_name_and_version": "Test Fixture Licence",
            "commercial_use_allowed": False,
            "modification_allowed": False,
            "redistribution_inside_game_allowed": False,
            "mobile_distribution_allowed": False,
            "attribution_required": False,
            "attribution_text": "",
            "restrictions": ["Test fixture; not production content"],
            "files": [{
                "path": "source/creature.blend",
                "role": "editable_source",
                "sha256": digest(source),
            }],
            "evidence_files": [{
                "path": "evidence/permission.txt",
                "sha256": digest(licence),
            }],
            "submitted_by": "Unit Test",
            "submission_date_utc": "2027-01-01T00:00:00Z",
        }
        self.write_manifest()

    def tearDown(self):
        self.temp.cleanup()

    def write_manifest(self):
        (self.asset / "manifest.json").write_text(
            json.dumps(self.manifest), encoding="utf-8"
        )

    def test_valid_fixture_passes_structure_and_integrity(self):
        self.assertEqual(
            VALIDATOR.validate_asset(self.asset, "thornmaw-boar"), []
        )

    def test_checksum_mismatch_is_rejected(self):
        self.manifest["files"][0]["sha256"] = "0" * 64
        self.write_manifest()
        errors = VALIDATOR.validate_asset(self.asset, "thornmaw-boar")
        self.assertTrue(any("SHA-256 mismatch" in error for error in errors))

    def test_path_traversal_is_rejected(self):
        self.manifest["files"][0]["path"] = "../outside.blend"
        self.write_manifest()
        errors = VALIDATOR.validate_asset(self.asset, "thornmaw-boar")
        self.assertTrue(any("escapes the asset folder" in error for error in errors))

    def test_missing_creator_and_licence_details_are_rejected(self):
        self.manifest["creator_or_rights_holder"] = ""
        self.manifest["license_name_and_version"] = ""
        self.write_manifest()
        errors = VALIDATOR.validate_asset(self.asset, "thornmaw-boar")
        self.assertTrue(any("creator_or_rights_holder" in error for error in errors))
        self.assertTrue(any("license_name_and_version" in error for error in errors))

    def test_evidence_entry_without_object_and_hash_is_rejected(self):
        self.manifest["evidence_files"] = ["evidence/permission.txt"]
        self.write_manifest()
        errors = VALIDATOR.validate_asset(self.asset, "thornmaw-boar")
        self.assertTrue(any("must be an object containing path and sha256" in error for error in errors))

    def test_evidence_checksum_mismatch_is_rejected(self):
        self.manifest["evidence_files"][0]["sha256"] = "0" * 64
        self.write_manifest()
        errors = VALIDATOR.validate_asset(self.asset, "thornmaw-boar")
        self.assertTrue(any("evidence_files[0]: SHA-256 mismatch" in error for error in errors))

    def test_invalid_restrictions_type_is_rejected(self):
        self.manifest["restrictions"] = "none"
        self.write_manifest()
        errors = VALIDATOR.validate_asset(self.asset, "thornmaw-boar")
        self.assertTrue(any("restrictions must be an array of strings" in error for error in errors))


if __name__ == "__main__":
    unittest.main()

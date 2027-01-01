"""Unit tests for the Level 1 blockout audit report generator."""
import csv
import importlib.util
import json
from pathlib import Path
import sys
import tempfile
import types
import unittest
from unittest.mock import patch

SCRIPT = Path(__file__).with_name("Level1_Blockout_Audit_Report.py")
SPEC = importlib.util.spec_from_file_location("level1_blockout_audit_report", SCRIPT)
REPORT = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(REPORT)


class BlockoutAuditReportTests(unittest.TestCase):
    def run_report(self, outcomes):
        with tempfile.TemporaryDirectory() as folder:
            output = Path(folder)
            for asset in REPORT.ASSETS:
                (output / (asset + "_Blockout.glb")).write_bytes(("fixture:" + asset).encode())
            fake_validator = types.ModuleType("Level1_GLB_Mesh_Validator")

            def validate(path):
                name = path.name.removesuffix("_Blockout.glb")
                return outcomes.get(name, (True, "GLB v2 mesh audit passed: 1 meshes, 1 primitives, 3 vertices; bounds 1.000 x 2.000 x 3.000 m"))

            fake_validator.validate_glb = validate
            fake_transform = types.ModuleType("Level1_GLB_Node_Transform_Audit")
            fake_transform.inspect_world_bounds = lambda path: {
                "extent": (1.0, 2.0, 3.0),
                "space": "active-scene world space after node hierarchy transforms",
            }
            with patch.dict(sys.modules, {
                "Level1_GLB_Mesh_Validator": fake_validator,
                "Level1_GLB_Node_Transform_Audit": fake_transform,
            }), \
                 patch.object(REPORT, "OUTPUT_DIR", output):
                REPORT.main()

            csv_path = output / "Level1_Blockout_Audit.csv"
            json_path = output / "Level1_Blockout_Audit.json"
            self.assertTrue(csv_path.is_file())
            self.assertTrue(json_path.is_file())
            with csv_path.open(newline="", encoding="utf-8") as stream:
                csv_rows = list(csv.DictReader(stream))
            json_data = json.loads(json_path.read_text(encoding="utf-8"))
            return csv_rows, json_data

    def test_writes_all_15_assets_and_hashes(self):
        rows, data = self.run_report({})
        self.assertEqual(len(rows), 15)
        self.assertEqual(len(data["assets"]), 15)
        self.assertTrue(all(len(row["sha256"]) == 64 for row in rows))
        self.assertTrue(all(row["status"] == "PASS" for row in rows))
        self.assertTrue(all(row["world_space_audit"] == "PASS" for row in rows))
        self.assertIn("node transforms are not applied", data["bounds_note"])

    def test_records_failed_asset_without_marking_report_as_approved(self):
        outcomes = {"RockTitan": (False, "mesh contains a non-finite vertex position")}
        rows, data = self.run_report(outcomes)
        rock = next(row for row in rows if row["asset"] == "RockTitan")
        self.assertEqual(rock["status"], "FAIL")
        self.assertEqual(rock["sha256"] != "", True)
        self.assertIn("not production approval", data["report_scope"])

    def test_missing_glb_is_recorded_as_failure(self):
        with tempfile.TemporaryDirectory() as folder:
            output = Path(folder)
            fake_validator = types.ModuleType("Level1_GLB_Mesh_Validator")
            fake_validator.validate_glb = lambda path: (False, "export file was not created")
            fake_transform = types.ModuleType("Level1_GLB_Node_Transform_Audit")
            fake_transform.inspect_world_bounds = lambda path: {"extent": (1.0, 1.0, 1.0), "space": "world"}
            with patch.dict(sys.modules, {
                "Level1_GLB_Mesh_Validator": fake_validator,
                "Level1_GLB_Node_Transform_Audit": fake_transform,
            }), \
                 patch.object(REPORT, "OUTPUT_DIR", output), \
                 patch.object(REPORT, "ASSETS", ("ThornmawBoar",)):
                REPORT.main()
            with (output / "Level1_Blockout_Audit.csv").open(newline="", encoding="utf-8") as stream:
                row = next(csv.DictReader(stream))
            self.assertEqual(row["status"], "FAIL")
            self.assertEqual(row["sha256"], "")


if __name__ == "__main__":
    unittest.main(verbosity=2)

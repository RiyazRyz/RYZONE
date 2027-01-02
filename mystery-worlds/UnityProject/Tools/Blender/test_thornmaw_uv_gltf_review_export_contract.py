"""Static contract tests for the non-destructive Thornmaw UV review exporter."""
import ast
from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[2]
SCRIPT = ROOT / "Tools" / "Blender" / "Thornmaw_UV_GLTF_Review_Export.py"


class ThornmawUvGltfReviewExportContractTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = SCRIPT.read_text(encoding="utf-8")
        cls.tree = ast.parse(cls.source, filename=str(SCRIPT))

    def test_script_is_valid_python_without_importing_blender(self):
        self.assertIsNotNone(self.tree)

    def test_source_mesh_is_duplicated_before_uv_operations(self):
        self.assertIn("duplicate = source.copy()", self.source)
        self.assertIn("duplicate.data = source.data.copy()", self.source)
        self.assertIn('ASSET_OBJECT = "Thornmaw_SculptBase_NOT_PRODUCTION"', self.source)
        self.assertIn('EXPORT_OBJECT = "Thornmaw_UVReview_NOT_PRODUCTION"', self.source)

    def test_uv_generation_and_diagnostics_are_present(self):
        self.assertIn('duplicate.data.uv_layers.new(name="UVMap_Review")', self.source)
        self.assertIn("bpy.ops.uv.smart_project(", self.source)
        self.assertIn('"all_coordinates_finite"', self.source)
        self.assertIn('"min_u"', self.source)
        self.assertIn('"max_v"', self.source)

    def test_export_is_review_only_and_not_production_approved(self):
        self.assertIn('export_format="GLB"', self.source)
        self.assertIn("Thornmaw_UVReview_NOT_PRODUCTION.glb", self.source)
        self.assertIn('"production_approval": False', self.source)
        self.assertIn("REVIEW_EXPORT_CREATED_NOT_PRODUCTION", self.source)
        self.assertIn("No PBR texture maps, armature, weights, animation", self.source)

    def test_source_is_never_saved_and_temporary_copy_is_removed(self):
        self.assertNotIn("bpy.ops.wm.save_as_mainfile", self.source)
        self.assertNotIn("bpy.ops.wm.save_mainfile", self.source)
        self.assertIn("bpy.data.objects.remove(duplicate, do_unlink=True)", self.source)
        self.assertIn("bpy.data.meshes.remove(duplicate_mesh)", self.source)
        self.assertIn('"source_modified": False', self.source)

    def test_report_is_written_even_when_export_fails(self):
        self.assertIn("finally:", self.source)
        self.assertIn("Thornmaw_UVReview_Export_Report.json", self.source)
        self.assertIn('report["result"] = "FAILED"', self.source)


if __name__ == "__main__":
    unittest.main()

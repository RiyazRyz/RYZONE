"""Static contract tests for the isolated Thornmaw authoring-base script."""
import ast
from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[2]
SCRIPT = ROOT / "Tools" / "Blender" / "Thornmaw_Production_Authoring_Base.py"


class ThornmawAuthoringBaseContractTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = SCRIPT.read_text(encoding="utf-8")
        cls.tree = ast.parse(cls.source, filename=str(SCRIPT))

    def test_python_syntax_without_blender_import(self):
        self.assertIsNotNone(self.tree)

    def test_reuses_existing_original_blockout_generator(self):
        self.assertIn('GENERATOR = HERE / "ThornmawBoar_Blockout_Generator.py"', self.source)
        self.assertIn('runpy.run_path(str(GENERATOR), run_name="__main__")', self.source)

    def test_unity_forward_and_metric_scale_are_declared(self):
        self.assertIn('Matrix.Rotation(-1.5707963267948966, 4, "Y")', self.source)
        self.assertIn('scene.unit_settings.system = "METRIC"', self.source)
        self.assertIn('scene.unit_settings.scale_length = 1.0', self.source)
        self.assertIn('obj["forward_axis"] = "+Z"', self.source)

    def test_output_is_isolated_and_explicitly_non_production(self):
        self.assertIn("Thornmaw_ProductionAuthoring_NOT_PRODUCTION.blend", self.source)
        self.assertIn("AUTHORING_BASE_NOT_PRODUCTION", self.source)
        self.assertIn("no FBX/textures/rig/animations/prefab", self.source)

    def test_does_not_delete_or_overwrite_production_assets(self):
        self.assertNotIn("bpy.data.objects.remove", self.source)
        self.assertNotIn("bpy.data.filepath", self.source)
        self.assertIn("OUTPUT_DIR /", self.source)


if __name__ == "__main__":
    unittest.main()

import importlib.util
import tempfile
import unittest
from pathlib import Path

SCRIPT = Path(__file__).with_name("Level1_Unity_Asset_Tree_Census.py")
SPEC = importlib.util.spec_from_file_location("asset_tree_census", SCRIPT)
MODULE = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(MODULE)


class UnityAssetTreeCensusTests(unittest.TestCase):
    def test_counts_asset_categories_case_insensitively(self):
        with tempfile.TemporaryDirectory() as temp:
            root = Path(temp)
            for relative in (
                "Scenes/Level1.unity",
                "Prefabs/Hero.prefab",
                "Models/Hero.FBX",
                "Materials/Hero.mat",
                "Textures/Hero.png",
                "Scripts/Hero.cs",
                "Shaders/World.shader",
            ):
                path = root / relative
                path.parent.mkdir(parents=True, exist_ok=True)
                path.write_text("fixture", encoding="utf-8")
            report = MODULE.census(root)
            categories = report["categories"]
            self.assertEqual(categories["scenes"]["count"], 1)
            self.assertEqual(categories["prefabs"]["count"], 1)
            self.assertEqual(categories["model_sources"]["count"], 1)
            self.assertEqual(categories["materials"]["count"], 1)
            self.assertEqual(categories["textures"]["count"], 1)
            self.assertEqual(categories["scripts"]["count"], 1)
            self.assertEqual(categories["shaders"]["count"], 1)
            self.assertEqual(report["total_files"], 7)

    def test_empty_or_missing_assets_tree_is_reported_without_fabrication(self):
        with tempfile.TemporaryDirectory() as temp:
            missing = Path(temp) / "MissingAssets"
            report = MODULE.census(missing)
            self.assertFalse(report["assets_root_exists"])
            self.assertEqual(report["total_files"], 0)
            self.assertEqual(report["categories"]["scenes"]["files"], [])

    def test_report_never_grants_production_approval(self):
        with tempfile.TemporaryDirectory() as temp:
            report = MODULE.census(Path(temp))
            self.assertEqual(report["production_approval"], "NOT_GRANTED")
            self.assertTrue(report["limitations"])


if __name__ == "__main__":
    unittest.main()

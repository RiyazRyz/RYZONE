"""Static safety contract for the authored forest scene builder."""
from pathlib import Path
import unittest

SOURCE = Path(__file__).resolve().parents[2] / "Assets" / "Editor" / "MysteryWorldsForestSceneAuthoringTool.cs"


class ForestSceneAuthoringContractTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = SOURCE.read_text(encoding="utf-8")

    def test_requires_authored_terrain_and_prefab_assets(self):
        for token in (
            "TerrainData is not assigned.",
            "PrefabUtility.IsPartOfPrefabAsset",
            "has no Renderer and will not be visible.",
            "Create Forest Scene",
            "ValidateAssets(true)",
        ):
            with self.subTest(token=token):
                self.assertIn(token, self.source)

    def test_does_not_create_primitive_placeholder_geometry(self):
        self.assertNotIn("PrimitiveType.", self.source)
        self.assertNotIn("GameObject.CreatePrimitive", self.source)
        self.assertIn("does not create placeholder meshes", self.source)

    def test_existing_scene_replacement_requires_confirmation(self):
        self.assertIn('EditorUtility.DisplayDialog("Replace scene?"', self.source)
        self.assertIn('"Replace", "Cancel"', self.source)

    def test_placement_is_seeded_and_reports_skipped_instances(self):
        self.assertIn("new System.Random(randomSeed)", self.source)
        self.assertIn("placements skipped", self.source)
        self.assertIn("Review all placements manually.", self.source)

    def test_scene_path_rejects_traversal_and_requires_unity_extension(self):
        self.assertIn("IsSafeSceneAssetPath(scenePath)", self.source)
        self.assertIn('segment == ".."', self.source)
        self.assertIn('segment == "."', self.source)
        self.assertIn('EndsWith(".unity"', self.source)
        self.assertIn('StartsWith("Assets/"', self.source)

    def test_scene_path_is_canonicalized_inside_project_assets(self):
        self.assertIn("System.IO.Path.GetFullPath", self.source)
        self.assertIn("Application.dataPath", self.source)
        self.assertIn("fullPath.StartsWith(prefix", self.source)

    def test_scene_path_is_rechecked_before_scene_creation(self):
        self.assertIn("if (!ValidateAssets(true) || !IsSafeSceneAssetPath(scenePath)) return;", self.source)


if __name__ == "__main__":
    unittest.main()

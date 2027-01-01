"""Contract tests: production gate must generate staging GLBs before inventory."""
from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[4]
WORKFLOW = ROOT / ".github" / "workflows" / "mystery-worlds-level1-production-gate.yml"
BLENDER_DIR = Path(__file__).resolve().parent


class StagingInventoryWorkflowContractTests(unittest.TestCase):
    def test_production_gate_generates_and_validates_blockouts_before_inventory(self):
        workflow = WORKFLOW.read_text(encoding="utf-8")
        exporter = "Level1_Blockout_Batch_Exporter.py"
        validator = "validate_level1_glb_batch.py"
        inventory = "Level1_Production_Asset_Inventory.py"
        self.assertIn("Install Blender for deterministic staging blockout export", workflow)
        self.assertIn("Generate all 15 staging blockout GLBs in this gate workspace", workflow)
        self.assertIn("Validate generated staging blockout GLBs", workflow)
        self.assertIn("Generate repository production asset inventory", workflow)
        self.assertLess(workflow.index(exporter), workflow.index(validator))
        self.assertLess(workflow.index(validator), workflow.index(inventory))
        self.assertIn("continue-on-error: true", workflow)
        self.assertIn("mystery-worlds-level1-production-asset-inventory", workflow)
        self.assertIn("Art/BlockoutImports/*.glb", workflow)
        self.assertIn("if: always()", workflow)

    def test_exporter_and_inventory_use_the_same_staging_directory(self):
        exporter = (BLENDER_DIR / "Level1_Blockout_Batch_Exporter.py").read_text(encoding="utf-8")
        inventory = (BLENDER_DIR / "Level1_Production_Asset_Inventory.py").read_text(encoding="utf-8")
        expected = ' / "Assets" / "MysteryWorlds" / "Art" / "BlockoutImports"'
        self.assertIn(expected, exporter)
        self.assertIn('ART_ROOT = UNITY_ROOT / "Assets" / "MysteryWorlds" / "Art"', inventory)
        self.assertIn('STAGING_ROOT = ART_ROOT / "BlockoutImports"', inventory)
        self.assertIn('"_Blockout.glb"', inventory)

    def test_staging_blockout_does_not_satisfy_production_model_gate(self):
        inventory = (BLENDER_DIR / "Level1_Production_Asset_Inventory.py").read_text(encoding="utf-8")
        self.assertIn('"model_source": {".fbx", ".obj", ".dae", ".glb", ".gltf"}', inventory)
        self.assertIn("stage_file = STAGING_ROOT / (folder_name + \"_Blockout.glb\")", inventory)
        self.assertIn('"A staging GLB is a blockout candidate, not a production model or playable prefab."', inventory)


if __name__ == "__main__":
    unittest.main(verbosity=2)

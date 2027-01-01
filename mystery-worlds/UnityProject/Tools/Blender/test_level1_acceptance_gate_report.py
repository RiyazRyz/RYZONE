"""Synthetic tests for the Level 1 acceptance gate report."""
import importlib.util
from pathlib import Path
import tempfile
import unittest

SCRIPT = Path(__file__).with_name("Level1_Acceptance_Gate_Report.py")
SPEC = importlib.util.spec_from_file_location("level1_acceptance_gate_report", SCRIPT)
REPORT = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(REPORT)


class AcceptanceGateReportTests(unittest.TestCase):
    def test_file_presence_and_manual_reviews_are_separate(self):
        rows = [{
            "step": 1,
            "asset": "Thornmaw Boar",
            "asset_id": "thornmaw-boar",
            "production_categories": {
                "model_source": {"count": 1, "files": ["Boar.fbx"]},
                "prefab": {"count": 0, "files": []},
                "material": {"count": 1, "files": ["Boar.mat"]},
                "texture": {"count": 1, "files": ["Boar.png"]},
                "animation_clip": {"count": 0, "files": []},
                "animator_controller": {"count": 0, "files": []},
            },
        }]
        result = REPORT.build_gate_rows(rows)[0]
        self.assertEqual(result["gates"]["model_source"]["status"], "FILE_PRESENT_REVIEW_REQUIRED")
        self.assertEqual(result["gates"]["rig_review"]["status"], "PENDING_MANUAL_REVIEW")
        self.assertEqual(result["gates"]["prefab"]["status"], "BLOCKED_MISSING_FILE")
        self.assertEqual(result["production_approval"], "NOT_GRANTED")

    def test_golden_egg_exact_prefab_gates(self):
        rows = [{
            "step": 15,
            "asset": "Golden Egg",
            "asset_id": "golden-egg",
            "exact_reward_prefab_present": True,
            "exact_reveal_vfx_prefab_present": False,
            "production_categories": {
                "model_source": {"count": 1, "files": ["Egg.glb"]},
                "prefab": {"count": 1, "files": ["PF_GoldenEgg.prefab"]},
                "material": {"count": 1, "files": ["Gold.mat"]},
                "texture": {"count": 1, "files": ["Gold.png"]},
                "animation_clip": {"count": 1, "files": ["GE_Reveal.anim"]},
                "animator_controller": {"count": 1, "files": ["AC_GoldenEgg.controller"]},
            },
        }]
        result = REPORT.build_gate_rows(rows)[0]
        self.assertEqual(result["gates"]["exact_reward_prefab"]["status"], "FILE_PRESENT_REVIEW_REQUIRED")
        self.assertEqual(result["gates"]["exact_reveal_vfx_prefab"]["status"], "BLOCKED_MISSING_FILE")
        self.assertEqual(result["gates"]["unity_validation"]["status"], "PENDING_MANUAL_REVIEW")

    def test_writes_report_without_approval_claim(self):
        with tempfile.TemporaryDirectory() as folder:
            path = Path(folder) / "gate.json"
            REPORT.write_report([], path)
            payload = path.read_text(encoding="utf-8")
            self.assertIn("not production approval", payload)
            self.assertIn("Rig, skinning, Unity validation", payload)


if __name__ == "__main__":
    unittest.main(verbosity=2)

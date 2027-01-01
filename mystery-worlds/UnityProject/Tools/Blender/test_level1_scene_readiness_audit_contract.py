"""Static contract tests for the read-only Unity Level 1 scene readiness audit."""
from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[2]
AUDIT = ROOT / "Assets/Editor/MysteryWorldsLevel1SceneReadinessAudit.cs"


class SceneReadinessAuditContractTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = AUDIT.read_text(encoding="utf-8")

    def test_audit_is_editor_only_and_read_only(self):
        self.assertTrue(self.source.startswith("#if UNITY_EDITOR"))
        self.assertIn("Read-only preflight", self.source)
        self.assertIn("does not create, move,", self.source)
        self.assertIn("Run Read-only Scene Audit", self.source)

    def test_scene_presence_checks_are_declared(self):
        for token in (
            "GetActiveScene()", "GetRootGameObjects()",
            "GetComponentsInChildren<Terrain>", "GetComponentsInChildren<Camera>",
            "GetComponentsInChildren<Light>", "GetComponentsInChildren<Animator>",
            "MysteryWorldsThirdPersonController",
            "MysteryWorldsMobileTouchControls",
            "GetComponentsInChildren<CharacterController>",
            "GraphicsSettings.currentRenderPipeline",
        ):
            with self.subTest(token=token):
                self.assertIn(token, self.source)

    def test_report_does_not_grant_production_approval(self):
        self.assertIn('productionApproval = "NOT_GRANTED"', self.source)
        self.assertIn('report.findings.Add("Production approval: NOT_GRANTED.")', self.source)
        self.assertIn('report.status = report.blockers.Count == 0 ? "SCENE_PREFLIGHT_REVIEW_REQUIRED" : "BLOCKED"', self.source)

    def test_json_output_is_explicitly_user_triggered(self):
        self.assertIn('Save JSON Report', self.source)
        self.assertIn('Level1_Scene_Readiness_Audit.json', self.source)


if __name__ == "__main__":
    unittest.main(verbosity=2)

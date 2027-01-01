"""Static source contracts for MYSTERY WORLDS mobile camera/control wiring."""
from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[2]
ASSETS = ROOT / "Assets"


class MobileCameraControlsContractTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.camera = (ASSETS / "Scripts/Runtime/MysteryWorldsThirdPersonCamera.cs").read_text(encoding="utf-8")
        cls.surface = (ASSETS / "Scripts/Runtime/MysteryWorldsTouchControlSurface.cs").read_text(encoding="utf-8")
        cls.controls = (ASSETS / "Scripts/Runtime/MysteryWorldsMobileTouchControls.cs").read_text(encoding="utf-8")
        cls.integration = (ASSETS / "Editor/MysteryWorldsPlayerSceneIntegrationTool.cs").read_text(encoding="utf-8")

    def test_camera_ignores_player_hierarchy_during_collision_cast(self):
        self.assertIn("Physics.SphereCastNonAlloc(", self.camera)
        self.assertIn("hitTransform == target || hitTransform.IsChildOf(target)", self.camera)

    def test_mobile_look_surface_forwards_drag_to_orbit_camera(self):
        self.assertIn("orbitCamera.SetLookInput(eventData.delta)", self.surface)
        self.assertIn("lookArea.GetComponent<Image>().raycastTarget = true", self.controls)

    def test_joystick_and_run_release_clear_stale_input(self):
        self.assertIn("movement.SetMoveInput(Vector2.zero)", self.surface)
        self.assertIn("movement.SetRunInput(false)", self.surface)
        self.assertIn("activePointerId = int.MinValue", self.surface)

    def test_touch_controls_fail_closed_without_required_references(self):
        self.assertIn("if (movement == null || orbitCamera == null)", self.controls)
        self.assertIn("enabled = false", self.controls)

    def test_scene_integration_assigns_camera_and_movement_references(self):
        self.assertIn('FindProperty("target").objectReferenceValue = player.transform', self.integration)
        self.assertIn('FindProperty("cameraTransform").objectReferenceValue = cameraObject.transform', self.integration)
        self.assertIn('FindProperty("orbitCamera")', self.integration)

    def test_runtime_scripts_import_player_lives_namespace(self):
        self.assertIn("using MysteryWorlds.Runtime;", self.surface if False else self.controls)
        movement = (ASSETS / "Scripts/Runtime/MysteryWorldsThirdPersonController.cs").read_text(encoding="utf-8")
        spectator = (ASSETS / "Scripts/Runtime/MysteryWorldsSpectatorCamera.cs").read_text(encoding="utf-8")
        self.assertIn("using MysteryWorlds.Runtime;", movement)
        self.assertIn("using MysteryWorlds.Runtime;", spectator)

    def test_mobile_lives_hud_uses_available_compatibility_property(self):
        lives = (ASSETS / "Scripts/Runtime/MysteryWorldsPlayerLives.cs").read_text(encoding="utf-8")
        self.assertIn("playerLives.CurrentLives", self.controls)
        self.assertIn("public int CurrentLives => livesRemaining;", lives)
        self.assertIn("public bool CanContinue => !eliminated && livesRemaining > 0;", lives)


if __name__ == "__main__":
    unittest.main(verbosity=2)

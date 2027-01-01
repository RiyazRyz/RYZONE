"""Static source-contract tests for third-person camera input safety."""
from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[2]
SOURCE = ROOT / "Assets/Scripts/Runtime/MysteryWorldsThirdPersonCamera.cs"


class ThirdPersonCameraInputContractTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = SOURCE.read_text(encoding="utf-8")

    def test_camera_tuning_values_are_clamped(self):
        for token in (
            "distance = Mathf.Max(0.5f, distance)",
            "maxPitch = Mathf.Clamp(maxPitch, minPitch + 1f, 89f)",
            "pitch = Mathf.Clamp(pitch, minPitch, maxPitch)",
            "followSmoothTime = Mathf.Max(0.01f, followSmoothTime)",
            "collisionRadius = Mathf.Max(0.05f, collisionRadius)",
        ):
            with self.subTest(token=token):
                self.assertIn(token, self.source)

    def test_non_finite_touch_deltas_are_ignored(self):
        self.assertIn("float.IsNaN(dragDelta.x)", self.source)
        self.assertIn("float.IsInfinity(dragDelta.x)", self.source)
        self.assertIn("float.IsNaN(dragDelta.y)", self.source)
        self.assertIn("float.IsInfinity(dragDelta.y)", self.source)

    def test_single_frame_touch_spikes_are_bounded(self):
        self.assertIn("Mathf.Clamp(dragDelta.x, -200f, 200f)", self.source)
        self.assertIn("Mathf.Clamp(dragDelta.y, -200f, 200f)", self.source)


if __name__ == "__main__":
    unittest.main(verbosity=2)

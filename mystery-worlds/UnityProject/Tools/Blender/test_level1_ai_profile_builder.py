"""Static contract tests for the 14-creature Unity AI profile authoring source."""
from pathlib import Path
import math
import re
import unittest

ROOT = Path(__file__).resolve().parents[2]
BUILDER = ROOT / "Assets/Editor/MysteryWorldsLevel1CreatureAiProfileBuilder.cs"
PROFILE = ROOT / "Assets/Scripts/Combat/MysteryWorldsCreatureAiProfile.cs"
CONTROLLER = ROOT / "Assets/Scripts/Combat/MysteryWorldsCreatureAiController.cs"
EXPECTED_IDS = {
    "thornmaw-boar", "mirefang-crocodile", "canopy-prowler", "venomcrest-serpent",
    "stonehide-bear", "webveil-spider", "emberclaw-scorpion", "mistfang-wolf",
    "cliffstorm-eagle", "rootbreaker-ram", "deepwater-guardian", "nightglass-panther",
    "ironback-monitor", "rock-titan",
}
SPEC = re.compile(r'new Spec\("([a-z0-9-]+)"\s*,\s*((?:[0-9.]+f\s*,\s*){8}[0-9.]+f)\)')

class CreatureAiProfileBuilderTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.builder = BUILDER.read_text(encoding="utf-8")
        cls.profile = PROFILE.read_text(encoding="utf-8")
        cls.controller = CONTROLLER.read_text(encoding="utf-8")

    def test_exact_fourteen_unique_profile_specs(self):
        rows = SPEC.findall(self.builder)
        ids = [row[0] for row in rows]
        self.assertEqual(len(rows), 14)
        self.assertEqual(len(set(ids)), 14)
        self.assertEqual(set(ids), EXPECTED_IDS)

    def test_all_tuning_values_are_finite_and_valid(self):
        for creature_id, raw_values in SPEC.findall(self.builder):
            values = [float(value.strip().rstrip("f")) for value in raw_values.split(",")]
            self.assertEqual(len(values), 9, creature_id)
            self.assertTrue(all(math.isfinite(value) for value in values), creature_id)
            speed, acceleration, turn, stop, detect, attack, window, cooldown, return_distance = values
            self.assertGreaterEqual(speed, 0.1, creature_id)
            self.assertGreaterEqual(acceleration, 0.1, creature_id)
            self.assertGreaterEqual(turn, 1.0, creature_id)
            self.assertGreaterEqual(stop, 0.0, creature_id)
            self.assertGreaterEqual(detect, 0.5, creature_id)
            self.assertGreaterEqual(attack, 0.5, creature_id)
            self.assertLessEqual(attack, detect, creature_id)
            self.assertGreaterEqual(window, 0.1, creature_id)
            self.assertGreaterEqual(cooldown, 0.1, creature_id)
            self.assertGreaterEqual(return_distance, 0.1, creature_id)

    def test_builder_preserves_existing_assets_and_has_audit(self):
        self.assertIn("if (profile != null) { existing++; continue; }", self.builder)
        self.assertIn("AssetDatabase.CreateAsset(profile, assetPath);", self.builder)
        self.assertIn('MenuItem("MYSTERY WORLDS/Level 1/Audit 14 Creature AI Profiles")', self.builder)
        self.assertIn("profile.IsValidFor(id)", self.builder)

    def test_runtime_controller_validates_and_applies_all_profile_fields(self):
        self.assertIn("public bool IsValidFor(string expectedCreatureId)", self.profile)
        self.assertIn("attackRange <= detectionRange", self.profile)
        self.assertIn("ApplyAssignedProfile();", self.controller)
        self.assertIn("profile.IsValidFor(creatureId)", self.controller)
        for field in ("moveSpeed", "acceleration", "angularSpeed", "stoppingDistance",
                      "detectionRange", "attackRange", "attackWindowSeconds",
                      "attackCooldownSeconds", "returnDistance"):
            self.assertIn("profile." + field, self.controller)

if __name__ == "__main__":
    unittest.main(verbosity=2)

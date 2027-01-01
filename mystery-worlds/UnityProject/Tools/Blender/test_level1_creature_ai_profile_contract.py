"""Static source-contract checks for the 14 Level 1 creature AI profiles."""
from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[2]
PROFILE = ROOT / "Assets/Scripts/Combat/MysteryWorldsCreatureAiProfile.cs"
CONTROLLER = ROOT / "Assets/Scripts/Combat/MysteryWorldsCreatureAiController.cs"
BUILDER = ROOT / "Assets/Editor/MysteryWorldsLevel1CreatureAiProfileBuilder.cs"

CREATURE_IDS = (
    "thornmaw-boar", "mirefang-crocodile", "canopy-prowler", "venomcrest-serpent",
    "stonehide-bear", "webveil-spider", "emberclaw-scorpion", "mistfang-wolf",
    "cliffstorm-eagle", "rootbreaker-ram", "deepwater-guardian", "nightglass-panther",
    "ironback-monitor", "rock-titan",
)


class CreatureAiProfileContractTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.profile = PROFILE.read_text(encoding="utf-8")
        cls.controller = CONTROLLER.read_text(encoding="utf-8")
        cls.builder = BUILDER.read_text(encoding="utf-8")

    def test_builder_declares_all_14_unique_stable_ids(self):
        ids = [line.split('"')[1] for line in self.builder.splitlines()
               if 'new Spec("' in line]
        self.assertEqual(tuple(ids), CREATURE_IDS)
        self.assertEqual(len(set(ids)), 14)

    def test_builder_preserves_existing_profile_assets(self):
        self.assertIn("AssetDatabase.LoadAssetAtPath<MysteryWorldsCreatureAiProfile>", self.builder)
        self.assertIn("if (profile != null) { existing++; continue; }", self.builder)
        self.assertIn("AssetDatabase.CreateAsset(profile, assetPath)", self.builder)

    def test_profile_rejects_wrong_identity_and_non_finite_tuning(self):
        for token in (
            "string.Equals(creatureId, expectedCreatureId, System.StringComparison.Ordinal)",
            "IsFinite(moveSpeed)", "IsFinite(acceleration)", "IsFinite(angularSpeed)",
            "IsFinite(detectionRange)", "IsFinite(attackRange)",
            "attackRange <= detectionRange", "IsFinite(attackWindowSeconds)",
            "IsFinite(attackCooldownSeconds)", "IsFinite(returnDistance)",
            "float.IsNaN(value)", "float.IsInfinity(value)",
        ):
            with self.subTest(token=token):
                self.assertIn(token, self.profile)

    def test_controller_applies_only_matching_valid_profile(self):
        self.assertIn("!profile.IsValidFor(creatureId)", self.controller)
        self.assertIn("agent.speed = Mathf.Max(0.1f, profile.moveSpeed)", self.controller)
        self.assertIn("agent.acceleration = Mathf.Max(0.1f, profile.acceleration)", self.controller)
        self.assertIn("agent.angularSpeed = Mathf.Max(1f, profile.angularSpeed)", self.controller)
        self.assertIn("agent.stoppingDistance = Mathf.Max(0f, profile.stoppingDistance)", self.controller)

    def test_builder_audit_checks_missing_duplicate_and_invalid_profiles(self):
        for token in (
            "Missing asset:", "ID mismatch:", "Duplicate ID:",
            "Invalid tuning values:", "profile.IsValidFor(id)",
            "Audit 14 Creature AI Profiles",
        ):
            with self.subTest(token=token):
                self.assertIn(token, self.builder)

    def test_profile_asset_creation_is_not_claimed_as_runtime_validation(self):
        self.assertIn("Build 14 Creature AI Profiles", self.builder)
        self.assertIn("Run the audit menu next.", self.builder)
        self.assertIn("ApplyAssignedProfile();", self.controller)


if __name__ == "__main__":
    unittest.main()

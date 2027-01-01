"""Static contract tests for the Unity player prefab integration preflight."""
from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[2]
SOURCE = ROOT / "Assets/Editor/MysteryWorldsPlayerSceneIntegrationTool.cs"


class PlayerPrefabPreflightContractTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = SOURCE.read_text(encoding="utf-8")

    def test_animator_parameter_names_and_types_are_checked(self):
        expected = (
            'ValidateAnimatorParameter(animator, "Speed",',
            'AnimatorControllerParameterType.Float',
            'ValidateAnimatorParameter(animator, "IsGrounded",',
            'AnimatorControllerParameterType.Bool',
            'ValidateAnimatorParameter(animator, "Jump",',
            'AnimatorControllerParameterType.Trigger',
            'parameter.type != expectedType',
        )
        for token in expected:
            with self.subTest(token=token):
                self.assertIn(token, self.source)

    def test_capsule_dimensions_are_bounded(self):
        self.assertIn("capsuleRadius * 2f <= capsuleHeight", self.source)
        self.assertIn("capsuleStepOffset <= capsuleHeight", self.source)
        self.assertIn("capsuleSkinWidth <= capsuleRadius", self.source)

    def test_no_placeholder_character_is_created(self):
        self.assertIn("It never creates a dummy player or placeholder mesh.", self.source)
        self.assertIn("ValidatePlayerPrefab(playerPrefab, true)", self.source)

    def test_camera_integration_does_not_add_a_duplicate_audio_listener(self):
        self.assertIn("Object.FindObjectsByType<AudioListener>", self.source)
        self.assertIn("FindObjectsInactive.Exclude", self.source)
        self.assertIn("if (!hasActiveListener)", self.source)
        self.assertIn("Undo.AddComponent<AudioListener>(cameraObject)", self.source)
        self.assertIn("without a second listener", self.source)

    def test_terrain_and_spawn_bounds_are_checked_before_player_creation(self):
        self.assertIn("ValidateSpawnTerrain(terrain, spawnPosition)", self.source)
        self.assertIn("terrain.terrainData == null", self.source)
        self.assertIn("terrainCollider == null || !terrainCollider.enabled", self.source)
        self.assertIn("terrainCollider.terrainData != terrain.terrainData", self.source)
        self.assertIn("terrain.transform.InverseTransformPoint(worldSpawnPosition)", self.source)
        self.assertIn("outside the Terrain or too close to its edge", self.source)

    def test_player_lives_namespace_is_imported(self):
        self.assertIn("using MysteryWorlds.Runtime;", self.source)

    def test_respawn_uses_a_fixed_checkpoint_not_the_moving_player(self):
        self.assertIn('new GameObject("MYSTERY WORLDS Player Respawn Point")', self.source)
        self.assertIn("playerLives.SetRespawnPoint(checkpointObject.transform)", self.source)
        self.assertNotIn("MysteryWorldsDirectHitRespawnController", self.source)

    def test_player_prefab_requires_combatant_for_life_system(self):
        self.assertIn("prefab.GetComponent<MysteryWorldsCombatant>() == null", self.source)
        self.assertIn("MysteryWorldsCombatant for the three-life respawn system", self.source)


if __name__ == "__main__":
    unittest.main(verbosity=2)

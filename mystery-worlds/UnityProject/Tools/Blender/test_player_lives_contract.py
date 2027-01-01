"""Static source-contract tests for the MYSTERY WORLDS three-life player system."""
from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[2]
SOURCE = ROOT / "Assets/Scripts/Runtime/MysteryWorldsPlayerLives.cs"


class PlayerLivesContractTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = SOURCE.read_text(encoding="utf-8")

    def test_starting_lives_are_capped_at_three(self):
        self.assertIn("public const int StartingLives = 3;", self.source)
        self.assertIn("Mathf.Clamp(startingLives, 1, StartingLives)", self.source)

    def test_defeat_is_processed_once_and_consumes_one_life(self):
        self.assertIn("if (eliminated || handlingDefeat || combatant.IsAlive)", self.source)
        self.assertIn("handlingDefeat = true;", self.source)
        self.assertIn("livesRemaining = Mathf.Max(0, livesRemaining - 1);", self.source)

    def test_respawn_waits_then_uses_checkpoint_and_restores_health(self):
        self.assertIn("StartCoroutine(RespawnAfterDelay())", self.source)
        self.assertIn("yield return new WaitForSeconds(respawnDelaySeconds);", self.source)
        self.assertIn("transform.SetPositionAndRotation(respawnPoint.position, respawnPoint.rotation);", self.source)
        self.assertIn("combatant.ResetForRespawn();", self.source)
        self.assertIn("onPlayerRespawned?.Invoke();", self.source)

    def test_zero_lives_eliminates_and_locks_player_control(self):
        self.assertIn("if (livesRemaining == 0)", self.source)
        self.assertIn("eliminated = true;", self.source)
        self.assertIn("SetPlayerControlEnabled(false);", self.source)
        self.assertIn("onPlayerEliminated?.Invoke();", self.source)

    def test_save_restore_rejects_out_of_range_life_values(self):
        self.assertIn("return savedLives >= 0 && savedLives <= Mathf.Clamp(startingLives, 1, StartingLives);", self.source)
        self.assertIn("StopAllCoroutines();", self.source)
        self.assertIn("eliminated = savedLives == 0;", self.source)

    def test_respawn_delay_rejects_non_finite_and_negative_values(self):
        self.assertIn("float.IsNaN(respawnDelaySeconds) || float.IsInfinity(respawnDelaySeconds)", self.source)
        self.assertIn("Mathf.Max(0f, respawnDelaySeconds)", self.source)

    def test_checkpoint_assignment_ignores_null(self):
        self.assertIn("public void SetRespawnPoint(Transform point)", self.source)
        self.assertIn("if (point != null)", self.source)
        self.assertIn("respawnPoint = point;", self.source)

    def test_compatibility_properties_match_existing_runtime_consumers(self):
        self.assertIn("public int CurrentLives => livesRemaining;", self.source)
        self.assertIn("public bool CanContinue => !eliminated && !handlingDefeat && livesRemaining > 0;", self.source)

    def test_level_save_system_imports_player_lives_runtime_namespace(self):
        save_system = (SOURCE.parent / "MysteryWorldsLevel1SaveSystem.cs").read_text(encoding="utf-8")
        self.assertIn("using MysteryWorlds.Runtime;", save_system)
        self.assertIn("playerLives.RestoreLives(data.livesRemaining)", save_system)

    def test_save_system_preflights_lives_before_mutating_progress(self):
        save_system = (SOURCE.parent / "MysteryWorldsLevel1SaveSystem.cs").read_text(encoding="utf-8")
        self.assertIn("!playerLives.CanRestoreLives(data.livesRemaining)", save_system)
        self.assertLess(
            save_system.index("!playerLives.CanRestoreLives(data.livesRemaining)"),
            save_system.index("levelDirector.RestoreProgress(data.completedCreatureIds, data.goldenEggCollected)")
        )
        self.assertIn("public bool CanRestoreLives(int savedLives)", self.source)


if __name__ == "__main__":
    unittest.main(verbosity=2)

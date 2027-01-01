"""Static source-contract tests for Level 1 local save/restore integration."""
from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[2]
SAVE = ROOT / "Assets/Scripts/Runtime/MysteryWorldsLevel1SaveSystem.cs"
DIRECTOR = ROOT / "Assets/Scripts/Runtime/MysteryWorldsLevel1Director.cs"
LIVES = ROOT / "Assets/Scripts/Runtime/MysteryWorldsPlayerLives.cs"


class Level1SaveSystemContractTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.save = SAVE.read_text(encoding="utf-8")
        cls.director = DIRECTOR.read_text(encoding="utf-8")
        cls.lives = LIVES.read_text(encoding="utf-8")

    def test_save_system_uses_runtime_lives_namespace_and_references(self):
        self.assertIn("using MysteryWorlds.Runtime;", self.save)
        self.assertIn("MysteryWorldsLevel1Director levelDirector", self.save)
        self.assertIn("MysteryWorldsPlayerLives playerLives", self.save)

    def test_load_waits_for_components_and_fails_closed_when_missing(self):
        self.assertIn("yield return null;", self.save)
        self.assertIn("if (levelDirector == null || playerLives == null)", self.save)
        self.assertIn("yield break;", self.save)

    def test_save_data_is_versioned_and_contains_all_progress_fields(self):
        for token in ("private const int SaveVersion = 1;", "completedCreatureIds", "goldenEggCollected", "livesRemaining"):
            self.assertIn(token, self.save)
        self.assertIn("data.version != SaveVersion", self.save)

    def test_corrupt_or_blank_json_is_not_applied(self):
        self.assertIn("string.IsNullOrWhiteSpace(json)", self.save)
        self.assertIn("JsonUtility.FromJson<SaveData>(json)", self.save)
        self.assertIn("catch (Exception exception)", self.save)
        self.assertIn("data == null", self.save)

    def test_lives_are_prevalidated_before_progression_mutation(self):
        lives_check = self.save.index("!playerLives.CanRestoreLives(data.livesRemaining)")
        progress_restore = self.save.index("levelDirector.RestoreProgress(data.completedCreatureIds, data.goldenEggCollected)")
        self.assertLess(lives_check, progress_restore)
        self.assertIn("return savedLives >= 0 && savedLives <= Mathf.Clamp(startingLives, 1, StartingLives);", self.lives)

    def test_director_rejects_non_contiguous_or_early_egg_saves(self):
        self.assertIn("completedIds.Length > CreatureStepCount", self.director)
        self.assertIn("completedIds[i], creatureSteps[i].id", self.director)
        self.assertIn("eggWasCollected && completedIds.Length != CreatureStepCount", self.director)

    def test_pause_and_quit_force_persistence(self):
        self.assertIn("private void OnApplicationPause(bool paused)", self.save)
        self.assertIn("if (paused && ready)", self.save)
        self.assertIn("private void OnApplicationQuit()", self.save)
        self.assertIn("if (ready)\n            SaveNow();", self.save)

    def test_changed_state_cache_tracks_progress_lives_and_egg(self):
        for token in ("levelDirector.CompletedCreatureSteps != lastSavedStep",
                      "playerLives.LivesRemaining != lastSavedLives",
                      "levelDirector.IsLevelCompleted != lastSavedEgg",
                      "CacheCurrentState();"):
            self.assertIn(token, self.save)

    def test_delete_save_clears_key_and_resets_change_cache(self):
        self.assertIn("PlayerPrefs.DeleteKey(SaveKey);", self.save)
        self.assertIn("lastSavedStep = -1;", self.save)
        self.assertIn("lastSavedLives = -1;", self.save)
        self.assertIn("lastSavedEgg = false;", self.save)


if __name__ == "__main__":
    unittest.main(verbosity=2)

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


    def test_creature_victory_accepts_only_the_next_ordered_step(self):
        method = self.director.split("public bool CompleteCreatureStep", 1)[1].split(
            "public bool TryCollectGoldenEgg", 1
        )[0]
        self.assertIn("CreatureStepDefinition current = creatureSteps[completedCreatureSteps];", method)
        self.assertIn('StringComparison.OrdinalIgnoreCase', method)
        self.assertIn("if (!completedCreatureIds.Add(current.id))", method)
        self.assertIn("completedCreatureSteps++;", method)

    def test_golden_egg_unlock_event_occurs_only_after_all_14_victories(self):
        method = self.director.split("public bool CompleteCreatureStep", 1)[1].split(
            "public bool TryCollectGoldenEgg", 1
        )[0]
        self.assertIn("if (completedCreatureSteps == CreatureStepCount)", method)
        self.assertIn("onGoldenEggUnlocked?.Invoke();", method)
        self.assertIn("public bool IsGoldenEggUnlocked => completedCreatureSteps == CreatureStepCount && HasValidCreatureConfiguration();", self.director)

    def test_golden_egg_collection_is_one_time_and_completes_level(self):
        method = self.director.split("public bool TryCollectGoldenEgg", 1)[1].split(
            "public void RespawnAtCheckpoint", 1
        )[0]
        self.assertIn("if (levelCompleted || goldenEggCollected || !IsGoldenEggUnlocked)", method)
        self.assertIn("goldenEggCollected = true;", method)
        self.assertIn("levelCompleted = true;", method)
        self.assertIn("onLevelCompleted?.Invoke();", method)

    def test_restore_rejects_egg_without_all_14_ordered_creatures(self):
        method = self.director.split("public bool RestoreProgress", 1)[1].split(
            "private void PublishCurrentStep", 1
        )[0]
        self.assertIn("completedIds.Length > CreatureStepCount", method)
        self.assertIn("completedIds[i], creatureSteps[i].id", method)
        self.assertIn("eggWasCollected && completedIds.Length != CreatureStepCount", method)
        self.assertIn("goldenEggCollected = eggWasCollected;", method)
        self.assertIn("levelCompleted = eggWasCollected;", method)

    def test_local_save_persists_collected_egg_from_level_completion_state(self):
        self.assertIn("goldenEggCollected = levelDirector.IsLevelCompleted", self.save)
        self.assertIn("levelDirector.RestoreProgress(data.completedCreatureIds, data.goldenEggCollected)", self.save)
        self.assertIn("levelDirector.IsLevelCompleted != lastSavedEgg", self.save)


if __name__ == "__main__":
    unittest.main(verbosity=2)

using System;
using System.Collections;
using UnityEngine;
using MysteryWorlds.Runtime;

/// <summary>
/// Local-device checkpoint persistence for Level 1. This is not cloud sync,
/// account security, or authoritative multiplayer storage.
/// </summary>
[DisallowMultipleComponent]
public sealed class MysteryWorldsLevel1SaveSystem : MonoBehaviour
{
    private const string SaveKey = "mystery_worlds.level1.save.v1";
    private const int SaveVersion = 1;

    [Serializable]
    private sealed class SaveData
    {
        public int version = SaveVersion;
        public string[] completedCreatureIds = Array.Empty<string>();
        public bool goldenEggCollected;
        public int livesRemaining = MysteryWorldsPlayerLives.StartingLives;
    }

    [Header("Scene references")]
    [SerializeField] private MysteryWorldsLevel1Director levelDirector;
    [SerializeField] private MysteryWorldsPlayerLives playerLives;

    private int lastSavedStep = -1;
    private int lastSavedLives = -1;
    private bool lastSavedEgg;
    private bool ready;

    private IEnumerator Start()
    {
        // Let the director and player-life components initialize first.
        yield return null;

        if (levelDirector == null)
            levelDirector = FindFirstObjectByType<MysteryWorldsLevel1Director>();
        if (playerLives == null)
            playerLives = FindFirstObjectByType<MysteryWorldsPlayerLives>();

        if (levelDirector == null || playerLives == null)
        {
            Debug.LogWarning("Level 1 Save System needs a Level1Director and PlayerLives reference.", this);
            yield break;
        }

        LoadLocalSave();
        ready = true;
        SaveIfChanged();
    }

    private void Update()
    {
        if (ready)
            SaveIfChanged();
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused && ready)
            SaveNow();
    }

    private void OnApplicationQuit()
    {
        if (ready)
            SaveNow();
    }

    public void SaveNow()
    {
        if (levelDirector == null || playerLives == null)
            return;

        SaveData data = new SaveData
        {
            version = SaveVersion,
            completedCreatureIds = levelDirector.GetCompletedCreatureIds(),
            goldenEggCollected = levelDirector.IsLevelCompleted,
            livesRemaining = playerLives.LivesRemaining
        };

        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
        PlayerPrefs.Save();
        CacheCurrentState();
    }

    public void DeleteLocalSave()
    {
        PlayerPrefs.DeleteKey(SaveKey);
        PlayerPrefs.Save();
        lastSavedStep = -1;
        lastSavedLives = -1;
        lastSavedEgg = false;
    }

    private void LoadLocalSave()
    {
        if (!PlayerPrefs.HasKey(SaveKey))
            return;

        string json = PlayerPrefs.GetString(SaveKey, string.Empty);
        if (string.IsNullOrWhiteSpace(json))
            return;

        SaveData data;
        try
        {
            data = JsonUtility.FromJson<SaveData>(json);
        }
        catch (Exception exception)
        {
            Debug.LogWarning("Level 1 save could not be parsed; starting with current scene defaults. " + exception.Message, this);
            return;
        }

        if (data == null || data.version != SaveVersion ||
            data.completedCreatureIds == null ||
            !playerLives.CanRestoreLives(data.livesRemaining))
        {
            Debug.LogWarning("Level 1 save has an unsupported or invalid format; it was not applied.", this);
            return;
        }

        // Validate both halves before mutating either component. This prevents
        // progression from loading when the saved life count is invalid for
        // this player's configured starting-life limit.
        if (!levelDirector.RestoreProgress(data.completedCreatureIds, data.goldenEggCollected))
        {
            Debug.LogWarning("Level 1 save progression failed validation and was not applied.", this);
            return;
        }

        if (!playerLives.RestoreLives(data.livesRemaining))
            Debug.LogWarning("Saved lives value failed validation.", this);
    }

    private void SaveIfChanged()
    {
        if (levelDirector.CompletedCreatureSteps != lastSavedStep ||
            playerLives.LivesRemaining != lastSavedLives ||
            levelDirector.IsLevelCompleted != lastSavedEgg)
            SaveNow();
    }

    private void CacheCurrentState()
    {
        lastSavedStep = levelDirector.CompletedCreatureSteps;
        lastSavedLives = playerLives.LivesRemaining;
        lastSavedEgg = levelDirector.IsLevelCompleted;
    }
}

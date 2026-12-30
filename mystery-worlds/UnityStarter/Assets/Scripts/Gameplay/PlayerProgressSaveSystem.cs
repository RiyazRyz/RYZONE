using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// Local, versioned progress save for MYSTERY WORLDS.
/// Keeps completed levels, mission history, collectibles and achievements
/// across app updates. Attach to a persistent bootstrap object.
/// </summary>
[DisallowMultipleComponent]
public sealed class PlayerProgressSaveSystem : MonoBehaviour
{
    private const int CurrentSchemaVersion = 1;
    private const string SaveFileName = "mystery_worlds_progress.json";
    private const string BackupFileName = "mystery_worlds_progress.backup.json";

    [Serializable]
    public sealed class ProgressData
    {
        public int schemaVersion = CurrentSchemaVersion;
        public int highestUnlockedLevel = 1;
        public int currentLevel = 1;
        public string currentMissionId = "L01_FIRST_SURVEY";
        public List<int> completedLevels = new List<int>();
        public List<string> completedMissionIds = new List<string>();
        public List<string> collectedItemIds = new List<string>();
        public List<string> achievementIds = new List<string>();
        public long lastSavedUtcTicks;
    }

    public ProgressData Data { get; private set; } = new ProgressData();
    public event Action<ProgressData> ProgressLoaded;
    public event Action<ProgressData> ProgressSaved;

    private string SavePath => Path.Combine(Application.persistentDataPath, SaveFileName);
    private string BackupPath => Path.Combine(Application.persistentDataPath, BackupFileName);
    private string TempPath => SavePath + ".tmp";

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        Load();
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused) Save();
    }

    private void OnApplicationQuit()
    {
        Save();
    }

    public bool Load()
    {
        ProgressData loaded = TryRead(SavePath);
        if (loaded == null) loaded = TryRead(BackupPath);

        if (loaded == null)
        {
            Data = new ProgressData();
            ProgressLoaded?.Invoke(Data);
            return false;
        }

        if (loaded.schemaVersion > CurrentSchemaVersion)
        {
            Debug.LogError("MYSTERY WORLDS save was created by a newer game version. It was not overwritten.");
            return false;
        }

        // Add future schema migrations here; never discard fields from an older save.
        loaded.schemaVersion = CurrentSchemaVersion;
        Normalize(loaded);
        Data = loaded;
        ProgressLoaded?.Invoke(Data);
        return true;
    }

    public bool Save()
    {
        try
        {
            Normalize(Data);
            Data.schemaVersion = CurrentSchemaVersion;
            Data.lastSavedUtcTicks = DateTime.UtcNow.Ticks;

            string json = JsonUtility.ToJson(Data, true);
            Directory.CreateDirectory(Application.persistentDataPath);
            File.WriteAllText(TempPath, json);

            // Keep the previous known-good save before replacing the primary file.
            if (File.Exists(SavePath))
            {
                if (File.Exists(BackupPath)) File.Delete(BackupPath);
                File.Copy(SavePath, BackupPath, true);
            }

            if (File.Exists(SavePath)) File.Delete(SavePath);
            File.Move(TempPath, SavePath);

            ProgressSaved?.Invoke(Data);
            return true;
        }
        catch (Exception ex)
        {
            Debug.LogError("MYSTERY WORLDS progress save failed: " + ex.Message);
            try { if (File.Exists(TempPath)) File.Delete(TempPath); } catch { }
            return false;
        }
    }

    public void SetCurrentMission(int levelNumber, string missionId)
    {
        if (levelNumber < 1 || string.IsNullOrWhiteSpace(missionId)) return;
        Data.currentLevel = levelNumber;
        Data.currentMissionId = missionId;
        Data.highestUnlockedLevel = Math.Max(Data.highestUnlockedLevel, levelNumber);
        Save();
    }

    public void CompleteMission(string missionId)
    {
        if (string.IsNullOrWhiteSpace(missionId)) return;
        AddUnique(Data.completedMissionIds, missionId);
        Save();
    }

    public void CompleteLevel(int levelNumber)
    {
        if (levelNumber < 1) return;
        AddUnique(Data.completedLevels, levelNumber);
        Data.highestUnlockedLevel = Math.Max(Data.highestUnlockedLevel, levelNumber + 1);
        Data.currentLevel = Math.Max(Data.currentLevel, levelNumber + 1);
        Save();
    }

    public void AddCollectedItem(string itemId)
    {
        if (string.IsNullOrWhiteSpace(itemId)) return;
        AddUnique(Data.collectedItemIds, itemId);
        Save();
    }

    public void AddAchievement(string achievementId)
    {
        if (string.IsNullOrWhiteSpace(achievementId)) return;
        AddUnique(Data.achievementIds, achievementId);
        Save();
    }

    public bool IsLevelCompleted(int levelNumber) =>
        Data.completedLevels != null && Data.completedLevels.Contains(levelNumber);

    public bool IsMissionCompleted(string missionId) =>
        Data.completedMissionIds != null && Data.completedMissionIds.Contains(missionId);

    private static ProgressData TryRead(string path)
    {
        try
        {
            if (!File.Exists(path)) return null;
            ProgressData value = JsonUtility.FromJson<ProgressData>(File.ReadAllText(path));
            return value != null ? value : null;
        }
        catch (Exception ex)
        {
            Debug.LogWarning("Could not read progress save " + path + ": " + ex.Message);
            return null;
        }
    }

    private static void Normalize(ProgressData data)
    {
        if (data.completedLevels == null) data.completedLevels = new List<int>();
        if (data.completedMissionIds == null) data.completedMissionIds = new List<string>();
        if (data.collectedItemIds == null) data.collectedItemIds = new List<string>();
        if (data.achievementIds == null) data.achievementIds = new List<string>();
        if (data.highestUnlockedLevel < 1) data.highestUnlockedLevel = 1;
        if (data.currentLevel < 1) data.currentLevel = 1;
        if (string.IsNullOrWhiteSpace(data.currentMissionId)) data.currentMissionId = "L01_FIRST_SURVEY";
    }

    private static void AddUnique<T>(List<T> list, T value)
    {
        if (list == null) return;
        if (!list.Contains(value)) list.Add(value);
    }
}

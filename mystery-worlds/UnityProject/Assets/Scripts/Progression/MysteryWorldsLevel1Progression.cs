using System;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Ordered Level 1 progression: 14 distinct creature victories, then the ordinary Golden Egg.
/// This component tracks progression only; combat, lives, rewards, networking and UI remain separate.
/// Local PlayerPrefs storage is a development/offline save, not an authoritative multiplayer save.
/// </summary>
[DisallowMultipleComponent]
public sealed class MysteryWorldsLevel1Progression : MonoBehaviour
{
    [Serializable] private sealed class SaveData
    {
        public int schemaVersion = 1;
        public int completedCreatureCount;
        public bool goldenEggRewardClaimed;
    }

    [Serializable] public sealed class CreatureStepEvent : UnityEvent<int, string> { }

    private const int SchemaVersion = 1;
    private const int CreatureStepCount = 14;
    private static readonly string[] CreatureIds =
    {
        "thornmaw-boar",
        "mirefang-crocodile",
        "canopy-prowler",
        "venomcrest-serpent",
        "stonehide-bear",
        "webveil-spider",
        "emberclaw-scorpion",
        "mistfang-wolf",
        "cliffstorm-eagle",
        "rootbreaker-ram",
        "deepwater-guardian",
        "nightglass-panther",
        "ironback-monitor",
        "rock-titan"
    };

    [Header("Save Slot")]
    [SerializeField, Tooltip("Use a stable, non-empty slot ID. Different profiles should use different IDs.")]
    private string saveSlotId = "default";

    [Header("Progression Events")]
    [SerializeField] private CreatureStepEvent onCreatureEncounterStarted = new CreatureStepEvent();
    [SerializeField] private CreatureStepEvent onCreatureVictoryConfirmed = new CreatureStepEvent();
    [SerializeField] private UnityEvent onGoldenEggUnlocked = new UnityEvent();
    [SerializeField] private UnityEvent onGoldenEggRewardClaimed = new UnityEvent();

    private SaveData save;
    private bool encounterInProgress;
    private string activeCreatureId;

    public int CompletedCreatureCount => save != null ? save.completedCreatureCount : 0;
    public int CurrentStepNumber => CompletedCreatureCount < CreatureStepCount ? CompletedCreatureCount + 1 : 15;
    public bool IsGoldenEggUnlocked => CompletedCreatureCount == CreatureStepCount;
    public bool IsGoldenEggRewardClaimed => save != null && save.goldenEggRewardClaimed;
    public bool IsLevel1Complete => IsGoldenEggUnlocked && IsGoldenEggRewardClaimed;
    public bool IsEncounterInProgress => encounterInProgress;
    public CreatureStepEvent OnCreatureVictoryConfirmed => onCreatureVictoryConfirmed;
    public UnityEvent OnGoldenEggUnlocked => onGoldenEggUnlocked;
    public UnityEvent OnGoldenEggRewardClaimed => onGoldenEggRewardClaimed;

    private string SaveKey => "MW_LEVEL1_PROGRESS_V1_" + SafeSlot(saveSlotId);

    private void Awake()
    {
        LoadProgress();
    }

    public string GetCurrentCreatureId()
    {
        if (CompletedCreatureCount >= CreatureStepCount) return string.Empty;
        return CreatureIds[CompletedCreatureCount];
    }

    /// <summary>Starts only the next creature in the fixed order. Repeated starts are rejected.</summary>
    public bool TryBeginCurrentEncounter()
    {
        string expectedId = GetCurrentCreatureId();
        if (string.IsNullOrEmpty(expectedId) || encounterInProgress) return false;

        encounterInProgress = true;
        activeCreatureId = expectedId;
        onCreatureEncounterStarted.Invoke(CurrentStepNumber, expectedId);
        return true;
    }

    /// <summary>
    /// Cancels a started encounter when its creature could not be spawned. Only the matching
    /// active creature can release the encounter lock; completed progress is never changed.
    /// </summary>
    public bool CancelCurrentEncounter(string creatureId)
    {
        if (!encounterInProgress || string.IsNullOrEmpty(activeCreatureId) ||
            !string.Equals(activeCreatureId, creatureId, StringComparison.Ordinal))
            return false;

        encounterInProgress = false;
        activeCreatureId = string.Empty;
        return true;
    }

    /// <summary>
    /// Call only after the combat system has authoritatively confirmed the current creature's victory.
    /// A wrong creature ID, out-of-order victory, or duplicate callback is rejected.
    /// </summary>
    public bool ConfirmCurrentCreatureVictory(string creatureId)
    {
        string expectedId = GetCurrentCreatureId();
        if (!encounterInProgress || string.IsNullOrEmpty(expectedId) ||
            !string.Equals(activeCreatureId, expectedId, StringComparison.Ordinal) ||
            !string.Equals(creatureId, expectedId, StringComparison.Ordinal))
            return false;

        int completedStep = CurrentStepNumber;
        encounterInProgress = false;
        activeCreatureId = string.Empty;
        save.completedCreatureCount = Mathf.Clamp(save.completedCreatureCount + 1, 0, CreatureStepCount);
        SaveProgress();

        onCreatureVictoryConfirmed.Invoke(completedStep, expectedId);
        if (save.completedCreatureCount == CreatureStepCount)
            onGoldenEggUnlocked.Invoke();

        return true;
    }

    /// <summary>
    /// Call only after the game's ordinary Level 1 reward system has successfully granted the egg reward.
    /// This method records the one-time claim; it does not create currency or a cash prize.
    /// </summary>
    public bool ConfirmGoldenEggRewardGranted()
    {
        if (!IsGoldenEggUnlocked || save.goldenEggRewardClaimed) return false;

        save.goldenEggRewardClaimed = true;
        SaveProgress();
        onGoldenEggRewardClaimed.Invoke();
        return true;
    }

    private void LoadProgress()
    {
        encounterInProgress = false;
        activeCreatureId = string.Empty;
        save = new SaveData();
        string json = PlayerPrefs.GetString(SaveKey, string.Empty);
        if (string.IsNullOrEmpty(json)) return;

        try
        {
            SaveData loaded = JsonUtility.FromJson<SaveData>(json);
            if (loaded == null || loaded.schemaVersion != SchemaVersion) return;

            loaded.completedCreatureCount = Mathf.Clamp(loaded.completedCreatureCount, 0, CreatureStepCount);
            if (loaded.completedCreatureCount < CreatureStepCount)
                loaded.goldenEggRewardClaimed = false;
            save = loaded;
        }
        catch (Exception exception)
        {
            Debug.LogWarning("MYSTERY WORLDS: Level 1 save could not be read; starting a fresh local progression. " + exception.Message, this);
            save = new SaveData();
        }
    }

    private void SaveProgress()
    {
        save.schemaVersion = SchemaVersion;
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(save));
        PlayerPrefs.Save();
    }

    private static string SafeSlot(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return "default";
        return value.Trim().Replace(" ", "_");
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (string.IsNullOrWhiteSpace(saveSlotId)) saveSlotId = "default";
        saveSlotId = saveSlotId.Trim();
    }
#endif
}

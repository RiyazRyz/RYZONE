using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Local progression/profile scaffold for a fictional AI game companion.
/// It does not create consciousness, real feelings, or a live AI service.
/// Persistent save, AI inference, and avatar animation require separate systems.
/// </summary>
[DisallowMultipleComponent]
public sealed class AICloneLifeProfile : MonoBehaviour
{
    [Serializable]
    public sealed class ClonePower
    {
        public string id;
        public string displayName;
        [Min(1)] public int unlockLevel = 1;
        [TextArea] public string description;
    }

    [Header("Clone identity")]
    [SerializeField] private string cloneDisplayName = "My Clone";
    [SerializeField] private string personalityPreset = "Curious";
    [SerializeField, Min(1)] private int level = 1;
    [SerializeField, Min(0)] private int experience;

    [Header("Player-controlled permissions")]
    [SerializeField] private bool memoryFeatureEnabled;
    [SerializeField] private bool cloneCallEnabled = true;

    [Header("Unlockable game powers")]
    [SerializeField] private List<ClonePower> powers = new List<ClonePower>();

    public string CloneDisplayName => cloneDisplayName;
    public string PersonalityPreset => personalityPreset;
    public int Level => level;
    public int Experience => experience;
    public bool MemoryFeatureEnabled => memoryFeatureEnabled;
    public bool CloneCallEnabled => cloneCallEnabled;
    public event Action ProfileChanged;
    public event Action<string> PowerUnlocked;

    public void ConfigureIdentity(string displayName, string preset)
    {
        if (!string.IsNullOrWhiteSpace(displayName))
            cloneDisplayName = displayName.Trim();

        if (!string.IsNullOrWhiteSpace(preset))
            personalityPreset = preset.Trim();

        ProfileChanged?.Invoke();
    }

    public void SetMemoryFeatureEnabled(bool enabled)
    {
        memoryFeatureEnabled = enabled;
        ProfileChanged?.Invoke();
    }

    public void SetCloneCallEnabled(bool enabled)
    {
        cloneCallEnabled = enabled;
        ProfileChanged?.Invoke();
    }

    public bool TryAddExperience(int amount)
    {
        if (amount <= 0)
            return false;

        int oldLevel = level;
        experience = Mathf.Max(0, experience + amount);

        // Simple prototype progression curve. A server-authoritative game
        // must validate XP and unlocks before granting them in multiplayer.
        while (experience >= ExperienceRequiredForNextLevel(level))
            level++;

        if (level != oldLevel)
            CheckPowerUnlocks();

        ProfileChanged?.Invoke();
        return true;
    }

    public bool IsPowerUnlocked(string powerId)
    {
        if (string.IsNullOrWhiteSpace(powerId))
            return false;

        ClonePower power = powers.Find(p => p != null && p.id == powerId);
        return power != null && level >= Mathf.Max(1, power.unlockLevel);
    }

    public int ExperienceRequiredForNextLevel(int currentLevel)
    {
        return Mathf.Max(100, currentLevel * 100);
    }

    private void CheckPowerUnlocks()
    {
        foreach (ClonePower power in powers)
        {
            if (power != null && level == Mathf.Max(1, power.unlockLevel))
                PowerUnlocked?.Invoke(power.id);
        }
    }
}

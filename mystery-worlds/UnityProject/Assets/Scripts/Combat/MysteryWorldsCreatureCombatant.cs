using System;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Non-graphic creature encounter health state. Only a validated Avatar power
/// controller should call ApplyPowerHit. Victory is raised once at zero health.
/// This component does not implement animation, AI, networking, or VFX.
/// </summary>
[DisallowMultipleComponent]
public sealed class MysteryWorldsCreatureCombatant : MonoBehaviour
{
    [Serializable] public sealed class HealthChangedEvent : UnityEvent<float, float> { }
    [Serializable] public sealed class CreatureIdEvent : UnityEvent<string> { }

    [Header("Creature Identity")]
    [SerializeField] private string creatureId;

    [Header("Encounter Health")]
    [SerializeField, Min(1f)] private float maximumHealth = 100f;
    [SerializeField, Min(0f)] private float currentHealth = 100f;

    [Header("Events")]
    [SerializeField] private HealthChangedEvent onHealthChanged = new HealthChangedEvent();
    [SerializeField] private CreatureIdEvent onVictory = new CreatureIdEvent();

    private bool victoryRaised;

    private void Awake()
    {
        maximumHealth = IsFinite(maximumHealth) ? Mathf.Max(1f, maximumHealth) : 100f;
        currentHealth = IsFinite(currentHealth) ? Mathf.Clamp(currentHealth, 0f, maximumHealth) : maximumHealth;
    }

    private static bool IsFinite(float value)
    {
        return !float.IsNaN(value) && !float.IsInfinity(value);
    }

    /// <summary>Raised once after this combatant accepts a genuine zero-health victory.</summary>
    public event Action<string> VictoryAccepted;

    public string CreatureId => creatureId;
    public float CurrentHealth => currentHealth;
    public float MaximumHealth => maximumHealth;
    public bool IsDefeated => victoryRaised;

    /// <summary>Applies a positive, validated fantasy-power hit.</summary>
    public bool ApplyPowerHit(float powerStrength)
    {
        if (victoryRaised || string.IsNullOrWhiteSpace(creatureId) ||
            !IsFinite(powerStrength) || powerStrength <= 0f || !IsFinite(currentHealth) ||
            !IsFinite(maximumHealth) || maximumHealth <= 0f)
            return false;

        currentHealth = Mathf.Max(0f, currentHealth - powerStrength);
        onHealthChanged.Invoke(currentHealth, maximumHealth);

        if (currentHealth <= 0f)
        {
            victoryRaised = true;
            onVictory.Invoke(creatureId);
            VictoryAccepted?.Invoke(creatureId);
        }

        return true;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        maximumHealth = IsFinite(maximumHealth) ? Mathf.Max(1f, maximumHealth) : 100f;
        currentHealth = IsFinite(currentHealth) ? Mathf.Clamp(currentHealth, 0f, maximumHealth) : maximumHealth;
        if (string.IsNullOrWhiteSpace(creatureId))
            Debug.LogWarning("MYSTERY WORLDS: Assign the exact Level 1 creature ID.", this);
    }
#endif
}

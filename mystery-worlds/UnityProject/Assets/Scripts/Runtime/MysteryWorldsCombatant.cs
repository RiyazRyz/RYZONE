using UnityEngine;

public enum MysteryWorldsTeam
{
    Neutral,
    Player,
    Ally,
    Enemy
}

/// <summary>
/// Shared health and temporary shield state for fantasy-power combatants.
/// Assign Player/Ally/Enemy in the Inspector on actual character prefabs.
/// </summary>
[DisallowMultipleComponent]
public sealed class MysteryWorldsCombatant : MonoBehaviour
{
    [SerializeField] private MysteryWorldsTeam team = MysteryWorldsTeam.Neutral;
    [SerializeField, Min(1f)] private float maximumHealth = 100f;
    [SerializeField] private float startingHealth = 100f;

    private float currentHealth;
    private float shieldPoints;

    public MysteryWorldsTeam Team => team;
    public float MaximumHealth => maximumHealth;
    public float CurrentHealth => currentHealth;
    public float ShieldPoints => shieldPoints;
    public bool IsAlive => currentHealth > 0f;

    private static bool IsFinite(float value)
    {
        return !float.IsNaN(value) && !float.IsInfinity(value);
    }

    private void Awake()
    {
        maximumHealth = IsFinite(maximumHealth) ? Mathf.Max(1f, maximumHealth) : 100f;
        currentHealth = IsFinite(startingHealth) ? Mathf.Clamp(startingHealth, 0f, maximumHealth) : maximumHealth;
    }

    public float ApplyDamage(float amount)
    {
        if (!IsAlive || !IsFinite(amount) || amount <= 0f) return 0f;
        float remaining = amount;
        float absorbed = Mathf.Min(shieldPoints, remaining);
        shieldPoints -= absorbed;
        remaining -= absorbed;
        float applied = Mathf.Min(currentHealth, remaining);
        currentHealth -= applied;
        return applied;
    }

    public float RestoreHealth(float amount)
    {
        if (!IsAlive || amount <= 0f) return 0f;
        float restored = Mathf.Min(amount, maximumHealth - currentHealth);
        currentHealth += restored;
        return restored;
    }

    /// <summary>Restores a defeated combatant for a legitimate respawn.</summary>
    public void ResetForRespawn()
    {
        currentHealth = maximumHealth;
        shieldPoints = 0f;
    }

    public void AddShield(float amount)
    {
        if (IsAlive && IsFinite(amount) && amount > 0f) shieldPoints += amount;
    }
}

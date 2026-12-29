using System;
using UnityEngine;

/// <summary>
/// Starter prototype for the MYSTERY WORLDS battle medical system.
/// Attach one instance to each player. Wire inventory counts in the Inspector
/// or from the future authoritative match/inventory service.
/// </summary>
public class BattleMedicalSupportSystem : MonoBehaviour
{
    [Header("Health and lives")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private int startingLives = 3;
    [SerializeField] private float currentHealth = 100f;
    [SerializeField] private int livesRemaining = 3;

    [Header("Medical inventory (set by match inventory)")]
    [SerializeField] private int medicalKits;
    [SerializeField] private int injections;

    [Header("Restore amounts")]
    [SerializeField] private float medicalKitRestore = 40f;
    [SerializeField] private float injectionRestore = 25f;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public int LivesRemaining => livesRemaining;
    public int MedicalKits => medicalKits;
    public int Injections => injections;
    public bool IsSpectator { get; private set; }

    public event Action<float, float> HealthChanged;
    public event Action<int> LivesChanged;
    public event Action BecameSpectator;
    public event Action<string> SupportItemUsed;

    private void Awake()
    {
        maxHealth = Mathf.Max(1f, maxHealth);
        startingLives = Mathf.Max(1, startingLives);
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
        livesRemaining = Mathf.Clamp(livesRemaining, 0, startingLives);
        if (livesRemaining == 0) BecomeSpectator();
    }

    /// <summary>Called by the battle damage system; no graphic effects are included.</summary>
    public void ReceiveDamage(float amount)
    {
        if (IsSpectator || amount <= 0f) return;

        currentHealth = Mathf.Max(0f, currentHealth - amount);
        HealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0f)
        {
            livesRemaining = Mathf.Max(0, livesRemaining - 1);
            LivesChanged?.Invoke(livesRemaining);

            if (livesRemaining == 0)
            {
                BecomeSpectator();
                return;
            }

            // A remaining life starts a fresh health bar. This does not revive
            // a player who has already lost all three lives.
            currentHealth = maxHealth;
            HealthChanged?.Invoke(currentHealth, maxHealth);
        }
    }

    public bool TryUseMedicalKitOn(BattleMedicalSupportSystem teammate)
    {
        if (teammate == null || teammate == this || IsSpectator ||
            medicalKits <= 0 || teammate.IsSpectator)
            return false;

        if (!teammate.TryRestoreHealth(medicalKitRestore)) return false;

        medicalKits--;
        SupportItemUsed?.Invoke("Medical Kit");
        return true;
    }

    public bool TryUseInjectionOnSelf()
    {
        if (IsSpectator || injections <= 0) return false;
        if (!TryRestoreHealth(injectionRestore)) return false;

        injections--;
        SupportItemUsed?.Invoke("Injection");
        return true;
    }

    /// <summary>Used by a future Health Transfer Power after team validation.</summary>
    public bool TryReceiveHealthTransfer(float amount)
    {
        if (IsSpectator) return false;
        return TryRestoreHealth(amount);
    }

    private bool TryRestoreHealth(float amount)
    {
        if (amount <= 0f || IsSpectator || currentHealth >= maxHealth) return false;

        float before = currentHealth;
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        if (currentHealth <= before) return false;

        HealthChanged?.Invoke(currentHealth, maxHealth);
        return true;
    }

    /// <summary>Inventory service may grant items; never set negative counts.</summary>
    public void AddMedicalKits(int amount)
    {
        if (amount > 0 && !IsSpectator) medicalKits += amount;
    }

    public void AddInjections(int amount)
    {
        if (amount > 0 && !IsSpectator) injections += amount;
    }

    private void BecomeSpectator()
    {
        if (IsSpectator) return;
        IsSpectator = true;
        currentHealth = 0f;
        HealthChanged?.Invoke(currentHealth, maxHealth);
        BecameSpectator?.Invoke();
    }
}

using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Local Level 1 fantasy-battle prototype. Attach this component to the player or
/// Thornmaw root, assign the opposing unit and optional team members, then call
/// the public activation methods from UI buttons. This is local gameplay logic;
/// it is not a network-authoritative combat system and has no final VFX/animation.
/// </summary>
[DisallowMultipleComponent]
public sealed class Level1FantasyBattlePowers : MonoBehaviour
{
    public enum PowerUser { PlayerAvatar, Thornmaw }
    public enum PlayerPower { EnergyShield, LightningDash, HealingAura }
    public enum ThornmawPower { ThornShield, EarthRoar, FuryAura }

    [Header("Power owner")]
    [SerializeField] private PowerUser powerUser = PowerUser.PlayerAvatar;

    [Header("Targets")]
    [SerializeField] private FantasyBattleVitals opposingUnit;
    [SerializeField] private FantasyBattleVitals[] nearbyTeammates = Array.Empty<FantasyBattleVitals>();

    [Header("Shared tuning")]
    [SerializeField, Min(0.1f)] private float shieldDuration = 3f;
    [SerializeField, Min(0.1f)] private float powerCooldown = 8f;
    [SerializeField, Min(0.1f)] private float effectRadius = 5f;

    [Header("Player avatar tuning")]
    [SerializeField, Min(0.1f)] private float dashDistance = 4f;
    [SerializeField, Range(0f, 80f)] private float maximumDashSlope = 45f;
    [SerializeField, Min(0f)] private float healingAmount = 25f;

    [Header("Thornmaw tuning")]
    [SerializeField, Min(0f)] private float earthRoarSlow = 0.45f;
    [SerializeField, Min(0.1f)] private float earthRoarDuration = 2f;
    [SerializeField, Min(0.1f)] private float furyDuration = 4f;
    [SerializeField, Min(1f)] private float furySpeedMultiplier = 1.35f;

    private CharacterController characterController;
    private float nextPowerTime;

    public event Action<string> PowerActivated;
    public event Action<string> PowerRejected;

    public float CooldownRemaining => Mathf.Max(0f, nextPowerTime - Time.time);
    // Readiness is governed by the shared cooldown; timed target effects are tracked by FantasyBattleVitals.
    public bool IsReady => CooldownRemaining <= 0f;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        if (characterController == null)
            characterController = GetComponentInChildren<CharacterController>();
    }

    // Parameterless entry points can be connected directly to Unity UI Button OnClick events.
    public void UseEnergyShield() => ActivatePlayerPower(PlayerPower.EnergyShield);
    public void UseLightningDash() => ActivatePlayerPower(PlayerPower.LightningDash);
    public void UseHealingAura() => ActivatePlayerPower(PlayerPower.HealingAura);
    public void UseThornShield() => ActivateThornmawPower(ThornmawPower.ThornShield);
    public void UseEarthRoar() => ActivateThornmawPower(ThornmawPower.EarthRoar);
    public void UseFuryAura() => ActivateThornmawPower(ThornmawPower.FuryAura);

    public bool ActivatePlayerPower(PlayerPower power)
    {
        if (powerUser != PowerUser.PlayerAvatar)
            return Reject("Player powers are not enabled on this unit.");

        if (IsOwnerEliminated())
            return Reject("Eliminated players cannot use powers while spectating.");

        if (!TryBeginPower())
            return false;

        switch (power)
        {
            case PlayerPower.EnergyShield:
                FantasyBattleVitals ownVitals = GetComponent<FantasyBattleVitals>();
                if (ownVitals == null) ownVitals = GetComponentInParent<FantasyBattleVitals>();
                if (ownVitals == null) return RejectAndRefund("Add FantasyBattleVitals to the player first.");
                StartCoroutine(ownVitals.TemporaryShield(shieldDuration));
                Notify("Energy Shield");
                return true;

            case PlayerPower.LightningDash:
                if (characterController == null)
                    return RejectAndRefund("Lightning Dash needs a CharacterController.");

                // This prototype dash is ground-based; never fall back to a tilted forward vector.
                if (!characterController.isGrounded)
                    return RejectAndRefund("Lightning Dash can only start while grounded.");

                Vector3 direction = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
                if (direction.sqrMagnitude < 0.001f)
                    return RejectAndRefund("Lightning Dash needs a valid horizontal facing direction.");

                // Sweep the character capsule before moving so the dash cannot pass through
                // a wall or other solid collider in a single large CharacterController.Move.
                Vector3 capsuleCenter = transform.TransformPoint(characterController.center);
                float capsuleRadius = Mathf.Max(0.05f, characterController.radius - characterController.skinWidth);
                float halfSegment = Mathf.Max(0f, characterController.height * 0.5f - characterController.radius);
                Vector3 capsuleBottom = capsuleCenter - transform.up * halfSegment;
                Vector3 capsuleTop = capsuleCenter + transform.up * halfSegment;

                if (Physics.CapsuleCast(capsuleBottom, capsuleTop, capsuleRadius, direction,
                    out RaycastHit obstacleHit, dashDistance, Physics.DefaultRaycastLayers,
                    QueryTriggerInteraction.Ignore))
                {
                    return RejectAndRefund("Lightning Dash path is blocked.");
                }

                // Check the landing surface and reject excessively steep ground.
                Vector3 destination = transform.position + direction * dashDistance;
                Vector3 probeOrigin = destination + Vector3.up * Mathf.Max(1f, characterController.height * 0.5f);
                float probeDistance = Mathf.Max(2f, characterController.height + 1f);
                if (!Physics.Raycast(probeOrigin, Vector3.down, out RaycastHit groundHit,
                    probeDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                {
                    return RejectAndRefund("Lightning Dash needs a safe ground surface ahead.");
                }

                float groundSlope = Vector3.Angle(groundHit.normal, Vector3.up);
                if (groundSlope > maximumDashSlope)
                    return RejectAndRefund("Lightning Dash landing slope is too steep.");

                characterController.Move(direction * dashDistance);
                Notify("Lightning Dash");
                return true;

            case PlayerPower.HealingAura:
                int healed = 0;
                FantasyBattleVitals ownHealingVitals = GetComponent<FantasyBattleVitals>();
                if (ownHealingVitals == null)
                    ownHealingVitals = GetComponentInParent<FantasyBattleVitals>();

                // Heal the player using their own vitals reference when enabled.
                if (ownHealingVitals != null && healingAmount > 0f)
                {
                    float healthBefore = ownHealingVitals.CurrentHealth;
                    ownHealingVitals.Heal(healingAmount);
                    if (ownHealingVitals.CurrentHealth > healthBefore)
                        healed++;
                }

                // Only explicitly assigned teammates are eligible. Do not discover
                // every nearby vitals component, because that could heal enemies.
                if (nearbyTeammates != null)
                {
                    for (int i = 0; i < nearbyTeammates.Length; i++)
                    {
                        FantasyBattleVitals teammate = nearbyTeammates[i];
                        if (teammate == null || teammate == ownHealingVitals)
                            continue;

                        // Ignore duplicate Inspector references so a unit is healed once.
                        bool alreadyProcessed = false;
                        for (int previous = 0; previous < i; previous++)
                        {
                            if (nearbyTeammates[previous] == teammate)
                            {
                                alreadyProcessed = true;
                                break;
                            }
                        }
                        if (alreadyProcessed)
                            continue;

                        if (Vector3.Distance(transform.position, teammate.transform.position) > effectRadius)
                            continue;

                        float healthBefore = teammate.CurrentHealth;
                        teammate.Heal(healingAmount);
                        if (teammate.CurrentHealth > healthBefore)
                            healed++;
                    }
                }

                Notify("Healing Aura (" + healed + " unit(s) healed)");
                return true;

            default:
                return RejectAndRefund("Unknown player power.");
        }
    }

    public bool ActivateThornmawPower(ThornmawPower power)
    {
        if (powerUser != PowerUser.Thornmaw)
            return Reject("Thornmaw powers are not enabled on this unit.");

        if (IsOwnerEliminated())
            return Reject("Eliminated units cannot use powers.");

        if (!TryBeginPower())
            return false;

        FantasyBattleVitals ownVitals = GetComponent<FantasyBattleVitals>();
        if (ownVitals == null) ownVitals = GetComponentInParent<FantasyBattleVitals>();

        switch (power)
        {
            case ThornmawPower.ThornShield:
                if (ownVitals == null) return RejectAndRefund("Add FantasyBattleVitals to Thornmaw first.");
                StartCoroutine(ownVitals.TemporaryShield(shieldDuration));
                Notify("Thorn Shield");
                return true;

            case ThornmawPower.EarthRoar:
                if (opposingUnit == null)
                    return RejectAndRefund("Assign the player avatar as Thornmaw's opposing unit.");
                if (Vector3.Distance(transform.position, opposingUnit.transform.position) > effectRadius)
                    return RejectAndRefund("The player is outside Earth Roar range.");
                StartCoroutine(opposingUnit.TemporarySlow(earthRoarSlow, earthRoarDuration));
                Notify("Earth Roar");
                return true;

            case ThornmawPower.FuryAura:
                if (ownVitals == null) return RejectAndRefund("Add FantasyBattleVitals to Thornmaw first.");
                StartCoroutine(ownVitals.TemporarySpeedBoost(furySpeedMultiplier, furyDuration));
                Notify("Fury Aura");
                return true;

            default:
                return RejectAndRefund("Unknown Thornmaw power.");
        }
    }

    private bool IsOwnerEliminated()
    {
        FantasyBattleVitals ownerVitals = GetComponent<FantasyBattleVitals>();
        if (ownerVitals == null)
            ownerVitals = GetComponentInParent<FantasyBattleVitals>();

        return ownerVitals != null && ownerVitals.IsEliminated;
    }

    private bool TryBeginPower()
    {
        if (!IsReady)
            return Reject("Power cooling down: " + Mathf.CeilToInt(CooldownRemaining) + "s.");

        nextPowerTime = Time.time + powerCooldown;
        return true;
    }

    private bool Reject(string reason)
    {
        PowerRejected?.Invoke(reason);
        return false;
    }

    private bool RejectAndRefund(string reason)
    {
        nextPowerTime = Time.time;
        return Reject(reason);
    }

    private void Notify(string powerName) => PowerActivated?.Invoke(powerName);
}

/// <summary>
/// Small local prototype vitals/effect receiver. Connect the displayed health and
/// movement/animation systems to these values before integrating a full battle.
/// </summary>
[DisallowMultipleComponent]
public sealed class FantasyBattleVitals : MonoBehaviour
{
    [SerializeField, Min(1f)] private float maximumHealth = 100f;
    [SerializeField, Min(0f)] private float currentHealth = 100f;
    [SerializeField, Min(1)] private int startingLives = 3;

    private int remainingLives;
    private bool eliminated;
    private float speedMultiplier = 1f;
    private bool shieldActive;
    private int shieldEffectVersion;
    private int speedEffectVersion;
    private bool speedEffectActive;
    private float speedEffectBaseMultiplier = 1f;

    public float MaximumHealth => maximumHealth;
    public float CurrentHealth => currentHealth;
    public int RemainingLives => remainingLives;
    public bool IsEliminated => eliminated;
    public float SpeedMultiplier => speedMultiplier;
    public bool ShieldActive => shieldActive;

    public event Action<float, float> HealthChanged;
    public event Action<int, int> LivesChanged;
    public event Action Eliminated;
    public event Action<bool> ShieldChanged;
    public event Action<float> SpeedMultiplierChanged;

    private void Awake()
    {
        maximumHealth = Mathf.Max(1f, maximumHealth);
        currentHealth = Mathf.Clamp(currentHealth, 0f, maximumHealth);
        startingLives = Mathf.Max(1, startingLives);
        remainingLives = startingLives;
    }

    public void Heal(float amount)
    {
        if (amount <= 0f || currentHealth <= 0f || eliminated) return;
        currentHealth = Mathf.Min(maximumHealth, currentHealth + amount);
        HealthChanged?.Invoke(currentHealth, maximumHealth);
    }

    public void ApplyPowerImpact(float amount)
    {
        if (amount <= 0f || currentHealth <= 0f || shieldActive || eliminated) return;

        currentHealth = Mathf.Max(0f, currentHealth - amount);
        if (currentHealth <= 0f)
        {
            remainingLives = Mathf.Max(0, remainingLives - 1);
            LivesChanged?.Invoke(remainingLives, startingLives);

            if (remainingLives > 0)
            {
                // Each lost life starts the next round at full health.
                currentHealth = maximumHealth;
            }
            else
            {
                eliminated = true;
                Eliminated?.Invoke();
            }
        }

        HealthChanged?.Invoke(currentHealth, maximumHealth);
    }

    public IEnumerator TemporaryShield(float duration)
    {
        // A newer shield refresh supersedes the older expiry routine.
        int version = ++shieldEffectVersion;
        shieldActive = true;
        ShieldChanged?.Invoke(true);

        yield return new WaitForSeconds(Mathf.Max(0.1f, duration));

        if (version != shieldEffectVersion)
            yield break;

        shieldActive = false;
        ShieldChanged?.Invoke(false);
    }

    public IEnumerator TemporarySlow(float slowFraction, float duration)
    {
        yield return TemporarySpeedEffect(
            Mathf.Clamp(1f - slowFraction, 0.1f, 1f), duration);
    }

    public IEnumerator TemporarySpeedBoost(float multiplier, float duration)
    {
        yield return TemporarySpeedEffect(Mathf.Max(1f, multiplier), duration);
    }

    private IEnumerator TemporarySpeedEffect(float targetMultiplier, float duration)
    {
        // Keep the pre-effect speed as the restore point while effects overlap.
        if (!speedEffectActive)
            speedEffectBaseMultiplier = speedMultiplier;

        speedEffectActive = true;
        int version = ++speedEffectVersion;
        speedMultiplier = targetMultiplier;
        SpeedMultiplierChanged?.Invoke(speedMultiplier);

        yield return new WaitForSeconds(Mathf.Max(0.1f, duration));

        // Only the newest effect may restore the original movement multiplier.
        if (version != speedEffectVersion)
            yield break;

        speedMultiplier = speedEffectBaseMultiplier;
        speedEffectActive = false;
        SpeedMultiplierChanged?.Invoke(speedMultiplier);
    }
}

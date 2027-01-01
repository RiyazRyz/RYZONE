using System;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Configurable, original fantasy-power input for a single-player encounter.
/// Assign the currently spawned creature combatant before casting. Multiplayer
/// must validate power use, cooldowns, and hit results on a trusted server.
/// </summary>
[DisallowMultipleComponent]
public sealed class MysteryWorldsAvatarPowerController : MonoBehaviour
{
    [Serializable] public sealed class PowerCastEvent : UnityEvent<string> { }

    [Header("Target")]
    [SerializeField] private MysteryWorldsCreatureCombatant currentTarget;

    [Header("Power Tuning")]
    [SerializeField, Min(0.1f)] private float powerStrength = 25f;
    [SerializeField, Min(0f)] private float cooldownSeconds = 1.5f;
    [SerializeField] private string powerId = "avatar-energy-pulse";

    [Header("Events")]
    [SerializeField] private PowerCastEvent onPowerCast = new PowerCastEvent();
    [SerializeField] private UnityEvent onPowerRejected = new UnityEvent();

    private float nextAllowedCastTime;

    public void SetCurrentTarget(MysteryWorldsCreatureCombatant target)
    {
        currentTarget = target;
    }

    /// <summary>Call from the Avatar's UI action button or input action.</summary>
    public bool TryCastPower()
    {
        if (currentTarget == null || currentTarget.IsDefeated ||
            Time.time < nextAllowedCastTime ||
            powerStrength <= 0f || string.IsNullOrWhiteSpace(powerId))
        {
            onPowerRejected.Invoke();
            return false;
        }

        nextAllowedCastTime = Time.time + cooldownSeconds;
        if (!currentTarget.ApplyPowerHit(powerStrength))
        {
            onPowerRejected.Invoke();
            return false;
        }

        onPowerCast.Invoke(powerId);
        return true;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        powerStrength = Mathf.Max(0.1f, powerStrength);
        cooldownSeconds = Mathf.Max(0f, cooldownSeconds);
        if (string.IsNullOrWhiteSpace(powerId))
            powerId = "avatar-energy-pulse";
    }
#endif
}

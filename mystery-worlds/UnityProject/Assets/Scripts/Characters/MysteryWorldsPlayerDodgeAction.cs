using UnityEngine;
using UnityEngine.Events;
using MysteryWorlds.Runtime;

/// <summary>
/// Validated local dodge action for Level 1. Wire TryDodge to the Avatar dodge UI/input
/// and connect onDodgeAccepted to the existing movement/animation presentation.
/// This grants a short invulnerability window; it does not move the Avatar by itself.
/// Multiplayer dodge validation must be authoritative on the server.
/// </summary>
[DisallowMultipleComponent]
public sealed class MysteryWorldsPlayerDodgeAction : MonoBehaviour
{
    [Header("Dodge Configuration")]
    [SerializeField] private MysteryWorlds.Runtime.MysteryWorldsPlayerLives playerLives;
    [SerializeField] private MysteryWorldsThirdPersonController movementController;
    [SerializeField, Min(0.05f)] private float invulnerabilityDuration = 0.35f;
    [SerializeField, Min(0f)] private float cooldownSeconds = 1.2f;

    [Header("Events")]
    [SerializeField] private UnityEvent onDodgeAccepted = new UnityEvent();
    [SerializeField] private UnityEvent onDodgeRejected = new UnityEvent();

    public UnityEvent OnDodgeAccepted => onDodgeAccepted;

    private float nextAllowedDodgeTime;

    private void Awake()
    {
        // Keep this local action bound to the life component on the same Avatar.
        MysteryWorlds.Runtime.MysteryWorldsPlayerLives localLives = GetComponent<MysteryWorlds.Runtime.MysteryWorldsPlayerLives>();
        if (playerLives == null || playerLives != localLives)
            playerLives = localLives;
        MysteryWorldsThirdPersonController localMovement = GetComponent<MysteryWorldsThirdPersonController>();
        if (movementController == null || movementController != localMovement)
            movementController = localMovement;
    }

    /// <summary>Call from the Avatar's dodge button or input action.</summary>
    public bool TryDodge()
    {
        if (playerLives == null || movementController == null || !playerLives.CanContinue ||
            Time.time < nextAllowedDodgeTime ||
            !IsFinite(invulnerabilityDuration) || invulnerabilityDuration <= 0f ||
            !IsFinite(cooldownSeconds) || cooldownSeconds < 0f)
        {
            onDodgeRejected.Invoke();
            return false;
        }

        playerLives.GrantInvulnerability(invulnerabilityDuration);
        if (!playerLives.IsInvulnerable)
        {
            onDodgeRejected.Invoke();
            return false;
        }
        movementController.RequestDodge();
        // Bound cooldown to a practical maximum and avoid overflow in the absolute deadline.
        nextAllowedDodgeTime = Time.time + Mathf.Min(cooldownSeconds, 60f);
        onDodgeAccepted.Invoke();
        return true;
    }

    private static bool IsFinite(float value)
    {
        return !float.IsNaN(value) && !float.IsInfinity(value);
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        invulnerabilityDuration = IsFinite(invulnerabilityDuration)
            ? Mathf.Clamp(invulnerabilityDuration, 0.05f, 5f) : 0.35f;
        cooldownSeconds = IsFinite(cooldownSeconds)
            ? Mathf.Clamp(cooldownSeconds, 0f, 60f) : 1.2f;

        MysteryWorldsPlayerLives localLives = GetComponent<MysteryWorldsPlayerLives>();
        if (localLives != null)
            playerLives = localLives;
        MysteryWorldsThirdPersonController localMovement = GetComponent<MysteryWorldsThirdPersonController>();
        if (localMovement != null)
            movementController = localMovement;
    }
#endif
}

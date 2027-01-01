using System.Collections;
using UnityEngine;

/// <summary>
/// Optional checkpoint/respawn companion for the direct accepted-hit life model.
/// Wire MysteryWorldsPlayerLives.onPlayerNeedsRecovery to HandleRecoveryRequested
/// and onPlayerAllLivesUsed to HandleAllLivesUsed in the Avatar prefab Inspector.
/// Do NOT attach MysteryWorlds.Runtime.MysteryWorldsPlayerLives to the same Avatar.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(MysteryWorldsPlayerLives))]
public sealed class MysteryWorldsDirectHitRespawnController : MonoBehaviour
{
    [Header("Optional References")]
    [SerializeField] private Transform respawnPoint;
    [SerializeField] private MysteryWorldsCombatant combatant;
    [SerializeField] private MysteryWorldsThirdPersonController movementController;

    [Header("Recovery")]
    [SerializeField, Min(0f)] private float recoveryDelaySeconds = 2f;

    private CharacterController characterController;
    private Coroutine recoveryRoutine;
    private bool permanentlyDisabled;
    private bool originalMovementEnabled;
    private bool originalCharacterControllerEnabled;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        if (combatant == null) combatant = GetComponent<MysteryWorldsCombatant>();
        if (movementController == null) movementController = GetComponent<MysteryWorldsThirdPersonController>();

        originalMovementEnabled = movementController != null && movementController.enabled;
        originalCharacterControllerEnabled = characterController != null && characterController.enabled;
    }

    /// <summary>Connect to direct-hit PlayerLives.onPlayerNeedsRecovery in the Inspector.</summary>
    public void HandleRecoveryRequested()
    {
        if (permanentlyDisabled || recoveryRoutine != null) return;
        recoveryRoutine = StartCoroutine(RecoverAtCheckpoint());
    }

    /// <summary>Connect to direct-hit PlayerLives.onPlayerAllLivesUsed in the Inspector.</summary>
    public void HandleAllLivesUsed()
    {
        permanentlyDisabled = true;
        if (recoveryRoutine != null)
        {
            StopCoroutine(recoveryRoutine);
            recoveryRoutine = null;
        }
        SetControlEnabled(false);
    }

    private IEnumerator RecoverAtCheckpoint()
    {
        SetControlEnabled(false);

        // Yield at least once so StartCoroutine's returned handle is assigned
        // before this routine can clear it when the configured delay is zero.
        if (recoveryDelaySeconds > 0f)
            yield return new WaitForSeconds(recoveryDelaySeconds);
        else
            yield return null;

        if (permanentlyDisabled)
        {
            recoveryRoutine = null;
            yield break;
        }

        if (respawnPoint != null)
        {
            if (characterController != null) characterController.enabled = false;
            transform.SetPositionAndRotation(respawnPoint.position, respawnPoint.rotation);
            if (characterController != null)
                characterController.enabled = originalCharacterControllerEnabled;
        }

        if (combatant != null)
            combatant.ResetForRespawn();

        RestoreOriginalControlState();
        recoveryRoutine = null;
    }

    private void SetControlEnabled(bool enabledState)
    {
        if (movementController != null)
            movementController.enabled = enabledState;
        else if (characterController != null)
            characterController.enabled = enabledState;
    }

    private void RestoreOriginalControlState()
    {
        if (movementController != null)
            movementController.enabled = originalMovementEnabled;
        else if (characterController != null)
            characterController.enabled = originalCharacterControllerEnabled;
    }

    private void OnDisable()
    {
        if (recoveryRoutine == null) return;

        StopCoroutine(recoveryRoutine);
        recoveryRoutine = null;

        // If recovery was interrupted (for example, this bridge was disabled),
        // do not leave the Avatar permanently frozen. Exhausted lives remain locked.
        if (!permanentlyDisabled)
            RestoreOriginalControlState();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        recoveryDelaySeconds = float.IsNaN(recoveryDelaySeconds) || float.IsInfinity(recoveryDelaySeconds)
            ? 2f
            : Mathf.Max(0f, recoveryDelaySeconds);
    }
#endif
}

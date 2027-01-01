using System;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Thin adapter between a Level 1 encounter spawner/combat controller and progression.
/// The combat system must call NotifyCombatVictory only after it has validated a real win.
/// This adapter does not calculate damage, enemy health, lives, or rewards.
/// </summary>
[DisallowMultipleComponent]
public sealed class MysteryWorldsLevel1EncounterBridge : MonoBehaviour
{
    [Serializable] public sealed class CreatureIdEvent : UnityEvent<string> { }
    [Serializable] public sealed class StepEvent : UnityEvent<int, string> { }

    [Header("References")]
    [SerializeField] private MysteryWorldsLevel1Progression progression;

    [Header("Scene Integration Events")]
    [SerializeField] private CreatureIdEvent onSpawnRequested = new CreatureIdEvent();
    [SerializeField] private StepEvent onStepVictoryAccepted = new StepEvent();
    [SerializeField] private UnityEvent onProgressionRejected = new UnityEvent();

    public bool TryStartNextEncounter()
    {
        if (progression == null)
        {
            Debug.LogError("MYSTERY WORLDS: Level 1 progression reference is missing.", this);
            return false;
        }

        // Validate the next creature before locking progression into an active encounter.
        string creatureId = progression.GetCurrentCreatureId();
        if (string.IsNullOrEmpty(creatureId))
        {
            onProgressionRejected.Invoke();
            return false;
        }

        if (!progression.TryBeginCurrentEncounter()) return false;

        onSpawnRequested.Invoke(creatureId);
        return true;
    }

    /// <summary>Wire the spawner's spawn-failed event here to safely release a failed encounter.</summary>
    public void NotifySpawnFailed(string creatureId)
    {
        if (progression != null && progression.CancelCurrentEncounter(creatureId))
        {
            onProgressionRejected.Invoke();
            Debug.LogWarning("MYSTERY WORLDS: Creature spawn failed; encounter lock released for retry.", this);
        }
    }

    /// <summary>
    /// Wire this to a trusted combat-controller victory event, not to an animation/VFX event.
    /// </summary>
    public bool NotifyCombatVictory(string defeatedCreatureId)
    {
        if (progression == null)
        {
            onProgressionRejected.Invoke();
            return false;
        }

        int stepNumber = progression.CurrentStepNumber;
        bool accepted = progression.ConfirmCurrentCreatureVictory(defeatedCreatureId);
        if (accepted)
        {
            onStepVictoryAccepted.Invoke(stepNumber, defeatedCreatureId);
            return true;
        }

        onProgressionRejected.Invoke();
        return false;
    }

    private void Reset()
    {
        if (progression == null)
            progression = GetComponent<MysteryWorldsLevel1Progression>();
    }

    private void OnValidate()
    {
        if (progression == null)
            progression = GetComponent<MysteryWorldsLevel1Progression>();
    }
}

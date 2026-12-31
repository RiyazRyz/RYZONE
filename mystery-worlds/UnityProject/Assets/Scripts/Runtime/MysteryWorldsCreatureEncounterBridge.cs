using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Connects one creature's genuine encounter-win event to the sequential Level 1 director.
/// Attach one bridge to each creature encounter root and assign its unique step ID.
/// The creature AI/combat system must invoke NotifyEncounterWon only after its win condition.
/// </summary>
[DisallowMultipleComponent]
public sealed class MysteryWorldsCreatureEncounterBridge : MonoBehaviour
{
    [SerializeField] private MysteryWorldsLevel1Director levelDirector;
    [SerializeField] private string creatureStepId;
    [SerializeField] private UnityEvent onAcceptedAsCurrentStep;
    [SerializeField] private UnityEvent onRejectedAsOutOfOrder;

    private bool reported;

    /// <summary>
    /// Wire this method to the encounter controller's confirmed victory event.
    /// Returns without advancing if this is not the currently active step.
    /// </summary>
    public void NotifyEncounterWon()
    {
        if (reported || levelDirector == null || string.IsNullOrWhiteSpace(creatureStepId))
            return;

        if (levelDirector.CompleteCreatureStep(creatureStepId))
        {
            reported = true;
            onAcceptedAsCurrentStep?.Invoke();
        }
        else
        {
            onRejectedAsOutOfOrder?.Invoke();
        }
    }

    /// <summary>
    /// Optional reset for a scene-authored encounter that is intentionally re-armed
    /// before the level director records its completion. Do not call after accepted completion.
    /// </summary>
    public void ResetUnacceptedSignal()
    {
        if (levelDirector == null || !levelDirector.IsLevelCompleted)
            reported = false;
    }

    private void OnValidate()
    {
        if (levelDirector == null)
            Debug.LogWarning("Assign the Level 1 director to this creature encounter bridge.", this);
        if (string.IsNullOrWhiteSpace(creatureStepId))
            Debug.LogWarning("Assign the unique creature step ID used in the Level 1 director.", this);
    }
}

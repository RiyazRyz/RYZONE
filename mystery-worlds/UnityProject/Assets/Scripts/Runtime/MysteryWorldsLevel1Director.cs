using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Sequential progression for MYSTERY WORLDS Level 1: Golden Egg.
/// Steps 1-14 are separate creature encounters. Step 15 is Golden Egg discovery.
/// Creature AI/combat calls CompleteCreatureStep only after its encounter is won.
/// </summary>
[DisallowMultipleComponent]
public sealed class MysteryWorldsLevel1Director : MonoBehaviour
{
    public const int CreatureStepCount = 14;
    public const int TotalStepCount = 15;

    [Serializable]
    public sealed class CreatureStepDefinition
    {
        [Tooltip("Stable unique ID used by the encounter that completes this step.")]
        public string id;
        [Tooltip("Original creature name shown in the objective/HUD.")]
        public string creatureName;
        [TextArea] public string objective;
    }

    [Header("Level 1 — exactly 14 creature encounters, then Step 15 Golden Egg")]
    [SerializeField] private CreatureStepDefinition[] creatureSteps = new CreatureStepDefinition[CreatureStepCount];
    [SerializeField] private Transform startCheckpoint;
    [SerializeField] private Transform goldenEggSpawn;

    [Header("Events for HUD, creature encounters, audio and scene objects")]
    public UnityEvent<string> onObjectiveChanged;
    public UnityEvent<string> onCreatureStepStarted;
    public UnityEvent<string> onCreatureStepCompleted;
    public UnityEvent onGoldenEggUnlocked;
    public UnityEvent onLevelCompleted;
    public UnityEvent onCheckpointRespawn;

    private readonly HashSet<string> completedCreatureIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    private int completedCreatureSteps;
    private bool goldenEggCollected;
    private bool levelCompleted;

    public int CompletedCreatureSteps => completedCreatureSteps;
    public int CurrentStepNumber => levelCompleted ? TotalStepCount : Mathf.Min(completedCreatureSteps + 1, TotalStepCount);
    public int TotalSteps => TotalStepCount;
    public bool IsGoldenEggUnlocked => completedCreatureSteps == CreatureStepCount && HasValidCreatureConfiguration();
    public bool IsLevelCompleted => levelCompleted;
    public Transform GoldenEggSpawn => goldenEggSpawn;

    private void Start()
    {
        if (!HasValidCreatureConfiguration())
        {
            onObjectiveChanged?.Invoke("Level 1 setup incomplete: configure 14 unique creature encounters.");
            return;
        }

        PublishCurrentStep();
    }

    /// <summary>
    /// Called by the active creature encounter after the player has genuinely
    /// completed its challenge. Only the currently active creature can advance.
    /// </summary>
    public bool CompleteCreatureStep(string creatureStepId)
    {
        if (levelCompleted || !HasValidCreatureConfiguration() ||
            completedCreatureSteps >= CreatureStepCount ||
            string.IsNullOrWhiteSpace(creatureStepId))
            return false;

        CreatureStepDefinition current = creatureSteps[completedCreatureSteps];
        if (!string.Equals(current.id, creatureStepId, StringComparison.OrdinalIgnoreCase))
            return false;

        if (!completedCreatureIds.Add(current.id))
            return false;

        completedCreatureSteps++;
        onCreatureStepCompleted?.Invoke(current.id);

        if (completedCreatureSteps == CreatureStepCount)
        {
            onGoldenEggUnlocked?.Invoke();
            onObjectiveChanged?.Invoke("Step 15/15 — Golden Egg discovered: reach the crystal chamber.");
        }
        else
        {
            PublishCurrentStep();
        }

        return true;
    }

    /// <summary>
    /// Call from the egg interaction after proximity and interaction checks pass.
    /// Egg collection is impossible before all 14 creature encounters are complete.
    /// </summary>
    public bool TryCollectGoldenEgg()
    {
        if (levelCompleted || goldenEggCollected || !IsGoldenEggUnlocked)
            return false;

        goldenEggCollected = true;
        levelCompleted = true;
        onObjectiveChanged?.Invoke("Step 15/15 complete — Level 1 Golden Egg discovered!");
        onLevelCompleted?.Invoke();
        return true;
    }

    public void RespawnAtCheckpoint(Transform player)
    {
        if (player == null) return;
        Transform point = startCheckpoint != null ? startCheckpoint : transform;
        CharacterController controller = player.GetComponent<CharacterController>();
        if (controller != null) controller.enabled = false;
        player.SetPositionAndRotation(point.position, point.rotation);
        if (controller != null) controller.enabled = true;
        onCheckpointRespawn?.Invoke();
    }

    public void SetCheckpoint(Transform checkpoint)
    {
        if (checkpoint != null)
            startCheckpoint = checkpoint;
    }


    /// <summary>Returns the ordered completed encounter IDs for validated local saving.</summary>
    public string[] GetCompletedCreatureIds()
    {
        string[] ids = new string[completedCreatureSteps];
        for (int i = 0; i < completedCreatureSteps; i++)
            ids[i] = creatureSteps[i].id;
        return ids;
    }

    /// <summary>
    /// Restores only a contiguous, valid prefix of the configured encounter list.
    /// Invalid or out-of-order IDs are rejected; the egg can only be restored after all 14.
    /// </summary>
    public bool RestoreProgress(string[] completedIds, bool eggWasCollected)
    {
        if (!HasValidCreatureConfiguration() || completedIds == null ||
            completedIds.Length > CreatureStepCount)
            return false;

        for (int i = 0; i < completedIds.Length; i++)
        {
            if (!string.Equals(completedIds[i], creatureSteps[i].id, StringComparison.OrdinalIgnoreCase))
                return false;
        }

        if (eggWasCollected && completedIds.Length != CreatureStepCount)
            return false;

        completedCreatureIds.Clear();
        for (int i = 0; i < completedIds.Length; i++)
            completedCreatureIds.Add(creatureSteps[i].id);

        completedCreatureSteps = completedIds.Length;
        goldenEggCollected = eggWasCollected;
        levelCompleted = eggWasCollected;

        if (levelCompleted)
            onObjectiveChanged?.Invoke("Level 1 complete — Golden Egg already discovered.");
        else if (IsGoldenEggUnlocked)
        {
            onGoldenEggUnlocked?.Invoke();
            onObjectiveChanged?.Invoke("Step 15/15 — Golden Egg discovered: reach the crystal chamber.");
        }
        else
            PublishCurrentStep();

        return true;
    }

    private void PublishCurrentStep()
    {
        if (completedCreatureSteps >= CreatureStepCount || !HasValidCreatureConfiguration())
            return;

        CreatureStepDefinition current = creatureSteps[completedCreatureSteps];
        string name = string.IsNullOrWhiteSpace(current.creatureName) ? current.id : current.creatureName;
        string objective = string.IsNullOrWhiteSpace(current.objective)
            ? "Overcome the creature encounter."
            : current.objective;

        onObjectiveChanged?.Invoke($"Step {completedCreatureSteps + 1}/15 — {name}: {objective}");
        onCreatureStepStarted?.Invoke(current.id);
    }

    private bool HasValidCreatureConfiguration()
    {
        if (creatureSteps == null || creatureSteps.Length != CreatureStepCount)
            return false;

        HashSet<string> ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (CreatureStepDefinition step in creatureSteps)
        {
            if (step == null || string.IsNullOrWhiteSpace(step.id) ||
                string.IsNullOrWhiteSpace(step.creatureName) || !ids.Add(step.id))
                return false;
        }

        return true;
    }

    private void OnValidate()
    {
        if (creatureSteps == null || creatureSteps.Length != CreatureStepCount)
            Debug.LogWarning("Level 1 requires exactly 14 configured creature encounters. Step 15 is reserved for the Golden Egg.", this);
    }
}

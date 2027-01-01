using UnityEngine;

/// <summary>
/// Connects an accepted creature combat victory to encounter presentation and progression.
/// Attach beside the creature combatant; assign the AI, VFX player and Level 1 bridge.
/// VFX remains optional and never decides whether progression succeeds.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(MysteryWorldsCreatureCombatant))]
public sealed class MysteryWorldsLevel1CreatureVictoryRuntime : MonoBehaviour
{
    [Header("Optional Creature Components")]
    [SerializeField] private MysteryWorldsCreatureAiController creatureAi;
    [SerializeField] private MysteryWorldsCreatureVfxPlayer creatureVfx;

    [Header("Level 1 Progression")]
    [SerializeField] private MysteryWorldsLevel1EncounterBridge encounterBridge;
    [SerializeField] private MysteryWorldsLevel1CreatureSpawner creatureSpawner;

    private MysteryWorldsCreatureCombatant combatant;

    private void Awake()
    {
        combatant = GetComponent<MysteryWorldsCreatureCombatant>();
    }

    private void OnEnable()
    {
        if (combatant == null)
            combatant = GetComponent<MysteryWorldsCreatureCombatant>();

        if (combatant != null)
            combatant.VictoryAccepted += HandleVictoryAccepted;
    }

    private void OnDisable()
    {
        if (combatant != null)
            combatant.VictoryAccepted -= HandleVictoryAccepted;
    }

    private void HandleVictoryAccepted(string creatureId)
    {
        if (creatureAi != null)
            creatureAi.StopForVictory();

        if (creatureVfx != null)
            creatureVfx.PlayVictory();

        if (encounterBridge != null)
        {
            if (!encounterBridge.NotifyCombatVictory(creatureId))
            {
                Debug.LogWarning("MYSTERY WORLDS: Combat victory was real, but Level 1 progression rejected the creature ID/order.", this);
                return;
            }

            // A step-complete listener may already have spawned the next creature.
            // The spawner checks the ID, so this cannot despawn a newer encounter.
            if (creatureSpawner != null)
                creatureSpawner.DespawnAfterAcceptedVictory(creatureId);
            else
                Debug.LogWarning("MYSTERY WORLDS: Victory accepted, but the creature spawner reference is missing; the defeated instance may remain in the scene.", this);
        }
        else
        {
            Debug.LogWarning("MYSTERY WORLDS: Victory runtime has no Level 1 encounter bridge; progression was not advanced.", this);
        }
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (creatureAi == null)
            creatureAi = GetComponent<MysteryWorldsCreatureAiController>();
        if (creatureVfx == null)
            creatureVfx = GetComponent<MysteryWorldsCreatureVfxPlayer>();
    }
#endif
}

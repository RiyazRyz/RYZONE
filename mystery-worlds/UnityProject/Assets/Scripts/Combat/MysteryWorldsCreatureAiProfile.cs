using UnityEngine;

/// <summary>
/// Per-creature tuning data for original Level 1 encounter behaviour.
/// Assign only to the matching creature prefab/controller.
/// </summary>
[CreateAssetMenu(fileName = "MW_CreatureAIProfile", menuName = "MYSTERY WORLDS/Creature AI Profile")]
public sealed class MysteryWorldsCreatureAiProfile : ScriptableObject
{
    [Header("Identity")]
    public string creatureId;

    [Header("Movement")]
    [Min(0.1f)] public float moveSpeed = 3.5f;
    [Min(0.1f)] public float acceleration = 8f;
    [Min(1f)] public float angularSpeed = 240f;
    [Min(0f)] public float stoppingDistance = 1.2f;

    [Header("Encounter Ranges")]
    [Min(0.5f)] public float detectionRange = 14f;
    [Min(0.5f)] public float attackRange = 2.5f;
    [Min(0.1f)] public float attackWindowSeconds = 0.7f;
    [Min(0.1f)] public float attackCooldownSeconds = 2.2f;
    [Min(0.1f)] public float returnDistance = 1.2f;

    public bool IsValidFor(string expectedCreatureId)
    {
        return !string.IsNullOrWhiteSpace(expectedCreatureId) &&
               !string.IsNullOrWhiteSpace(creatureId) &&
               string.Equals(creatureId, expectedCreatureId, System.StringComparison.Ordinal) &&
               IsFinite(moveSpeed) && moveSpeed >= 0.1f &&
               IsFinite(acceleration) && acceleration >= 0.1f &&
               IsFinite(angularSpeed) && angularSpeed >= 1f &&
               IsFinite(stoppingDistance) && stoppingDistance >= 0f &&
               IsFinite(detectionRange) && detectionRange >= 0.5f &&
               IsFinite(attackRange) && attackRange >= 0.5f &&
               attackRange <= detectionRange &&
               IsFinite(attackWindowSeconds) && attackWindowSeconds >= 0.1f &&
               IsFinite(attackCooldownSeconds) && attackCooldownSeconds >= 0.1f &&
               IsFinite(returnDistance) && returnDistance >= 0.1f;
    }

    private static bool IsFinite(float value)
    {
        return !float.IsNaN(value) && !float.IsInfinity(value);
    }
}

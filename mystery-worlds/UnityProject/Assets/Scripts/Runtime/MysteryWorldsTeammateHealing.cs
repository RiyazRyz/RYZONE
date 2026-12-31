using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Short-range cooperative healing power for Player/Ally combatants.
/// Call TryHeal from a Medical Kit or Health Transfer Power UI button.
/// Enemy and Neutral targets are always rejected.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(MysteryWorldsCombatant))]
public sealed class MysteryWorldsTeammateHealing : MonoBehaviour
{
    [Header("Healing power")]
    [SerializeField, Min(0.1f)] private float healAmount = 25f;
    [SerializeField, Min(0.5f)] private float healRange = 8f;
    [SerializeField, Min(0f)] private float cooldownSeconds = 12f;

    [Header("Feedback")]
    public UnityEvent<float> onHealSucceeded;
    public UnityEvent onHealRejected;
    public UnityEvent<float> onCooldownStarted;

    private MysteryWorldsCombatant owner;
    private float cooldownRemaining;

    public float CooldownRemaining => Mathf.Max(0f, cooldownRemaining);
    public bool CanHeal => cooldownRemaining <= 0f;

    private void Awake()
    {
        owner = GetComponent<MysteryWorldsCombatant>();
    }

    private void Update()
    {
        if (cooldownRemaining > 0f)
            cooldownRemaining = Mathf.Max(0f, cooldownRemaining - Time.deltaTime);
    }

    /// <summary>
    /// Attempts to heal one nearby living teammate. Returns the actual health restored.
    /// </summary>
    public float TryHeal(MysteryWorldsCombatant teammate)
    {
        if (!CanHeal || !owner.IsAlive || !IsFriendlyTarget(teammate) ||
            !teammate.IsAlive ||
            Vector3.Distance(transform.position, teammate.transform.position) > healRange)
        {
            onHealRejected?.Invoke();
            return 0f;
        }

        float restored = teammate.RestoreHealth(healAmount);
        if (restored <= 0f)
        {
            onHealRejected?.Invoke();
            return 0f;
        }

        cooldownRemaining = cooldownSeconds;
        onHealSucceeded?.Invoke(restored);
        onCooldownStarted?.Invoke(cooldownSeconds);
        return restored;
    }

    /// <summary>Finds and heals the nearest eligible living teammate within range.</summary>
    public float TryHealNearestTeammate()
    {
        if (!CanHeal || owner == null || !owner.IsAlive)
        {
            onHealRejected?.Invoke();
            return 0f;
        }

        MysteryWorldsCombatant[] candidates =
            FindObjectsByType<MysteryWorldsCombatant>(FindObjectsSortMode.None);
        MysteryWorldsCombatant nearest = null;
        float nearestDistance = healRange;

        for (int i = 0; i < candidates.Length; i++)
        {
            MysteryWorldsCombatant candidate = candidates[i];
            if (!IsFriendlyTarget(candidate) || !candidate.IsAlive) continue;
            float distance = Vector3.Distance(transform.position, candidate.transform.position);
            if (distance <= nearestDistance)
            {
                nearest = candidate;
                nearestDistance = distance;
            }
        }

        return TryHeal(nearest);
    }

    private bool IsFriendlyTarget(MysteryWorldsCombatant target)
    {
        if (target == null || target == owner) return false;

        bool ownerIsPlayerSide =
            owner.Team == MysteryWorldsTeam.Player ||
            owner.Team == MysteryWorldsTeam.Ally;
        bool targetIsPlayerSide =
            target.Team == MysteryWorldsTeam.Player ||
            target.Team == MysteryWorldsTeam.Ally;

        return ownerIsPlayerSide && targetIsPlayerSide;
    }

    private void OnValidate()
    {
        healAmount = Mathf.Max(0.1f, healAmount);
        healRange = Mathf.Max(0.5f, healRange);
        cooldownSeconds = Mathf.Max(0f, cooldownSeconds);
    }
}

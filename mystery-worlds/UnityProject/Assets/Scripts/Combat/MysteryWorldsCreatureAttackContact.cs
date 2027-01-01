using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using MysteryWorlds.Runtime;

/// <summary>
/// Applies one validated gameplay hit per Avatar per cooldown while the creature's
/// attack trigger is active. Put this on a dedicated trigger collider and enable
/// it only during authored attack windows. Visual effects must not call this.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Collider))]
public sealed class MysteryWorldsCreatureAttackContact : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float hitCooldownSeconds = 1.25f;
    [SerializeField, Min(0.1f)] private float hitDamage = 25f;
    [SerializeField] private UnityEvent onValidPlayerHit = new UnityEvent();

    private readonly Dictionary<int, HashSet<int>> activeCollidersByPlayer = new Dictionary<int, HashSet<int>>();
    private readonly Dictionary<int, float> nextHitTimeByPlayer = new Dictionary<int, float>();
    private readonly List<int> expiredCooldownPlayers = new List<int>();

    private void Reset()
    {
        Collider trigger = GetComponent<Collider>();
        trigger.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        TryRegisterContact(other);
    }

    private void OnTriggerStay(Collider other)
    {
        // Stay also handles colliders enabled while already overlapping.
        TryRegisterContact(other);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other == null) return;
        MysteryWorlds.Runtime.MysteryWorldsPlayerLives lives = other.GetComponentInParent<MysteryWorlds.Runtime.MysteryWorldsPlayerLives>();
        if (lives == null) return;

        int playerId = lives.GetInstanceID();
        if (!activeCollidersByPlayer.TryGetValue(playerId, out HashSet<int> colliders)) return;
        colliders.Remove(other.GetInstanceID());
        if (colliders.Count == 0)
            activeCollidersByPlayer.Remove(playerId);
    }

    private void TryRegisterContact(Collider other)
    {
        if (other == null) return;
        MysteryWorldsPlayerLives lives = other.GetComponentInParent<MysteryWorldsPlayerLives>();
        if (lives == null) return;

        int playerId = lives.GetInstanceID();
        int colliderId = other.GetInstanceID();
        if (!activeCollidersByPlayer.TryGetValue(playerId, out HashSet<int> colliders))
        {
            colliders = new HashSet<int>();
            activeCollidersByPlayer.Add(playerId, colliders);
        }

        // A dodge that avoids the first contact is protected for this entire
        // overlap episode, even if its invulnerability timer ends before exit.
        bool firstContact = colliders.Count == 0;
        colliders.Add(colliderId);
        if (!firstContact || !lives.CanContinue || lives.IsInvulnerable) return;

        float now = Time.time;
        PruneExpiredCooldowns(now);
        if (nextHitTimeByPlayer.TryGetValue(playerId, out float nextTime) && now < nextTime)
            return;

        if (lives.TryApplyAcceptedHit(hitDamage))
        {
            nextHitTimeByPlayer[playerId] = now + hitCooldownSeconds;
            onValidPlayerHit.Invoke();
        }
    }

    // Expired per-player cooldowns must not accumulate for every Avatar that ever touched this trigger.
    // Keep the cooldown while active, then prune it on subsequent contacts without mutating during enumeration.
    private void PruneExpiredCooldowns(float now)
    {
        expiredCooldownPlayers.Clear();
        foreach (KeyValuePair<int, float> entry in nextHitTimeByPlayer)
        {
            if (now >= entry.Value)
                expiredCooldownPlayers.Add(entry.Key);
        }

        for (int i = 0; i < expiredCooldownPlayers.Count; i++)
            nextHitTimeByPlayer.Remove(expiredCooldownPlayers[i]);
    }

    /// <summary>Called by the owning creature AI when its attack window closes.</summary>
    public void ResetActiveContacts()
    {
        activeCollidersByPlayer.Clear();
    }

    private void OnDisable()
    {
        ResetActiveContacts();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        hitDamage = float.IsNaN(hitDamage) || float.IsInfinity(hitDamage)
            ? 25f
            : Mathf.Max(0.1f, hitDamage);
        hitCooldownSeconds = float.IsNaN(hitCooldownSeconds) || float.IsInfinity(hitCooldownSeconds)
            ? 1.25f
            : Mathf.Max(0.1f, hitCooldownSeconds);
        Collider trigger = GetComponent<Collider>();
        if (trigger != null && !trigger.isTrigger)
            Debug.LogWarning("MYSTERY WORLDS: Creature attack contact requires a trigger collider.", this);
    }
#endif
}

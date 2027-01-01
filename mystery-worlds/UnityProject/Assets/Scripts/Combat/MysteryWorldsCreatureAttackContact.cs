using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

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
    [SerializeField] private UnityEvent onValidPlayerHit = new UnityEvent();

    private readonly Dictionary<int, float> nextHitTimeByPlayer = new Dictionary<int, float>();

    private void Reset()
    {
        Collider trigger = GetComponent<Collider>();
        trigger.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        TryApplyHit(other);
    }

    private void OnTriggerStay(Collider other)
    {
        TryApplyHit(other);
    }

    private void TryApplyHit(Collider other)
    {
        if (other == null) return;

        MysteryWorldsPlayerLives lives = other.GetComponentInParent<MysteryWorldsPlayerLives>();
        if (lives == null || !lives.CanContinue || lives.IsInvulnerable) return;

        int playerId = lives.GetInstanceID();
        float now = Time.time;
        if (nextHitTimeByPlayer.TryGetValue(playerId, out float nextTime) && now < nextTime)
            return;

        if (!lives.RegisterAcceptedHit()) return;

        nextHitTimeByPlayer[playerId] = now + hitCooldownSeconds;
        onValidPlayerHit.Invoke();
    }

    private void OnDisable()
    {
        nextHitTimeByPlayer.Clear();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        hitCooldownSeconds = float.IsNaN(hitCooldownSeconds) || float.IsInfinity(hitCooldownSeconds)
            ? 1.25f
            : Mathf.Max(0.1f, hitCooldownSeconds);
        Collider trigger = GetComponent<Collider>();
        if (trigger != null && !trigger.isTrigger)
            Debug.LogWarning("MYSTERY WORLDS: Creature attack contact requires a trigger collider.", this);
    }
#endif
}

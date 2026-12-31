using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Mirefang's original three-stage Marshbreaker tail combo.
/// Add to the Mirefang prefab beside MysteryWorldsCreatureBrain and Combatant.
/// The brain calls ExecuteCombo after its normal attack telegraph completes.
/// Water/FX visuals can be connected later; this script contains gameplay logic only.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(MysteryWorldsCombatant))]
public sealed class MysteryWorldsMirefangTailCombo : MonoBehaviour
{
    [Header("Marshbreaker combo tuning")]
    [SerializeField, Min(0.1f)] private float chargeSeconds = 0.28f;
    [SerializeField, Min(0.1f)] private float stageGapSeconds = 0.22f;
    [SerializeField, Min(0.5f)] private float rippleRadius = 3.2f;
    [SerializeField, Min(0.5f)] private float sweepReach = 4.6f;
    [SerializeField, Range(10f, 180f)] private float sweepArcDegrees = 105f;
    [SerializeField, Min(0.5f)] private float pulseRadius = 5.2f;
    [SerializeField, Min(0f)] private float rippleDamage = 5f;
    [SerializeField, Min(0f)] private float sweepDamage = 6f;
    [SerializeField, Min(0f)] private float pulseDamage = 8f;
    [SerializeField, Min(0f)] private float finalPushImpulse = 5f;
    [SerializeField] private LayerMask targetLayers = ~0;
    [SerializeField] private GameObject chargeWarningVisual;

    private MysteryWorldsCombatant self;
    private bool isRunning;

    public bool IsRunning => isRunning;

    private void Awake()
    {
        self = GetComponent<MysteryWorldsCombatant>();
        SetWarning(false);
    }

    /// <summary>Starts the three-stage sequence once; returns false if unavailable.</summary>
    public bool ExecuteCombo()
    {
        if (isRunning || !isActiveAndEnabled || self == null ||
            !self.IsAlive || self.Team != MysteryWorldsTeam.Enemy)
            return false;

        StartCoroutine(RunCombo());
        return true;
    }

    private IEnumerator RunCombo()
    {
        isRunning = true;

        // 1) Ripple Charge: readable charge-up before the first circular wave.
        SetWarning(true);
        yield return new WaitForSeconds(chargeSeconds);
        SetWarning(false);
        ApplyRadialWave(rippleRadius, rippleDamage, false);

        yield return new WaitForSeconds(stageGapSeconds);

        // 2) Twin Current Sweep: two separate forward water-wave hit checks.
        ApplyForwardSweep();
        yield return new WaitForSeconds(0.16f);
        ApplyForwardSweep();

        yield return new WaitForSeconds(stageGapSeconds);

        // 3) Marshbreaker Pulse: final circular pulse with optional Rigidbody pushback.
        ApplyRadialWave(pulseRadius, pulseDamage, true);

        isRunning = false;
        SetWarning(false);
    }

    private void ApplyForwardSweep()
    {
        HashSet<MysteryWorldsCombatant> affected = CollectTargets(sweepReach);
        foreach (MysteryWorldsCombatant target in affected)
        {
            Vector3 offset = target.transform.position - transform.position;
            offset.y = 0f;
            float distance = offset.magnitude;
            if (distance > sweepReach || distance < 0.01f) continue;

            float angle = Vector3.Angle(transform.forward, offset / distance);
            if (angle <= sweepArcDegrees * 0.5f)
                target.ApplyDamage(sweepDamage);
        }
    }

    private void ApplyRadialWave(float radius, float damage, bool push)
    {
        HashSet<MysteryWorldsCombatant> targets = CollectTargets(radius);
        foreach (MysteryWorldsCombatant target in targets)
        {
            float distance = Vector3.Distance(transform.position, target.transform.position);
            if (distance > radius) continue;

            target.ApplyDamage(damage);
            if (push && finalPushImpulse > 0f)
            {
                Rigidbody body = target.GetComponentInParent<Rigidbody>();
                if (body != null && !body.isKinematic)
                {
                    Vector3 direction = target.transform.position - transform.position;
                    direction.y = 0.15f;
                    if (direction.sqrMagnitude > 0.001f)
                        body.AddForce(direction.normalized * finalPushImpulse, ForceMode.Impulse);
                }
            }
        }
    }

    private HashSet<MysteryWorldsCombatant> CollectTargets(float radius)
    {
        var result = new HashSet<MysteryWorldsCombatant>();
        Collider[] hits = Physics.OverlapSphere(transform.position, radius, targetLayers,
            QueryTriggerInteraction.Ignore);

        foreach (Collider hit in hits)
        {
            if (hit == null) continue;
            MysteryWorldsCombatant candidate =
                hit.GetComponentInParent<MysteryWorldsCombatant>();
            if (candidate == null || candidate == self || !candidate.IsAlive) continue;
            if (candidate.Team == MysteryWorldsTeam.Player ||
                candidate.Team == MysteryWorldsTeam.Ally)
                result.Add(candidate);
        }

        return result;
    }

    private void SetWarning(bool visible)
    {
        if (chargeWarningVisual != null && chargeWarningVisual.activeSelf != visible)
            chargeWarningVisual.SetActive(visible);
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        isRunning = false;
        SetWarning(false);
    }

    private void OnValidate()
    {
        chargeSeconds = Mathf.Max(0.1f, chargeSeconds);
        stageGapSeconds = Mathf.Max(0.1f, stageGapSeconds);
        rippleRadius = Mathf.Max(0.5f, rippleRadius);
        sweepReach = Mathf.Max(0.5f, sweepReach);
        pulseRadius = Mathf.Max(0.5f, pulseRadius);
        rippleDamage = Mathf.Max(0f, rippleDamage);
        sweepDamage = Mathf.Max(0f, sweepDamage);
        pulseDamage = Mathf.Max(0f, pulseDamage);
        finalPushImpulse = Mathf.Max(0f, finalPushImpulse);
    }
}

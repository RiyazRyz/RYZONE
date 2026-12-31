using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Original per-creature attack modifier for the 14 Level 1 encounters.
/// Attach beside MysteryWorldsCreatureBrain and choose one signature in the Inspector.
/// All effects are non-graphic fantasy gameplay and only affect Player/Ally combatants.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(MysteryWorldsCombatant))]
public sealed class MysteryWorldsCreatureSignatureAbility : MonoBehaviour
{
    public enum Signature
    {
        ThornmawBrambleCharge,
        MirefangMarshRing,
        CanopyProwlerSkyPounce,
        VenomcrestRuneBurst,
        StonehideGuardBreak,
        WebveilCrystalSnare,
        EmberclawScorchArc,
        MistfangEchoPounce,
        CliffstormDiveMark,
        RootbreakerBarrierRush,
        DeepwaterTideSurge,
        NightglassShadowStrike,
        IronbackTailSweep,
        RockTitanCrystalQuake
    }

    [SerializeField] private Signature signature;
    [SerializeField, Min(0.1f)] private float damageMultiplier = 1f;
    [SerializeField, Min(0f)] private float areaRadius = 0f;
    [SerializeField, Min(0.1f)] private float reachMultiplier = 1f;
    [SerializeField, Min(0f)] private float selfShieldOnCast = 0f;

    private MysteryWorldsCombatant self;

    public Signature CreatureSignature => signature;

    private void Awake()
    {
        self = GetComponent<MysteryWorldsCombatant>();
        ApplySignatureDefaults();
    }

    /// <summary>
    /// Applies this creature's signature when its normal telegraphed attack resolves.
    /// Returns total health damage applied to eligible player-side combatants.
    /// </summary>
    public float Execute(MysteryWorldsCombatant primaryTarget, float baseDamage, float baseReach)
    {
        if (self == null || !self.IsAlive || self.Team != MysteryWorldsTeam.Enemy ||
            primaryTarget == null || !primaryTarget.IsAlive ||
            !IsPlayerSide(primaryTarget))
            return 0f;

        if (selfShieldOnCast > 0f)
            self.AddShield(selfShieldOnCast);

        float reach = Mathf.Max(0.1f, baseReach * reachMultiplier);
        float damage = Mathf.Max(0f, baseDamage * damageMultiplier);
        float totalApplied = 0f;

        if (areaRadius <= 0f)
        {
            if (Vector3.Distance(transform.position, primaryTarget.transform.position) <= reach)
                totalApplied += primaryTarget.ApplyDamage(damage);
            return totalApplied;
        }

        Collider[] hits = Physics.OverlapSphere(transform.position, areaRadius);
        HashSet<MysteryWorldsCombatant> affected = new HashSet<MysteryWorldsCombatant>();
        for (int i = 0; i < hits.Length; i++)
        {
            MysteryWorldsCombatant candidate =
                hits[i].GetComponentInParent<MysteryWorldsCombatant>();
            if (candidate == null || !affected.Add(candidate) ||
                !candidate.IsAlive || !IsPlayerSide(candidate))
                continue;

            if (Vector3.Distance(transform.position, candidate.transform.position) <= reach + areaRadius)
                totalApplied += candidate.ApplyDamage(damage);
        }

        // Preserve a clear primary-target result even if its collider is not on the queried layer.
        if (affected.Count == 0 &&
            Vector3.Distance(transform.position, primaryTarget.transform.position) <= reach + areaRadius)
            totalApplied += primaryTarget.ApplyDamage(damage);

        return totalApplied;
    }

    private static bool IsPlayerSide(MysteryWorldsCombatant target)
    {
        return target.Team == MysteryWorldsTeam.Player ||
               target.Team == MysteryWorldsTeam.Ally;
    }

    private void ApplySignatureDefaults()
    {
        // Each creature gets its own combat read: single-target reach, area pulse, or guarded attack.
        switch (signature)
        {
            case Signature.ThornmawBrambleCharge:
                damageMultiplier = 1.15f; reachMultiplier = 1.35f; areaRadius = 0f; selfShieldOnCast = 0f;
                break;
            case Signature.MirefangMarshRing:
                damageMultiplier = 0.8f; reachMultiplier = 1.1f; areaRadius = 3.2f; selfShieldOnCast = 0f;
                break;
            case Signature.CanopyProwlerSkyPounce:
                damageMultiplier = 1.1f; reachMultiplier = 1.5f; areaRadius = 0f; selfShieldOnCast = 0f;
                break;
            case Signature.VenomcrestRuneBurst:
                damageMultiplier = 0.75f; reachMultiplier = 1.1f; areaRadius = 2.5f; selfShieldOnCast = 0f;
                break;
            case Signature.StonehideGuardBreak:
                damageMultiplier = 0.9f; reachMultiplier = 1f; areaRadius = 0f; selfShieldOnCast = 12f;
                break;
            case Signature.WebveilCrystalSnare:
                damageMultiplier = 0.7f; reachMultiplier = 1f; areaRadius = 3.8f; selfShieldOnCast = 0f;
                break;
            case Signature.EmberclawScorchArc:
                damageMultiplier = 0.85f; reachMultiplier = 1.15f; areaRadius = 2.8f; selfShieldOnCast = 0f;
                break;
            case Signature.MistfangEchoPounce:
                damageMultiplier = 0.95f; reachMultiplier = 1.4f; areaRadius = 0f; selfShieldOnCast = 0f;
                break;
            case Signature.CliffstormDiveMark:
                damageMultiplier = 1.05f; reachMultiplier = 1.65f; areaRadius = 0f; selfShieldOnCast = 0f;
                break;
            case Signature.RootbreakerBarrierRush:
                damageMultiplier = 1.2f; reachMultiplier = 1.25f; areaRadius = 0f; selfShieldOnCast = 0f;
                break;
            case Signature.DeepwaterTideSurge:
                damageMultiplier = 0.8f; reachMultiplier = 1.2f; areaRadius = 4.2f; selfShieldOnCast = 0f;
                break;
            case Signature.NightglassShadowStrike:
                damageMultiplier = 1.3f; reachMultiplier = 1.1f; areaRadius = 0f; selfShieldOnCast = 0f;
                break;
            case Signature.IronbackTailSweep:
                damageMultiplier = 0.8f; reachMultiplier = 1f; areaRadius = 3.5f; selfShieldOnCast = 0f;
                break;
            case Signature.RockTitanCrystalQuake:
                damageMultiplier = 0.9f; reachMultiplier = 1.2f; areaRadius = 5f; selfShieldOnCast = 20f;
                break;
        }
    }

    private void OnValidate()
    {
        damageMultiplier = Mathf.Max(0.1f, damageMultiplier);
        areaRadius = Mathf.Max(0f, areaRadius);
        reachMultiplier = Mathf.Max(0.1f, reachMultiplier);
        selfShieldOnCast = Mathf.Max(0f, selfShieldOnCast);
    }
}

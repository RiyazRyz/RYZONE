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
    [Header("Optional tuning multipliers (1 = default)")]
    [SerializeField, Min(0.1f)] private float damageTuning = 1f;
    [SerializeField, Min(0.1f)] private float reachTuning = 1f;
    [SerializeField, Min(0f)] private float extraAreaRadius = 0f;

    private MysteryWorldsCombatant self;

    public Signature CreatureSignature => signature;

    private void Awake()
    {
        self = GetComponent<MysteryWorldsCombatant>();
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

        GetProfile(out float profileDamage, out float profileReach, out float profileRadius, out float selfShield);
        float reach = Mathf.Max(0.1f, baseReach * profileReach * reachTuning);
        float damage = Mathf.Max(0f, baseDamage * profileDamage * damageTuning);
        float areaRadius = profileRadius + extraAreaRadius;
        if (selfShield > self.ShieldPoints) self.AddShield(selfShield - self.ShieldPoints);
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
        if (!affected.Contains(primaryTarget) &&
            Vector3.Distance(transform.position, primaryTarget.transform.position) <= reach + areaRadius)
            totalApplied += primaryTarget.ApplyDamage(damage);

        return totalApplied;
    }

    private static bool IsPlayerSide(MysteryWorldsCombatant target)
    {
        return target.Team == MysteryWorldsTeam.Player ||
               target.Team == MysteryWorldsTeam.Ally;
    }

    private void GetProfile(out float damage, out float reach, out float radius, out float shield)
    {
        damage = 1f; reach = 1f; radius = 0f; shield = 0f;
        switch (signature)
        {
            case Signature.ThornmawBrambleCharge: damage = 1.15f; reach = 1.35f; break;
            case Signature.MirefangMarshRing: damage = 0.8f; reach = 1.1f; radius = 3.2f; break;
            case Signature.CanopyProwlerSkyPounce: damage = 1.1f; reach = 1.5f; break;
            case Signature.VenomcrestRuneBurst: damage = 0.75f; reach = 1.1f; radius = 2.5f; break;
            case Signature.StonehideGuardBreak: damage = 0.9f; shield = 12f; break;
            case Signature.WebveilCrystalSnare: damage = 0.7f; radius = 3.8f; break;
            case Signature.EmberclawScorchArc: damage = 0.85f; reach = 1.15f; radius = 2.8f; break;
            case Signature.MistfangEchoPounce: damage = 0.95f; reach = 1.4f; break;
            case Signature.CliffstormDiveMark: damage = 1.05f; reach = 1.65f; break;
            case Signature.RootbreakerBarrierRush: damage = 1.2f; reach = 1.25f; break;
            case Signature.DeepwaterTideSurge: damage = 0.8f; reach = 1.2f; radius = 4.2f; break;
            case Signature.NightglassShadowStrike: damage = 1.3f; reach = 1.1f; break;
            case Signature.IronbackTailSweep: damage = 0.8f; radius = 3.5f; break;
            case Signature.RockTitanCrystalQuake: damage = 0.9f; reach = 1.2f; radius = 5f; shield = 20f; break;
        }
    }

    private void OnValidate()
    {
        damageTuning = Mathf.Max(0.1f, damageTuning);
        reachTuning = Mathf.Max(0.1f, reachTuning);
        extraAreaRadius = Mathf.Max(0f, extraAreaRadius);
    }
}

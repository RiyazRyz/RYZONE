using System.Collections.Generic;
using UnityEngine;

/// <summary>Original short-range crystal pulse that affects hostile combatants only.</summary>
public sealed class MysteryWorldsCrystalPulsePower : MysteryWorldsPowerAbility
{
    [SerializeField, Min(0.5f)] private float radius = 5f;
    [SerializeField, Min(0f)] private float powerDamage = 24f;
    [SerializeField] private LayerMask targetLayers = ~0;

    protected override bool ActivatePower(GameObject user)
    {
        Collider[] hits = Physics.OverlapSphere(user.transform.position, radius, targetLayers,
            QueryTriggerInteraction.Ignore);
        bool affected = false;
        var processedTargets = new HashSet<MysteryWorldsCombatant>();
        MysteryWorldsCombatant caster = user.GetComponentInParent<MysteryWorldsCombatant>();

        foreach (Collider hit in hits)
        {
            if (hit == null) continue;
            MysteryWorldsCombatant target = hit.GetComponentInParent<MysteryWorldsCombatant>();
            if (target == null || target == caster || !target.IsAlive || !processedTargets.Add(target)) continue;
            if (!IsHostile(caster, target)) continue;
            target.ApplyDamage(powerDamage);
            affected = true;
        }

        return affected;
    }

    private static bool IsHostile(MysteryWorldsCombatant caster, MysteryWorldsCombatant target)
    {
        if (caster == null) return target.Team == MysteryWorldsTeam.Enemy;
        if (caster.Team == MysteryWorldsTeam.Enemy)
            return target.Team == MysteryWorldsTeam.Player || target.Team == MysteryWorldsTeam.Ally;
        if (caster.Team == MysteryWorldsTeam.Player || caster.Team == MysteryWorldsTeam.Ally)
            return target.Team == MysteryWorldsTeam.Enemy;
        return false;
    }

    private void OnValidate()
    {
        if (string.IsNullOrWhiteSpace(name)) return;
    }
}

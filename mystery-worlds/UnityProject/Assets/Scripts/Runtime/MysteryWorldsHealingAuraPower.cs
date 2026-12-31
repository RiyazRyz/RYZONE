using UnityEngine;

/// <summary>Restores health to living Player/Ally combatants in a nearby area.</summary>
public sealed class MysteryWorldsHealingAuraPower : MysteryWorldsPowerAbility
{
    [SerializeField, Min(0.5f)] private float radius = 6f;
    [SerializeField, Min(0f)] private float healingAmount = 30f;
    [SerializeField] private LayerMask targetLayers = ~0;

    protected override bool ActivatePower(GameObject user)
    {
        Collider[] hits = Physics.OverlapSphere(user.transform.position, radius, targetLayers,
            QueryTriggerInteraction.Ignore);
        bool restoredSomeone = false;

        foreach (Collider hit in hits)
        {
            if (hit == null) continue;
            MysteryWorldsCombatant target = hit.GetComponentInParent<MysteryWorldsCombatant>();
            if (target == null || !target.IsAlive) continue;
            if (target.Team != MysteryWorldsTeam.Player && target.Team != MysteryWorldsTeam.Ally)
                continue;
            if (target.RestoreHealth(healingAmount) > 0f) restoredSomeone = true;
        }

        return restoredSomeone;
    }
}

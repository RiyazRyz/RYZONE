using UnityEngine;

/// <summary>Temporarily grants a shield to the user through the combatant component.</summary>
public sealed class MysteryWorldsGuardianWardPower : MysteryWorldsPowerAbility
{
    [SerializeField, Min(1f)] private float shieldAmount = 45f;

    protected override bool ActivatePower(GameObject user)
    {
        MysteryWorldsCombatant combatant = user.GetComponentInParent<MysteryWorldsCombatant>();
        if (combatant == null || !combatant.IsAlive) return false;
        combatant.AddShield(shieldAmount);
        return true;
    }
}

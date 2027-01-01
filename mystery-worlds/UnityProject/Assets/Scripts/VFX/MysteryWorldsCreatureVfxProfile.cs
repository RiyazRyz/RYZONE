using UnityEngine;

/// <summary>
/// Per-creature VFX identity. Create one asset for each of the 14 Level 1 encounters.
/// Assign original, mobile-budgeted ParticleSystem prefabs through the shared VFX pool.
/// This profile is cosmetic only and never changes combat outcomes or progression.
/// </summary>
[CreateAssetMenu(fileName = "VFX_Creature_", menuName = "MYSTERY WORLDS/VFX/Creature Profile")]
public sealed class MysteryWorldsCreatureVfxProfile : ScriptableObject
{
    [SerializeField] private string creatureId;
    [SerializeField] private string chargeEffectKey;
    [SerializeField] private string attackEffectKey;
    [SerializeField] private string impactEffectKey;
    [SerializeField] private string victoryEffectKey;
    [SerializeField, Min(0)] private int preferredConcurrentEffects = 2;

    public string CreatureId => creatureId;
    public string ChargeEffectKey => chargeEffectKey;
    public string AttackEffectKey => attackEffectKey;
    public string ImpactEffectKey => impactEffectKey;
    public string VictoryEffectKey => victoryEffectKey;
    public int PreferredConcurrentEffects => preferredConcurrentEffects;

    private void OnValidate()
    {
        creatureId = Normalize(creatureId);
        chargeEffectKey = Normalize(chargeEffectKey);
        attackEffectKey = Normalize(attackEffectKey);
        impactEffectKey = Normalize(impactEffectKey);
        victoryEffectKey = Normalize(victoryEffectKey);
        preferredConcurrentEffects = Mathf.Clamp(preferredConcurrentEffects, 0, 4);
    }

    private static string Normalize(string value) => string.IsNullOrWhiteSpace(value) ? string.Empty : value.Trim();
}

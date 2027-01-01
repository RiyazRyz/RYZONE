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

/// <summary>
/// Plays a selected creature profile through the shared pool.
/// Add to a creature root; assign anchors and a profile in the Inspector.
/// </summary>
[DisallowMultipleComponent]
public sealed class MysteryWorldsCreatureVfxPlayer : MonoBehaviour
{
    [SerializeField] private MysteryWorldsVfxPool pool;
    [SerializeField] private MysteryWorldsCreatureVfxProfile profile;
    [SerializeField] private Transform chargeAnchor;
    [SerializeField] private Transform attackAnchor;
    [SerializeField] private Transform impactAnchor;
    [SerializeField] private Transform victoryAnchor;

    public bool PlayCharge() => PlayAttached(profile != null ? profile.ChargeEffectKey : null, chargeAnchor);
    public bool PlayAttack() => PlayAttached(profile != null ? profile.AttackEffectKey : null, attackAnchor);
    public bool PlayImpact() => PlayAt(profile != null ? profile.ImpactEffectKey : null, impactAnchor);
    public bool PlayVictory() => PlayAt(profile != null ? profile.VictoryEffectKey : null, victoryAnchor);

    private bool PlayAttached(string key, Transform anchor)
    {
        if (!CanPlay(key, anchor)) return false;
        return pool.PlayAttached(key, anchor);
    }

    private bool PlayAt(string key, Transform anchor)
    {
        if (!CanPlay(key, anchor)) return false;
        return pool.PlayAt(key, anchor.position, anchor.rotation);
    }

    private bool CanPlay(string key, Transform anchor)
    {
        if (pool != null && anchor != null && !string.IsNullOrWhiteSpace(key)) return true;
        Debug.LogWarning("MYSTERY WORLDS VFX: profile, pool, key or anchor is missing. Visual skipped; gameplay is unchanged.", this);
        return false;
    }
}

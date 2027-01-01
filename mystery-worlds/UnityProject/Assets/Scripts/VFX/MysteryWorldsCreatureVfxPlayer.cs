using UnityEngine;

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

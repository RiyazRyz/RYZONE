using UnityEngine;

/// <summary>
/// Visual-only controller for Level 1 Step 15 Golden Egg.
/// Plays the normal reveal and reward sparkle; it does not grant items, currency,
/// cash prizes, monthly rewards, or unlocks. Progression is owned by game systems.
/// </summary>
[DisallowMultipleComponent]
public sealed class MysteryWorldsGoldenEggVfxController : MonoBehaviour
{
    [SerializeField] private MysteryWorldsVfxPool vfxPool;
    [SerializeField] private Transform eggVfxAnchor;
    [SerializeField] private string revealKey = "golden-egg.reveal";
    [SerializeField] private string rewardKey = "golden-egg.reward-sparkle";
    [SerializeField] private bool warnOnMissingReferences = true;

    /// <summary>Call only after the game progression system confirms Step 15 is unlocked.</summary>
    public bool PlayReveal()
    {
        return Play(revealKey);
    }

    /// <summary>Call after the ordinary Level 1 egg reward has been confirmed by game logic.</summary>
    public bool PlayRewardSparkle()
    {
        return Play(rewardKey);
    }

    private bool Play(string key)
    {
        if (vfxPool != null && eggVfxAnchor != null && !string.IsNullOrWhiteSpace(key))
            return vfxPool.PlayAt(key, eggVfxAnchor.position, eggVfxAnchor.rotation);

        if (warnOnMissingReferences)
            Debug.LogWarning("MYSTERY WORLDS: Golden Egg VFX pool, anchor, or key missing. Visual skipped; reward state is unchanged.", this);
        return false;
    }

    private void OnValidate()
    {
        if (string.IsNullOrWhiteSpace(revealKey)) revealKey = "golden-egg.reveal";
        if (string.IsNullOrWhiteSpace(rewardKey)) rewardKey = "golden-egg.reward-sparkle";
    }
}

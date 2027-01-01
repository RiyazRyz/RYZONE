using UnityEngine;

/// <summary>
/// Visual-only event bridge for Avatar, creature, puzzle, portal, co-op and Golden Egg VFX.
/// Wire authored Animation Events or UnityEvents to these public methods.
/// This component never applies damage, grants rewards, changes lives or advances progression.
/// </summary>
[DisallowMultipleComponent]
public sealed class MysteryWorldsVfxGameplayEventRelay : MonoBehaviour
{
    [Header("Shared VFX Pool")]
    [SerializeField] private MysteryWorldsVfxPool vfxPool;

    [Header("Effect Keys")]
    [SerializeField] private string avatarPowerCastKey = "avatar.power-cast";
    [SerializeField] private string avatarLandKey = "avatar.land-dust";
    [SerializeField] private string creatureHitKey = "creature.hit-flash";
    [SerializeField] private string creatureDefeatKey = "creature.defeat-dissolve";
    [SerializeField] private string puzzleActivateKey = "puzzle.activate";
    [SerializeField] private string portalOpenKey = "portal.open";
    [SerializeField] private string coOpHealKey = "coop.heal-link";
    [SerializeField] private string goldenEggRevealKey = "golden-egg.reveal";
    [SerializeField] private string goldenEggRewardKey = "golden-egg.reward-sparkle";

    [Header("Anchors")]
    [SerializeField] private Transform effectAnchor;
    [SerializeField] private Transform groundAnchor;
    [SerializeField] private Transform rewardAnchor;

    [SerializeField] private bool warnIfMissingReferences = true;

    public void Vfx_AvatarPowerCast() => PlayAttached(avatarPowerCastKey, effectAnchor);
    public void Vfx_AvatarLand() => PlayAt(avatarLandKey, groundAnchor);
    public void Vfx_CreatureHit() => PlayAttached(creatureHitKey, effectAnchor);
    public void Vfx_CreatureDefeat() => PlayAt(creatureDefeatKey, effectAnchor);
    public void Vfx_PuzzleActivate() => PlayAt(puzzleActivateKey, effectAnchor);
    public void Vfx_PortalOpen() => PlayAt(portalOpenKey, effectAnchor);
    public void Vfx_CoopHeal() => PlayAttached(coOpHealKey, effectAnchor);
    public void Vfx_GoldenEggReveal() => PlayAt(goldenEggRevealKey, rewardAnchor);
    public void Vfx_GoldenEggReward() => PlayAt(goldenEggRewardKey, rewardAnchor);

    private void PlayAttached(string key, Transform anchor)
    {
        if (!Ready(key, anchor)) return;
        vfxPool.PlayAttached(key, anchor);
    }

    private void PlayAt(string key, Transform anchor)
    {
        if (!Ready(key, anchor)) return;
        vfxPool.PlayAt(key, anchor.position, anchor.rotation);
    }

    private bool Ready(string key, Transform anchor)
    {
        if (vfxPool == null || anchor == null)
        {
            if (warnIfMissingReferences)
                Debug.LogWarning("MYSTERY WORLDS VFX: pool or anchor missing for '" + key + "'. Visual skipped; gameplay is unchanged.", this);
            return false;
        }
        return true;
    }

    private void OnValidate()
    {
        if (string.IsNullOrWhiteSpace(avatarPowerCastKey)) avatarPowerCastKey = "avatar.power-cast";
        if (string.IsNullOrWhiteSpace(avatarLandKey)) avatarLandKey = "avatar.land-dust";
        if (string.IsNullOrWhiteSpace(creatureHitKey)) creatureHitKey = "creature.hit-flash";
        if (string.IsNullOrWhiteSpace(creatureDefeatKey)) creatureDefeatKey = "creature.defeat-dissolve";
        if (string.IsNullOrWhiteSpace(puzzleActivateKey)) puzzleActivateKey = "puzzle.activate";
        if (string.IsNullOrWhiteSpace(portalOpenKey)) portalOpenKey = "portal.open";
        if (string.IsNullOrWhiteSpace(coOpHealKey)) coOpHealKey = "coop.heal-link";
        if (string.IsNullOrWhiteSpace(goldenEggRevealKey)) goldenEggRevealKey = "golden-egg.reveal";
        if (string.IsNullOrWhiteSpace(goldenEggRewardKey)) goldenEggRewardKey = "golden-egg.reward-sparkle";
    }
}

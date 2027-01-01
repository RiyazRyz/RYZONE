using UnityEngine;

/// <summary>
/// Animation-event bridge for creature and Avatar VFX.
/// Add this component to the animated character root and assign anchors in the Inspector.
/// Animation events trigger visuals only; they must never control combat or progression.
/// </summary>
[DisallowMultipleComponent]
public sealed class MysteryWorldsVfxAnimationEventRelay : MonoBehaviour
{
    [Header("Shared VFX Pool")]
    [SerializeField] private MysteryWorldsVfxPool vfxPool;

    [Header("Mirefang Effect Keys")]
    [SerializeField] private string chargeKey = "mirefang.tail-charge";
    [SerializeField] private string rippleKey = "mirefang.charge-ripple";
    [SerializeField] private string leftCurrentKey = "mirefang.left-current";
    [SerializeField] private string rightCurrentKey = "mirefang.right-current";
    [SerializeField] private string marshbreakerKey = "mirefang.marshbreaker-pulse";

    [Header("Creature Anchors")]
    [SerializeField] private Transform tailAnchor;
    [SerializeField] private Transform waterImpactAnchor;
    [SerializeField] private Transform leftCurrentAnchor;
    [SerializeField] private Transform rightCurrentAnchor;

    [Header("Fallback")]
    [SerializeField] private bool warnIfPoolMissing = true;

    // Add these exact function names as Animation Events to the authored clips.
    public void Vfx_TailCharge()
    {
        PlayAttached(chargeKey, tailAnchor);
        PlayAt(rippleKey, waterImpactAnchor);
    }

    public void Vfx_LeftCurrent()
    {
        PlayAttached(leftCurrentKey, leftCurrentAnchor != null ? leftCurrentAnchor : tailAnchor);
    }

    public void Vfx_RightCurrent()
    {
        PlayAttached(rightCurrentKey, rightCurrentAnchor != null ? rightCurrentAnchor : tailAnchor);
    }

    public void Vfx_MarshbreakerPulse()
    {
        PlayAt(marshbreakerKey, waterImpactAnchor);
    }

    private void PlayAttached(string key, Transform anchor)
    {
        if (!ValidatePool()) return;
        if (anchor == null)
        {
            Debug.LogWarning("MYSTERY WORLDS VFX: anchor missing for '" + key + "'. Visual skipped.", this);
            return;
        }
        vfxPool.PlayAttached(key, anchor);
    }

    private void PlayAt(string key, Transform anchor)
    {
        if (!ValidatePool()) return;
        if (anchor == null)
        {
            Debug.LogWarning("MYSTERY WORLDS VFX: world anchor missing for '" + key + "'. Visual skipped.", this);
            return;
        }
        vfxPool.PlayAt(key, anchor.position, anchor.rotation);
    }

    private bool ValidatePool()
    {
        if (vfxPool != null) return true;
        if (warnIfPoolMissing)
            Debug.LogWarning("MYSTERY WORLDS VFX: assign MysteryWorldsVfxPool. Animation and gameplay continue without VFX.", this);
        return false;
    }

    private void OnValidate()
    {
        if (string.IsNullOrWhiteSpace(chargeKey)) chargeKey = "mirefang.tail-charge";
        if (string.IsNullOrWhiteSpace(rippleKey)) rippleKey = "mirefang.charge-ripple";
        if (string.IsNullOrWhiteSpace(leftCurrentKey)) leftCurrentKey = "mirefang.left-current";
        if (string.IsNullOrWhiteSpace(rightCurrentKey)) rightCurrentKey = "mirefang.right-current";
        if (string.IsNullOrWhiteSpace(marshbreakerKey)) marshbreakerKey = "mirefang.marshbreaker-pulse";
    }
}

using UnityEngine;

/// <summary>
/// Base class for an actual MYSTERY WORLDS fantasy power behaviour.
/// Implement ActivatePower in a derived component for each original power.
/// </summary>
public abstract class MysteryWorldsPowerAbility : MonoBehaviour
{
    [SerializeField] private string powerId;
    [SerializeField] private string displayName;
    [SerializeField, Min(0f)] private float cooldownSeconds = 5f;

    private float nextReadyTime;

    public string PowerId => powerId;
    public string DisplayName => displayName;
    public float CooldownSeconds => cooldownSeconds;
    public bool IsReady => Time.time >= nextReadyTime;

    public bool TryActivate(GameObject user)
    {
        if (user == null || !isActiveAndEnabled || !IsReady) return false;
        if (!ActivatePower(user)) return false;
        nextReadyTime = Time.time + cooldownSeconds;
        return true;
    }

    /// <summary>Return true only when the power successfully activated.</summary>
    protected abstract bool ActivatePower(GameObject user);
}

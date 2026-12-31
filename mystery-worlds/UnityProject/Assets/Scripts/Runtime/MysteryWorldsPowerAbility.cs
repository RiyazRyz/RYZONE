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

    public string PowerId => string.IsNullOrWhiteSpace(powerId) ? GetType().Name : powerId;
    public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? GetType().Name.Replace("Power", "") : displayName;
    public float CooldownSeconds => cooldownSeconds;
    public bool IsReady => Time.time >= nextReadyTime;
    public float CooldownRemaining => Mathf.Max(0f, nextReadyTime - Time.time);
    public float CooldownProgress => cooldownSeconds <= 0f ? 1f : Mathf.Clamp01(1f - (CooldownRemaining / cooldownSeconds));

    public bool TryActivate(GameObject user)
    {
        if (user == null || !isActiveAndEnabled || !IsReady) return false;
        if (!ActivatePower(user)) return false;
        nextReadyTime = Time.time + cooldownSeconds;
        return true;
    }

    private void OnValidate()
    {
        if (string.IsNullOrWhiteSpace(powerId)) powerId = GetType().Name;
        if (string.IsNullOrWhiteSpace(displayName)) displayName = GetType().Name.Replace("Power", "");
    }

    /// <summary>Return true only when the power successfully activated.</summary>
    protected abstract bool ActivatePower(GameObject user);
}

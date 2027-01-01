using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Bridges the ordinary Level 1 Golden Egg reward presentation to progression.
/// A real reward provider must grant the configured in-game reward, then call
/// NotifyRewardGranted. This component never creates currency or cash rewards.
/// </summary>
[DisallowMultipleComponent]
public sealed class MysteryWorldsLevel1GoldenEggRuntime : MonoBehaviour
{
    [Header("Progression")]
    [SerializeField] private MysteryWorldsLevel1Progression progression;

    [Header("Reward Integration")]
    [SerializeField] private UnityEvent onGoldenEggUnlocked = new UnityEvent();
    [SerializeField] private UnityEvent onRewardGrantRequested = new UnityEvent();
    [SerializeField] private UnityEvent onLevel1Completed = new UnityEvent();
    [SerializeField] private UnityEvent onRewardRequestRejected = new UnityEvent();

    private bool rewardRequestPending;

    private void OnEnable()
    {
        if (progression == null)
        {
            Debug.LogError("MYSTERY WORLDS: Golden Egg runtime has no progression reference.", this);
            return;
        }

        progression.OnGoldenEggUnlocked.AddListener(HandleEggUnlocked);
        progression.OnGoldenEggRewardClaimed.AddListener(HandleRewardClaimed);

        if (progression.IsGoldenEggUnlocked)
            onGoldenEggUnlocked.Invoke();
        if (progression.IsLevel1Complete)
            onLevel1Completed.Invoke();
    }

    private void OnDisable()
    {
        if (progression != null)
        {
            progression.OnGoldenEggUnlocked.RemoveListener(HandleEggUnlocked);
            progression.OnGoldenEggRewardClaimed.RemoveListener(HandleRewardClaimed);
        }
        rewardRequestPending = false;
    }

    /// <summary>Call from the Golden Egg UI action after the egg has been unlocked.</summary>
    public bool RequestGoldenEggReward()
    {
        if (progression == null || !progression.IsGoldenEggUnlocked ||
            progression.IsGoldenEggRewardClaimed || rewardRequestPending)
        {
            onRewardRequestRejected.Invoke();
            return false;
        }

        rewardRequestPending = true;
        onRewardGrantRequested.Invoke();
        return true;
    }

    /// <summary>
    /// Call only after the ordinary in-game reward provider has actually granted the egg reward.
    /// Wire the reward provider's success event here, never its button-click or animation event.
    /// </summary>
    public bool NotifyRewardGranted()
    {
        if (progression == null || !rewardRequestPending)
        {
            onRewardRequestRejected.Invoke();
            return false;
        }

        if (!progression.ConfirmGoldenEggRewardGranted())
        {
            rewardRequestPending = false;
            onRewardRequestRejected.Invoke();
            return false;
        }

        rewardRequestPending = false;
        return true;
    }

    /// <summary>Use when the reward provider reports a failure so the player can retry.</summary>
    public void NotifyRewardGrantFailed()
    {
        rewardRequestPending = false;
    }

    private void HandleEggUnlocked()
    {
        rewardRequestPending = false;
        onGoldenEggUnlocked.Invoke();
    }

    private void HandleRewardClaimed()
    {
        rewardRequestPending = false;
        onLevel1Completed.Invoke();
    }

    private void Reset()
    {
        if (progression == null)
            progression = GetComponent<MysteryWorldsLevel1Progression>();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (progression == null)
            progression = GetComponent<MysteryWorldsLevel1Progression>();
    }
#endif
}

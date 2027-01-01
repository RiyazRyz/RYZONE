using System;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Three-life gameplay state for the player. Call RegisterAcceptedHit only from
/// the validated combat controller. Presentation should use a safe retreat or
/// crystal-rest state; this component contains no graphic defeat presentation.
/// Local state only: multiplayer authority must validate life changes server-side.
/// </summary>
[DisallowMultipleComponent]
public sealed class MysteryWorldsPlayerLives : MonoBehaviour
{
    public const int MaximumLives = 3;

    [Serializable] public sealed class LivesChangedEvent : UnityEvent<int, int> { }

    [Header("Current State")]
    [SerializeField, Range(0, MaximumLives)] private int currentLives = MaximumLives;

    [Header("Gameplay Events")]
    [SerializeField] private LivesChangedEvent onLivesChanged = new LivesChangedEvent();
    [SerializeField] private UnityEvent onPlayerNeedsRecovery = new UnityEvent();
    [SerializeField] private UnityEvent onPlayerAllLivesUsed = new UnityEvent();

    public int CurrentLives => currentLives;
    public UnityEvent OnPlayerNeedsRecovery => onPlayerNeedsRecovery;
    public UnityEvent OnPlayerAllLivesUsed => onPlayerAllLivesUsed;
    public bool CanContinue => currentLives > 0;
    public bool IsInvulnerable => Time.time < invulnerableUntil;

    private float invulnerableUntil;

    /// <summary>Grants a short, timed dodge window after a valid player dodge action.</summary>
    public void GrantInvulnerability(float durationSeconds)
    {
        if (currentLives <= 0 || durationSeconds <= 0f ||
            float.IsNaN(durationSeconds) || float.IsInfinity(durationSeconds)) return;
        float requestedUntil = Time.time + Mathf.Min(durationSeconds, 5f);
        if (float.IsNaN(requestedUntil) || float.IsInfinity(requestedUntil)) return;
        invulnerableUntil = Mathf.Max(invulnerableUntil, requestedUntil);
    }

    /// <summary>Consumes one life after a combat system has validated an incoming hit.</summary>
    public bool RegisterAcceptedHit()
    {
        // Central guard: every damage caller must respect the dodge/invulnerability window.
        if (currentLives <= 0 || IsInvulnerable) return false;

        currentLives = Mathf.Max(0, currentLives - 1);
        onLivesChanged.Invoke(currentLives, MaximumLives);

        if (currentLives == 0)
            onPlayerAllLivesUsed.Invoke();
        else
            onPlayerNeedsRecovery.Invoke();

        return true;
    }

    /// <summary>Restores one life through a validated in-game recovery action.</summary>
    public bool RestoreOneLife()
    {
        if (currentLives >= MaximumLives) return false;

        currentLives = Mathf.Min(MaximumLives, currentLives + 1);
        onLivesChanged.Invoke(currentLives, MaximumLives);
        return true;
    }

    /// <summary>Restores the player to the normal three-life starting state.</summary>
    public void RestoreAllLives()
    {
        if (currentLives == MaximumLives) return;

        currentLives = MaximumLives;
        onLivesChanged.Invoke(currentLives, MaximumLives);
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        currentLives = Mathf.Clamp(currentLives, 0, MaximumLives);
    }
#endif
}

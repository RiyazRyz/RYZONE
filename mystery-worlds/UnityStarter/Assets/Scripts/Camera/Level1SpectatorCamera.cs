using UnityEngine;

/// <summary>
/// Optional local spectator hand-off for Level 1.
/// Attach to the eliminated player's root and explicitly assign the shared
/// camera follow component plus eligible teammate vitals in the Inspector.
/// This is local prototype logic, not network-authoritative spectator state.
/// </summary>
[DisallowMultipleComponent]
public sealed class Level1SpectatorCamera : MonoBehaviour
{
    [Header("Spectator camera")]
    [SerializeField] private RiyzoneCameraFollow followCamera;

    [Header("Eligible teammates (explicit assignments only)")]
    [SerializeField] private FantasyBattleVitals[] teammateTargets = new FantasyBattleVitals[0];

    private FantasyBattleVitals ownVitals;
    private bool spectatorActive;
    private Transform currentTarget;

    public bool IsSpectating => spectatorActive;
    public bool HasSpectatorTarget => currentTarget != null;

    private void Awake()
    {
        ownVitals = GetComponent<FantasyBattleVitals>();
        if (ownVitals == null)
            ownVitals = GetComponentInParent<FantasyBattleVitals>();
    }

    private void OnEnable()
    {
        if (ownVitals == null)
        {
            ownVitals = GetComponent<FantasyBattleVitals>();
            if (ownVitals == null)
                ownVitals = GetComponentInParent<FantasyBattleVitals>();
        }

        if (ownVitals != null)
            ownVitals.Eliminated += HandleEliminated;

        // Supports enabling this component after the player was already eliminated.
        if (ownVitals != null && ownVitals.IsEliminated)
            BeginSpectating();
    }

    private void OnDisable()
    {
        if (ownVitals != null)
            ownVitals.Eliminated -= HandleEliminated;
    }

    private void HandleEliminated()
    {
        BeginSpectating();
    }

    private void BeginSpectating()
    {
        if (spectatorActive)
            return;

        spectatorActive = true;
        SelectNextActiveTeammate();
    }

    private void LateUpdate()
    {
        if (!spectatorActive)
            return;

        // A destroyed or newly eliminated target must not leave the camera
        // attached to an invalid player; choose the next explicitly assigned ally.
        FantasyBattleVitals targetVitals = FindVitalsForCurrentTarget();
        if (currentTarget == null || targetVitals == null || targetVitals.IsEliminated)
            SelectNextActiveTeammate();
    }

    private FantasyBattleVitals FindVitalsForCurrentTarget()
    {
        if (currentTarget == null || teammateTargets == null)
            return null;

        for (int i = 0; i < teammateTargets.Length; i++)
        {
            FantasyBattleVitals candidate = teammateTargets[i];
            if (candidate != null && candidate.transform == currentTarget)
                return candidate;
        }

        return null;
    }

    private void SelectNextActiveTeammate()
    {
        currentTarget = null;

        if (teammateTargets != null)
        {
            for (int i = 0; i < teammateTargets.Length; i++)
            {
                FantasyBattleVitals candidate = teammateTargets[i];
                if (candidate == null || candidate == ownVitals || candidate.IsEliminated)
                    continue;

                currentTarget = candidate.transform;
                break;
            }
        }

        if (followCamera != null)
            followCamera.SetTarget(currentTarget);
    }
}

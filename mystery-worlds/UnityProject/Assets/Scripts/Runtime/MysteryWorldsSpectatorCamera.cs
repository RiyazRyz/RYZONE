using UnityEngine;
using UnityEngine.Events;
using MysteryWorlds.Runtime;

/// <summary>
/// Follows a living Player/Ally teammate after the local player loses all three lives.
/// If no eligible teammate is alive, the camera remains on the eliminated player's
/// position so the player can still observe the encounter. No gameplay control is restored.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(MysteryWorldsPlayerLives))]
public sealed class MysteryWorldsSpectatorCamera : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MysteryWorldsPlayerLives playerLives;
    [SerializeField] private MysteryWorldsThirdPersonCamera cameraRig;

    [Header("Spectator feedback")]
    public UnityEvent<Transform> onSpectatorTargetChanged;
    public UnityEvent onSpectatingStarted;
    public UnityEvent onSpectatingEnded;

    private Transform currentSpectatorTarget;
    private bool isSpectating;

    public bool IsSpectating => isSpectating;
    public Transform CurrentSpectatorTarget => currentSpectatorTarget;

    private void Awake()
    {
        if (playerLives == null) playerLives = GetComponent<MysteryWorldsPlayerLives>();
        if (cameraRig == null) cameraRig = FindFirstObjectByType<MysteryWorldsThirdPersonCamera>();
    }

    private void OnEnable()
    {
        if (playerLives == null) playerLives = GetComponent<MysteryWorldsPlayerLives>();
        if (playerLives != null)
        {
            playerLives.onPlayerEliminated.AddListener(BeginSpectating);
            playerLives.onPlayerRespawned.AddListener(EndSpectating);
        }
    }

    private void OnDisable()
    {
        if (playerLives != null)
        {
            playerLives.onPlayerEliminated.RemoveListener(BeginSpectating);
            playerLives.onPlayerRespawned.RemoveListener(EndSpectating);
        }
    }

    private void Update()
    {
        if (!isSpectating) return;

        if (currentSpectatorTarget == null ||
            (currentSpectatorTarget != transform && !IsLivingPlayerSide(currentSpectatorTarget)))
            SelectSpectatorTarget();
    }

    public void BeginSpectating()
    {
        if (isSpectating) return;
        isSpectating = true;
        onSpectatingStarted?.Invoke();
        SelectSpectatorTarget();
    }

    public void EndSpectating()
    {
        if (!isSpectating) return;
        isSpectating = false;
        currentSpectatorTarget = transform;
        if (cameraRig != null) cameraRig.SetTarget(transform);
        onSpectatingEnded?.Invoke();
    }

    private void SelectSpectatorTarget()
    {
        MysteryWorldsCombatant[] candidates =
            FindObjectsByType<MysteryWorldsCombatant>(FindObjectsSortMode.None);

        MysteryWorldsCombatant nearest = null;
        float nearestDistance = float.MaxValue;

        for (int i = 0; i < candidates.Length; i++)
        {
            MysteryWorldsCombatant candidate = candidates[i];
            if (candidate == null || candidate.transform == transform ||
                !IsLivingPlayerSide(candidate.transform))
                continue;

            float distance = (candidate.transform.position - transform.position).sqrMagnitude;
            if (distance < nearestDistance)
            {
                nearest = candidate;
                nearestDistance = distance;
            }
        }

        // In solo play or when every teammate is out, retain a safe observation
        // target at the eliminated player's location rather than following an enemy.
        currentSpectatorTarget = nearest != null ? nearest.transform : transform;
        if (cameraRig != null) cameraRig.SetTarget(currentSpectatorTarget);
        onSpectatorTargetChanged?.Invoke(currentSpectatorTarget);
    }

    private static bool IsLivingPlayerSide(Transform candidateTransform)
    {
        if (candidateTransform == null) return false;
        MysteryWorldsCombatant combatant = candidateTransform.GetComponent<MysteryWorldsCombatant>();
        if (combatant == null) combatant = candidateTransform.GetComponentInParent<MysteryWorldsCombatant>();
        return combatant != null && combatant.IsAlive &&
            (combatant.Team == MysteryWorldsTeam.Player || combatant.Team == MysteryWorldsTeam.Ally);
    }
}

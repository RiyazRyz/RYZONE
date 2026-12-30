using UnityEngine;

/// <summary>
/// Detects solid obstacles ahead of the Veyrwing and gently reduces forward speed.
/// Attach to the Veyrwing root. Configure probe origin, radius, distance and obstacle layers.
/// This is a safety brake, not autonomous pathfinding or terrain avoidance.
/// </summary>
public sealed class VeyrwingObstacleAwareness : MonoBehaviour
{
    [Header("Forward Safety Probe")]
    [SerializeField] private Transform probeOrigin;
    [SerializeField, Min(0.1f)] private float probeDistance = 7f;
    [SerializeField, Min(0.05f)] private float probeRadius = 0.8f;
    [SerializeField] private LayerMask obstacleLayers = ~0;
    [SerializeField, Range(0.05f, 1f)] private float minimumSpeedFactor = 0.18f;
    [SerializeField, Min(0.1f)] private float responseSpeed = 4f;

    private float currentSpeedFactor = 1f;

    public bool ObstacleAhead { get; private set; }
    public float CurrentSpeedFactor => currentSpeedFactor;

    /// <summary>Returns a smoothed speed factor based on a sphere cast in the requested direction.</summary>
    public float GetSpeedFactor(Vector3 forward)
    {
        Vector3 origin = probeOrigin != null ? probeOrigin.position : transform.position + Vector3.up;
        Vector3 direction = forward.sqrMagnitude > 0.001f ? forward.normalized : transform.forward;
        bool hit = Physics.SphereCast(origin, probeRadius, direction, out RaycastHit info,
            probeDistance, obstacleLayers, QueryTriggerInteraction.Ignore);

        ObstacleAhead = hit;
        float target = 1f;
        if (hit)
        {
            float safeDistance = Mathf.Clamp01(info.distance / Mathf.Max(0.1f, probeDistance));
            target = Mathf.Lerp(minimumSpeedFactor, 1f, safeDistance);
        }

        currentSpeedFactor = Mathf.MoveTowards(currentSpeedFactor, target,
            responseSpeed * Time.deltaTime);
        return currentSpeedFactor;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Vector3 origin = probeOrigin != null ? probeOrigin.position : transform.position + Vector3.up;
        Gizmos.color = ObstacleAhead ? Color.red : Color.cyan;
        Gizmos.DrawWireSphere(origin + transform.forward * probeDistance, probeRadius);
        Gizmos.DrawLine(origin, origin + transform.forward * probeDistance);
    }
#endif
}

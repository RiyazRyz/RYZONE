using UnityEngine;

/// <summary>
/// Lightweight local follow behaviour for a companion creature.
/// This is movement scaffolding only; it does not provide creature AI or animation.
/// </summary>
[DisallowMultipleComponent]
public sealed class MatchCreatureFollowTarget : MonoBehaviour
{
    [SerializeField] private Vector3 followOffset = new Vector3(1.8f, 0f, -2.2f);
    [SerializeField, Min(0.01f)] private float positionSmoothTime = 0.22f;
    [SerializeField, Min(0.1f)] private float rotationSpeed = 7f;
    [SerializeField] private float stopDistance = 1.2f;
    [SerializeField] private float teleportDistance = 18f;

    private Transform target;
    private Vector3 velocity;

    public Transform Target => target;
    public float DistanceToTarget => target == null ? float.PositiveInfinity : Vector3.Distance(transform.position, target.position);
    public bool IsWithinComfortRange => target != null && DistanceToTarget <= Mathf.Max(stopDistance, 2.5f);

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        velocity = Vector3.zero;
    }

    public void ClearTarget()
    {
        target = null;
        velocity = Vector3.zero;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desired = target.TransformPoint(followOffset);
        Vector3 delta = desired - transform.position;
        if (delta.sqrMagnitude > teleportDistance * teleportDistance)
        {
            transform.position = desired;
            velocity = Vector3.zero;
        }
        else if (delta.sqrMagnitude > stopDistance * stopDistance)
        {
            transform.position = Vector3.SmoothDamp(
                transform.position, desired, ref velocity, positionSmoothTime);
        }

        Vector3 look = target.position - transform.position;
        look.y = 0f;
        if (look.sqrMagnitude > 0.001f)
        {
            Quaternion wanted = Quaternion.LookRotation(look.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(
                transform.rotation, wanted, rotationSpeed * Time.deltaTime);
        }
    }
}

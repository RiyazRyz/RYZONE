using UnityEngine;

/// <summary>
/// Smooth third-person orbit camera for MYSTERY WORLDS.
/// Attach to the gameplay Camera and assign the player root as Target.
/// Mobile look UI should call SetLookInput with drag deltas.
/// </summary>
[DisallowMultipleComponent]
public sealed class MysteryWorldsThirdPersonCamera : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 targetOffset = new Vector3(0f, 1.55f, 0f);

    [Header("Orbit")]
    [SerializeField, Min(0.5f)] private float distance = 4.8f;
    [SerializeField, Range(-20f, 35f)] private float minPitch = -12f;
    [SerializeField, Range(20f, 85f)] private float maxPitch = 68f;
    [SerializeField] private float pitch = 18f;
    [SerializeField] private float yawSensitivity = 0.16f;
    [SerializeField] private float pitchSensitivity = 0.14f;
    [SerializeField, Min(0.1f)] private float followSmoothTime = 0.075f;
    [SerializeField, Min(0.1f)] private float rotationSmooth = 18f;

    [Header("Collision")]
    [SerializeField, Min(0.05f)] private float collisionRadius = 0.22f;
    [SerializeField, Min(0f)] private float collisionPadding = 0.12f;
    [SerializeField] private LayerMask collisionLayers = ~0;

    private Vector2 lookInput;
    private float yaw;
    private Vector3 followVelocity;
    private bool initialized;
    // Reused buffer avoids per-frame allocations on mobile.
    private readonly RaycastHit[] collisionHits = new RaycastHit[16];

    /// <summary>Pass touch drag delta from the mobile look area.</summary>
    public void SetLookInput(Vector2 dragDelta)
    {
        lookInput += dragDelta;
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        initialized = false;
    }

    private void OnEnable()
    {
        yaw = transform.eulerAngles.y;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        yaw += lookInput.x * yawSensitivity;
        pitch = Mathf.Clamp(pitch - lookInput.y * pitchSensitivity, minPitch, maxPitch);
        lookInput = Vector2.zero;

        Quaternion orbit = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focus = target.position + targetOffset;
        Vector3 desiredPosition = focus - orbit * Vector3.forward * distance;

        Vector3 toCamera = desiredPosition - focus;
        float desiredDistance = toCamera.magnitude;
        if (desiredDistance > 0.001f)
        {
            int hitCount = Physics.SphereCastNonAlloc(
                focus, collisionRadius, toCamera.normalized, collisionHits,
                desiredDistance, collisionLayers, QueryTriggerInteraction.Ignore);

            // The cast can overlap the player's own capsule or child colliders.
            // Ignore the target hierarchy and use the nearest real world obstacle.
            float nearestDistance = float.MaxValue;
            for (int i = 0; i < hitCount; i++)
            {
                Collider hitCollider = collisionHits[i].collider;
                if (hitCollider == null) continue;
                Transform hitTransform = hitCollider.transform;
                if (hitTransform == target || hitTransform.IsChildOf(target)) continue;
                if (collisionHits[i].distance < nearestDistance)
                    nearestDistance = collisionHits[i].distance;
            }

            if (nearestDistance < float.MaxValue)
            {
                desiredPosition = focus + toCamera.normalized *
                    Mathf.Max(0.15f, nearestDistance - collisionPadding);
            }
        }

        if (!initialized)
        {
            transform.position = desiredPosition;
            transform.rotation = Quaternion.LookRotation(focus - desiredPosition, Vector3.up);
            initialized = true;
            return;
        }

        transform.position = Vector3.SmoothDamp(
            transform.position, desiredPosition, ref followVelocity, followSmoothTime);

        Quaternion desiredRotation = Quaternion.LookRotation(
            focus - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(
            transform.rotation, desiredRotation, rotationSmooth * Time.deltaTime);
    }
}

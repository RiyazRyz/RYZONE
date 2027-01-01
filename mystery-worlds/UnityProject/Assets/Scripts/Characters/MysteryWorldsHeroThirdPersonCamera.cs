using UnityEngine;

namespace MysteryWorlds.Characters
{
    /// <summary>
    /// Lightweight third-person follow camera with orbit input and sphere-cast collision protection.
    /// Feed look input from a mobile drag area; this component does not create UI or read touch input.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MysteryWorldsHeroThirdPersonCamera : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform followTarget;
        [SerializeField] private Vector3 targetOffset = new Vector3(0f, 1.45f, 0f);

        [Header("Orbit")]
        [SerializeField, Min(0.5f)] private float distance = 4.2f;
        [SerializeField, Range(-20f, 35f)] private float minimumPitch = -12f;
        [SerializeField, Range(20f, 85f)] private float maximumPitch = 68f;
        [SerializeField] private float startingPitch = 14f;
        [SerializeField, Min(0f)] private float lookSensitivity = 0.16f;
        [SerializeField] private bool invertLookY;

        [Header("Smoothing")]
        [SerializeField, Min(0f)] private float positionSmoothTime = 0.075f;
        [SerializeField, Min(0f)] private float rotationLerpSpeed = 18f;

        [Header("Collision")]
        [SerializeField] private LayerMask collisionMask = ~0;
        [SerializeField, Min(0.01f)] private float collisionRadius = 0.22f;
        [SerializeField, Min(0f)] private float collisionPadding = 0.08f;
        [SerializeField, Min(0f)] private float collisionReturnSpeed = 8f;

        private float yaw;
        private float pitch;
        private float currentDistance;
        private float positionVelocity;
        private Vector3 positionSmoothVelocity;
        private bool initialized;

        public Transform FollowTarget { get { return followTarget; } }

        private void OnEnable()
        {
            pitch = Mathf.Clamp(startingPitch, minimumPitch, maximumPitch);
            currentDistance = distance;
            initialized = false;
        }

        /// <summary>Assign or replace the followed Hero transform at runtime.</summary>
        public void SetFollowTarget(Transform target)
        {
            followTarget = target;
            initialized = false;
        }

        /// <summary>Feed normalized mobile look-drag delta; X orbits, Y adjusts pitch.</summary>
        public void AddLookInput(Vector2 delta)
        {
            float ySign = invertLookY ? 1f : -1f;
            yaw += delta.x * lookSensitivity;
            pitch = Mathf.Clamp(
                pitch + delta.y * lookSensitivity * ySign,
                minimumPitch,
                maximumPitch);
        }

        public void SetLookSensitivity(float value)
        {
            lookSensitivity = Mathf.Max(0f, value);
        }

        private void LateUpdate()
        {
            if (followTarget == null)
                return;

            Vector3 pivot = followTarget.position + targetOffset;
            Quaternion orbitRotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 desiredDirection = orbitRotation * Vector3.back;
            float desiredDistance = Mathf.Max(0.5f, distance);

            if (Physics.SphereCast(
                pivot,
                collisionRadius,
                desiredDirection,
                out RaycastHit hit,
                desiredDistance,
                collisionMask,
                QueryTriggerInteraction.Ignore))
            {
                desiredDistance = Mathf.Clamp(
                    hit.distance - collisionPadding,
                    0.35f,
                    desiredDistance);
            }

            if (!initialized)
            {
                currentDistance = desiredDistance;
                transform.position = pivot + desiredDirection * currentDistance;
                transform.rotation = Quaternion.LookRotation(pivot - transform.position, Vector3.up);
                initialized = true;
                return;
            }

            if (desiredDistance < currentDistance)
                currentDistance = desiredDistance;
            else
                currentDistance = Mathf.MoveTowards(
                    currentDistance,
                    desiredDistance,
                    collisionReturnSpeed * Time.deltaTime);

            Vector3 desiredPosition = pivot + desiredDirection * currentDistance;
            transform.position = Vector3.SmoothDamp(
                transform.position,
                desiredPosition,
                ref positionSmoothVelocity,
                positionSmoothTime);

            Quaternion desiredRotation = Quaternion.LookRotation(
                pivot - transform.position,
                Vector3.up);
            float rotationBlend = 1f - Mathf.Exp(-rotationLerpSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                desiredRotation,
                rotationBlend);
        }
    }
}

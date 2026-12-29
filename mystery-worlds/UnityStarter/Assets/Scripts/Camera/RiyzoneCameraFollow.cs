using UnityEngine;

/// <summary>
/// Smooth third-person follow camera for the first RIYZONE prototype.
/// Place this on the Main Camera and assign the player as target.
/// </summary>
public sealed class RiyzoneCameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 3.2f, -5.5f);
    [SerializeField, Min(0.01f)] private float positionSmoothTime = 0.12f;
    [SerializeField, Min(0f)] private float lookHeight = 1.5f;
    [SerializeField, Min(0f)] private float rotationSharpness = 10f;

    private Vector3 positionVelocity;

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.TransformPoint(offset);
        transform.position = Vector3.SmoothDamp(
            transform.position, desiredPosition, ref positionVelocity, positionSmoothTime);

        Vector3 lookPoint = target.position + Vector3.up * lookHeight;
        Vector3 lookDirection = lookPoint - transform.position;
        if (lookDirection.sqrMagnitude > 0.001f)
        {
            Quaternion desiredRotation = Quaternion.LookRotation(lookDirection, Vector3.up);
            transform.rotation = Quaternion.Slerp(
                transform.rotation, desiredRotation, rotationSharpness * Time.deltaTime);
        }
    }

    public void SetTarget(Transform newTarget) => target = newTarget;
}

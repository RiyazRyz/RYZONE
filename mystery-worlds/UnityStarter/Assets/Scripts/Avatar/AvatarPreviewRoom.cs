using System;
using UnityEngine;

/// <summary>
/// MYSTERY WORLDS avatar preview room prototype.
/// Rotates a preview model, adjusts a preview camera distance, and exposes
/// approve/cancel actions. A scene, camera, lighting, UI controls, and
/// integration with the avatar/outfit systems must be configured in Unity.
/// </summary>
public class AvatarPreviewRoom : MonoBehaviour
{
    [Header("Preview references")]
    [SerializeField] private Transform avatarModel;
    [SerializeField] private Camera previewCamera;
    [SerializeField] private Transform cameraLookTarget;

    [Header("Rotation")]
    [SerializeField] private float rotationDegreesPerSecond = 90f;

    [Header("Camera zoom")]
    [SerializeField] private float zoomSpeed = 2f;
    [SerializeField] private float minCameraDistance = 2f;
    [SerializeField] private float maxCameraDistance = 6f;

    private float currentCameraDistance;
    private bool previewActive;

    public event Action PreviewApproved;
    public event Action PreviewCancelled;

    public bool PreviewActive => previewActive;

    private void Awake()
    {
        if (previewCamera != null && cameraLookTarget != null)
        {
            currentCameraDistance = Vector3.Distance(
                previewCamera.transform.position,
                cameraLookTarget.position);
        }
    }

    public void BeginPreview(Transform model)
    {
        if (model == null) return;

        avatarModel = model;
        previewActive = true;
    }

    /// <summary>Rotate the avatar by a horizontal drag delta supplied by the UI.</summary>
    public void RotateBy(float horizontalDelta)
    {
        if (!previewActive || avatarModel == null) return;

        avatarModel.Rotate(
            Vector3.up,
            -horizontalDelta * rotationDegreesPerSecond * Time.deltaTime,
            Space.World);
    }

    /// <summary>Rotate continuously while a left/right preview control is held.</summary>
    public void RotateDirection(float direction)
    {
        if (!previewActive || avatarModel == null) return;

        float clampedDirection = Mathf.Clamp(direction, -1f, 1f);
        avatarModel.Rotate(
            Vector3.up,
            clampedDirection * rotationDegreesPerSecond * Time.deltaTime,
            Space.World);
    }

    /// <summary>Positive input zooms in; negative input zooms out.</summary>
    public void AdjustZoom(float zoomInput)
    {
        if (!previewActive || previewCamera == null || cameraLookTarget == null)
            return;

        currentCameraDistance = Mathf.Clamp(
            currentCameraDistance - zoomInput * zoomSpeed,
            minCameraDistance,
            maxCameraDistance);

        Vector3 direction =
            (previewCamera.transform.position - cameraLookTarget.position).normalized;

        if (direction.sqrMagnitude < 0.001f)
            direction = Vector3.back;

        previewCamera.transform.position =
            cameraLookTarget.position + direction * currentCameraDistance;
    }

    public void ApprovePreview()
    {
        if (!previewActive || avatarModel == null) return;

        previewActive = false;
        PreviewApproved?.Invoke();
    }

    public void CancelPreview()
    {
        if (!previewActive) return;

        previewActive = false;
        PreviewCancelled?.Invoke();
    }
}

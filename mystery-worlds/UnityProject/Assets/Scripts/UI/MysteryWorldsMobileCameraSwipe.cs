using UnityEngine;
using UnityEngine.EventSystems;

namespace MysteryWorlds.Characters
{
    /// <summary>
    /// Attach to a right-side transparent UI drag panel to orbit the third-person camera.
    /// Keep this panel separate from the movement joystick and action buttons.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MysteryWorldsMobileCameraSwipe : MonoBehaviour,
        IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [Header("Reference")]
        [SerializeField] private MysteryWorldsHeroThirdPersonCamera targetCamera;

        [Header("Touch")]
        [SerializeField, Min(1f)] private float referenceScreenHeight = 1080f;
        [SerializeField, Range(0.1f, 3f)] private float sensitivityMultiplier = 1f;
        [SerializeField] private bool requireRightHalfOfScreen = true;

        private int activePointerId = int.MinValue;
        private Vector2 previousPosition;

        private void Awake()
        {
            if (targetCamera == null)
                targetCamera = Camera.main != null
                    ? Camera.main.GetComponent<MysteryWorldsHeroThirdPersonCamera>()
                    : null;

            if (targetCamera == null)
            {
                Debug.LogWarning("Camera swipe needs a Hero Third Person Camera reference.", this);
                enabled = false;
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (activePointerId != int.MinValue)
                return;

            if (requireRightHalfOfScreen && eventData.position.x < Screen.width * 0.5f)
                return;

            activePointerId = eventData.pointerId;
            previousPosition = eventData.position;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.pointerId != activePointerId || targetCamera == null)
                return;

            Vector2 currentPosition = eventData.position;
            Vector2 pixelDelta = currentPosition - previousPosition;
            previousPosition = currentPosition;

            float scale = referenceScreenHeight / Mathf.Max(1f, Screen.height);
            targetCamera.AddLookInput(pixelDelta * (scale * sensitivityMultiplier));
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId == activePointerId)
                activePointerId = int.MinValue;
        }

        private void OnDisable()
        {
            activePointerId = int.MinValue;
        }
    }
}

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MysteryWorlds.Characters
{
    /// <summary>
    /// UI virtual joystick adapter for touch and mouse pointer events.
    /// Attach to a UI joystick background under a Canvas with an EventSystem.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MysteryWorldsMobileVirtualJoystick :
        MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [Header("References")]
        [SerializeField] private RectTransform joystickArea;
        [SerializeField] private RectTransform handle;
        [SerializeField] private MysteryWorldsHeroCharacterMotor characterMotor;

        [Header("Input")]
        [SerializeField, Range(0.1f, 1f)] private float handleRange = 0.72f;
        [SerializeField, Min(0f)] private float deadZone = 0.08f;
        [SerializeField] private bool invertY;

        private Vector2 input;
        private int activePointerId = int.MinValue;

        public Vector2 Value { get { return input; } }

        private void Reset()
        {
            joystickArea = transform as RectTransform;
            if (handle == null && transform.childCount > 0)
                handle = transform.GetChild(0) as RectTransform;
        }

        private void Awake()
        {
            if (joystickArea == null)
                joystickArea = transform as RectTransform;

            if (joystickArea == null || handle == null || characterMotor == null)
            {
                Debug.LogWarning(
                    "Mobile joystick needs its RectTransform area, handle, and Hero Character Motor assigned.",
                    this);
                enabled = false;
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (activePointerId != int.MinValue && activePointerId != eventData.pointerId)
                return;

            activePointerId = eventData.pointerId;
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (activePointerId != eventData.pointerId || joystickArea == null)
                return;

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                joystickArea, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
                return;

            Rect rect = joystickArea.rect;
            float radiusX = Mathf.Max(1f, rect.width * 0.5f);
            float radiusY = Mathf.Max(1f, rect.height * 0.5f);
            Vector2 normalized = new Vector2(localPoint.x / radiusX, localPoint.y / radiusY);
            input = Vector2.ClampMagnitude(normalized, 1f);

            if (input.magnitude < deadZone)
                input = Vector2.zero;

            if (invertY)
                input.y = -input.y;

            handle.anchoredPosition = new Vector2(
                input.x * radiusX * handleRange,
                input.y * radiusY * handleRange);

            characterMotor.SetMoveInput(input);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (activePointerId != eventData.pointerId)
                return;

            activePointerId = int.MinValue;
            ResetInput();
        }

        private void OnDisable()
        {
            activePointerId = int.MinValue;
            ResetInput();
        }

        private void ResetInput()
        {
            input = Vector2.zero;
            if (handle != null)
                handle.anchoredPosition = Vector2.zero;
            if (characterMotor != null)
                characterMotor.SetMoveInput(Vector2.zero);
        }
    }
}

using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Pointer-driven touch surface used by the generated mobile HUD.</summary>
public sealed class MysteryWorldsTouchControlSurface : MonoBehaviour,
    IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    public enum ControlType { Move, Look, Jump, Run, PowerOne, PowerTwo, PowerThree, Heal }

    [SerializeField] private ControlType controlType;
    private MysteryWorldsThirdPersonController movement;
    private MysteryWorldsThirdPersonCamera orbitCamera;
    private MysteryWorldsFantasyPowerSlots powerSlots;
    private MysteryWorldsTeammateHealing teammateHealing;
    private RectTransform area;
    private RectTransform knob;
    private int activePointerId = int.MinValue;
    private const float JoystickRadius = 72f;

    public void Configure(ControlType type, MysteryWorldsThirdPersonController player,
        MysteryWorldsThirdPersonCamera cameraRig, RectTransform rect, RectTransform joystickKnob)
    {
        controlType = type;
        movement = player;
        orbitCamera = cameraRig;
        area = rect;
        knob = joystickKnob;
    }

    public void SetJoystickKnob(RectTransform joystickKnob) { knob = joystickKnob; }
    public void SetPowerSlots(MysteryWorldsFantasyPowerSlots slots) { powerSlots = slots; }
    public void SetTeammateHealing(MysteryWorldsTeammateHealing healing) { teammateHealing = healing; }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (activePointerId != int.MinValue && activePointerId != eventData.pointerId) return;
        activePointerId = eventData.pointerId;
        if (controlType == ControlType.Jump && movement != null) movement.RequestJump();
        if (controlType == ControlType.Run && movement != null) movement.SetRunInput(true);
        if (controlType == ControlType.PowerOne && powerSlots != null) powerSlots.CastSlot(0, null);
        if (controlType == ControlType.PowerTwo && powerSlots != null) powerSlots.CastSlot(1, null);
        if (controlType == ControlType.PowerThree && powerSlots != null) powerSlots.CastSlot(2, null);
        if (controlType == ControlType.Heal && teammateHealing != null) teammateHealing.TryHealNearestTeammate();
        if (controlType == ControlType.Move) UpdateJoystick(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.pointerId != activePointerId) return;
        if (controlType == ControlType.Move) UpdateJoystick(eventData);
        if (controlType == ControlType.Look && orbitCamera != null)
            orbitCamera.SetLookInput(eventData.delta);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.pointerId != activePointerId) return;
        if (controlType == ControlType.Move && movement != null) movement.SetMoveInput(Vector2.zero);
        if (controlType == ControlType.Move && knob != null) knob.anchoredPosition = Vector2.zero;
        if (controlType == ControlType.Run && movement != null) movement.SetRunInput(false);
        activePointerId = int.MinValue;
    }

    private void UpdateJoystick(PointerEventData eventData)
    {
        if (area == null || movement == null) return;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            area, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
            return;

        Vector2 clamped = Vector2.ClampMagnitude(localPoint, JoystickRadius);
        movement.SetMoveInput(clamped / JoystickRadius);
        if (knob != null) knob.anchoredPosition = clamped;
    }

    private void OnDisable()
    {
        if (movement != null)
        {
            if (controlType == ControlType.Move) movement.SetMoveInput(Vector2.zero);
            if (controlType == ControlType.Run) movement.SetRunInput(false);
        }
        activePointerId = int.MinValue;
    }
}


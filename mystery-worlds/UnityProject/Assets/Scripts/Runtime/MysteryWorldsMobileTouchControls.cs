using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Runtime-generated landscape touch controls for MYSTERY WORLDS.
/// Attach to the player root. Uses the existing movement and orbit camera scripts.
/// </summary>
[DisallowMultipleComponent]
public sealed class MysteryWorldsMobileTouchControls : MonoBehaviour
{
    [SerializeField] private MysteryWorldsThirdPersonController movement;
    [SerializeField] private MysteryWorldsThirdPersonCamera orbitCamera;

    private Canvas canvas;
    private Font builtInFont;

    private void Awake()
    {
        if (movement == null) movement = GetComponent<MysteryWorldsThirdPersonController>();
        if (orbitCamera == null) orbitCamera = FindFirstObjectByType<MysteryWorldsThirdPersonCamera>();
    }

    private void Start()
    {
        if (movement == null || orbitCamera == null)
        {
            Debug.LogWarning("MYSTERY WORLDS touch controls need a player controller and third-person camera.");
            enabled = false;
            return;
        }

        EnsureEventSystem();
        BuildCanvas();
    }

    private void OnDestroy()
    {
        if (canvas != null) Destroy(canvas.gameObject);
        if (movement != null) movement.SetMoveInput(Vector2.zero);
        if (movement != null) movement.SetRunInput(false);
    }

    private void EnsureEventSystem()
    {
        if (FindFirstObjectByType<EventSystem>() != null) return;

        var eventSystemObject = new GameObject("MYSTERY WORLDS EventSystem");
        DontDestroyOnLoad(eventSystemObject);
        eventSystemObject.AddComponent<EventSystem>();
        eventSystemObject.AddComponent<StandaloneInputModule>();
    }

    private void BuildCanvas()
    {
        var canvasObject = new GameObject("MYSTERY WORLDS Mobile Controls");
        canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;
        canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObject.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1920f, 1080f);
        canvasObject.GetComponent<CanvasScaler>().matchWidthOrHeight = 0.5f;
        canvasObject.AddComponent<GraphicRaycaster>();

        RectTransform joystickBase = CreatePanel("Move Joystick", canvas.transform,
            new Vector2(0.12f, 0.19f), new Vector2(0.17f, 0.25f),
            new Vector2(190f, 190f), new Color(0.05f, 0.08f, 0.10f, 0.48f));
        Image joystickBaseImage = joystickBase.GetComponent<Image>();
        var joystick = joystickBase.gameObject.AddComponent<MysteryWorldsTouchControlSurface>();
        joystick.Configure(MysteryWorldsTouchControlSurface.ControlType.Move, movement, orbitCamera, joystickBase, null);

        RectTransform joystickKnob = CreatePanel("Joystick Knob", joystickBase,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(78f, 78f), new Color(0.80f, 0.86f, 0.88f, 0.78f));
        joystickKnob.SetAsLastSibling();
        joystick.SetJoystickKnob(joystickKnob);

        RectTransform lookArea = CreatePanel("Camera Look Area", canvas.transform,
            new Vector2(0.58f, 0.18f), new Vector2(0.98f, 0.91f),
            Vector2.zero, new Color(0f, 0f, 0f, 0f));
        lookArea.GetComponent<Image>().raycastTarget = true;
        var look = lookArea.gameObject.AddComponent<MysteryWorldsTouchControlSurface>();
        look.Configure(MysteryWorldsTouchControlSurface.ControlType.Look, movement, orbitCamera, lookArea, null);

        RectTransform jump = CreateButton("JUMP", canvas.transform,
            new Vector2(0.91f, 0.18f), new Vector2(0.91f, 0.18f), new Vector2(128f, 128f));
        var jumpSurface = jump.gameObject.AddComponent<MysteryWorldsTouchControlSurface>();
        jumpSurface.Configure(MysteryWorldsTouchControlSurface.ControlType.Jump, movement, orbitCamera, jump, null);

        RectTransform run = CreateButton("RUN", canvas.transform,
            new Vector2(0.78f, 0.16f), new Vector2(0.78f, 0.16f), new Vector2(112f, 112f));
        var runSurface = run.gameObject.AddComponent<MysteryWorldsTouchControlSurface>();
        runSurface.Configure(MysteryWorldsTouchControlSurface.ControlType.Run, movement, orbitCamera, run, null);
    }

    private RectTransform CreatePanel(string objectName, Transform parent, Vector2 anchorMin,
        Vector2 anchorMax, Vector2 size, Color color)
    {
        var go = new GameObject(objectName, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = Vector2.zero;
        go.GetComponent<Image>().color = color;
        return rect;
    }

    private RectTransform CreateButton(string label, Transform parent, Vector2 anchor,
        Vector2 position, Vector2 size)
    {
        RectTransform rect = CreatePanel(label + " Button", parent, anchor, anchor, size,
            new Color(0.08f, 0.12f, 0.14f, 0.68f));
        var textObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(rect, false);
        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
        Text text = textObject.GetComponent<Text>();
        text.text = label;
        text.alignment = TextAnchor.MiddleCenter;
        text.fontSize = 30;
        text.fontStyle = FontStyle.Bold;
        text.color = Color.white;
        text.raycastTarget = false;
        if (builtInFont == null) builtInFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.font = builtInFont;
        return rect;
    }
}

/// <summary>Pointer-driven touch surface used by the generated mobile HUD.</summary>
public sealed class MysteryWorldsTouchControlSurface : MonoBehaviour,
    IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    public enum ControlType { Move, Look, Jump, Run }

    [SerializeField] private ControlType controlType;
    private MysteryWorldsThirdPersonController movement;
    private MysteryWorldsThirdPersonCamera orbitCamera;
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

    public void OnPointerDown(PointerEventData eventData)
    {
        if (activePointerId != int.MinValue && activePointerId != eventData.pointerId) return;
        activePointerId = eventData.pointerId;
        if (controlType == ControlType.Jump && movement != null) movement.RequestJump();
        if (controlType == ControlType.Run && movement != null) movement.SetRunInput(true);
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

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Creates a simple touch HUD at runtime for the MYSTERY WORLDS prototype.</summary>
public sealed class MobileControlUI : MonoBehaviour
{
    [SerializeField] private RiyzoneController player;
    [SerializeField] private bool showInEditor = false;

    private void Awake()
    {
#if UNITY_EDITOR
        if (!showInEditor) return;
#endif
        if (player == null) player = FindObjectOfType<RiyzoneController>();
        if (player == null) { Debug.LogWarning("MobileControlUI: no RiyzoneController found."); return; }

        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("Mobile EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }

        GameObject canvasObject = new GameObject("Mobile Controls Canvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;
        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObject.AddComponent<GraphicRaycaster>();

        RectTransform joystick = MakePanel(canvas.transform, "Joystick Base",
            new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(190f, 190f),
            new Vector2(150f, 150f), new Color(0.08f, 0.12f, 0.18f, 0.55f));
        RectTransform knob = MakePanel(joystick, "Joystick Handle",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(90f, 90f),
            Vector2.zero, new Color(0.35f, 0.68f, 1f, 0.8f));
        MobileJoystickPad pad = joystick.gameObject.AddComponent<MobileJoystickPad>();
        pad.Initialize(player, joystick, knob, 75f);
        joystick.gameObject.AddComponent<MobileControlLayoutEditor>();

        CreateActionButton(canvas.transform, "RUN", new Vector2(1f, 0f),
            new Vector2(-300f, 150f), new Vector2(145f, 110f), player, false);
        CreateActionButton(canvas.transform, "JUMP", new Vector2(1f, 0f),
            new Vector2(-145f, 245f), new Vector2(145f, 145f), player, true);
        CreateInteractButton(canvas.transform);
        CreateLayoutButton(canvas.transform);
    }

    private static void CreateActionButton(Transform parent, string label, Vector2 anchor,
        Vector2 offset, Vector2 size, RiyzoneController controller, bool jump)
    {
        RectTransform rect = MakePanel(parent, label + " Button", anchor, anchor, size, offset,
            new Color(0.08f, 0.25f, 0.48f, 0.72f));
        GameObject textObject = new GameObject("Label");
        textObject.transform.SetParent(rect, false);
        RectTransform textRect = textObject.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero; textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero; textRect.offsetMax = Vector2.zero;
        Text text = textObject.AddComponent<Text>();
        text.text = label; text.alignment = TextAnchor.MiddleCenter;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 30; text.color = Color.white;
        rect.gameObject.AddComponent<MobileActionButton>().Initialize(controller, jump);
        rect.gameObject.AddComponent<MobileControlLayoutEditor>();
    }

    private static void CreateInteractButton(Transform parent)
    {
        RectTransform rect = MakePanel(parent, "Interact Button",
            new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(175f, 90f),
            new Vector2(-165f, 85f), new Color(0.05f, 0.48f, 0.62f, 0.82f));
        GameObject textObject = new GameObject("Label");
        textObject.transform.SetParent(rect, false);
        RectTransform textRect = textObject.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero; textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero; textRect.offsetMax = Vector2.zero;
        Text label = textObject.AddComponent<Text>();
        label.text = "INTERACT"; label.alignment = TextAnchor.MiddleCenter;
        label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        label.fontSize = 24; label.color = Color.white;
        rect.gameObject.AddComponent<MobileRuneInteractButton>();
    }

    private static void CreateLayoutButton(Transform parent)
    {
        RectTransform rect = MakePanel(parent, "Control Layout Edit Button",
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(150f, 64f),
            new Vector2(-105f, -55f), new Color(0.08f, 0.25f, 0.48f, 0.82f));
        GameObject textObject = new GameObject("Label");
        textObject.transform.SetParent(rect, false);
        RectTransform textRect = textObject.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero; textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero; textRect.offsetMax = Vector2.zero;
        Text label = textObject.AddComponent<Text>();
        label.text = "EDIT"; label.alignment = TextAnchor.MiddleCenter;
        label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        label.fontSize = 26; label.color = Color.white;
        Button button = rect.gameObject.AddComponent<Button>();
        button.onClick.AddListener(() => MobileControlLayoutEditor.ToggleEditing(label));
    }

    private static RectTransform MakePanel(Transform parent, string objectName,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 size, Vector2 offset, Color color)
    {
        GameObject go = new GameObject(objectName);
        go.transform.SetParent(parent, false);
        RectTransform rect = go.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin; rect.anchorMax = anchorMax;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size; rect.anchoredPosition = offset;
        Image image = go.AddComponent<Image>();
        image.color = color;
        return rect;
    }
}

public sealed class MobileJoystickPad : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    private RiyzoneController player;
    private RectTransform baseRect;
    private RectTransform handle;
    private float radius;

    public void Initialize(RiyzoneController controller, RectTransform pad, RectTransform knob, float movementRadius)
    { player = controller; baseRect = pad; handle = knob; radius = movementRadius; }

    public void OnPointerDown(PointerEventData eventData) => OnDrag(eventData);

    public void OnDrag(PointerEventData eventData)
    {
        if (MobileControlLayoutEditor.IsEditing || player == null || baseRect == null) return;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            baseRect, eventData.position, eventData.pressEventCamera, out Vector2 local)) return;
        Vector2 input = Vector2.ClampMagnitude(local / radius, 1f);
        handle.anchoredPosition = input * radius;
        player.SetMoveInput(input);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (handle != null) handle.anchoredPosition = Vector2.zero;
        if (player != null) player.SetMoveInput(Vector2.zero);
    }
}

public sealed class MobileActionButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
{
    private RiyzoneController player;
    private bool jump;

    public void Initialize(RiyzoneController controller, bool isJump)
    { player = controller; jump = isJump; }

    public void OnPointerDown(PointerEventData eventData)
    { if (!MobileControlLayoutEditor.IsEditing && !jump && player != null) player.SetRunHeld(true); }

    public void OnPointerUp(PointerEventData eventData)
    { if (!jump && player != null) player.SetRunHeld(false); }

    public void OnPointerClick(PointerEventData eventData)
    { if (!MobileControlLayoutEditor.IsEditing && jump && player != null) player.JumpPressed(); }
}


/// <summary>Mobile interaction bridge for nearby world puzzles and collectibles.</summary>
public sealed class MobileRuneInteractButton : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        if (MobileControlLayoutEditor.IsEditing) return;
        VeyrwingBondingBehaviour veyrwing = FindObjectOfType<VeyrwingBondingBehaviour>();
        if (veyrwing != null && veyrwing.TryBond()) return;
        OrderedCrystalTrial orderedTrial = FindObjectOfType<OrderedCrystalTrial>();
        if (orderedTrial != null) orderedTrial.TryInteract();

        FourRunePillarsPuzzle puzzle = FindObjectOfType<FourRunePillarsPuzzle>();
        if (puzzle != null) puzzle.TryActivateNearestPillar();

        AncientCrystalRelicCollectible relic = FindObjectOfType<AncientCrystalRelicCollectible>();
        if (relic != null) relic.TryCollect();

        CrystalRewardExitPortal portal = FindObjectOfType<CrystalRewardExitPortal>();
        if (portal != null) portal.TryEnterPortal();

        CrystalHeartMysteryTrial trial = FindObjectOfType<CrystalHeartMysteryTrial>();
        if (trial != null) trial.TryActivateNearestMemoryNode();

        CrystalHeartExitPortal heartExit = FindObjectOfType<CrystalHeartExitPortal>();
        if (heartExit != null) heartExit.TryEnter();
    }
}

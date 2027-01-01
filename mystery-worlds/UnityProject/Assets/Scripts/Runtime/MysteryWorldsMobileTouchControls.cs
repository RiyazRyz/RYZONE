using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using MysteryWorlds.Runtime;

/// <summary>
/// Runtime-generated landscape touch controls for MYSTERY WORLDS.
/// Attach to the player root. Uses the existing movement and orbit camera scripts.
/// </summary>
[DisallowMultipleComponent]
public sealed class MysteryWorldsMobileTouchControls : MonoBehaviour
{
    [SerializeField] private MysteryWorldsThirdPersonController movement;
    [SerializeField] private MysteryWorldsThirdPersonCamera orbitCamera;
    [SerializeField] private MysteryWorldsFantasyPowerSlots powerSlots;
    [SerializeField] private MysteryWorldsPlayerLives playerLives;
    [SerializeField] private MysteryWorldsPlayerDodgeAction dodgeAction;
    [SerializeField] private MysteryWorldsTeammateHealing teammateHealing;
    [SerializeField] private MysteryWorldsSpectatorCamera spectatorCamera;
    private MysteryWorldsCombatant playerCombatant;

    private Canvas canvas;
    private Font builtInFont;
    private Text powerOneStatus;
    private Text powerTwoStatus;
    private Text powerThreeStatus;
    private Text healthStatus;
    private Text livesStatus;
    private Text healingStatus;
    private bool layoutEditMode;
    private readonly System.Collections.Generic.List<MysteryWorldsControlLayoutHandle> layoutHandles = new System.Collections.Generic.List<MysteryWorldsControlLayoutHandle>();

    private void Awake()
    {
        if (movement == null) movement = GetComponent<MysteryWorldsThirdPersonController>();
        if (orbitCamera == null) orbitCamera = FindFirstObjectByType<MysteryWorldsThirdPersonCamera>();
        if (powerSlots == null) powerSlots = GetComponent<MysteryWorldsFantasyPowerSlots>();
        if (playerLives == null) playerLives = GetComponent<MysteryWorldsPlayerLives>();
        if (dodgeAction == null) dodgeAction = GetComponent<MysteryWorldsPlayerDodgeAction>();
        if (teammateHealing == null) teammateHealing = GetComponent<MysteryWorldsTeammateHealing>();
        if (spectatorCamera == null) spectatorCamera = GetComponent<MysteryWorldsSpectatorCamera>();
        playerCombatant = GetComponent<MysteryWorldsCombatant>();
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

    private void Update()
    {
        RefreshPowerHud();
    }

    private void RefreshPowerHud()
    {
        if (powerSlots != null)
        {
            UpdatePowerStatus(powerOneStatus, 0);
            UpdatePowerStatus(powerTwoStatus, 1);
            UpdatePowerStatus(powerThreeStatus, 2);
        }
        if (healingStatus != null && teammateHealing != null)
            healingStatus.text = teammateHealing.CooldownRemaining > 0.05f
                ? "HEAL\n" + teammateHealing.CooldownRemaining.ToString("0.0") + "s"
                : "HEAL\nREADY";
        if (healthStatus != null && playerCombatant != null)
            healthStatus.text = "HEALTH  " + Mathf.CeilToInt(playerCombatant.CurrentHealth) + " / " + Mathf.CeilToInt(playerCombatant.MaximumHealth)
                + (playerCombatant.ShieldPoints > 0f ? "   SHIELD  " + Mathf.CeilToInt(playerCombatant.ShieldPoints) : "");
        if (livesStatus != null && playerLives != null)
            livesStatus.text = spectatorCamera != null && spectatorCamera.IsSpectating
                ? "SPECTATING" : "LIVES  " + playerLives.CurrentLives + " / 3";
    }

    private void UpdatePowerStatus(Text label, int slotIndex)
    {
        if (label == null) return;
        string powerName = slotIndex == 0 ? "ARCANE BOLT"
            : slotIndex == 1 ? "CRYSTAL PULSE"
            : slotIndex == 2 ? "GUARDIAN SHIELD" : "POWER";
        float remaining = powerSlots.GetCooldownRemaining(slotIndex);
        label.text = remaining > 0.05f
            ? powerName + "\n" + remaining.ToString("0.0") + "s"
            : powerName + "\nREADY";
    }

    private void OnDestroy()
    {
        if (canvas != null) Destroy(canvas.gameObject);
        if (movement != null) movement.SetMoveInput(Vector2.zero);
        if (movement != null) movement.SetRunInput(false);
    }

    private void EnsureEventSystem()
    {
        EventSystem eventSystem = FindFirstObjectByType<EventSystem>();
        if (eventSystem == null)
        {
            var eventSystemObject = new GameObject("MYSTERY WORLDS EventSystem");
            DontDestroyOnLoad(eventSystemObject);
            eventSystem = eventSystemObject.AddComponent<EventSystem>();
        }

        if (eventSystem.GetComponent<InputSystemUIInputModule>() == null)
            eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();

        // Avoid two active modules competing for the same EventSystem.
        StandaloneInputModule legacyModule = eventSystem.GetComponent<StandaloneInputModule>();
        if (legacyModule != null) legacyModule.enabled = false;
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
        AddLayoutHandle(joystickBase, "move");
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
        AddLayoutHandle(lookArea, "look");
        var look = lookArea.gameObject.AddComponent<MysteryWorldsTouchControlSurface>();
        look.Configure(MysteryWorldsTouchControlSurface.ControlType.Look, movement, orbitCamera, lookArea, null);

        RectTransform jump = CreateButton("JUMP", canvas.transform,
            new Vector2(0.91f, 0.18f), new Vector2(0.91f, 0.18f), new Vector2(128f, 128f));
        AddLayoutHandle(jump, "jump");
        var jumpSurface = jump.gameObject.AddComponent<MysteryWorldsTouchControlSurface>();
        jumpSurface.Configure(MysteryWorldsTouchControlSurface.ControlType.Jump, movement, orbitCamera, jump, null);

        RectTransform run = CreateButton("RUN", canvas.transform,
            new Vector2(0.78f, 0.16f), new Vector2(0.78f, 0.16f), new Vector2(112f, 112f));
        AddLayoutHandle(run, "run");
        var runSurface = run.gameObject.AddComponent<MysteryWorldsTouchControlSurface>();
        runSurface.Configure(MysteryWorldsTouchControlSurface.ControlType.Run, movement, orbitCamera, run, null);

        if (dodgeAction != null)
        {
            RectTransform dodge = CreateButton("DODGE", canvas.transform,
                new Vector2(0.64f, 0.16f), new Vector2(0.64f, 0.16f), new Vector2(112f, 112f));
            AddLayoutHandle(dodge, "dodge");
            Button dodgeButton = dodge.gameObject.AddComponent<Button>();
            dodgeButton.onClick.AddListener(() => dodgeAction.TryDodge());
        }

        RectTransform powerOne = CreateButton("POWER 1", canvas.transform,
            new Vector2(0.84f, 0.34f), new Vector2(0.84f, 0.34f), new Vector2(118f, 118f));
        var powerOneSurface = powerOne.gameObject.AddComponent<MysteryWorldsTouchControlSurface>();
        powerOneSurface.Configure(MysteryWorldsTouchControlSurface.ControlType.PowerOne, movement, orbitCamera, powerOne, null);
        powerOneSurface.SetPowerSlots(powerSlots);
        powerOneStatus = CreatePowerStatusLabel(powerOne);
        AddLayoutHandle(powerOne, "power1");

        RectTransform powerTwo = CreateButton("POWER 2", canvas.transform,
            new Vector2(0.94f, 0.48f), new Vector2(0.94f, 0.48f), new Vector2(118f, 118f));
        var powerTwoSurface = powerTwo.gameObject.AddComponent<MysteryWorldsTouchControlSurface>();
        powerTwoSurface.Configure(MysteryWorldsTouchControlSurface.ControlType.PowerTwo, movement, orbitCamera, powerTwo, null);
        powerTwoSurface.SetPowerSlots(powerSlots);
        powerTwoStatus = CreatePowerStatusLabel(powerTwo);
        AddLayoutHandle(powerTwo, "power2");

        RectTransform powerThree = CreateButton("POWER 3", canvas.transform,
            new Vector2(0.80f, 0.70f), new Vector2(0.80f, 0.70f), new Vector2(118f, 118f));
        var powerThreeSurface = powerThree.gameObject.AddComponent<MysteryWorldsTouchControlSurface>();
        powerThreeSurface.Configure(MysteryWorldsTouchControlSurface.ControlType.PowerThree, movement, orbitCamera, powerThree, null);
        powerThreeSurface.SetPowerSlots(powerSlots);
        powerThreeStatus = CreatePowerStatusLabel(powerThree);
        AddLayoutHandle(powerThree, "power3");

        RectTransform heal = CreateButton("HEAL", canvas.transform,
            new Vector2(0.70f, 0.48f), new Vector2(0.70f, 0.48f), new Vector2(118f, 118f));
        var healSurface = heal.gameObject.AddComponent<MysteryWorldsTouchControlSurface>();
        healSurface.Configure(MysteryWorldsTouchControlSurface.ControlType.Heal, movement, orbitCamera, heal, null);
        healSurface.SetTeammateHealing(teammateHealing);
        healingStatus = CreatePowerStatusLabel(heal);
        AddLayoutHandle(heal, "heal");

        RectTransform edit = CreateButton("EDIT LAYOUT", canvas.transform,
            new Vector2(0.88f, 0.94f), new Vector2(0.88f, 0.94f), new Vector2(210f, 64f));
        Button editButton = edit.gameObject.AddComponent<Button>();
        editButton.onClick.AddListener(ToggleLayoutEditMode);

        healthStatus = CreateHudInfoLabel("Health and Shield", canvas.transform,
            new Vector2(0.02f, 0.94f), new Vector2(0.30f, 0.99f), 24);
        livesStatus = CreateHudInfoLabel("Lives", canvas.transform,
            new Vector2(0.02f, 0.89f), new Vector2(0.18f, 0.94f), 22);

        if (powerSlots == null)
            Debug.LogWarning("MYSTERY WORLDS: Add MysteryWorldsFantasyPowerSlots to the player to enable all three fantasy powers.");
        if (playerCombatant == null)
            Debug.LogWarning("MYSTERY WORLDS: Add MysteryWorldsCombatant to the player to display health.");
        if (playerLives == null)
            Debug.LogWarning("MYSTERY WORLDS: Add MysteryWorldsPlayerLives to the player to display lives.");
        if (teammateHealing == null)
            Debug.LogWarning("MYSTERY WORLDS: Add MysteryWorldsTeammateHealing to the player to enable the HEAL button.");
        if (spectatorCamera == null)
            Debug.LogWarning("MYSTERY WORLDS: Add MysteryWorldsSpectatorCamera to the player to enable teammate spectating after elimination.");
    }

    private Text CreatePowerStatusLabel(RectTransform parent)
    {
        var go = new GameObject("Power Name and Cooldown", typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.04f, 0.02f);
        rect.anchorMax = new Vector2(0.96f, 0.42f);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        Text text = go.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 17;
        text.alignment = TextAnchor.MiddleCenter;
        text.fontStyle = FontStyle.Bold;
        text.color = Color.white;
        text.raycastTarget = false;
        return text;
    }

    private Text CreateHudInfoLabel(string objectName, Transform parent,
        Vector2 anchorMin, Vector2 anchorMax, int fontSize)
    {
        var go = new GameObject(objectName, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        Text text = go.GetComponent<Text>();
        if (builtInFont == null) builtInFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.font = builtInFont;
        text.fontSize = fontSize;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleLeft;
        text.color = Color.white;
        text.raycastTarget = false;
        return text;
    }

    private void AddLayoutHandle(RectTransform rect, string key)
    {
        var handle = rect.gameObject.AddComponent<MysteryWorldsControlLayoutHandle>();
        handle.Configure(key, rect);
        layoutHandles.Add(handle);
    }

    private void ToggleLayoutEditMode()
    {
        layoutEditMode = !layoutEditMode;
        foreach (MysteryWorldsControlLayoutHandle handle in layoutHandles)
            if (handle != null) handle.SetEditMode(layoutEditMode);

        Debug.Log(layoutEditMode
            ? "MYSTERY WORLDS: Drag controls to reposition them. Tap EDIT LAYOUT again when finished."
            : "MYSTERY WORLDS: Control layout saved.");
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

using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Runtime profile panel showing the player's account level and XP progress.
/// This is a local UI prototype; account identity and server-synced profile
/// data must be connected by the production authentication service.
/// </summary>
public sealed class PlayerProfileUI : MonoBehaviour
{
    [Header("Prototype profile display")]
    [SerializeField] private string playerDisplayName = "RIYZONE";
    [SerializeField] private int fallbackLevel = 1;
    [SerializeField] private int lives = 5;
    [SerializeField] private string currentWorld = "Mystery Forest";
    [SerializeField] private int completedLevels = 0;
    [SerializeField] private PlayerLevelProgression progression;

    private GameObject panel;
    private Text profileName;
    private Text levelBadge;
    private Text xpLabel;
    private Text stats;
    private Slider xpSlider;

    private void Start()
    {
        if (progression == null)
            progression = FindObjectOfType<PlayerLevelProgression>();

        if (progression != null)
        {
            progression.ExperienceChanged += HandleExperienceChanged;
            progression.LevelUp += HandleLevelUp;
        }

        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObject = new GameObject("Player Profile Canvas");
            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasObject.AddComponent<GraphicRaycaster>();
        }

        Button openButton = MakeButton(canvas.transform, "PROFILE", new Vector2(1f, 1f),
            new Vector2(-112f, -135f), new Vector2(190f, 70f), new Color(0.08f, 0.28f, 0.52f, 0.95f));
        openButton.onClick.AddListener(ToggleProfile);
        BuildPanel(canvas.transform);
    }

    private void OnDestroy()
    {
        if (progression == null) return;
        progression.ExperienceChanged -= HandleExperienceChanged;
        progression.LevelUp -= HandleLevelUp;
    }

    private void BuildPanel(Transform parent)
    {
        panel = new GameObject("Player Profile Panel");
        panel.transform.SetParent(parent, false);
        RectTransform rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(680f, 700f);

        panel.AddComponent<Image>().color = new Color(0.035f, 0.09f, 0.16f, 0.98f);

        profileName = MakeText(panel.transform, playerDisplayName, 38, FontStyle.Bold,
            new Vector2(0.08f, 0.84f), new Vector2(0.92f, 0.96f), TextAnchor.MiddleCenter);

        levelBadge = MakeText(panel.transform, "", 32, FontStyle.Bold,
            new Vector2(0.20f, 0.70f), new Vector2(0.80f, 0.84f), TextAnchor.MiddleCenter);
        levelBadge.color = new Color(0.55f, 0.82f, 1f, 1f);

        xpLabel = MakeText(panel.transform, "", 20, FontStyle.Normal,
            new Vector2(0.10f, 0.61f), new Vector2(0.90f, 0.69f), TextAnchor.MiddleCenter);

        xpSlider = BuildXpSlider(panel.transform);

        stats = MakeText(panel.transform, "", 23, FontStyle.Normal,
            new Vector2(0.08f, 0.19f), new Vector2(0.92f, 0.52f), TextAnchor.MiddleCenter);
        RefreshStats();

        Button close = MakeButton(panel.transform, "CLOSE", new Vector2(0.5f, 0.0f),
            new Vector2(0f, 48f), new Vector2(190f, 64f), new Color(0.12f, 0.38f, 0.68f, 1f));
        close.onClick.AddListener(() => panel.SetActive(false));
        panel.SetActive(false);
    }

    private Slider BuildXpSlider(Transform parent)
    {
        GameObject bar = new GameObject("XP Progress Bar");
        bar.transform.SetParent(parent, false);
        RectTransform rect = bar.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.14f, 0.56f);
        rect.anchorMax = new Vector2(0.86f, 0.60f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image background = bar.AddComponent<Image>();
        background.color = new Color(0.12f, 0.20f, 0.29f, 1f);

        GameObject fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(bar.transform, false);
        RectTransform fillAreaRect = fillArea.AddComponent<RectTransform>();
        fillAreaRect.anchorMin = Vector2.zero;
        fillAreaRect.anchorMax = Vector2.one;
        fillAreaRect.offsetMin = new Vector2(4f, 4f);
        fillAreaRect.offsetMax = new Vector2(-4f, -4f);

        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(fillArea.transform, false);
        RectTransform fillRect = fill.AddComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;
        Image fillImage = fill.AddComponent<Image>();
        fillImage.color = new Color(0.12f, 0.62f, 1f, 1f);

        Slider slider = bar.AddComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;
        slider.interactable = false;
        slider.fillRect = fillRect;
        slider.targetGraphic = background;
        slider.direction = Slider.Direction.LeftToRight;
        return slider;
    }

    private void ToggleProfile()
    {
        if (panel == null) return;
        RefreshStats();
        panel.SetActive(!panel.activeSelf);
    }

    private void HandleExperienceChanged(int newLevel, int xpRemaining)
    {
        RefreshStats();
    }

    private void HandleLevelUp(int newLevel)
    {
        RefreshStats();
    }

    private void RefreshStats()
    {
        int currentLevel = progression != null ? progression.Level : Mathf.Max(1, fallbackLevel);
        long totalXp = progression != null ? progression.TotalXP : 0L;
        long xpIntoLevel = progression != null ? progression.XPIntoCurrentLevel : 0L;
        long xpRequired = progression != null ? progression.XPRequiredForNextLevel : 100L;
        float progress = xpRequired > 0L
            ? Mathf.Clamp01((float)((double)xpIntoLevel / xpRequired))
            : 0f;

        if (levelBadge != null)
            levelBadge.text = "LEVEL  " + currentLevel;
        if (xpLabel != null)
            xpLabel.text = progression != null
                ? xpIntoLevel + " / " + xpRequired + " XP  •  " + totalXp + " TOTAL XP"
                : "XP PROGRESS WILL APPEAR WHEN PROGRESSION IS CONNECTED";
        if (xpSlider != null)
            xpSlider.value = progress;
        if (stats != null)
        {
            stats.text = "WORLD  " + currentWorld +
                "\nLIVES  " + lives +
                "\nLEVELS COMPLETED  " + completedLevels +
                "\n\nYour profile is private by default.";
        }
    }

    private static Button MakeButton(Transform parent, string label, Vector2 anchor,
        Vector2 offset, Vector2 size, Color color)
    {
        GameObject go = new GameObject(label + " Button");
        go.transform.SetParent(parent, false);
        RectTransform rect = go.AddComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = offset;
        go.AddComponent<Image>().color = color;
        Button button = go.AddComponent<Button>();
        Text text = MakeText(go.transform, label, 25, FontStyle.Bold,
            Vector2.zero, Vector2.one, TextAnchor.MiddleCenter);
        text.color = Color.white;
        return button;
    }

    private static Text MakeText(Transform parent, string value, int fontSize,
        FontStyle style, Vector2 anchorMin, Vector2 anchorMax, TextAnchor alignment)
    {
        GameObject go = new GameObject("Text - " + value);
        go.transform.SetParent(parent, false);
        RectTransform rect = go.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        Text text = go.AddComponent<Text>();
        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = fontSize;
        text.fontStyle = style;
        text.alignment = alignment;
        text.color = Color.white;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }
}
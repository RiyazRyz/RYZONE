using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Runtime profile panel for level, XP and selected appearance.
/// Appearance strings are supplied by the future authenticated inventory/profile
/// adapter. This prototype does not load 3D models or sync online data.
/// </summary>
public sealed class PlayerProfileUI : MonoBehaviour
{
    [Header("Prototype profile display")]
    [SerializeField] private string playerDisplayName = "RIYZONE";
    [SerializeField] private int fallbackLevel = 1;
    [SerializeField] private int lives = 5;
    [SerializeField] private string currentWorld = "Mystery Forest";
    [SerializeField] private int completedLevels = 0;

    [Header("Selected appearance")]
    [SerializeField] private string avatarName = "Blue Hero";
    [SerializeField] private string outfitName = "Blue Explorer Outfit";
    [SerializeField] private string petName = "No pet selected";
    [SerializeField] private PlayerLevelProgression progression;

    private GameObject panel;
    private Text profileName;
    private Text levelBadge;
    private Text xpLabel;
    private Text appearance;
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

    /// <summary>
    /// Called by the authenticated profile/inventory adapter after it confirms
    /// the player's currently equipped avatar, outfit and pet.
    /// </summary>
    public void SetAppearance(string avatar, string outfit, string pet)
    {
        avatarName = Clean(avatar, "Default avatar");
        outfitName = Clean(outfit, "Default outfit");
        petName = Clean(pet, "No pet selected");
        RefreshStats();
    }

    public void SetProfileSummary(string displayName, string world, int currentLives, int finishedLevels)
    {
        playerDisplayName = Clean(displayName, "Player");
        currentWorld = Clean(world, "Mystery Forest");
        lives = Mathf.Max(0, currentLives);
        completedLevels = Mathf.Max(0, finishedLevels);
        RefreshStats();
    }

    private void BuildPanel(Transform parent)
    {
        panel = new GameObject("Player Profile Panel");
        panel.transform.SetParent(parent, false);
        RectTransform rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(700f, 760f);
        panel.AddComponent<Image>().color = new Color(0.035f, 0.09f, 0.16f, 0.98f);

        profileName = MakeText(panel.transform, "", 36, FontStyle.Bold,
            new Vector2(0.08f, 0.88f), new Vector2(0.92f, 0.97f), TextAnchor.MiddleCenter);

        levelBadge = MakeText(panel.transform, "", 30, FontStyle.Bold,
            new Vector2(0.18f, 0.79f), new Vector2(0.82f, 0.87f), TextAnchor.MiddleCenter);
        levelBadge.color = new Color(0.55f, 0.82f, 1f, 1f);

        xpLabel = MakeText(panel.transform, "", 18, FontStyle.Normal,
            new Vector2(0.08f, 0.72f), new Vector2(0.92f, 0.78f), TextAnchor.MiddleCenter);
        xpSlider = BuildXpSlider(panel.transform);

        appearance = MakeText(panel.transform, "", 22, FontStyle.Normal,
            new Vector2(0.08f, 0.39f), new Vector2(0.92f, 0.66f), TextAnchor.MiddleCenter);

        stats = MakeText(panel.transform, "", 21, FontStyle.Normal,
            new Vector2(0.08f, 0.18f), new Vector2(0.92f, 0.36f), TextAnchor.MiddleCenter);

        Button close = MakeButton(panel.transform, "CLOSE", new Vector2(0.5f, 0.0f),
            new Vector2(0f, 48f), new Vector2(190f, 60f), new Color(0.12f, 0.38f, 0.68f, 1f));
        close.onClick.AddListener(() => panel.SetActive(false));
        RefreshStats();
        panel.SetActive(false);
    }

    private Slider BuildXpSlider(Transform parent)
    {
        GameObject bar = new GameObject("XP Progress Bar");
        bar.transform.SetParent(parent, false);
        RectTransform rect = bar.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.14f, 0.68f);
        rect.anchorMax = new Vector2(0.86f, 0.71f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        Image background = bar.AddComponent<Image>();
        background.color = new Color(0.12f, 0.20f, 0.29f, 1f);

        GameObject fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(bar.transform, false);
        RectTransform areaRect = fillArea.AddComponent<RectTransform>();
        areaRect.anchorMin = Vector2.zero;
        areaRect.anchorMax = Vector2.one;
        areaRect.offsetMin = new Vector2(4f, 4f);
        areaRect.offsetMax = new Vector2(-4f, -4f);

        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(fillArea.transform, false);
        RectTransform fillRect = fill.AddComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;
        fill.AddComponent<Image>().color = new Color(0.12f, 0.62f, 1f, 1f);

        Slider slider = bar.AddComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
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

    private void HandleExperienceChanged(int newLevel, int xpRemaining) => RefreshStats();
    private void HandleLevelUp(int newLevel) => RefreshStats();

    private void RefreshStats()
    {
        int currentLevel = progression != null ? progression.Level : Mathf.Max(1, fallbackLevel);
        long totalXp = progression != null ? progression.TotalXP : 0L;
        long xpIntoLevel = progression != null ? progression.XPIntoCurrentLevel : 0L;
        long xpRequired = progression != null ? progression.XPRequiredForNextLevel : 100L;
        float progress = xpRequired > 0L ? Mathf.Clamp01((float)((double)xpIntoLevel / xpRequired)) : 0f;

        if (profileName != null) profileName.text = Clean(playerDisplayName, "Player");
        if (levelBadge != null) levelBadge.text = "LEVEL  " + currentLevel;
        if (xpLabel != null)
            xpLabel.text = progression != null
                ? xpIntoLevel + " / " + xpRequired + " XP  •  " + totalXp + " TOTAL XP"
                : "XP PROGRESS WILL APPEAR WHEN CONNECTED";
        if (xpSlider != null) xpSlider.value = progress;
        if (appearance != null)
            appearance.text = "YOUR LOOK\nAVATAR  •  " + Clean(avatarName, "Default avatar") +
                "\nOUTFIT  •  " + Clean(outfitName, "Default outfit") +
                "\nPET  •  " + Clean(petName, "No pet selected");
        if (stats != null)
            stats.text = "WORLD  " + currentWorld + "     LIVES  " + lives +
                "\nLEVELS COMPLETED  " + completedLevels +
                "\n\nYour profile is private by default.";
    }

    private static string Clean(string value, string fallback) =>
        string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();

    private static Button MakeButton(Transform parent, string label, Vector2 anchor,
        Vector2 offset, Vector2 size, Color color)
    {
        GameObject go = new GameObject(label + " Button");
        go.transform.SetParent(parent, false);
        RectTransform rect = go.AddComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = offset;
        go.AddComponent<Image>().color = color;
        Button button = go.AddComponent<Button>();
        Text text = MakeText(go.transform, label, 23, FontStyle.Bold,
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
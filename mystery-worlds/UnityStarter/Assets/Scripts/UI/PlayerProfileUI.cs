using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Builds a lightweight in-game player profile panel at runtime.
/// Attach to the player or a scene manager. Values are prototype display data,
/// not an online account/profile service.
/// </summary>
public sealed class PlayerProfileUI : MonoBehaviour
{
    [Header("Prototype profile display")]
    [SerializeField] private string playerDisplayName = "RIYZONE";
    [SerializeField] private int level = 1;
    [SerializeField] private int lives = 5;
    [SerializeField] private string currentWorld = "Mystery Forest";
    [SerializeField] private int completedLevels = 0;

    private GameObject panel;
    private Text profileName;
    private Text stats;

    private void Start()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObject = new GameObject("Player Profile Canvas");
            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasObject.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1920, 1080);
            canvasObject.AddComponent<GraphicRaycaster>();
        }

        Button openButton = MakeButton(canvas.transform, "PROFILE", new Vector2(1f, 1f),
            new Vector2(-112f, -135f), new Vector2(190f, 70f), new Color(0.08f, 0.28f, 0.52f, 0.95f));
        openButton.onClick.AddListener(ToggleProfile);
        BuildPanel(canvas.transform);
    }

    private void BuildPanel(Transform parent)
    {
        panel = new GameObject("Player Profile Panel");
        panel.transform.SetParent(parent, false);
        RectTransform rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(650f, 620f);

        Image background = panel.AddComponent<Image>();
        background.color = new Color(0.035f, 0.09f, 0.16f, 0.97f);

        profileName = MakeText(panel.transform, playerDisplayName, 38, FontStyle.Bold,
            new Vector2(0.08f, 0.78f), new Vector2(0.92f, 0.94f), TextAnchor.MiddleCenter);

        Text avatar = MakeText(panel.transform, "●", 112, FontStyle.Bold,
            new Vector2(0.34f, 0.48f), new Vector2(0.66f, 0.78f), TextAnchor.MiddleCenter);
        avatar.color = new Color(0.35f, 0.72f, 1f, 1f);

        stats = MakeText(panel.transform, "", 25, FontStyle.Normal,
            new Vector2(0.08f, 0.18f), new Vector2(0.92f, 0.48f), TextAnchor.MiddleCenter);
        RefreshStats();

        Button close = MakeButton(panel.transform, "CLOSE", new Vector2(0.5f, 0.0f),
            new Vector2(0f, 48f), new Vector2(190f, 64f), new Color(0.12f, 0.38f, 0.68f, 1f));
        close.onClick.AddListener(() => panel.SetActive(false));
        panel.SetActive(false);
    }

    private void ToggleProfile()
    {
        if (panel == null) return;
        RefreshStats();
        panel.SetActive(!panel.activeSelf);
    }

    private void RefreshStats()
    {
        if (stats == null) return;
        stats.text = "LEVEL  " + level +
            "\\nWORLD  " + currentWorld +
            "\\nLIVES  " + lives +
            "\\nLEVELS COMPLETED  " + completedLevels +
            "\\n\\nYour profile is private by default.";
    }

    private static Button MakeButton(Transform parent, string label, Vector2 anchor,
        Vector2 offset, Vector2 size, Color color)
    {
        GameObject go = new GameObject(label + " Button");
        go.transform.SetParent(parent, false);
        RectTransform rect = go.AddComponent<RectTransform>();
        rect.anchorMin = anchor; rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size; rect.anchoredPosition = offset;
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
        rect.anchorMin = anchorMin; rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
        Text text = go.AddComponent<Text>();
        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = fontSize;
        text.fontStyle = style;
        text.alignment = alignment;
        text.color = Color.white;
        return text;
    }
}

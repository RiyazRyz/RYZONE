using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Four-slot appearance showcase for the Pre-Game Practice Hall.
/// Displays each player's selected avatar, outfit and pet using trusted data
/// supplied by a future profile/inventory/room adapter. This is UI text only;
/// it does not generate, load, or synchronise 3D character models.
/// </summary>
public sealed class PracticeHallPlayerShowcaseUI : MonoBehaviour
{
    [Header("Local preview data — replace with verified player profile data")]
    [SerializeField] private string[] playerNames = { "RIYZONE", "", "", "" };
    [SerializeField] private string[] avatarNames = { "Blue Hero", "", "", "" };
    [SerializeField] private string[] outfitNames = { "Blue Explorer Outfit", "", "", "" };
    [SerializeField] private string[] petNames = { "No pet selected", "", "", "" };

    private Text showcaseText;
    private GameObject panel;

    private void Start()
    {
        NormalizeArrays();
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObject = new GameObject("Practice Hall Showcase Canvas");
            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasObject.AddComponent<GraphicRaycaster>();
        }

        Button open = MakeButton(canvas.transform, "TEAM LOOKS", new Vector2(1f, 1f),
            new Vector2(-125f, -390f), new Vector2(220f, 64f));
        open.onClick.AddListener(TogglePanel);
        BuildPanel(canvas.transform);
        Refresh();
    }

    /// <summary>Updates one occupied team slot from the authenticated room/profile service.</summary>
    public bool SetPlayerAppearance(int slot, string displayName, string avatar,
        string outfit, string pet)
    {
        if (slot < 0 || slot >= 4 || string.IsNullOrWhiteSpace(displayName))
            return false;

        playerNames[slot] = Clean(displayName, "Player");
        avatarNames[slot] = Clean(avatar, "Default avatar");
        outfitNames[slot] = Clean(outfit, "Default outfit");
        petNames[slot] = Clean(pet, "No pet selected");
        Refresh();
        return true;
    }

    /// <summary>Clears a team slot when a player leaves the practice room.</summary>
    public bool ClearPlayer(int slot)
    {
        if (slot < 0 || slot >= 4 || slot == 0) return false;
        playerNames[slot] = "";
        avatarNames[slot] = "";
        outfitNames[slot] = "";
        petNames[slot] = "";
        Refresh();
        return true;
    }

    public void SetTeamAppearances(string[] names, string[] avatars, string[] outfits, string[] pets)
    {
        for (int i = 0; i < 4; i++)
        {
            string name = At(names, i);
            if (string.IsNullOrWhiteSpace(name))
            {
                if (i > 0) ClearPlayer(i);
                continue;
            }
            SetPlayerAppearance(i, name, At(avatars, i), At(outfits, i), At(pets, i));
        }
    }

    private void NormalizeArrays()
    {
        playerNames = Normalize(playerNames);
        avatarNames = Normalize(avatarNames);
        outfitNames = Normalize(outfitNames);
        petNames = Normalize(petNames);
    }

    private void BuildPanel(Transform parent)
    {
        panel = new GameObject("Practice Hall Team Looks Panel");
        panel.transform.SetParent(parent, false);
        RectTransform rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(760f, 660f);
        panel.AddComponent<Image>().color = new Color(0.025f, 0.075f, 0.14f, 0.98f);

        MakeText(panel.transform, "TEAM AVATARS • OUTFITS • PETS", 30,
            new Vector2(0.06f, 0.86f), new Vector2(0.94f, 0.96f), TextAnchor.MiddleCenter);
        showcaseText = MakeText(panel.transform, "", 23,
            new Vector2(0.09f, 0.19f), new Vector2(0.91f, 0.84f), TextAnchor.UpperLeft);

        Button close = MakeButton(panel.transform, "CLOSE", new Vector2(0.5f, 0.07f),
            Vector2.zero, new Vector2(190f, 58f));
        close.onClick.AddListener(() => panel.SetActive(false));
        panel.SetActive(false);
    }

    private void TogglePanel()
    {
        Refresh();
        panel.SetActive(!panel.activeSelf);
    }

    private void Refresh()
    {
        if (showcaseText == null) return;
        string output = "";
        for (int i = 0; i < 4; i++)
        {
            if (string.IsNullOrWhiteSpace(playerNames[i]))
                output += "PLAYER " + (i + 1) + "  •  Waiting for teammate\n\n";
            else
                output += "PLAYER " + (i + 1) + "  •  " + playerNames[i] +
                    "\n   AVATAR: " + Clean(avatarNames[i], "Default avatar") +
                    "\n   OUTFIT: " + Clean(outfitNames[i], "Default outfit") +
                    "\n   PET: " + Clean(petNames[i], "No pet selected") + "\n\n";
        }
        showcaseText.text = output +
            "Your selected look travels with you into the Adventure.";
    }

    private static string[] Normalize(string[] values)
    {
        string[] result = new string[4];
        if (values != null)
            for (int i = 0; i < Mathf.Min(4, values.Length); i++) result[i] = values[i];
        return result;
    }

    private static string At(string[] values, int index) =>
        values != null && index < values.Length ? values[index] : "";

    private static string Clean(string value, string fallback) =>
        string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();

    private static Button MakeButton(Transform parent, string label, Vector2 anchor,
        Vector2 offset, Vector2 size)
    {
        GameObject go = new GameObject(label + " Button");
        go.transform.SetParent(parent, false);
        RectTransform rect = go.AddComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = offset;
        go.AddComponent<Image>().color = new Color(0.08f, 0.3f, 0.56f, 0.98f);
        Button button = go.AddComponent<Button>();
        Text text = MakeText(go.transform, label, 21, Vector2.zero, Vector2.one, TextAnchor.MiddleCenter);
        text.fontStyle = FontStyle.Bold;
        return button;
    }

    private static Text MakeText(Transform parent, string value, int size,
        Vector2 anchorMin, Vector2 anchorMax, TextAnchor alignment)
    {
        GameObject go = new GameObject("Text");
        go.transform.SetParent(parent, false);
        RectTransform rect = go.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        Text text = go.AddComponent<Text>();
        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = size;
        text.alignment = alignment;
        text.color = Color.white;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }
}

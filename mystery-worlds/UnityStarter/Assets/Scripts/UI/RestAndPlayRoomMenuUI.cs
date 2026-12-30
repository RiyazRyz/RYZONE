using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Local front-end menu for the Rest & Play Room.
/// It raises selection events only; scene loading, online rooms, rewards and ad playback
/// must be connected to trusted services separately.
/// </summary>
public sealed class RestAndPlayRoomMenuUI : MonoBehaviour
{
    public enum MiniGame { LightMaze, EscapeRoom, MysteryBoxChallenge }

    public event Action<MiniGame, int> GameLaunchRequested;
    public event Action RoomClosed;

    [SerializeField, Range(1, 4)] private int playerCount = 1;
    private GameObject panel;
    private Text playerCountLabel;
    private Text statusLabel;

    private void Start()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObject = new GameObject("Rest And Play Canvas");
            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasObject.AddComponent<GraphicRaycaster>();
        }

        Button open = MakeButton(canvas.transform, "REST & PLAY", new Vector2(0.5f, 1f),
            new Vector2(0f, -205f), new Vector2(300f, 76f));
        open.onClick.AddListener(() => panel.SetActive(true));
        BuildPanel(canvas.transform);
    }

    private void BuildPanel(Transform parent)
    {
        panel = new GameObject("Rest And Play Room Panel");
        panel.transform.SetParent(parent, false);
        RectTransform rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(820f, 850f);
        panel.AddComponent<Image>().color = new Color(0.025f, 0.075f, 0.14f, 0.98f);

        MakeText(panel.transform, "REST & PLAY ROOM", 36,
            new Vector2(0.05f, 0.90f), new Vector2(0.95f, 0.98f), TextAnchor.MiddleCenter);
        MakeText(panel.transform, "Choose a mini-game", 22,
            new Vector2(0.08f, 0.84f), new Vector2(0.92f, 0.90f), TextAnchor.MiddleCenter);

        MakeGameButton(panel.transform, "LIGHT MAZE", MiniGame.LightMaze, 0.75f);
        MakeGameButton(panel.transform, "ESCAPE ROOM", MiniGame.EscapeRoom, 0.63f);
        MakeGameButton(panel.transform, "MYSTERY BOX CHALLENGE", MiniGame.MysteryBoxChallenge, 0.51f);

        MakeText(panel.transform, "ROOM SIZE", 21,
            new Vector2(0.08f, 0.39f), new Vector2(0.40f, 0.46f), TextAnchor.MiddleLeft);
        Button minus = MakeButton(panel.transform, "−", new Vector2(0.52f, 0.425f),
            Vector2.zero, new Vector2(64f, 58f));
        minus.onClick.AddListener(() => SetPlayerCount(playerCount - 1));
        playerCountLabel = MakeText(panel.transform, "1 PLAYER", 23,
            new Vector2(0.59f, 0.39f), new Vector2(0.82f, 0.46f), TextAnchor.MiddleCenter);
        Button plus = MakeButton(panel.transform, "+", new Vector2(0.88f, 0.425f),
            Vector2.zero, new Vector2(64f, 58f));
        plus.onClick.AddListener(() => SetPlayerCount(playerCount + 1));

        MakeText(panel.transform,
            "Optional sponsor TV corner — no forced ads and no ad playback in this prototype.",
            17, new Vector2(0.08f, 0.27f), new Vector2(0.92f, 0.37f), TextAnchor.MiddleCenter);

        statusLabel = MakeText(panel.transform,
            "Local menu prototype. Online rooms and shared play are not connected.",
            17, new Vector2(0.08f, 0.16f), new Vector2(0.92f, 0.25f), TextAnchor.MiddleCenter);

        Button close = MakeButton(panel.transform, "CLOSE", new Vector2(0.5f, 0.08f),
            Vector2.zero, new Vector2(190f, 58f));
        close.onClick.AddListener(() =>
        {
            panel.SetActive(false);
            RoomClosed?.Invoke();
        });
        panel.SetActive(false);
        RefreshPlayerCount();
    }

    private void MakeGameButton(Transform parent, string label, MiniGame game, float y)
    {
        Button button = MakeButton(parent, label, new Vector2(0.5f, y),
            Vector2.zero, new Vector2(570f, 76f));
        button.onClick.AddListener(() =>
        {
            if (statusLabel != null)
                statusLabel.text = label + " selected. A scene/room loader must handle this request.";
            GameLaunchRequested?.Invoke(game, playerCount);
        });
    }

    public void HideMenu()
    {
        if (panel != null) panel.SetActive(false);
    }

    public void ShowMenu()
    {
        if (panel != null) panel.SetActive(true);
    }

    public void SetPlayerCount(int count)
    {
        playerCount = Mathf.Clamp(count, 1, 4);
        RefreshPlayerCount();
    }

    private void RefreshPlayerCount()
    {
        if (playerCountLabel != null)
            playerCountLabel.text = playerCount + (playerCount == 1 ? " PLAYER" : " PLAYERS");
    }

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
        Text text = MakeText(go.transform, label, 24, Vector2.zero, Vector2.one, TextAnchor.MiddleCenter);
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
        rect.offsetMin = rect.offsetMax = Vector2.zero;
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

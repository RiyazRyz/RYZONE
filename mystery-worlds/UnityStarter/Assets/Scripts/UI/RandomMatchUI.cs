using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Local front-end prototype for Solo, Random Match and Friends Room.
/// Network matchmaking is deliberately not simulated. A future authenticated
/// matchmaking service can subscribe to the request events.
/// </summary>
public sealed class RandomMatchUI : MonoBehaviour
{
    public event Action SoloRequested;
    public event Action RandomMatchRequested;
    public event Action FriendsRoomRequested;
    public event Action CancelMatchmakingRequested;

    [Header("Match settings")]
    [SerializeField, Range(1, 4)] private int maximumPlayers = 4;

    private GameObject panel;
    private Text statusText;
    private Button cancelSearchButton;

    private void Start()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObject = new GameObject("Play Mode Canvas");
            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasObject.AddComponent<GraphicRaycaster>();
        }

        Button open = MakeButton(canvas.transform, "PLAY", new Vector2(0.5f, 1f),
            new Vector2(0f, -120f), new Vector2(240f, 76f));
        open.onClick.AddListener(() => panel.SetActive(true));

        BuildPanel(canvas.transform);
    }

    private void BuildPanel(Transform parent)
    {
        panel = new GameObject("Play Mode Panel");
        panel.transform.SetParent(parent, false);
        RectTransform rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(760f, 700f);
        panel.AddComponent<Image>().color = new Color(0.025f, 0.075f, 0.14f, 0.98f);

        MakeText(panel.transform, "CHOOSE HOW TO PLAY", 36,
            new Vector2(0.06f, 0.83f), new Vector2(0.94f, 0.96f), TextAnchor.MiddleCenter);

        MakeText(panel.transform, "SOLO OR CO-OP  •  UP TO " + maximumPlayers + " PLAYERS",
            22, new Vector2(0.06f, 0.76f), new Vector2(0.94f, 0.83f), TextAnchor.MiddleCenter);

        Button solo = MakeButton(panel.transform, "PLAY SOLO", new Vector2(0.5f, 0.65f),
            new Vector2(0f, 0f), new Vector2(500f, 76f));
        solo.onClick.AddListener(RequestSolo);

        Button random = MakeButton(panel.transform, "RANDOM MATCH", new Vector2(0.5f, 0.49f),
            new Vector2(0f, 0f), new Vector2(500f, 76f));
        random.onClick.AddListener(RequestRandomMatch);

        Button friends = MakeButton(panel.transform, "FRIENDS ROOM", new Vector2(0.5f, 0.33f),
            new Vector2(0f, 0f), new Vector2(500f, 76f));
        friends.onClick.AddListener(RequestFriendsRoom);

        statusText = MakeText(panel.transform,
            "Online matchmaking is not connected yet. This screen is a UI prototype.",
            19, new Vector2(0.08f, 0.18f), new Vector2(0.92f, 0.29f), TextAnchor.MiddleCenter);

        cancelSearchButton = MakeButton(panel.transform, "CANCEL SEARCH", new Vector2(0.5f, 0.105f),
            new Vector2(0f, 0f), new Vector2(280f, 56f));
        cancelSearchButton.onClick.AddListener(CancelMatchmaking);
        cancelSearchButton.gameObject.SetActive(false);

        Button close = MakeButton(panel.transform, "CLOSE", new Vector2(0.5f, 0.045f),
            new Vector2(0f, 0f), new Vector2(190f, 58f));
        close.onClick.AddListener(() => panel.SetActive(false));
        panel.SetActive(false);
    }

    public void RequestSolo()
    {
        SetStatus("Solo mode selected. Connect this event to the level loader.");
        SoloRequested?.Invoke();
    }

    public void RequestRandomMatch()
    {
        SetStatus("Searching for a suitable team... Waiting for the online matchmaking service.");
        if (cancelSearchButton != null) cancelSearchButton.gameObject.SetActive(true);
        RandomMatchRequested?.Invoke();
    }

    public void RequestFriendsRoom()
    {
        SetStatus("Friends Room requested. Friend authentication and room networking are not connected yet.");
        FriendsRoomRequested?.Invoke();
    }

    /// <summary>Called by a future trusted matchmaking adapter with a validated team size.</summary>
    public void SetMatchStatus(string message)
    {
        SetStatus(message);
    }

    /// <summary>Called by the trusted matchmaking adapter when a room is ready.</summary>
    public void SetMatchFound(int playerCount, string roomLabel)
    {
        int safeCount = Mathf.Clamp(playerCount, 1, maximumPlayers);
        SetStatus("TEAM READY: " + safeCount + " / " + maximumPlayers + " players\\n" +
            (string.IsNullOrWhiteSpace(roomLabel) ? "Adventure room found." : roomLabel));
        if (cancelSearchButton != null) cancelSearchButton.gameObject.SetActive(false);
    }

    public void CancelMatchmaking()
    {
        if (cancelSearchButton != null) cancelSearchButton.gameObject.SetActive(false);
        SetStatus("Match search cancelled.");
        CancelMatchmakingRequested?.Invoke();
    }

    public void SetMaximumPlayers(int count)
    {
        maximumPlayers = Mathf.Clamp(count, 1, 4);
    }

    private void SetStatus(string message)
    {
        if (statusText != null) statusText.text = message;
    }

    private static Button MakeButton(Transform parent, string label, Vector2 anchor,
        Vector2 offset, Vector2 size)
    {
        GameObject go = new GameObject(label + " Button");
        go.transform.SetParent(parent, false);
        RectTransform rect = go.AddComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = offset;
        go.AddComponent<Image>().color = new Color(0.08f, 0.3f, 0.56f, 0.98f);
        Button button = go.AddComponent<Button>();
        Text text = MakeText(go.transform, label, 27, Vector2.zero, Vector2.one, TextAnchor.MiddleCenter);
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

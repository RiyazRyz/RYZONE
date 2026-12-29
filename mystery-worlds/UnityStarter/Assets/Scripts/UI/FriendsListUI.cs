using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Friends list and friend-request UI prototype.
/// Requests are raised as an event for a future trusted service. A production
/// service must resolve game IDs, require recipient acceptance, enforce age
/// safeguards, and apply block/report rules. No real network request is sent here.
/// </summary>
public sealed class FriendsListUI : MonoBehaviour
{
    public event Action<string> FriendRequestSubmitted;

    [Header("Local display preview — load from the authenticated friends service")]
    [SerializeField] private string[] approvedFriends = new string[0];
    [SerializeField] private int maximumFriends = 100;

    private readonly HashSet<string> uniqueFriends = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    private GameObject panel;
    private InputField gameIdInput;
    private Text friendsText;
    private Text statusText;
    private Text countText;

    private void Start()
    {
        LoadPreviewFriends();

        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObject = new GameObject("Friends List Canvas");
            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasObject.AddComponent<GraphicRaycaster>();
        }

        Button open = MakeButton(canvas.transform, "FRIENDS", new Vector2(1f, 1f),
            new Vector2(-115f, -390f), new Vector2(210f, 68f));
        open.onClick.AddListener(TogglePanel);
        BuildPanel(canvas.transform);
    }

    /// <summary>
    /// Call only after the trusted server confirms that the other player
    /// accepted the request and is not blocked.
    /// </summary>
    public bool AddConfirmedFriend(string displayName)
    {
        string safeName = Clean(displayName);
        if (safeName.Length == 0 || uniqueFriends.Count >= Mathf.Clamp(maximumFriends, 1, 500))
            return false;
        if (!uniqueFriends.Add(safeName)) return false;
        RefreshFriends();
        return true;
    }

    /// <summary>Call after a confirmed removal or block action from the trusted service.</summary>
    public bool RemoveConfirmedFriend(string displayName)
    {
        string safeName = Clean(displayName);
        bool removed = safeName.Length > 0 && uniqueFriends.Remove(safeName);
        if (removed) RefreshFriends();
        return removed;
    }

    public void LoadConfirmedFriends(string[] names)
    {
        uniqueFriends.Clear();
        if (names != null)
        {
            for (int i = 0; i < names.Length && uniqueFriends.Count < Mathf.Clamp(maximumFriends, 1, 500); i++)
            {
                string safeName = Clean(names[i]);
                if (safeName.Length > 0) uniqueFriends.Add(safeName);
            }
        }
        RefreshFriends();
    }

    private void LoadPreviewFriends()
    {
        LoadConfirmedFriends(approvedFriends);
    }

    private void BuildPanel(Transform parent)
    {
        panel = new GameObject("Friends List Panel");
        panel.transform.SetParent(parent, false);
        RectTransform root = panel.AddComponent<RectTransform>();
        root.anchorMin = root.anchorMax = new Vector2(0.5f, 0.5f);
        root.pivot = new Vector2(0.5f, 0.5f);
        root.sizeDelta = new Vector2(720f, 720f);
        panel.AddComponent<Image>().color = new Color(0.025f, 0.075f, 0.14f, 0.98f);

        MakeText(panel.transform, "MY FRIENDS", 34, new Vector2(0.08f, 0.88f),
            new Vector2(0.92f, 0.97f), TextAnchor.MiddleCenter);
        countText = MakeText(panel.transform, "", 20, new Vector2(0.08f, 0.82f),
            new Vector2(0.92f, 0.88f), TextAnchor.MiddleCenter);

        GameObject inputObject = new GameObject("Friend Game ID Input");
        inputObject.transform.SetParent(panel.transform, false);
        RectTransform inputRect = inputObject.AddComponent<RectTransform>();
        inputRect.anchorMin = new Vector2(0.10f, 0.70f);
        inputRect.anchorMax = new Vector2(0.90f, 0.79f);
        inputRect.offsetMin = Vector2.zero;
        inputRect.offsetMax = Vector2.zero;
        Image inputBackground = inputObject.AddComponent<Image>();
        inputBackground.color = Color.white;
        gameIdInput = inputObject.AddComponent<InputField>();
        Text inputText = MakeText(inputObject.transform, "", 22, Vector2.zero, Vector2.one, TextAnchor.MiddleLeft);
        inputText.color = new Color(0.05f, 0.1f, 0.16f);
        inputText.raycastTarget = false;
        gameIdInput.textComponent = inputText;
        gameIdInput.targetGraphic = inputBackground;
        gameIdInput.characterLimit = 32;
        gameIdInput.contentType = InputField.ContentType.Alphanumeric;

        Button add = MakeButton(panel.transform, "SEND FRIEND REQUEST", new Vector2(0.5f, 0.63f),
            Vector2.zero, new Vector2(300f, 58f));
        add.onClick.AddListener(SubmitRequest);

        statusText = MakeText(panel.transform, "Add people using their in-game ID. They must accept first.",
            18, new Vector2(0.08f, 0.52f), new Vector2(0.92f, 0.61f), TextAnchor.MiddleCenter);

        friendsText = MakeText(panel.transform, "", 22, new Vector2(0.10f, 0.15f),
            new Vector2(0.90f, 0.50f), TextAnchor.UpperLeft);

        MakeText(panel.transform,
            "Never share your phone number, password, OTP or private details. Block or report anyone who makes you uncomfortable.",
            16, new Vector2(0.08f, 0.07f), new Vector2(0.92f, 0.14f), TextAnchor.MiddleCenter);

        Button close = MakeButton(panel.transform, "CLOSE", new Vector2(0.5f, 0f),
            new Vector2(0f, 28f), new Vector2(170f, 54f));
        close.onClick.AddListener(() => panel.SetActive(false));

        RefreshFriends();
        panel.SetActive(false);
    }

    private void SubmitRequest()
    {
        string gameId = Clean(gameIdInput != null ? gameIdInput.text : "");
        if (gameId.Length < 3)
        {
            SetStatus("Enter a valid in-game ID (at least 3 characters).");
            return;
        }
        if (uniqueFriends.Contains(gameId))
        {
            SetStatus("This player is already on your friends list.");
            return;
        }

        FriendRequestSubmitted?.Invoke(gameId);
        SetStatus("Request prepared. Online delivery and recipient approval are not connected in this prototype.");
        if (gameIdInput != null) gameIdInput.text = "";
    }

    private void TogglePanel()
    {
        if (panel == null) return;
        RefreshFriends();
        panel.SetActive(!panel.activeSelf);
    }

    private void RefreshFriends()
    {
        if (friendsText == null) return;
        if (countText != null) countText.text = "FRIENDS  " + uniqueFriends.Count + " / " + Mathf.Clamp(maximumFriends, 1, 500);
        if (uniqueFriends.Count == 0)
        {
            friendsText.text = "No confirmed friends yet.\n\nFriend requests appear here only after the other player accepts.";
            return;
        }

        List<string> sorted = new List<string>(uniqueFriends);
        sorted.Sort(StringComparer.OrdinalIgnoreCase);
        string output = "";
        for (int i = 0; i < sorted.Count; i++)
            output += "•  " + sorted[i] + (i == sorted.Count - 1 ? "" : "\n");
        friendsText.text = output;
    }

    private void SetStatus(string message)
    {
        if (statusText != null) statusText.text = message;
    }

    private static string Clean(string value) => string.IsNullOrWhiteSpace(value) ? "" : value.Trim();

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
        go.AddComponent<Image>().color = new Color(0.08f, 0.3f, 0.56f, 0.96f);
        Button button = go.AddComponent<Button>();
        Text text = MakeText(go.transform, label, 20, Vector2.zero, Vector2.one, TextAnchor.MiddleCenter);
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
        rect.offsetMin = new Vector2(10f, 4f);
        rect.offsetMax = new Vector2(-10f, -4f);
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
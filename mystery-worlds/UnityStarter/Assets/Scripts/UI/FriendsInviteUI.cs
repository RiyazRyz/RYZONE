using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Friends-only invite panel prototype.
/// The approved-friends list must come from a trusted account/friends service before release.
/// This component only queues local UI requests; it does not send network invitations.
/// </summary>
public sealed class FriendsInviteUI : MonoBehaviour
{
    [Header("Prototype allowlist — populate only from the authenticated friends service")]
    [SerializeField] private string[] approvedFriendNames = new string[0];
    [SerializeField] private int maximumPendingInvites = 3;

    private readonly List<string> pendingInvites = new List<string>();
    private InputField friendNameInput;
    private Text statusText;
    private Text pendingText;
    private GameObject panel;

    private void Start()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObject = new GameObject("Friends Invite Canvas");
            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasObject.AddComponent<GraphicRaycaster>();
        }

        Button open = MakeButton(canvas.transform, "INVITE FRIEND", new Vector2(1f, 1f),
            new Vector2(-145f, -305f), new Vector2(250f, 70f));
        open.onClick.AddListener(TogglePanel);
        BuildPanel(canvas.transform);
    }

    private void BuildPanel(Transform parent)
    {
        panel = new GameObject("Friends Invite Panel");
        panel.transform.SetParent(parent, false);
        RectTransform root = panel.AddComponent<RectTransform>();
        root.anchorMin = new Vector2(0.5f, 0.5f);
        root.anchorMax = new Vector2(0.5f, 0.5f);
        root.pivot = new Vector2(0.5f, 0.5f);
        root.sizeDelta = new Vector2(700f, 600f);
        panel.AddComponent<Image>().color = new Color(0.025f, 0.075f, 0.14f, 0.98f);

        MakeText(panel.transform, "INVITE FRIENDS", 36, new Vector2(0.08f, 0.82f),
            new Vector2(0.92f, 0.95f), TextAnchor.MiddleCenter);

        GameObject inputObject = new GameObject("Friend Name Input");
        inputObject.transform.SetParent(panel.transform, false);
        RectTransform inputRect = inputObject.AddComponent<RectTransform>();
        inputRect.anchorMin = new Vector2(0.1f, 0.68f);
        inputRect.anchorMax = new Vector2(0.9f, 0.79f);
        inputRect.offsetMin = Vector2.zero; inputRect.offsetMax = Vector2.zero;
        inputObject.AddComponent<Image>().color = Color.white;
        friendNameInput = inputObject.AddComponent<InputField>();
        Text inputText = MakeText(inputObject.transform, "", 24, Vector2.zero, Vector2.one, TextAnchor.MiddleLeft);
        inputText.color = new Color(0.05f, 0.1f, 0.16f);
        inputText.raycastTarget = false;
        friendNameInput.textComponent = inputText;
        friendNameInput.targetGraphic = inputObject.GetComponent<Image>();
        friendNameInput.characterLimit = 32;
        friendNameInput.contentType = InputField.ContentType.Standard;

        Button send = MakeButton(panel.transform, "SEND INVITE", new Vector2(0.5f, 0.58f),
            new Vector2(0f, 0f), new Vector2(220f, 65f));
        send.onClick.AddListener(QueueInvite);

        statusText = MakeText(panel.transform, "Only approved friends can be invited.", 20,
            new Vector2(0.08f, 0.43f), new Vector2(0.92f, 0.55f), TextAnchor.MiddleCenter);
        pendingText = MakeText(panel.transform, "", 22, new Vector2(0.08f, 0.18f),
            new Vector2(0.92f, 0.4f), TextAnchor.UpperCenter);

        MakeText(panel.transform,
            "Invites are optional. Blocked users must never appear in the approved friends list.\nThis prototype does not send real online invitations.",
            17, new Vector2(0.08f, 0.07f), new Vector2(0.92f, 0.17f), TextAnchor.MiddleCenter);

        Button close = MakeButton(panel.transform, "CLOSE", new Vector2(0.5f, 0f),
            new Vector2(0f, 28f), new Vector2(160f, 55f));
        close.onClick.AddListener(() => panel.SetActive(false));
        RefreshPending();
        panel.SetActive(false);
    }

    /// <summary>Open the existing local friends invite panel from another UI.</summary>
    public void OpenInvitePanel()
    {
        if (panel == null)
            return;

        panel.SetActive(true);
        RefreshPending();
    }

    private void TogglePanel()
    {
        if (panel == null) return;
        panel.SetActive(!panel.activeSelf);
        if (panel.activeSelf) RefreshPending();
    }

    private void QueueInvite()
    {
        string requestedName = friendNameInput == null ? "" : friendNameInput.text.Trim();
        if (string.IsNullOrEmpty(requestedName))
        {
            SetStatus("Enter a friend name first.");
            return;
        }
        if (!IsApprovedFriend(requestedName))
        {
            SetStatus("This name is not in your approved friends list.");
            return;
        }
        if (pendingInvites.Contains(requestedName))
        {
            SetStatus("An invite is already pending for this friend.");
            return;
        }
        if (pendingInvites.Count >= Mathf.Clamp(maximumPendingInvites, 1, 3))
        {
            SetStatus("Your team invite limit has been reached.");
            return;
        }

        pendingInvites.Add(requestedName);
        friendNameInput.text = "";
        SetStatus("Added to the local invite queue. Online sending is not connected yet.");
        RefreshPending();
    }

    private bool IsApprovedFriend(string requestedName)
    {
        if (approvedFriendNames == null) return false;
        foreach (string approved in approvedFriendNames)
            if (!string.IsNullOrWhiteSpace(approved) &&
                string.Equals(approved.Trim(), requestedName, System.StringComparison.OrdinalIgnoreCase))
                return true;
        return false;
    }

    private void SetStatus(string message)
    {
        if (statusText != null) statusText.text = message;
    }

    private void RefreshPending()
    {
        if (pendingText == null) return;
        if (pendingInvites.Count == 0)
        {
            pendingText.text = "PENDING INVITES\nNone yet";
            return;
        }
        string value = "PENDING INVITES\n";
        for (int i = 0; i < pendingInvites.Count; i++)
            value += (i + 1) + ". " + pendingInvites[i] + (i == pendingInvites.Count - 1 ? "" : "\n");
        pendingText.text = value;
    }

    private static Button MakeButton(Transform parent, string label, Vector2 anchor,
        Vector2 offset, Vector2 size)
    {
        GameObject go = new GameObject(label + " Button");
        go.transform.SetParent(parent, false);
        RectTransform rect = go.AddComponent<RectTransform>();
        rect.anchorMin = anchor; rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size; rect.anchoredPosition = offset;
        go.AddComponent<Image>().color = new Color(0.08f, 0.3f, 0.56f, 0.96f);
        Button button = go.AddComponent<Button>();
        Text text = MakeText(go.transform, label, 22, Vector2.zero, Vector2.one, TextAnchor.MiddleCenter);
        text.fontStyle = FontStyle.Bold;
        return button;
    }

    private static Text MakeText(Transform parent, string value, int size,
        Vector2 anchorMin, Vector2 anchorMax, TextAnchor alignment)
    {
        GameObject go = new GameObject("Text");
        go.transform.SetParent(parent, false);
        RectTransform rect = go.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin; rect.anchorMax = anchorMax;
        rect.offsetMin = new Vector2(12f, 4f); rect.offsetMax = new Vector2(-12f, -4f);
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

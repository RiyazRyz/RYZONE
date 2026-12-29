using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Incoming friend-request inbox prototype with Accept and Reject actions.
/// Actions emit events for a trusted server adapter. A request becomes a friend
/// only after the server confirms acceptance; this local UI never grants friendship.
/// </summary>
public sealed class FriendRequestInboxUI : MonoBehaviour
{
    public event Action<string> AcceptRequested;
    public event Action<string> RejectRequested;

    [SerializeField, Range(1, 50)] private int maximumPendingRequests = 20;

    private readonly List<string> pending = new List<string>();
    private readonly HashSet<string> pendingLookup = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    private readonly List<GameObject> requestRows = new List<GameObject>();

    private GameObject panel;
    private Transform listRoot;
    private Text statusText;
    private Text countText;

    private void Start()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObject = new GameObject("Friend Request Inbox Canvas");
            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasObject.AddComponent<GraphicRaycaster>();
        }

        Button open = MakeButton(canvas.transform, "REQUESTS", new Vector2(1f, 1f),
            new Vector2(-120f, -475f), new Vector2(220f, 66f));
        open.onClick.AddListener(TogglePanel);
        BuildPanel(canvas.transform);
    }

    /// <summary>Call when the authenticated server delivers a valid incoming request.</summary>
    public bool QueueIncomingRequest(string requesterDisplayName)
    {
        string name = Clean(requesterDisplayName);
        if (name.Length < 2 || pending.Count >= maximumPendingRequests || !pendingLookup.Add(name))
            return false;

        pending.Add(name);
        RefreshRows();
        return true;
    }

    /// <summary>Call only after the server confirms the accepted request.</summary>
    public bool ConfirmAccepted(string requesterDisplayName)
    {
        return RemovePending(requesterDisplayName);
    }

    /// <summary>Call after the server confirms rejection or cancellation.</summary>
    public bool ConfirmRejected(string requesterDisplayName)
    {
        return RemovePending(requesterDisplayName);
    }

    public void LoadPendingRequests(string[] requesterNames)
    {
        pending.Clear();
        pendingLookup.Clear();
        if (requesterNames != null)
        {
            for (int i = 0; i < requesterNames.Length && pending.Count < maximumPendingRequests; i++)
            {
                string name = Clean(requesterNames[i]);
                if (name.Length >= 2 && pendingLookup.Add(name)) pending.Add(name);
            }
        }
        RefreshRows();
    }

    private bool RemovePending(string requesterDisplayName)
    {
        string name = Clean(requesterDisplayName);
        if (!pendingLookup.Remove(name)) return false;
        pending.RemoveAll(x => string.Equals(x, name, StringComparison.OrdinalIgnoreCase));
        RefreshRows();
        return true;
    }

    private void BuildPanel(Transform parent)
    {
        panel = new GameObject("Friend Request Inbox Panel");
        panel.transform.SetParent(parent, false);
        RectTransform rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(720f, 700f);
        panel.AddComponent<Image>().color = new Color(0.025f, 0.075f, 0.14f, 0.98f);

        MakeText(panel.transform, "FRIEND REQUESTS", 34,
            new Vector2(0.06f, 0.88f), new Vector2(0.94f, 0.97f), TextAnchor.MiddleCenter);
        countText = MakeText(panel.transform, "", 20,
            new Vector2(0.08f, 0.82f), new Vector2(0.92f, 0.88f), TextAnchor.MiddleCenter);

        GameObject scroll = new GameObject("Requests Scroll Area");
        scroll.transform.SetParent(panel.transform, false);
        RectTransform scrollRect = scroll.AddComponent<RectTransform>();
        scrollRect.anchorMin = new Vector2(0.07f, 0.20f);
        scrollRect.anchorMax = new Vector2(0.93f, 0.80f);
        scrollRect.offsetMin = Vector2.zero;
        scrollRect.offsetMax = Vector2.zero;
        scroll.AddComponent<Image>().color = new Color(0.04f, 0.11f, 0.19f, 1f);
        ScrollRect scrollView = scroll.AddComponent<ScrollRect>();
        scrollView.horizontal = false;

        GameObject content = new GameObject("Request Rows");
        content.transform.SetParent(scroll.transform, false);
        RectTransform contentRect = content.AddComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0f, 1f);
        contentRect.anchorMax = new Vector2(1f, 1f);
        contentRect.pivot = new Vector2(0.5f, 1f);
        contentRect.sizeDelta = new Vector2(0f, 100f);
        VerticalLayoutGroup layout = content.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(12, 12, 12, 12);
        layout.spacing = 10f;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        ContentSizeFitter fitter = content.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scrollView.viewport = scrollRect;
        scrollView.content = contentRect;
        listRoot = content.transform;

        statusText = MakeText(panel.transform,
            "Accept only people you know or feel comfortable connecting with.",
            17, new Vector2(0.06f, 0.11f), new Vector2(0.94f, 0.19f), TextAnchor.MiddleCenter);

        Button close = MakeButton(panel.transform, "CLOSE", new Vector2(0.5f, 0f),
            new Vector2(0f, 28f), new Vector2(170f, 54f));
        close.onClick.AddListener(() => panel.SetActive(false));

        RefreshRows();
        panel.SetActive(false);
    }

    private void TogglePanel()
    {
        if (panel == null) return;
        panel.SetActive(!panel.activeSelf);
        if (panel.activeSelf) RefreshRows();
    }

    private void RefreshRows()
    {
        if (countText != null) countText.text = "PENDING  " + pending.Count + " / " + maximumPendingRequests;
        if (listRoot == null) return;

        for (int i = 0; i < requestRows.Count; i++)
            if (requestRows[i] != null) Destroy(requestRows[i]);
        requestRows.Clear();

        if (pending.Count == 0)
        {
            GameObject empty = new GameObject("No Requests");
            empty.transform.SetParent(listRoot, false);
            LayoutElement element = empty.AddComponent<LayoutElement>();
            element.preferredHeight = 90f;
            Text label = empty.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            label.fontSize = 22;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = Color.white;
            label.text = "No pending friend requests.";
            requestRows.Add(empty);
            return;
        }

        for (int i = 0; i < pending.Count; i++)
            CreateRequestRow(pending[i]);
    }

    private void CreateRequestRow(string requester)
    {
        GameObject row = new GameObject("Request - " + requester);
        row.transform.SetParent(listRoot, false);
        LayoutElement rowLayout = row.AddComponent<LayoutElement>();
        rowLayout.preferredHeight = 76f;

        Image background = row.AddComponent<Image>();
        background.color = new Color(0.07f, 0.17f, 0.27f, 1f);

        Text name = MakeText(row.transform, requester, 20,
            new Vector2(0.02f, 0f), new Vector2(0.43f, 1f), TextAnchor.MiddleLeft);
        name.fontStyle = FontStyle.Bold;

        Button accept = MakeButton(row.transform, "ACCEPT", new Vector2(0.66f, 0.5f),
            Vector2.zero, new Vector2(130f, 52f));
        Button reject = MakeButton(row.transform, "REJECT", new Vector2(0.88f, 0.5f),
            Vector2.zero, new Vector2(130f, 52f));

        accept.onClick.AddListener(() =>
        {
            AcceptRequested?.Invoke(requester);
            SetStatus("Accept request sent for server confirmation.");
        });
        reject.onClick.AddListener(() =>
        {
            RejectRequested?.Invoke(requester);
            SetStatus("Reject request sent for server confirmation.");
        });
        requestRows.Add(row);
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
        go.AddComponent<Image>().color = label == "REJECT"
            ? new Color(0.42f, 0.16f, 0.20f, 1f)
            : new Color(0.08f, 0.3f, 0.56f, 0.96f);
        Button button = go.AddComponent<Button>();
        Text text = MakeText(go.transform, label, 18, Vector2.zero, Vector2.one, TextAnchor.MiddleCenter);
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
        rect.offsetMin = new Vector2(8f, 4f);
        rect.offsetMax = new Vector2(-8f, -4f);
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
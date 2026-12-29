using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Four-slot local team lobby UI prototype.
/// This displays roster data supplied by the Inspector or future approved matchmaking code.
/// It does not connect players or send invitations by itself.
/// </summary>
public sealed class TeamLobbyUI : MonoBehaviour
{
    [Header("Local prototype roster (slot 1 is the player)")]
    [SerializeField] private string[] memberNames = { "RIYZONE", "", "", "" };
    [SerializeField] private string teamTitle = "ADVENTURE TEAM";
    [SerializeField] private bool[] memberReady = new bool[4];
    [SerializeField] private string[] avatarLabels = { "R", "", "", "" };

    private GameObject panel;
    private Text rosterText;
    private Text teamCountText;
    private Text readyButtonLabel;
    private Text readySummaryText;
    private int localPlayerSlot = 0;

    /// <summary>True when the local player is present; teams may contain 1 to 4 players.</summary>
    public bool CanStartMatch => CountMembers() >= 1 && CountMembers() <= 4 && AreAllMembersReady();

    public int CurrentTeamSize => CountMembers();

    private void Start()
    {
        if (memberNames == null || memberNames.Length != 4)
        {
            string[] fixedSlots = new string[4];
            if (memberNames != null)
                for (int i = 0; i < Mathf.Min(4, memberNames.Length); i++)
                    fixedSlots[i] = memberNames[i];
            memberNames = fixedSlots;
        }
        if (memberReady == null || memberReady.Length != 4) memberReady = new bool[4];
        if (avatarLabels == null || avatarLabels.Length != 4) avatarLabels = new string[4];

        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObject = new GameObject("Team Lobby Canvas");
            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasObject.AddComponent<GraphicRaycaster>();
        }

        Button open = MakeButton(canvas.transform, "TEAM", new Vector2(1f, 1f),
            new Vector2(-112f, -220f), new Vector2(190f, 70f));
        open.onClick.AddListener(TogglePanel);
        BuildPanel(canvas.transform);
    }

    private void BuildPanel(Transform parent)
    {
        panel = new GameObject("Four Player Team Panel");
        panel.transform.SetParent(parent, false);
        RectTransform panelRect = panel.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(700f, 650f);
        panel.AddComponent<Image>().color = new Color(0.025f, 0.075f, 0.14f, 0.97f);

        MakeText(panel.transform, teamTitle, 38, new Vector2(0.08f, 0.82f),
            new Vector2(0.92f, 0.95f), TextAnchor.MiddleCenter);

        teamCountText = MakeText(panel.transform, "TEAM SIZE: 1 / 4", 24,
            new Vector2(0.08f, 0.75f), new Vector2(0.92f, 0.82f), TextAnchor.MiddleCenter);

        rosterText = MakeText(panel.transform, "", 25, new Vector2(0.08f, 0.39f),
            new Vector2(0.92f, 0.74f), TextAnchor.MiddleCenter);

        readySummaryText = MakeText(panel.transform, "Waiting for players to ready up.", 18,
            new Vector2(0.08f, 0.31f), new Vector2(0.92f, 0.39f), TextAnchor.MiddleCenter);

        Button ready = MakeButton(panel.transform, "READY", new Vector2(0.5f, 0.23f),
            new Vector2(0f, 0f), new Vector2(230f, 58f));
        readyButtonLabel = ready.GetComponentInChildren<Text>();
        ready.onClick.AddListener(ToggleLocalReady);

        MakeText(panel.transform,
            "Invite and online matchmaking will be connected in a later network milestone.\nFriends-only team access; no public stranger invites by default.",
            19, new Vector2(0.08f, 0.16f), new Vector2(0.92f, 0.32f), TextAnchor.MiddleCenter);

        Button close = MakeButton(panel.transform, "CLOSE", new Vector2(0.5f, 0f),
            new Vector2(0f, 55f), new Vector2(190f, 64f));
        close.onClick.AddListener(() => panel.SetActive(false));
        RefreshRoster();
        panel.SetActive(false);
    }

    private void TogglePanel()
    {
        if (panel == null) return;
        RefreshRoster();
        panel.SetActive(!panel.activeSelf);
    }

    /// <summary>Sets a displayed roster slot. Connect this to trusted friends-only matchmaking later.</summary>
    public bool SetMember(int slot, string displayName)
    {
        if (slot < 0 || slot >= 4 || string.IsNullOrWhiteSpace(displayName)) return false;
        memberNames[slot] = displayName.Trim();
        if (string.IsNullOrWhiteSpace(avatarLabels[slot])) avatarLabels[slot] = displayName.Trim().Substring(0, 1).ToUpperInvariant();
        RefreshRoster();
        return true;
    }

    public bool ClearMember(int slot)
    {
        if (slot < 0 || slot >= 4 || slot == localPlayerSlot) return false;
        memberNames[slot] = "";
        memberReady[slot] = false;
        avatarLabels[slot] = "";
        RefreshRoster();
        return true;
    }

    public bool SetMemberReady(int slot, bool isReady)
    {
        if (slot < 0 || slot >= 4 || string.IsNullOrWhiteSpace(memberNames[slot])) return false;
        memberReady[slot] = isReady;
        RefreshRoster();
        return true;
    }

    public bool SetMemberAvatarLabel(int slot, string label)
    {
        if (slot < 0 || slot >= 4 || string.IsNullOrWhiteSpace(memberNames[slot])) return false;
        avatarLabels[slot] = string.IsNullOrWhiteSpace(label) ? "?" : label.Trim().Substring(0, 1).ToUpperInvariant();
        RefreshRoster();
        return true;
    }

    private void ToggleLocalReady()
    {
        memberReady[localPlayerSlot] = !memberReady[localPlayerSlot];
        RefreshRoster();
    }

    private bool AreAllMembersReady()
    {
        for (int i = 0; i < 4; i++)
            if (!string.IsNullOrWhiteSpace(memberNames[i]) && !memberReady[i]) return false;
        return true;
    }

    private int CountMembers()
    {
        if (memberNames == null) return 0;
        int count = 0;
        for (int i = 0; i < memberNames.Length; i++)
            if (!string.IsNullOrWhiteSpace(memberNames[i])) count++;
        return count;
    }

    private void RefreshRoster()
    {
        if (rosterText == null) return;
        if (teamCountText != null)
            teamCountText.text = "TEAM SIZE: " + CountMembers() + " / 4";
        string lines = "";
        for (int i = 0; i < 4; i++)
        {
            string name = string.IsNullOrWhiteSpace(memberNames[i]) ? "Empty slot" : memberNames[i];
            string avatar = string.IsNullOrWhiteSpace(avatarLabels[i]) ? "?" : avatarLabels[i];
            string state = string.IsNullOrWhiteSpace(memberNames[i]) ? "OPEN" : (memberReady[i] ? "READY" : "NOT READY");
            lines += "[" + avatar + "]  PLAYER " + (i + 1) + "   •   " + name + "   •   " + state;
            if (i == localPlayerSlot) lines += "  (YOU)";
            if (i < 3) lines += "\\n\\n";
        }
        rosterText.text = lines;
        if (readySummaryText != null)
            readySummaryText.text = AreAllMembersReady() ? "ALL PLAYERS READY — ROOM CAN START" : "Waiting for every joined player to be READY.";
        if (readyButtonLabel != null)
            readyButtonLabel.text = memberReady[localPlayerSlot] ? "NOT READY" : "READY";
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
        Text text = MakeText(go.transform, label, 25, Vector2.zero, Vector2.one, TextAnchor.MiddleCenter);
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
        rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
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

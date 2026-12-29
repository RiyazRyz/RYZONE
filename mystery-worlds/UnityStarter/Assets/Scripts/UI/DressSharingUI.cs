using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Local prototype for lending an owned cosmetic dress to an approved friend for exactly seven days.
/// Ownership stays with the lender. Borrowed dresses cannot be lent onward.
/// This is not an online service; connect it to authenticated inventory/friend data and server time before release.
/// </summary>
public sealed class DressSharingUI : MonoBehaviour
{
    [Serializable]
    private class DressLoan
    {
        public string dressName;
        public string friendName;
        public long expiresAtUnix;
    }

    [Header("Prototype data only — replace with trusted account data")]
    [SerializeField] private string[] ownedDressNames = { "Forest Explorer" };
    [SerializeField] private string[] approvedFriendNames = { "Friend 1" };
    [SerializeField] private string[] borrowedDressNames = new string[0];

    private const int LoanDays = 7;
    private readonly List<DressLoan> activeLoans = new List<DressLoan>();
    private readonly List<DressLoan> borrowedLoans = new List<DressLoan>();
    private GameObject panel;
    private Text statusText;
    private Text detailsText;
    private int nextFriendIndex;

    public event Action<string, string, DateTime> DressLoanCreated;
    public event Action<string> BorrowedDressReturned;

    private void Start()
    {
        BuildUI();
        Refresh();
    }

    private void Update()
    {
        if (ExpireLoans())
            Refresh();
    }

    /// <summary>Shares an owned dress with a friend in the approved-friends list for seven days.</summary>
    public bool TryShareDress(string dressName, string friendName)
    {
        if (string.IsNullOrWhiteSpace(dressName) || string.IsNullOrWhiteSpace(friendName))
            return false;
        if (!Contains(ownedDressNames, dressName) || Contains(borrowedDressNames, dressName))
            return false;
        if (!Contains(approvedFriendNames, friendName))
            return false;
        if (activeLoans.Exists(x => Same(x.dressName, dressName)))
            return false;

        DateTime expiry = DateTime.UtcNow.AddDays(LoanDays);
        activeLoans.Add(new DressLoan
        {
            dressName = dressName.Trim(),
            friendName = friendName.Trim(),
            expiresAtUnix = new DateTimeOffset(expiry).ToUnixTimeSeconds()
        });
        DressLoanCreated?.Invoke(dressName.Trim(), friendName.Trim(), expiry);
        Refresh();
        return true;
    }

    /// <summary>Records a borrowed dress locally. A borrowed dress cannot be shared onward.</summary>
    public bool TryAcceptBorrowedDress(string dressName, string lenderName, DateTime expiresAtUtc)
    {
        if (string.IsNullOrWhiteSpace(dressName) || string.IsNullOrWhiteSpace(lenderName))
            return false;
        if (Contains(ownedDressNames, dressName) || Contains(borrowedDressNames, dressName))
            return false;
        if (expiresAtUtc <= DateTime.UtcNow)
            return false;

        if (borrowedDressNames == null) borrowedDressNames = new string[0];
        Array.Resize(ref borrowedDressNames, borrowedDressNames.Length + 1);
        borrowedDressNames[borrowedDressNames.Length - 1] = dressName.Trim();
        borrowedLoans.Add(new DressLoan
        {
            dressName = dressName.Trim(),
            friendName = lenderName.Trim(),
            expiresAtUnix = new DateTimeOffset(expiresAtUtc).ToUnixTimeSeconds()
        });
        Refresh();
        return true;
    }

    /// <summary>Returns a borrowed dress early. Its owner remains the lender.</summary>
    public bool TryReturnBorrowedDress(string dressName)
    {
        int index = Array.FindIndex(borrowedDressNames, x => Same(x, dressName));
        if (index < 0) return false;

        List<string> items = new List<string>(borrowedDressNames);
        string returnedName = items[index];
        items.RemoveAt(index);
        borrowedDressNames = items.ToArray();
        borrowedLoans.RemoveAll(x => Same(x.dressName, returnedName));
        BorrowedDressReturned?.Invoke(returnedName);
        Refresh();
        return true;
    }

    public bool IsBorrowedDress(string dressName) => Contains(borrowedDressNames, dressName);

    private bool ExpireLoans()
    {
        long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        int before = activeLoans.Count + borrowedLoans.Count;
        activeLoans.RemoveAll(x => x.expiresAtUnix <= now);
        List<string> expiredBorrowed = borrowedLoans.FindAll(x => x.expiresAtUnix <= now)
            .ConvertAll(x => x.dressName);
        borrowedLoans.RemoveAll(x => x.expiresAtUnix <= now);
        if (expiredBorrowed.Count > 0)
        {
            List<string> remaining = new List<string>(borrowedDressNames);
            foreach (string name in expiredBorrowed) remaining.RemoveAll(x => Same(x, name));
            borrowedDressNames = remaining.ToArray();
            foreach (string name in expiredBorrowed) BorrowedDressReturned?.Invoke(name);
        }
        return before != activeLoans.Count + borrowedLoans.Count;
    }

    private void BuildUI()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObject = new GameObject("Dress Sharing Canvas");
            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasObject.AddComponent<GraphicRaycaster>();
        }

        Button open = MakeButton(canvas.transform, "DRESS SHARE", new Vector2(1f, 1f),
            new Vector2(-145f, -305f), new Vector2(240f, 68f));
        open.onClick.AddListener(() =>
        {
            Refresh();
            panel.SetActive(!panel.activeSelf);
        });

        panel = new GameObject("Dress Sharing Panel");
        panel.transform.SetParent(canvas.transform, false);
        RectTransform rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(760f, 650f);
        panel.AddComponent<Image>().color = new Color(0.025f, 0.075f, 0.14f, 0.98f);

        MakeText(panel.transform, "DRESS SHARING", 36, new Vector2(0.06f, 0.86f),
            new Vector2(0.94f, 0.97f), TextAnchor.MiddleCenter);
        statusText = MakeText(panel.transform, "Your ownership stays with you. Loan period: 7 days.",
            21, new Vector2(0.07f, 0.77f), new Vector2(0.93f, 0.86f), TextAnchor.MiddleCenter);
        detailsText = MakeText(panel.transform, "", 19, new Vector2(0.07f, 0.2f),
            new Vector2(0.93f, 0.76f), TextAnchor.UpperLeft);

        Button share = MakeButton(panel.transform, "SHARE WITH NEXT APPROVED FRIEND",
            new Vector2(0.5f, 0.13f), Vector2.zero, new Vector2(480f, 62f));
        share.onClick.AddListener(ShareNextOwnedDress);

        Button close = MakeButton(panel.transform, "CLOSE", new Vector2(0.5f, 0.035f),
            Vector2.zero, new Vector2(190f, 54f));
        close.onClick.AddListener(() => panel.SetActive(false));
        panel.SetActive(false);
    }

    private void ShareNextOwnedDress()
    {
        if (approvedFriendNames == null || approvedFriendNames.Length == 0)
        {
            statusText.text = "No approved friends are available in this local prototype.";
            return;
        }

        if (ownedDressNames != null)
        {
            foreach (string dress in ownedDressNames)
            {
                if (string.IsNullOrWhiteSpace(dress) || Contains(borrowedDressNames, dress) ||
                    activeLoans.Exists(x => Same(x.dressName, dress)))
                    continue;

                string friend = approvedFriendNames[nextFriendIndex % approvedFriendNames.Length];
                nextFriendIndex++;
                if (TryShareDress(dress, friend))
                {
                    statusText.text = dress + " is locally marked as lent to " + friend + " for 7 days.";
                    return;
                }
            }
        }
        statusText.text = "No available owned dress to share. Borrowed or already-lent dresses cannot be shared.";
    }

    private void Refresh()
    {
        if (detailsText == null) return;
        long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        string text = "YOUR DRESSES\n";
        if (ownedDressNames != null)
            foreach (string dress in ownedDressNames)
                if (!string.IsNullOrWhiteSpace(dress))
                {
                    DressLoan loan = activeLoans.Find(x => Same(x.dressName, dress));
                    text += "• " + dress + (loan == null ? " — AVAILABLE" :
                        " — LENT TO " + loan.friendName + " (" + Remaining(loan.expiresAtUnix, now) + " left)") + "\n";
                }

        text += "\nBORROWED DRESSES\n";
        if (borrowedLoans.Count == 0) text += "• None\n";
        foreach (DressLoan loan in borrowedLoans)
            text += "• " + loan.dressName + " — from " + loan.friendName + " (" +
                Remaining(loan.expiresAtUnix, now) + " left)\n";
        text += "\nBorrowed dresses cannot be shared onward. Expired loans return automatically in this local session.";
        detailsText.text = text;
    }

    private static string Remaining(long expiry, long now)
    {
        TimeSpan span = TimeSpan.FromSeconds(Math.Max(0, expiry - now));
        return span.Days + "d " + span.Hours + "h";
    }

    private static bool Contains(string[] values, string target)
    {
        if (values == null || string.IsNullOrWhiteSpace(target)) return false;
        foreach (string value in values) if (Same(value, target)) return true;
        return false;
    }

    private static bool Same(string a, string b) =>
        string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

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

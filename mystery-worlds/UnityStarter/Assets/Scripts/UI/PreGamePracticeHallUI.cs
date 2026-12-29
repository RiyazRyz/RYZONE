using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Local UI prototype for the pre-game practice hall.
/// Players choose a team size (1-4), enter one shared hall, test demo powers,
/// and see a 60-second countdown. Sponsor messages rotate passively on TV screens.
/// This is not online matchmaking, real ad playback, or a networked shared room.
/// </summary>
public sealed class PreGamePracticeHallUI : MonoBehaviour
{
    public event Action<int> TeamSizeSelected;
    public event Action<string> DemoPowerSelected;
    public event Action AdventureStartRequested;

    [Header("Hall settings")]
    [SerializeField, Range(1, 4)] private int selectedTeamSize = 4;
    [SerializeField, Min(10f)] private float countdownSeconds = 60f;
    [SerializeField] private string[] demoPowers =
        { "BLUE ENERGY", "CRYSTAL SHIELD", "WIND CONTROL", "THUNDER", "SKY JUMP" };
    [SerializeField] private string[] sponsorMessages =
        { "SPONSOR TV 1  •  DRESS SHOWCASE", "SPONSOR TV 2  •  GAME GEAR",
          "SPONSOR TV 3  •  ADVENTURE PARTNER" };

    private GameObject panel;
    private Text timerText;
    private Text hallStatusText;
    private Text adText;
    private Button readyButton;
    private float remaining;
    private float adRotation;
    private bool hallActive;
    private bool localReady;
    private bool adventureStarted;

    private void Start()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObject = new GameObject("Pre-Game Practice Hall Canvas");
            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasObject.AddComponent<GraphicRaycaster>();
        }

        Button open = MakeButton(canvas.transform, "PRACTICE HALL", new Vector2(0.5f, 1f),
            new Vector2(0f, -205f), new Vector2(300f, 72f));
        open.onClick.AddListener(() => { if (panel != null) panel.SetActive(true); });
        BuildPanel(canvas.transform);
    }

    private void BuildPanel(Transform parent)
    {
        panel = new GameObject("Pre-Game Practice Hall Panel");
        panel.transform.SetParent(parent, false);
        RectTransform rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(900f, 780f);
        panel.AddComponent<Image>().color = new Color(0.025f, 0.075f, 0.14f, 0.98f);

        MakeText(panel.transform, "PRE-GAME PRACTICE HALL", 34,
            new Vector2(0.05f, 0.88f), new Vector2(0.95f, 0.97f), TextAnchor.MiddleCenter);
        MakeText(panel.transform, "Choose how many players enter this same hall together",
            20, new Vector2(0.06f, 0.81f), new Vector2(0.94f, 0.88f), TextAnchor.MiddleCenter);

        for (int i = 1; i <= 4; i++)
        {
            int count = i;
            Button sizeButton = MakeButton(panel.transform, i + " PLAYER" + (i == 1 ? "" : "S"),
                new Vector2(0.5f, 0.73f), new Vector2((i - 2.5f) * 190f, 0f), new Vector2(170f, 58f));
            sizeButton.onClick.AddListener(() => EnterHall(count));
        }

        timerText = MakeText(panel.transform, "60", 48,
            new Vector2(0.36f, 0.61f), new Vector2(0.64f, 0.70f), TextAnchor.MiddleCenter);
        hallStatusText = MakeText(panel.transform, "Select 1, 2, 3 or 4 players to enter.",
            19, new Vector2(0.08f, 0.54f), new Vector2(0.92f, 0.61f), TextAnchor.MiddleCenter);

        MakeText(panel.transform, "TRY DEMO POWERS", 23,
            new Vector2(0.08f, 0.46f), new Vector2(0.92f, 0.53f), TextAnchor.MiddleCenter);
        for (int i = 0; i < demoPowers.Length; i++)
        {
            int index = i;
            float x = (i % 3) - 1;
            float y = i < 3 ? 0.39f : 0.31f;
            Button power = MakeButton(panel.transform, demoPowers[i],
                new Vector2(0.5f, y), new Vector2(x * 245f, 0f), new Vector2(220f, 54f));
            power.onClick.AddListener(() => UseDemoPower(demoPowers[index]));
        }

        adText = MakeText(panel.transform, "SPONSOR TV  •  Ads play quietly in the background",
            20, new Vector2(0.08f, 0.20f), new Vector2(0.92f, 0.27f), TextAnchor.MiddleCenter);

        readyButton = MakeButton(panel.transform, "READY", new Vector2(0.32f, 0.105f),
            Vector2.zero, new Vector2(220f, 60f));
        readyButton.onClick.AddListener(ToggleReady);

        Button start = MakeButton(panel.transform, "START ADVENTURE", new Vector2(0.70f, 0.105f),
            Vector2.zero, new Vector2(280f, 60f));
        start.onClick.AddListener(StartAdventure);

        Button close = MakeButton(panel.transform, "CLOSE", new Vector2(0.5f, 0.035f),
            Vector2.zero, new Vector2(170f, 48f));
        close.onClick.AddListener(() => panel.SetActive(false));
        panel.SetActive(false);
    }

    private void Update()
    {
        if (!hallActive || adventureStarted) return;

        remaining = Mathf.Max(0f, remaining - Time.deltaTime);
        if (timerText != null) timerText.text = Mathf.CeilToInt(remaining).ToString() + " SEC";

        adRotation += Time.deltaTime;
        if (adText != null && sponsorMessages != null && sponsorMessages.Length > 0 && adRotation >= 8f)
        {
            adRotation = 0f;
            int index = (Mathf.FloorToInt(Time.time / 8f)) % sponsorMessages.Length;
            adText.text = sponsorMessages[index] + "  •  Playing in background";
        }

        if (remaining <= 0f) StartAdventure();
    }

    public void EnterHall(int teamSize)
    {
        selectedTeamSize = Mathf.Clamp(teamSize, 1, 4);
        remaining = countdownSeconds;
        adRotation = 0f;
        hallActive = true;
        adventureStarted = false;
        localReady = false;
        if (timerText != null) timerText.text = Mathf.CeilToInt(remaining) + " SEC";
        if (hallStatusText != null)
            hallStatusText.text = selectedTeamSize + " player slot(s) selected. Everyone practises together in this hall.";
        if (readyButton != null) readyButton.GetComponentInChildren<Text>().text = "READY";
        TeamSizeSelected?.Invoke(selectedTeamSize);
    }

    public void UseDemoPower(string powerName)
    {
        if (!hallActive || adventureStarted || string.IsNullOrWhiteSpace(powerName)) return;
        if (hallStatusText != null) hallStatusText.text = "Demo power selected: " + powerName + ". Practice freely!";
        DemoPowerSelected?.Invoke(powerName);
    }

    public void ToggleReady()
    {
        if (!hallActive || adventureStarted) return;
        localReady = !localReady;
        if (readyButton != null) readyButton.GetComponentInChildren<Text>().text = localReady ? "NOT READY" : "READY";
        if (hallStatusText != null)
            hallStatusText.text = localReady
                ? "You are READY. Waiting for the team or the countdown."
                : "You are NOT READY. Keep practising until the timer ends.";
    }

    /// <summary>Call only after the trusted room service confirms every joined player is ready.</summary>
    public void SetEveryoneReady(bool everyoneReady)
    {
        if (hallActive && everyoneReady) StartAdventure();
    }

    public void StartAdventure()
    {
        if (!hallActive || adventureStarted) return;
        adventureStarted = true;
        hallActive = false;
        if (hallStatusText != null) hallStatusText.text = "Adventure starting...";
        AdventureStartRequested?.Invoke();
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
        go.AddComponent<Image>().color = new Color(0.08f, 0.3f, 0.56f, 0.98f);
        Button button = go.AddComponent<Button>();
        Text text = MakeText(go.transform, label, 19, Vector2.zero, Vector2.one, TextAnchor.MiddleCenter);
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

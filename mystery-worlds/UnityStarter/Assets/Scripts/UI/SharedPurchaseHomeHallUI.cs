using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Local UI prototype for the shared Purchase Home Hall.
/// A trusted multiplayer service must supply the visitor list and enforce shared-room state.
/// No online presence, purchases, ad playback or payment processing is implemented here.
/// </summary>
public sealed class SharedPurchaseHomeHallUI : MonoBehaviour
{
    [Header("Local prototype only — populate visitors from a trusted room service later")]
    [SerializeField] private string localPlayerName = "You";
    [SerializeField] private string[] prototypeVisitors = { "You" };

    private readonly List<string> visitors = new List<string>();
    private GameObject hallPanel;
    private GameObject infoPanel;
    private Text visitorText;
    private Text infoText;
    private Text languageText;
    private string selectedLanguage = "English";

    public event Action<string> PurchaseCategorySelected;
    public event Action<int> SponsorTVSelected;
    public event Action<string> ScamLanguageSelected;

    private void Start()
    {
        visitors.Clear();
        if (prototypeVisitors != null) visitors.AddRange(prototypeVisitors);
        if (visitors.Count == 0) visitors.Add(localPlayerName);
        BuildUI();
        RefreshVisitors();
    }

    /// <summary>Call with the verified members of the current shared hall from your online room service.</summary>
    public void SetVisitors(string[] verifiedVisitorNames)
    {
        visitors.Clear();
        if (verifiedVisitorNames != null)
        {
            foreach (string name in verifiedVisitorNames)
                if (!string.IsNullOrWhiteSpace(name) && !visitors.Contains(name.Trim()))
                    visitors.Add(name.Trim());
        }
        RefreshVisitors();
    }

    private void BuildUI()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObject = new GameObject("Shared Purchase Hall Canvas");
            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasObject.AddComponent<GraphicRaycaster>();
        }

        Button open = MakeButton(canvas.transform, "PURCHASE HOME HALL",
            new Vector2(1f, 1f), new Vector2(-190f, -390f), new Vector2(330f, 72f));
        open.onClick.AddListener(() => hallPanel.SetActive(!hallPanel.activeSelf));

        hallPanel = MakePanel(canvas.transform, "Shared Purchase Home Hall", new Vector2(1120f, 820f));
        MakeText(hallPanel.transform, "SHARED PURCHASE HOME HALL", 34,
            new Vector2(0.04f, 0.91f), new Vector2(0.96f, 0.99f), TextAnchor.MiddleCenter);
        MakeText(hallPanel.transform, "Meet friends • Browse stores • Watch optional sponsor screens",
            18, new Vector2(0.05f, 0.86f), new Vector2(0.95f, 0.91f), TextAnchor.MiddleCenter);

        visitorText = MakeText(hallPanel.transform, "", 18,
            new Vector2(0.05f, 0.66f), new Vector2(0.95f, 0.84f), TextAnchor.UpperLeft);

        string[] categories = { "DRESS STORE", "POWER STORE", "COIN STORE", "VEHICLE STORE",
            "PET STORE", "KINGDOM STORE", "AVATAR STUDIO" };
        for (int i = 0; i < categories.Length; i++)
        {
            int index = i;
            float x = (i % 4) / 4f;
            float y = i < 4 ? 0.54f : 0.43f;
            Button store = MakeButton(hallPanel.transform, categories[i],
                new Vector2(0.08f + x * 0.88f, y), Vector2.zero, new Vector2(205f, 58f));
            store.onClick.AddListener(() => {\n                PurchaseCategorySelected?.Invoke(categories[index]);\n                ShowInfo(categories[index] +
                "\nStore preview only. Connect approved inventory and age-appropriate purchase services before release.");\n            });
        }

        MakeText(hallPanel.transform, "SPONSOR & SAFETY SCREENS", 20,
            new Vector2(0.05f, 0.31f), new Vector2(0.95f, 0.37f), TextAnchor.MiddleCenter);

        for (int i = 1; i <= 3; i++)
        {
            int tv = i;
            Button screen = MakeButton(hallPanel.transform, "TV " + i + " • SPONSOR ADS",
                new Vector2(0.2f + (i - 1) * 0.3f, 0.25f), Vector2.zero, new Vector2(250f, 66f));
            screen.onClick.AddListener(() =>
            {
                SponsorTVSelected?.Invoke(tv);
                ShowInfo("TV " + tv + " — SPONSOR ADS\nOptional sponsor screen. No forced viewing. Approved campaign playback must be connected separately.");
            });
        }

        Button safetyTV = MakeButton(hallPanel.transform, "TV 4 • SCAM ALERT",
            new Vector2(0.5f, 0.14f), Vector2.zero, new Vector2(300f, 66f));
        safetyTV.onClick.AddListener(OpenScamLanguagePanel);

        Button close = MakeButton(hallPanel.transform, "CLOSE HALL",
            new Vector2(0.5f, 0.045f), Vector2.zero, new Vector2(190f, 52f));
        close.onClick.AddListener(() => hallPanel.SetActive(false));

        infoPanel = MakePanel(canvas.transform, "Hall Information", new Vector2(650f, 380f));
        infoText = MakeText(infoPanel.transform, "", 22,
            new Vector2(0.08f, 0.25f), new Vector2(0.92f, 0.9f), TextAnchor.MiddleCenter);
        Button infoClose = MakeButton(infoPanel.transform, "BACK",
            new Vector2(0.5f, 0.1f), Vector2.zero, new Vector2(180f, 54f));
        infoClose.onClick.AddListener(() => infoPanel.SetActive(false));
        infoPanel.SetActive(false);

        hallPanel.SetActive(false);
    }

    private void OpenScamLanguagePanel()
    {
        infoPanel.SetActive(true);
        infoText.text = "SCAM ALERT — CHOOSE LANGUAGE";
        AddLanguageButton(infoPanel.transform, "தமிழ்", "Tamil", new Vector2(0.25f, 0.58f));
        AddLanguageButton(infoPanel.transform, "English", "English", new Vector2(0.5f, 0.58f));
        AddLanguageButton(infoPanel.transform, "हिन्दी", "Hindi", new Vector2(0.75f, 0.58f));
    }

    private void AddLanguageButton(Transform parent, string label, string language, Vector2 anchor)
    {
        Button button = MakeButton(parent, label, anchor, Vector2.zero, new Vector2(155f, 54f));
        button.onClick.AddListener(() =>
        {
            selectedLanguage = language;
            ScamLanguageSelected?.Invoke(language);
            ShowScamMessage();
        });
    }

    private void ShowScamMessage()
    {
        string message;
        if (selectedLanguage == "Tamil")
            message = "எச்சரிக்கை! யாராவது பணம் கேட்டால் உடனே கொடுக்காதீர்கள். ஆன்லைனில் அறிமுகமானவர்களை உடனே நம்பாதீர்கள். முடிந்தவரை உங்கள் மொபைல் எண்ணைப் பகிராதீர்கள். OTP, Password, UPI PIN யாரிடமும் சொல்லாதீர்கள். தெரியாத Link-களைத் திறக்காதீர்கள். சந்தேகமானவர்களை Block & Report செய்யுங்கள்.";
        else if (selectedLanguage == "Hindi")
            message = "सावधान! किसी अनजान व्यक्ति को पैसे न दें। ऑनलाइन मिले लोगों पर तुरंत भरोसा न करें। अपना फोन नंबर सोच-समझकर साझा करें। OTP, पासवर्ड या UPI PIN किसी को न बताएं। अनजान लिंक न खोलें। संदिग्ध लोगों को ब्लॉक और रिपोर्ट करें।";
        else
            message = "STAY SAFE — Never give money to strangers. Do not trust people you meet online too quickly. Avoid sharing your phone number. Never share your OTP, password or UPI PIN. Do not open unknown links. Block and report suspicious players.";

        infoText.text = "SCAM ALERT • " + selectedLanguage + "\n\n" + message;
    }

    private void ShowInfo(string message)
    {
        infoPanel.SetActive(true);
        infoText.text = message;
    }

    private void RefreshVisitors()
    {
        if (visitorText == null) return;
        string list = "PLAYERS IN THIS HALL (" + visitors.Count + ")\n";
        foreach (string visitor in visitors) list += "• " + visitor + "\n";
        list += "\nPrototype note: names are local sample data until a trusted online room service supplies verified visitors.";
        visitorText.text = list;
    }

    private static GameObject MakePanel(Transform parent, string name, Vector2 size)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(parent, false);
        RectTransform rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        panel.AddComponent<Image>().color = new Color(0.025f, 0.075f, 0.14f, 0.98f);
        return panel;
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
        go.AddComponent<Image>().color = new Color(0.08f, 0.3f, 0.56f, 0.96f);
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

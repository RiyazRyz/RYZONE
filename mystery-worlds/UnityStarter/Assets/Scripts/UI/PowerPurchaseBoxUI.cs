using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Local prototype for fixed-price Power Purchase Boxes placed at Mystery checkpoints
/// and Battle Arena stations. Uses earned in-game coins only; no real-money checkout,
/// random loot boxes, or server inventory is implemented.
/// A trusted server must validate balance, ownership, purchases and active battle rules.
/// </summary>
public sealed class PowerPurchaseBoxUI : MonoBehaviour
{
    [Serializable]
    public sealed class PowerOffer
    {
        public string powerName = "Lightning";
        [Min(0)] public int coinPrice = 100;
        [TextArea] public string description = "A short-range lightning burst.";
    }

    [Header("Fixed, visible offers — configure each box in the Inspector")]
    [SerializeField] private List<PowerOffer> offers = new List<PowerOffer>
    {
        new PowerOffer { powerName = "Lightning", coinPrice = 100, description = "Lightning magic." },
        new PowerOffer { powerName = "Fire", coinPrice = 100, description = "Fire magic." },
        new PowerOffer { powerName = "Wind", coinPrice = 100, description = "Wind magic." },
        new PowerOffer { powerName = "Ice", coinPrice = 100, description = "Ice magic." },
        new PowerOffer { powerName = "Crystal Shield", coinPrice = 120, description = "Defensive crystal magic." }
    };

    [Header("Prototype wallet — replace with verified server balance")]
    [SerializeField, Min(0)] private int prototypeEarnedCoins = 250;

    private GameObject panel;
    private Text balanceText;
    private Text statusText;
    private string selectedPower;

    /// <summary>Connect to the server-authoritative inventory/power system before online release.</summary>
    public event Action<string> PowerPurchaseRequested;
    public event Action<string> PowerSelected;

    public int PrototypeEarnedCoins => prototypeEarnedCoins;
    public string SelectedPower => selectedPower;

    private void Start()
    {
        BuildUI();
        RefreshBalance();
        panel.SetActive(false);
    }

    /// <summary>Set only from a trusted wallet adapter after verifying the player's earned balance.</summary>
    public void SetVerifiedBalanceForDisplay(int earnedCoins)
    {
        prototypeEarnedCoins = Mathf.Max(0, earnedCoins);
        RefreshBalance();
    }

    private void BuildUI()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObject = new GameObject("Power Purchase Box Canvas");
            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasObject.AddComponent<GraphicRaycaster>();
        }

        Button openButton = MakeButton(canvas.transform, "POWER BOX",
            new Vector2(0.86f, 0.5f), new Vector2(230f, 64f));
        openButton.onClick.AddListener(() => panel.SetActive(!panel.activeSelf));

        panel = MakePanel(canvas.transform, "Power Purchase Box Panel", new Vector2(760f, 720f));
        MakeText(panel.transform, "POWER PURCHASE BOX", 30,
            new Vector2(0.05f, 0.91f), new Vector2(0.95f, 0.99f), TextAnchor.MiddleCenter);

        balanceText = MakeText(panel.transform, "", 20,
            new Vector2(0.08f, 0.84f), new Vector2(0.92f, 0.9f), TextAnchor.MiddleCenter);

        statusText = MakeText(panel.transform,
            "Choose a power. Prices are fixed and shown before selection.", 17,
            new Vector2(0.08f, 0.12f), new Vector2(0.92f, 0.2f), TextAnchor.MiddleCenter);

        int count = offers == null ? 0 : offers.Count;
        for (int i = 0; i < count; i++)
        {
            PowerOffer offer = offers[i];
            if (offer == null) continue;

            float y = 0.75f - (i * 0.115f);
            string label = offer.powerName + "  •  " + offer.coinPrice + " coins";
            Button buyButton = MakeButton(panel.transform, label,
                new Vector2(0.5f, y), new Vector2(520f, 62f));
            string capturedPower = offer.powerName;
            int capturedPrice = Mathf.Max(0, offer.coinPrice);
            string capturedDescription = offer.description;
            buyButton.onClick.AddListener(() =>
                TryPurchase(capturedPower, capturedPrice, capturedDescription));
        }

        Button closeButton = MakeButton(panel.transform, "CLOSE",
            new Vector2(0.5f, 0.055f), new Vector2(180f, 48f));
        closeButton.onClick.AddListener(() => panel.SetActive(false));
    }

    private void TryPurchase(string powerName, int price, string description)
    {
        if (string.IsNullOrWhiteSpace(powerName))
        {
            statusText.text = "This power is not configured.";
            return;
        }

        if (prototypeEarnedCoins < price)
        {
            statusText.text = "Not enough earned coins. Complete mysteries to earn more.";
            return;
        }

        // Local prototype preview only. Do not treat this as a completed online purchase.
        prototypeEarnedCoins -= price;
        selectedPower = powerName;
        RefreshBalance();
        statusText.text = powerName + " selected. " + description +
            "\nPrototype only: server confirmation and inventory save are not connected.";
        PowerPurchaseRequested?.Invoke(powerName);
        PowerSelected?.Invoke(powerName);
    }

    private void RefreshBalance()
    {
        if (balanceText != null)
            balanceText.text = "EARNED COINS: " + prototypeEarnedCoins +
                (string.IsNullOrEmpty(selectedPower) ? "" : "   •   SELECTED: " + selectedPower);
    }

    private static GameObject MakePanel(Transform parent, string objectName, Vector2 size)
    {
        GameObject panelObject = new GameObject(objectName);
        panelObject.transform.SetParent(parent, false);
        RectTransform rect = panelObject.AddComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        panelObject.AddComponent<Image>().color = new Color(0.025f, 0.075f, 0.14f, 0.98f);
        return panelObject;
    }

    private static Button MakeButton(Transform parent, string label, Vector2 anchor, Vector2 size)
    {
        GameObject buttonObject = new GameObject(label + " Button");
        buttonObject.transform.SetParent(parent, false);
        RectTransform rect = buttonObject.AddComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        buttonObject.AddComponent<Image>().color = new Color(0.08f, 0.3f, 0.56f, 0.96f);
        Button button = buttonObject.AddComponent<Button>();
        Text text = MakeText(buttonObject.transform, label, 18,
            Vector2.zero, Vector2.one, TextAnchor.MiddleCenter);
        text.fontStyle = FontStyle.Bold;
        return button;
    }

    private static Text MakeText(Transform parent, string value, int size,
        Vector2 anchorMin, Vector2 anchorMax, TextAnchor alignment)
    {
        GameObject textObject = new GameObject("Text");
        textObject.transform.SetParent(parent, false);
        RectTransform rect = textObject.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        Text text = textObject.AddComponent<Text>();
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

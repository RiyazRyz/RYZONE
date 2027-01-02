using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Profile-only avatar studio prototype for MYSTERY WORLDS.
/// Provides Male/Female avatar selection, a consent-gated own-photo clone request,
/// and cosmetic shop category entry points. It does not upload/process photos,
/// create 3D models, charge money, or grant inventory; trusted services must do that.
/// </summary>
public sealed class ProfileAvatarStudioUI : MonoBehaviour
{
    public enum AvatarType { Male, Female }
    public enum ShopCategory { Dresses, Shoes, Cars, Accessories }

    public event Action<AvatarType> AvatarTypeSelected;
    public event Action OwnPhotoCloneRequested;
    public event Action<ShopCategory> ShopCategorySelected;

    [Header("Profile state")]
    [SerializeField] private AvatarType selectedAvatar = AvatarType.Male;
    [SerializeField] private bool ownPhotoConsent;
    [SerializeField] private bool showOnStart = false;
    private const string AvatarPreferenceKey = "MW_ProfileAvatarType";

    public AvatarType SelectedAvatar => selectedAvatar;

    private GameObject panel;
    private Text status;

    private void Start()
    {
        selectedAvatar = (AvatarType)Mathf.Clamp(PlayerPrefs.GetInt(AvatarPreferenceKey, 0), 0, 1);
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObject = new GameObject("Profile Avatar Studio Canvas");
            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            canvasObject.AddComponent<GraphicRaycaster>();
        }

        Button open = MakeButton(canvas.transform, "AVATAR & SHOP", new Vector2(1f, 1f),
            new Vector2(-150f, -215f), new Vector2(250f, 68f));
        open.onClick.AddListener(TogglePanel);
        BuildPanel(canvas.transform);
        panel.SetActive(showOnStart);
    }

    public void SelectMaleAvatar()
    {
        selectedAvatar = AvatarType.Male;
        SaveAvatarSelection();
        AvatarTypeSelected?.Invoke(selectedAvatar);
        SetStatus("Male Avatar selected and saved on this device. 3D model hookup is pending.");
    }

    public void SelectFemaleAvatar()
    {
        selectedAvatar = AvatarType.Female;
        SaveAvatarSelection();
        AvatarTypeSelected?.Invoke(selectedAvatar);
        SetStatus("Female Avatar selected and saved on this device. 3D model hookup is pending.");
    }

    /// <summary>Records the player's explicit in-panel choice; no photo is accessed here.</summary>
    public void SetOwnPhotoConsent(bool consent)
    {
        ownPhotoConsent = consent;
        SetStatus(consent
            ? "Photo-clone request can now be started."
            : "Photo-clone request is not enabled.");
    }

    /// <summary>
    /// Requests a future private photo-avatar service only after the player opts in.
    /// A real implementation must explain storage/deletion, obtain required guardian
    /// approval, and never expose the source photo to other players.
    /// </summary>
    public void RequestOwnPhotoClone()
    {
        if (!ownPhotoConsent)
        {
            SetStatus("Please enable the photo-clone consent option first.");
            return;
        }

        OwnPhotoCloneRequested?.Invoke();
        SetStatus("No private photo-avatar service is connected yet. No photo was uploaded.");
    }

    public void OpenDresses() => OpenShopCategory(ShopCategory.Dresses);
    public void OpenShoes() => OpenShopCategory(ShopCategory.Shoes);
    public void OpenCars() => OpenShopCategory(ShopCategory.Cars);
    public void OpenAccessories() => OpenShopCategory(ShopCategory.Accessories);

    private void SaveAvatarSelection()
    {
        PlayerPrefs.SetInt(AvatarPreferenceKey, (int)selectedAvatar);
        PlayerPrefs.Save();
    }

    private void OpenShopCategory(ShopCategory category)
    {
        ShopCategorySelected?.Invoke(category);
        SetStatus(category + " selected. Product catalogue and purchases are not connected yet.");
    }

    private void BuildPanel(Transform parent)
    {
        panel = new GameObject("Profile Avatar Studio Panel");
        panel.transform.SetParent(parent, false);
        RectTransform rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(760f, 820f);
        panel.AddComponent<Image>().color = new Color(0.035f, 0.09f, 0.16f, 0.98f);

        MakeText(panel.transform, "PROFILE AVATAR STUDIO", 32,
            new Vector2(0.06f, 0.88f), new Vector2(0.94f, 0.97f));

        MakeButton(panel.transform, "MALE AVATAR", new Vector2(0.08f, 0.75f),
            new Vector2(0f, 0f), new Vector2(270f, 72f)).onClick.AddListener(SelectMaleAvatar);
        MakeButton(panel.transform, "FEMALE AVATAR", new Vector2(0.54f, 0.75f),
            new Vector2(0f, 0f), new Vector2(270f, 72f)).onClick.AddListener(SelectFemaleAvatar);

        MakeText(panel.transform,
            "OWN PHOTO CLONE\nOptional. Guardian approval and a secure private photo service are required before upload.",
            19, new Vector2(0.08f, 0.58f), new Vector2(0.92f, 0.70f));

        Toggle consent = MakeToggle(panel.transform, "I understand guardian approval and a secure private service are required",
            new Vector2(0.10f, 0.49f), new Vector2(0.90f, 0.56f));
        consent.isOn = ownPhotoConsent;
        consent.onValueChanged.AddListener(SetOwnPhotoConsent);

        MakeButton(panel.transform, "CREATE FROM MY PHOTO", new Vector2(0.20f, 0.40f),
            new Vector2(0f, 0f), new Vector2(440f, 64f)).onClick.AddListener(RequestOwnPhotoClone);

        MakeText(panel.transform, "PROFILE SHOP", 25,
            new Vector2(0.08f, 0.30f), new Vector2(0.92f, 0.37f));
        MakeButton(panel.transform, "DRESSES", new Vector2(0.08f, 0.20f),
            new Vector2(0f, 0f), new Vector2(250f, 58f)).onClick.AddListener(OpenDresses);
        MakeButton(panel.transform, "SHOES", new Vector2(0.55f, 0.20f),
            new Vector2(0f, 0f), new Vector2(250f, 58f)).onClick.AddListener(OpenShoes);
        MakeButton(panel.transform, "CARS", new Vector2(0.08f, 0.11f),
            new Vector2(0f, 0f), new Vector2(250f, 58f)).onClick.AddListener(OpenCars);
        MakeButton(panel.transform, "ACCESSORIES", new Vector2(0.55f, 0.11f),
            new Vector2(0f, 0f), new Vector2(250f, 58f)).onClick.AddListener(OpenAccessories);

        status = MakeText(panel.transform, "Selected: " + selectedAvatar + " Avatar. Selection is saved on this device.",
            16, new Vector2(0.08f, 0.025f), new Vector2(0.92f, 0.085f));

        MakeButton(panel.transform, "CLOSE", new Vector2(0.5f, 0f),
            new Vector2(0f, -34f), new Vector2(150f, 48f)).onClick.AddListener(() => panel.SetActive(false));
    }

    private void TogglePanel()
    {
        if (panel != null) panel.SetActive(!panel.activeSelf);
    }

    private void SetStatus(string message)
    {
        if (status != null) status.text = message;
    }

    private static Text MakeText(Transform parent, string value, int size,
        Vector2 anchorMin, Vector2 anchorMax)
    {
        GameObject go = new GameObject("Label");
        go.transform.SetParent(parent, false);
        RectTransform rect = go.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        Text label = go.AddComponent<Text>();
        label.text = value;
        label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        label.fontSize = size;
        label.color = Color.white;
        label.alignment = TextAnchor.MiddleCenter;
        label.horizontalOverflow = HorizontalWrapMode.Wrap;
        label.verticalOverflow = VerticalWrapMode.Overflow;
        return label;
    }

    private static Button MakeButton(Transform parent, string label, Vector2 anchor,
        Vector2 offset, Vector2 size)
    {
        GameObject go = new GameObject(label + " Button");
        go.transform.SetParent(parent, false);
        RectTransform rect = go.AddComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = offset;
        rect.sizeDelta = size;
        Image image = go.AddComponent<Image>();
        image.color = new Color(0.10f, 0.34f, 0.58f, 1f);
        Button button = go.AddComponent<Button>();
        button.targetGraphic = image;
        MakeText(go.transform, label, 18, Vector2.zero, Vector2.one);
        return button;
    }

    private static Toggle MakeToggle(Transform parent, string label, Vector2 anchorMin, Vector2 anchorMax)
    {
        GameObject go = new GameObject("Photo Clone Consent");
        go.transform.SetParent(parent, false);
        RectTransform rect = go.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = rect.offsetMax = Vector2.zero;

        Toggle toggle = go.AddComponent<Toggle>();
        GameObject background = new GameObject("Checkbox Background");
        background.transform.SetParent(go.transform, false);
        RectTransform bgRect = background.AddComponent<RectTransform>();
        bgRect.anchorMin = new Vector2(0f, 0.25f);
        bgRect.anchorMax = new Vector2(0f, 0.75f);
        bgRect.sizeDelta = new Vector2(34f, 0f);
        bgRect.anchoredPosition = new Vector2(18f, 0f);
        Image bg = background.AddComponent<Image>();
        bg.color = Color.white;

        GameObject check = new GameObject("Checkmark");
        check.transform.SetParent(background.transform, false);
        RectTransform checkRect = check.AddComponent<RectTransform>();
        checkRect.anchorMin = new Vector2(0.2f, 0.2f);
        checkRect.anchorMax = new Vector2(0.8f, 0.8f);
        checkRect.offsetMin = checkRect.offsetMax = Vector2.zero;
        Image checkImage = check.AddComponent<Image>();
        checkImage.color = new Color(0.1f, 0.55f, 0.85f, 1f);
        toggle.targetGraphic = bg;
        toggle.graphic = checkImage;

        Text caption = MakeText(go.transform, label, 16,
            new Vector2(0.08f, 0f), new Vector2(1f, 1f));
        caption.alignment = TextAnchor.MiddleLeft;
        return toggle;
    }
}

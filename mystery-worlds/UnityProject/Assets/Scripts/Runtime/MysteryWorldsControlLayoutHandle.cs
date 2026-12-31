using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Optional player-facing layout editor for mobile controls.
/// Positions are stored as normalized offsets so they scale with screen size.
/// </summary>
[DisallowMultipleComponent]
public sealed class MysteryWorldsControlLayoutHandle : MonoBehaviour,
    IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    private const string PreferencePrefix = "MW_CONTROL_LAYOUT_";
    private RectTransform rect;
    private RectTransform parentRect;
    private Image image;
    private MysteryWorldsTouchControlSurface touchSurface;
    private string controlKey;
    private bool editMode;
    private Vector2 pointerOffset;
    private Color originalColor;

    public void Configure(string key, RectTransform target)
    {
        controlKey = key;
        rect = target;
        parentRect = target.parent as RectTransform;
        image = target.GetComponent<Image>();
        touchSurface = target.GetComponent<MysteryWorldsTouchControlSurface>();
        if (image != null) originalColor = image.color;
        LoadPosition();
    }

    public void SetEditMode(bool enabled)
    {
        editMode = enabled;
        if (touchSurface != null) touchSurface.enabled = !enabled;
        if (image != null)
            image.color = enabled
                ? new Color(0.20f, 0.75f, 0.95f, 0.72f)
                : originalColor;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!editMode || rect == null || parentRect == null) return;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect, eventData.position, eventData.pressEventCamera, out Vector2 local))
            pointerOffset = rect.anchoredPosition - (local - GetAnchorReference());
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!editMode || rect == null || parentRect == null) return;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect, eventData.position, eventData.pressEventCamera, out Vector2 local))
            return;

        Vector2 next = local - GetAnchorReference() + pointerOffset;
        Vector2 half = parentRect.rect.size * 0.5f;
        rect.anchoredPosition = new Vector2(
            Mathf.Clamp(next.x, -half.x + 48f, half.x - 48f),
            Mathf.Clamp(next.y, -half.y + 40f, half.y - 40f));
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (editMode) SavePosition();
    }

    private Vector2 GetAnchorReference()
    {
        Vector2 anchorCenter = (rect.anchorMin + rect.anchorMax) * 0.5f;
        return new Vector2(
            Mathf.Lerp(parentRect.rect.xMin, parentRect.rect.xMax, anchorCenter.x),
            Mathf.Lerp(parentRect.rect.yMin, parentRect.rect.yMax, anchorCenter.y));
    }

    private void SavePosition()
    {
        Vector2 size = parentRect.rect.size;
        if (size.x <= 0f || size.y <= 0f) return;
        Vector2 normalized = new Vector2(
            rect.anchoredPosition.x / size.x,
            rect.anchoredPosition.y / size.y);
        PlayerPrefs.SetFloat(PreferencePrefix + controlKey + "_X", normalized.x);
        PlayerPrefs.SetFloat(PreferencePrefix + controlKey + "_Y", normalized.y);
        PlayerPrefs.Save();
    }

    private void LoadPosition()
    {
        if (rect == null || parentRect == null) return;
        string xKey = PreferencePrefix + controlKey + "_X";
        string yKey = PreferencePrefix + controlKey + "_Y";
        if (!PlayerPrefs.HasKey(xKey) || !PlayerPrefs.HasKey(yKey)) return;

        Vector2 size = parentRect.rect.size;
        rect.anchoredPosition = new Vector2(
            PlayerPrefs.GetFloat(xKey) * size.x,
            PlayerPrefs.GetFloat(yKey) * size.y);
    }
}

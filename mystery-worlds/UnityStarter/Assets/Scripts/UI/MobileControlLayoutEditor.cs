using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Lets players reposition touch controls and stores their layout locally.
/// Attach to each movable control RectTransform.
/// </summary>
[RequireComponent(typeof(RectTransform))]
public sealed class MobileControlLayoutEditor : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private static bool editing;
    private static bool layoutDirty;
    private RectTransform rect;
    private Canvas rootCanvas;
    private Vector2 dragOffset;

    public static bool IsEditing => editing;

    private string PositionKey => "MW_ControlPos_" + gameObject.name;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        rootCanvas = GetComponentInParent<Canvas>();
        LoadPosition();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!editing || rect == null || rootCanvas == null) return;
        RectTransform parent = rect.parent as RectTransform;
        if (parent != null && RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parent, eventData.position, eventData.pressEventCamera, out Vector2 local))
            dragOffset = parent.InverseTransformPoint(rect.position) - local;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!editing || rect == null || rootCanvas == null) return;
        RectTransform parent = rect.parent as RectTransform;
        if (parent == null) return;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parent, eventData.position, eventData.pressEventCamera, out Vector2 local))
        {
            Vector2 desiredLocalCenter = ClampToCanvas(local + dragOffset, parent);
            Vector2 anchorReference = Vector2.Scale(parent.rect.size, rect.anchorMin) + parent.rect.min;
            rect.anchoredPosition = desiredLocalCenter - anchorReference;
            layoutDirty = true;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (editing) SavePosition();
    }

    private Vector2 ClampToCanvas(Vector2 position, RectTransform parent)
    {
        Vector2 half = rect.rect.size * 0.5f;
        Rect bounds = parent.rect;
        return new Vector2(
            Mathf.Clamp(position.x, bounds.xMin + half.x, bounds.xMax - half.x),
            Mathf.Clamp(position.y, bounds.yMin + half.y, bounds.yMax - half.y));
    }

    private void LoadPosition()
    {
        if (rect == null) rect = GetComponent<RectTransform>();
        if (PlayerPrefs.HasKey(PositionKey))
        {
            float x = PlayerPrefs.GetFloat(PositionKey + "_x");
            float y = PlayerPrefs.GetFloat(PositionKey + "_y");
            rect.anchoredPosition = new Vector2(x, y);
        }
    }

    private void SavePosition()
    {
        if (rect == null) return;
        PlayerPrefs.SetFloat(PositionKey + "_x", rect.anchoredPosition.x);
        PlayerPrefs.SetFloat(PositionKey + "_y", rect.anchoredPosition.y);
        PlayerPrefs.Save();
    }

    public static void ToggleEditing(Text buttonLabel)
    {
        editing = !editing;
        if (!editing && layoutDirty)
        {
            PlayerPrefs.Save();
            layoutDirty = false;
        }
        if (buttonLabel != null)
            buttonLabel.text = editing ? "SAVE" : "EDIT";
    }

    public static void ResetLayout()
    {
        string[] names = { "Joystick Base", "RUN Button", "JUMP Button" };
        foreach (string name in names)
        {
            string key = "MW_ControlPos_" + name;
            PlayerPrefs.DeleteKey(key + "_x");
            PlayerPrefs.DeleteKey(key + "_y");
        }
        PlayerPrefs.Save();
    }
}

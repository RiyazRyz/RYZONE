using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Small runtime inventory menu. The player chooses which slot to fill,
/// then chooses an available power component attached under the player.
/// </summary>
[DisallowMultipleComponent]
public sealed class MysteryWorldsPowerSelectionMenu : MonoBehaviour
{
    [SerializeField] private MysteryWorldsTwoPowerSlots slots;
    [SerializeField] private Transform abilityRoot;

    private RectTransform panel;
    private Text statusText;
    private int targetSlot;
    private readonly List<MysteryWorldsPowerAbility> available = new List<MysteryWorldsPowerAbility>();

    public void Build(Transform canvasRoot, MysteryWorldsTwoPowerSlots powerSlots)
    {
        slots = powerSlots;
        abilityRoot = transform;
        RefreshAbilities();

        var toggleRect = MakeButton("POWERS", canvasRoot, new Vector2(0.73f, 0.94f),
            new Vector2(150f, 62f), TogglePanel);
        toggleRect.name = "Power Selection Menu Button";

        panel = MakePanel("Power Selection Panel", canvasRoot,
            new Vector2(0.70f, 0.52f), new Vector2(0.70f, 0.52f), new Vector2(440f, 560f));
        panel.gameObject.SetActive(false);

        MakeButton("ASSIGN TO SLOT 1", panel, new Vector2(0.5f, 0.91f),
            new Vector2(390f, 64f), () => SetTargetSlot(0));
        MakeButton("ASSIGN TO SLOT 2", panel, new Vector2(0.5f, 0.79f),
            new Vector2(390f, 64f), () => SetTargetSlot(1));

        var statusObject = new GameObject("Power Selection Status", typeof(RectTransform), typeof(Text));
        statusObject.transform.SetParent(panel, false);
        RectTransform statusRect = statusObject.GetComponent<RectTransform>();
        statusRect.anchorMin = new Vector2(0.05f, 0.65f);
        statusRect.anchorMax = new Vector2(0.95f, 0.72f);
        statusRect.offsetMin = statusRect.offsetMax = Vector2.zero;
        statusText = statusObject.GetComponent<Text>();
        statusText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        statusText.fontSize = 22;
        statusText.alignment = TextAnchor.MiddleCenter;
        statusText.color = Color.white;

        RefreshStatus();
        BuildAbilityButtons();
    }

    private void RefreshAbilities()
    {
        available.Clear();
        if (abilityRoot == null) return;
        MysteryWorldsPowerAbility[] found = abilityRoot.GetComponentsInChildren<MysteryWorldsPowerAbility>(true);
        foreach (MysteryWorldsPowerAbility ability in found)
        {
            if (ability != null && !available.Contains(ability))
                available.Add(ability);
        }
    }

    private void BuildAbilityButtons()
    {
        for (int i = 0; i < available.Count; i++)
        {
            MysteryWorldsPowerAbility ability = available[i];
            if (ability == null) continue;
            int index = i;
            float y = 0.55f - i * 0.12f;
            MakeButton(string.IsNullOrWhiteSpace(ability.DisplayName) ? ability.PowerId : ability.DisplayName,
                panel, new Vector2(0.5f, y), new Vector2(390f, 58f),
                () => Assign(index));
        }

        if (available.Count == 0)
        {
            var empty = MakeButton("NO POWERS AVAILABLE", panel, new Vector2(0.5f, 0.45f),
                new Vector2(390f, 58f), () => RefreshAbilities());
            empty.GetComponent<Button>().interactable = false;
        }
    }

    private void Assign(int index)
    {
        if (index < 0 || index >= available.Count || slots == null) return;
        MysteryWorldsPowerAbility ability = available[index];
        if (ability == null || !ability.isActiveAndEnabled) return;

        if (slots.AssignPower(targetSlot, ability))
        {
            RefreshStatus();
            Debug.Log("MYSTERY WORLDS: Assigned " + ability.DisplayName +
                " to Power Slot " + (targetSlot + 1) + ".");
        }
    }

    private void SetTargetSlot(int index)
    {
        targetSlot = Mathf.Clamp(index, 0, 1);
        RefreshStatus();
    }

    private void RefreshStatus()
    {
        if (statusText == null) return;
        string first = slots != null ? slots.GetPowerName(0) : "EMPTY";
        string second = slots != null ? slots.GetPowerName(1) : "EMPTY";
        statusText.text = "Choose Slot " + (targetSlot + 1) +
            "\nSlot 1: " + first + "   |   Slot 2: " + second;
    }

    private void TogglePanel()
    {
        if (panel == null) return;
        bool open = !panel.gameObject.activeSelf;
        panel.gameObject.SetActive(open);
        if (open)
        {
            RefreshAbilities();
            RefreshStatus();
        }
    }

    private static RectTransform MakePanel(string name, Transform parent, Vector2 anchorMin,
        Vector2 anchorMax, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = Vector2.zero;
        go.GetComponent<Image>().color = new Color(0.025f, 0.045f, 0.06f, 0.94f);
        return rect;
    }

    private static RectTransform MakeButton(string label, Transform parent, Vector2 anchor,
        Vector2 size, UnityEngine.Events.UnityAction action)
    {
        var go = new GameObject(label + " Button", typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = Vector2.zero;
        go.GetComponent<Image>().color = new Color(0.08f, 0.14f, 0.17f, 0.92f);
        go.GetComponent<Button>().onClick.AddListener(action);

        var labelObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
        labelObject.transform.SetParent(rect, false);
        RectTransform labelRect = labelObject.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = labelRect.offsetMax = Vector2.zero;
        Text text = labelObject.GetComponent<Text>();
        text.text = label;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 23;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.raycastTarget = false;
        return rect;
    }
}

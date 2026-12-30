using UnityEngine;

/// <summary>
/// Local playable mission-flow scaffold for Level 1: The Silent Landing.
/// Scene objects are assigned by the editor scene builder. Progress is local and
/// is not saved or validated by a server.
/// </summary>
[DisallowMultipleComponent]
public sealed class SilentLandingMissionController : MonoBehaviour
{
    [SerializeField] private Transform[] surveyMarkers = new Transform[3];
    [SerializeField] private Transform[] beaconComponents = new Transform[3];
    [SerializeField] private Transform beaconCore;
    [SerializeField] private Transform[] reflectorPanels = new Transform[3];
    [SerializeField] private Transform[] shelterEvidence = new Transform[3];
    [SerializeField] private Transform finalRouteMarker;
    [SerializeField, Min(1f)] private float interactionRange = 3.2f;

    private int surveyCount;
    private int componentCount;
    private int reflectorCount;
    private int evidenceCount;
    private int stage;
    private bool complete;
    private string status = "Explore the landing site and scan the three geological markers.";

    public bool IsComplete => complete;
    public int Stage => stage;

    public void Configure(Transform[] survey, Transform[] components, Transform core,
        Transform[] reflectors, Transform[] evidence, Transform routeMarker)
    {
        surveyMarkers = survey ?? new Transform[0];
        beaconComponents = components ?? new Transform[0];
        beaconCore = core;
        reflectorPanels = reflectors ?? new Transform[0];
        shelterEvidence = evidence ?? new Transform[0];
        finalRouteMarker = routeMarker;
        SetAllActive(beaconComponents, false);
        SetActive(beaconCore, false);
        SetAllActive(reflectorPanels, false);
        SetAllActive(shelterEvidence, false);
        SetActive(finalRouteMarker, false);
    }

    private void Update()
    {
        if (!complete && (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space)))
            TryInteract();
    }

    /// <summary>Called by the desktop key or mobile INTERACT button.</summary>
    public bool TryInteract()
    {
        if (complete) return false;

        switch (stage)
        {
            case 0: return TryCollectFrom(surveyMarkers, ref surveyCount, "Survey marker scanned.");
            case 1: return TryCollectFrom(beaconComponents, ref componentCount, "Beacon component recovered.");
            case 2: return TryCollectFrom(reflectorPanels, ref reflectorCount, "Reflector aligned.");
            case 3: return TryCollectFrom(shelterEvidence, ref evidenceCount, "Shelter evidence recorded.");
            case 4:
                if (IsNear(finalRouteMarker))
                {
                    SetActive(finalRouteMarker, false);
                    complete = true;
                    status = "Level 1 complete — the signal points beyond this world.";
                    Debug.Log("MYSTERY WORLDS Level 1 complete (local prototype only).");
                    return true;
                }
                return false;
            default: return false;
        }
    }

    private bool TryCollectFrom(Transform[] items, ref int count, string action)
    {
        Transform nearest = FindNearestUncollected(items);
        if (nearest == null) return false;
        SetActive(nearest, false);
        count++;
        status = action;
        if (count >= items.Length) AdvanceStage();
        return true;
    }

    private Transform FindNearestUncollected(Transform[] items)
    {
        Transform nearest = null;
        float best = interactionRange * interactionRange;
        if (items == null) return null;
        foreach (Transform item in items)
        {
            if (item == null || !item.gameObject.activeInHierarchy) continue;
            float distance = (item.position - transform.position).sqrMagnitude;
            if (distance <= best) { best = distance; nearest = item; }
        }
        return nearest;
    }

    private bool IsNear(Transform item) =>
        item != null && item.gameObject.activeInHierarchy &&
        (item.position - transform.position).sqrMagnitude <= interactionRange * interactionRange;

    private void AdvanceStage()
    {
        stage++;
        switch (stage)
        {
            case 1:
                status = "Survey complete. Find the three beacon components.";
                SetActive(beaconCore, true);
                SetAllActive(beaconComponents, true);
                break;
            case 2:
                status = "Beacon repaired. Align the three signal reflectors.";
                SetActive(beaconCore, true);
                SetAllActive(reflectorPanels, true);
                break;
            case 3:
                status = "Signal aligned. Investigate the abandoned shelter.";
                SetAllActive(shelterEvidence, true);
                break;
            case 4:
                status = "Evidence recorded. Inspect the sealed route marker.";
                SetActive(finalRouteMarker, true);
                break;
        }
    }

    private static void SetAllActive(Transform[] items, bool active)
    {
        if (items == null) return;
        foreach (Transform item in items) SetActive(item, active);
    }

    private static void SetActive(Transform item, bool active)
    {
        if (item != null) item.gameObject.SetActive(active);
    }

    private string Objective
    {
        get
        {
            switch (stage)
            {
                case 0: return "FIRST SURVEY  •  " + surveyCount + "/3 geological markers";
                case 1: return "BROKEN BEACON  •  " + componentCount + "/3 components";
                case 2: return "SIGNAL GEOMETRY  •  " + reflectorCount + "/3 reflectors";
                case 3: return "THE SHELTER  •  " + evidenceCount + "/3 evidence clues";
                case 4: return "FINAL DISCOVERY  •  Inspect the sealed route marker";
                default: return "THE SILENT LANDING";
            }
        }
    }

    private void OnGUI()
    {
        GUI.color = Color.white;
        GUI.Box(new Rect(18f, 18f, Mathf.Min(510f, Screen.width - 36f), 76f), "");
        GUI.Label(new Rect(32f, 28f, 480f, 28f), "THE SILENT LANDING");
        GUI.Label(new Rect(32f, 57f, 480f, 28f), complete ? "LEVEL COMPLETE" : Objective);
        GUI.Box(new Rect(18f, Screen.height - 68f, Mathf.Min(650f, Screen.width - 36f), 48f), status);
        if (!complete)
            GUI.Label(new Rect(Screen.width - 190f, Screen.height - 112f, 175f, 34f), "Move close • INTERACT");
    }
}

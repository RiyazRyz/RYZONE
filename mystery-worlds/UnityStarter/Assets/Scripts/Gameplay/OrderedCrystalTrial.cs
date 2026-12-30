using UnityEngine;

/// <summary>
/// First forest puzzle: awaken Moon, River, then Star to unlock the exit portal.
/// Attach to the player root. Crystal and portal objects need trigger colliders.
/// </summary>
public sealed class OrderedCrystalTrial : MonoBehaviour
{
    [SerializeField] private Transform[] crystals = new Transform[3];
    [SerializeField] private Transform exitPortal;
    [SerializeField] private float interactionRange = 3f;
    [SerializeField] private float portalOpenHeight = 2.2f;

    private int nextCrystalIndex;
    private bool portalUnlocked;
    private Vector3 portalClosedScale;

    public int AwakenedCrystals => nextCrystalIndex;
    public bool PortalUnlocked => portalUnlocked;

    public void Configure(Transform[] orderedCrystals, Transform portal)
    {
        crystals = orderedCrystals ?? new Transform[0];
        exitPortal = portal;
    }

    private void Start()
    {
        if (exitPortal != null)
        {
            portalClosedScale = exitPortal.localScale;
            exitPortal.gameObject.SetActive(false);
        }
        for (int i = 0; i < crystals.Length; i++)
            SetCrystalAwakeVisual(crystals[i], false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space))
            TryInteract();
    }

    /// <summary>Call this from a mobile INTERACT button.</summary>
    public void TryInteract()
    {
        if (portalUnlocked)
        {
            if (exitPortal != null &&
                Vector3.Distance(transform.position, exitPortal.position) <= interactionRange)
                Debug.Log("Forest trial complete!");
            return;
        }

        if (nextCrystalIndex < crystals.Length)
        {
            Transform target = crystals[nextCrystalIndex];
            if (target != null && Vector3.Distance(transform.position, target.position) <= interactionRange)
            {
                SetCrystalAwakeVisual(target, true);
                nextCrystalIndex++;
                if (nextCrystalIndex >= crystals.Length)
                    UnlockPortal();
                return;
            }
        }

    }

    private void UnlockPortal()
    {
        portalUnlocked = true;
        if (exitPortal == null) return;

        exitPortal.gameObject.SetActive(true);
        exitPortal.localScale = new Vector3(portalClosedScale.x, portalOpenHeight, portalClosedScale.z);
        Debug.Log("All memory crystals awakened. Exit portal unlocked.");
    }

    private static void SetCrystalAwakeVisual(Transform crystal, bool awake)
    {
        if (crystal == null) return;
        Renderer renderer = crystal.GetComponent<Renderer>();
        if (renderer == null) renderer = crystal.GetComponentInChildren<Renderer>();
        if (renderer == null) return;

        Color color = awake ? new Color(0.35f, 0.95f, 1f) : new Color(0.16f, 0.38f, 0.52f);
        renderer.material.color = color;
        if (renderer.material.HasProperty("_EmissionColor"))
        {
            renderer.material.EnableKeyword("_EMISSION");
            renderer.material.SetColor("_EmissionColor", awake ? color * 2f : Color.black);
        }
    }
}

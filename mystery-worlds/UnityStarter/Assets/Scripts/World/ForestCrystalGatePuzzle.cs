using UnityEngine;

/// <summary>
/// Exploration objective for the Mystery Forest greybox.
/// Assign a player, crystal transforms, and a gate transform in the Inspector.
/// Collect each nearby crystal with E; after all are found, interact near the gate.
/// </summary>
public sealed class ForestCrystalGatePuzzle : MonoBehaviour
{
    [Header("Puzzle Objects")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform[] crystals = new Transform[3];
    [SerializeField] private Transform gate;
    [SerializeField, Min(0.5f)] private float interactDistance = 2.2f;
    [SerializeField, Min(0.5f)] private float gateInteractDistance = 3f;

    [Header("Gate Animation")]
    [SerializeField] private Vector3 openEulerOffset = new Vector3(0f, 105f, 0f);
    [SerializeField, Min(0.1f)] private float openSpeed = 1.5f;

    private bool[] collected;
    private Quaternion openRotation;
    private int collectedCount;
    private bool gateUnlocked;
    private bool gateOpened;

    private void Awake()
    {
        collected = new bool[crystals == null ? 0 : crystals.Length];

        if (player == null)
        {
            GameObject found = GameObject.Find("RIYZONE_Player_Placeholder");
            if (found == null)
            {
                try { found = GameObject.FindWithTag("Player"); }
                catch (UnityException) { }
            }
            if (found != null) player = found.transform;
        }

        if (gate != null)
            openRotation = gate.localRotation * Quaternion.Euler(openEulerOffset);
    }

    private void Update()
    {
        if (player == null) return;

        if (Input.GetKeyDown(KeyCode.E))
            TryInteract();

        if (gateUnlocked && gate != null && !gateOpened)
        {
            gate.localRotation = Quaternion.Slerp(
                gate.localRotation, openRotation, Time.deltaTime * openSpeed);

            if (Quaternion.Angle(gate.localRotation, openRotation) < 1f)
            {
                gate.localRotation = openRotation;
                gateOpened = true;
            }
        }
    }

    /// <summary>Connect this method to the mobile interaction button.</summary>
    public void TryInteract()
    {
        if (player == null || crystals == null) return;

        if (collectedCount >= crystals.Length)
        {
            if (gate == null)
            {
                gateUnlocked = true;
                return;
            }

            if (Vector3.Distance(player.position, gate.position) <= gateInteractDistance)
                gateUnlocked = true;
            return;
        }

        int nearestIndex = -1;
        float nearestDistance = interactDistance;

        for (int i = 0; i < crystals.Length; i++)
        {
            if (collected[i] || crystals[i] == null) continue;

            float distance = Vector3.Distance(player.position, crystals[i].position);
            if (distance <= nearestDistance)
            {
                nearestDistance = distance;
                nearestIndex = i;
            }
        }

        if (nearestIndex < 0) return;

        collected[nearestIndex] = true;
        collectedCount++;
        crystals[nearestIndex].gameObject.SetActive(false);

        if (collectedCount >= crystals.Length && gate == null)
            gateUnlocked = true;
    }

    private void OnGUI()
    {
        if (player == null) return;

        string status = gateOpened
            ? "Forest Gate Open — Trial Complete!"
            : collectedCount >= (crystals == null ? 0 : crystals.Length)
                ? "All crystals found — go near the gate and press E."
                : "Forest Crystals: " + collectedCount + " / " +
                  (crystals == null ? 0 : crystals.Length) + "   |   Find crystals and press E";

        GUI.Box(new Rect(12f, Screen.height - 58f,
            Mathf.Min(520f, Screen.width - 24f), 42f), status);
    }
}

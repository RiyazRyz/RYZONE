using UnityEngine;

/// <summary>
/// Small exploration objective for the Mystery Forest greybox.
/// Assign a player, three crystal transforms, and a gate transform in the Inspector.
/// The player collects nearby crystals with E; the gate opens after all are found.
/// </summary>
public sealed class ForestCrystalGatePuzzle : MonoBehaviour
{
    [Header("Puzzle Objects")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform[] crystals = new Transform[3];
    [SerializeField] private Transform gate;
    [SerializeField, Min(0.5f)] private float interactDistance = 2.2f;

    [Header("Gate Animation")]
    [SerializeField] private Vector3 openEulerOffset = new Vector3(0f, 105f, 0f);
    [SerializeField, Min(0.1f)] private float openSpeed = 1.5f;

    private readonly bool[] collected = new bool[3];
    private Quaternion closedRotation;
    private Quaternion openRotation;
    private int collectedCount;
    private bool gateUnlocked;
    private bool gateOpened;

    private void Awake()
    {
        if (player == null)
        {
            GameObject found = GameObject.Find("RIYZONE_Player_Placeholder");
            if (found == null) found = GameObject.FindWithTag("Player");
            if (found != null) player = found.transform;
        }

        if (gate != null)
        {
            closedRotation = gate.localRotation;
            openRotation = closedRotation * Quaternion.Euler(openEulerOffset);
        }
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

    /// <summary>Call from a mobile interaction button to use the same puzzle action.</summary>
    public void TryInteract()
    {
        if (player == null) return;

        if (collectedCount >= crystals.Length)
        {
            gateUnlocked = true;
            return;
        }

        int nearestIndex = -1;
        float nearestDistance = interactDistance;

        for (int i = 0; i < crystals.Length && i < collected.Length; i++)
        {
            if (collected[i] || crystals[i] == null) continue;

            float distance = Vector3.Distance(player.position, crystals[i].position);
            if (distance <= nearestDistance)
            {
                nearestDistance = distance;
                nearestIndex = i;
            }
        }

        if (nearestIndex >= 0)
        {
            collected[nearestIndex] = true;
            collectedCount++;
            crystals[nearestIndex].gameObject.SetActive(false);

            if (collectedCount >= crystals.Length)
                gateUnlocked = true;
        }
    }

    private void OnGUI()
    {
        if (player == null) return;

        string status = gateOpened
            ? "Forest Gate Open — Trial Complete!"
            : gateUnlocked
                ? "All crystals found — press E near the gate to open it."
                : "Forest Crystals: " + collectedCount + " / " + crystals.Length + "   |   Find crystals and press E";

        GUI.Box(new Rect(12f, Screen.height - 58f, Mathf.Min(520f, Screen.width - 24f), 42f), status);
    }
}

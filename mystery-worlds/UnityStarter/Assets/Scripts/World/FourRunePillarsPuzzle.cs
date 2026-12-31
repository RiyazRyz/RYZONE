using UnityEngine;

/// <summary>
/// Four-rune sequence puzzle for the Secret Crystal Cave.
/// Assign the player, four low floor-marker transforms, and the sealed gate in the Inspector.
/// Press E near a floor marker in the order shown by the rune hint.
/// </summary>
public class FourRunePillarsPuzzle : MonoBehaviour
{
    [Header("Scene references")]
    [SerializeField] private Transform player;
    [Tooltip("Assign the four low floor markers; keep these at ground level.")]
    [SerializeField] private Transform[] runePillars = new Transform[4];
    [SerializeField] private Transform sealedGate;

    [Header("Puzzle settings")]
    [SerializeField] private float interactionRange = 3f;
    [SerializeField] private float gateOpenAngle = 105f;
    [SerializeField] private float gateOpenSpeed = 65f;

    [Header("Rune sequence (floor marker numbers)")]
    [SerializeField] private int[] correctSequence = { 2, 4, 1, 3 };

    private readonly int[] enteredSequence = new int[4];
    private int enteredCount;
    private Quaternion gateClosedRotation;
    private Quaternion gateOpenRotation;
    private bool solved;
    private string status = "Find the four floor runes. Activate: 2 - 4 - 1 - 3";

    private void Start()
    {
        if (sealedGate != null)
        {
            gateClosedRotation = sealedGate.localRotation;
            gateOpenRotation = gateClosedRotation * Quaternion.Euler(0f, gateOpenAngle, 0f);
        }

        RefreshRuneVisuals();
    }

    private void Update()
    {
        if (solved)
        {
            if (sealedGate != null)
                sealedGate.localRotation = Quaternion.RotateTowards(
                    sealedGate.localRotation, gateOpenRotation, gateOpenSpeed * Time.deltaTime);
            return;
        }

        int nearby = FindNearestPillar();
        if (nearby >= 0 && Input.GetKeyDown(KeyCode.E))
            TryActivateNearestPillar();
    }

    private int FindNearestPillar()
    {
        if (player == null || runePillars == null) return -1;

        int nearestIndex = -1;
        float nearestDistance = interactionRange;
        for (int i = 0; i < runePillars.Length && i < 4; i++)
        {
            if (runePillars[i] == null) continue;
            float distance = Vector3.Distance(player.position, runePillars[i].position);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestIndex = i;
            }
        }
        return nearestIndex;
    }

    /// <summary>Activates the closest floor rune marker; used by the mobile INTERACT button.</summary>
    public void TryActivateNearestPillar()
    {
        int nearby = FindNearestPillar();
        if (nearby >= 0) TryActivatePillar(nearby);
    }

    /// <summary>Call this from a mobile interaction button with a zero-based floor-marker index.</summary>
    public void TryActivatePillar(int pillarIndex)
    {
        if (solved || pillarIndex < 0 || pillarIndex >= 4) return;
        if (runePillars == null || pillarIndex >= runePillars.Length ||
            runePillars[pillarIndex] == null) return;

        int expectedMarkerNumber = correctSequence[enteredCount];
        int chosenMarkerNumber = pillarIndex + 1;

        if (chosenPillarNumber != expectedPillarNumber)
        {
            enteredCount = 0;
            status = "Wrong marker! Sequence reset. Try: 2 - 4 - 1 - 3";
            RefreshRuneVisuals();
            return;
        }

        enteredSequence[enteredCount] = chosenPillarNumber;
        enteredCount++;
        status = "Floor rune accepted: " + enteredCount + "/4";

        if (enteredCount >= 4)
        {
            solved = true;
            status = "Puzzle solved! The ancient gate is opening.";
        }

        RefreshRuneVisuals();
    }

    private void RefreshRuneVisuals()
    {
        if (runePillars == null) return;

        for (int i = 0; i < runePillars.Length && i < 4; i++)
        {
            Transform pillar = runePillars[i];
            if (pillar == null) continue;

            bool activated = false;
            for (int j = 0; j < enteredCount; j++)
                if (enteredSequence[j] == i + 1) activated = true;

            Renderer[] renderers = pillar.GetComponentsInChildren<Renderer>();
            foreach (Renderer item in renderers)
            {
                if (item == null || item.sharedMaterial == null) continue;
                Material material = item.material;
                if (material.HasProperty("_EmissionColor"))
                {
                    material.EnableKeyword("_EMISSION");
                    material.SetColor("_EmissionColor", activated
                        ? new Color(0.08f, 0.85f, 1f) * 2.5f
                        : Color.black);
                }
            }
        }
    }

    private void OnGUI()
    {
        GUI.Box(new Rect(18f, 18f, 330f, 62f), "CRYSTAL RUNE PUZZLE\n" + status);
        if (!solved && FindNearestPillar() >= 0)
            GUI.Label(new Rect(28f, 84f, 300f, 28f), "Press E to activate the nearby rune");
    }
}

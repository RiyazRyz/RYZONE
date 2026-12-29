using UnityEngine;

/// <summary>
/// Three-memory-orb sequence trial. It becomes available only after the guardian calms.
/// Correct order: Moon, River, Star (node indices 2, 0, 1).
/// </summary>
public sealed class CrystalHeartMysteryTrial : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private AncientGuardianSentinel guardian;
    [SerializeField] private Transform[] memoryNodes = new Transform[3];
    [SerializeField] private Renderer crystalHeart;
    [SerializeField] private CrystalHeartExitPortal exitPortal;
    [SerializeField, Min(0.1f)] private float interactionRange = 3f;

    private readonly int[] sequence = { 2, 0, 1 };
    private int progress;
    private bool completed;
    private string status = "The Guardian's trial is not yet ready.";

    public void Configure(Transform playerTransform, AncientGuardianSentinel guardianSentinel,
        Transform[] nodes, Renderer heartRenderer, CrystalHeartExitPortal portal = null)
    {
        player = playerTransform;
        guardian = guardianSentinel;
        memoryNodes = nodes;
        crystalHeart = heartRenderer;
        exitPortal = portal;
    }

    private void Update()
    {
        if (completed) return;
        if (guardian == null || !guardian.IsCalmed)
        {
            status = "Earn the Ancient Guardian's trust first.";
            return;
        }

        int nearest = FindNearestNode();
        status = nearest >= 0
            ? "Memory trial: activate Moon, River, Star. Press E / INTERACT."
            : "Find the three memory orbs: Moon, River, Star.";

        if (nearest >= 0 && Input.GetKeyDown(KeyCode.E))
            TryActivateNearestMemoryNode();
    }

    private int FindNearestNode()
    {
        if (player == null || memoryNodes == null) return -1;
        int nearest = -1;
        float distanceLimit = interactionRange;
        for (int i = 0; i < memoryNodes.Length && i < 3; i++)
        {
            if (memoryNodes[i] == null) continue;
            float distance = Vector3.Distance(player.position, memoryNodes[i].position);
            if (distance < distanceLimit)
            {
                distanceLimit = distance;
                nearest = i;
            }
        }
        return nearest;
    }

    public void TryActivateNearestMemoryNode()
    {
        if (completed || guardian == null || !guardian.IsCalmed) return;
        int nearest = FindNearestNode();
        if (nearest >= 0) TryActivateMemoryNode(nearest);
    }

    public void TryActivateMemoryNode(int nodeIndex)
    {
        if (completed || guardian == null || !guardian.IsCalmed ||
            memoryNodes == null || nodeIndex < 0 || nodeIndex >= 3 ||
            nodeIndex >= memoryNodes.Length || memoryNodes[nodeIndex] == null) return;

        if (nodeIndex != sequence[progress])
        {
            progress = 0;
            status = "The memory faded. Begin again: Moon, River, Star.";
            RefreshNodeGlow();
            return;
        }

        progress++;
        if (progress >= sequence.Length)
        {
            completed = true;
            status = "Trial complete! The Crystal Heart has awakened. The exit is open.";
            if (exitPortal != null) exitPortal.Unlock();
            if (crystalHeart != null)
            {
                Material material = crystalHeart.material;
                if (material != null && material.HasProperty("_EmissionColor"))
                {
                    material.EnableKeyword("_EMISSION");
                    material.SetColor("_EmissionColor", new Color(0.15f, 0.9f, 1f) * 5f);
                }
            }
        }
        else
        {
            status = "Memory accepted: " + progress + "/3.";
        }
        RefreshNodeGlow();
    }

    private void RefreshNodeGlow()
    {
        if (memoryNodes == null) return;
        for (int i = 0; i < memoryNodes.Length && i < 3; i++)
        {
            if (memoryNodes[i] == null) continue;
            Renderer renderer = memoryNodes[i].GetComponent<Renderer>();
            if (renderer == null) continue;
            Material material = renderer.material;
            if (material != null && material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                bool activated = false;
                for (int j = 0; j < progress; j++)
                    if (sequence[j] == i) activated = true;
                material.SetColor("_EmissionColor", activated
                    ? new Color(0.1f, 0.9f, 1f) * 3f
                    : new Color(0.08f, 0.45f, 0.8f));
            }
        }
    }

    private void OnGUI()
    {
        GUI.Box(new Rect(18f, 92f, 360f, 58f), "CRYSTAL HEART TRIAL\n" + status);
    }
}

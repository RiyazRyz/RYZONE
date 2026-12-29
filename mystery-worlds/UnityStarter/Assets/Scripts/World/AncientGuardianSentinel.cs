using UnityEngine;

/// <summary>
/// A peaceful magical sentinel for the Secret Crystal Chamber.
/// It watches the player, then settles into a calm state when approached.
/// This is a greybox behaviour script; final character art and animation are pending.
/// </summary>
public sealed class AncientGuardianSentinel : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Renderer[] glowParts;
    [SerializeField, Min(0.1f)] private float noticeDistance = 8f;
    [SerializeField, Min(0.1f)] private float calmDistance = 4f;
    [SerializeField, Min(0f)] private float hoverHeight = 0.22f;
    [SerializeField, Min(0f)] private float hoverSpeed = 1.1f;
    [SerializeField, Min(0f)] private float turnSpeed = 55f;

    private Vector3 homePosition;
    private Color[] baseColors;
    private float noticedAt = -1f;
    private bool hasCalmed;

    public bool IsCalmed => hasCalmed;

    private void Awake()
    {
        homePosition = transform.position;
        if (glowParts == null) return;

        baseColors = new Color[glowParts.Length];
        for (int i = 0; i < glowParts.Length; i++)
        {
            Material material = glowParts[i] != null ? glowParts[i].material : null;
            baseColors[i] = material != null && material.HasProperty("_EmissionColor")
                ? material.GetColor("_EmissionColor")
                : Color.cyan;
        }
    }

    /// <summary>Assigns the test-scene player and glowing placeholder pieces.</summary>
    public void Configure(Transform playerTransform, Renderer[] renderers)
    {
        player = playerTransform;
        glowParts = renderers;
        baseColors = new Color[glowParts.Length];
        for (int i = 0; i < glowParts.Length; i++)
        {
            Material material = glowParts[i] != null ? glowParts[i].material : null;
            baseColors[i] = material != null && material.HasProperty("_EmissionColor")
                ? material.GetColor("_EmissionColor")
                : Color.cyan;
        }
    }

    private void Update()
    {
        float wave = (Mathf.Sin(Time.time * hoverSpeed) + 1f) * 0.5f;
        transform.position = homePosition + Vector3.up * (wave * hoverHeight);
        transform.Rotate(Vector3.up, turnSpeed * Time.deltaTime, Space.World);

        if (player == null) return;

        float distance = Vector3.Distance(player.position, transform.position);
        if (distance <= noticeDistance && noticedAt < 0f)
            noticedAt = Time.time;

        if (noticedAt >= 0f && distance <= calmDistance && Time.time - noticedAt >= 2.5f)
            hasCalmed = true;

        float glow = hasCalmed ? 0.35f : (noticedAt >= 0f ? 1.25f : 0.65f);
        ApplyGlow(glow);
    }

    private void ApplyGlow(float multiplier)
    {
        if (glowParts == null || baseColors == null) return;
        int count = Mathf.Min(glowParts.Length, baseColors.Length);
        for (int i = 0; i < count; i++)
        {
            Renderer item = glowParts[i];
            if (item == null) continue;
            Material material = item.material;
            if (material != null && material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", baseColors[i] * multiplier);
            }
        }
    }

    private void OnGUI()
    {
        if (player == null) return;
        float distance = Vector3.Distance(player.position, transform.position);
        if (distance > noticeDistance) return;

        string message = hasCalmed
            ? "ANCIENT GUARDIAN: The Crystal Heart welcomes you."
            : "ANCIENT GUARDIAN: Approach with patience.";
        GUI.Box(new Rect((Screen.width - 420f) * 0.5f, Screen.height - 92f, 420f, 34f), message);
    }
}

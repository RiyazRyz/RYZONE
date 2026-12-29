using UnityEngine;

/// <summary>
/// Lightweight animated focal point for the Secret Crystal Chamber.
/// Attach to the crystal heart and assign its glow light in the Inspector.
/// </summary>
public sealed class CrystalHeartCoreEffect : MonoBehaviour
{
    [SerializeField] private Light glowLight;
    [SerializeField, Min(0f)] private float rotationSpeed = 24f;
    [SerializeField, Min(0f)] private float pulseSpeed = 1.8f;
    [SerializeField, Min(0f)] private float pulseAmount = 0.12f;
    [SerializeField, Min(0f)] private float lightPulseAmount = 0.7f;

    private Vector3 baseScale;
    private float baseLightIntensity;

    private void Awake()
    {
        baseScale = transform.localScale;
        if (glowLight != null) baseLightIntensity = glowLight.intensity;
    }

    private void Update()
    {
        float wave = (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f;
        float scale = 1f + wave * pulseAmount;
        transform.localScale = baseScale * scale;
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);

        if (glowLight != null)
            glowLight.intensity = baseLightIntensity + wave * lightPulseAmount;
    }
}

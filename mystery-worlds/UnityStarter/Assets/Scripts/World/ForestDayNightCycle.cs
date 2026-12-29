using UnityEngine;

/// <summary>
/// Lightweight four-phase day/night lighting cycle for the Living Forest prototype.
/// Uses one directional light and RenderSettings; no extra lights or real-time shadows are created.
/// </summary>
public class ForestDayNightCycle : MonoBehaviour
{
    [SerializeField] private Light sun;
    [SerializeField, Min(60f)] private float fullCycleSeconds = 900f;
    [SerializeField, Range(0f, 1f)] private float startingTime = 0.32f;
    [SerializeField] private bool runAutomatically = true;

    private float timeOfDay;
    private Color originalFogColor;
    private float originalFogDensity;

    private void Start()
    {
        if (sun == null)
        {
            Light[] lights = FindObjectsOfType<Light>();
            foreach (Light candidate in lights)
                if (candidate.type == LightType.Directional) { sun = candidate; break; }
        }
        timeOfDay = startingTime;
        originalFogColor = RenderSettings.fogColor;
        originalFogDensity = RenderSettings.fogDensity;
        ApplyLighting();
    }

    private void Update()
    {
        if (runAutomatically)
            timeOfDay = Mathf.Repeat(timeOfDay + Time.deltaTime / Mathf.Max(60f, fullCycleSeconds), 1f);
        ApplyLighting();
    }

    /// <summary>Set normalized time: 0 = midnight, 0.25 = sunrise, 0.5 = noon, 0.75 = sunset.</summary>
    public void SetTime(float normalizedTime)
    {
        timeOfDay = Mathf.Repeat(normalizedTime, 1f);
        ApplyLighting();
    }

    public float GetTime() { return timeOfDay; }

    private void ApplyLighting()
    {
        float sunAngle = timeOfDay * 360f - 90f;
        float daylight = Mathf.Clamp01(Mathf.Sin((timeOfDay - 0.25f) * Mathf.PI * 2f) * 1.35f + 0.12f);
        float horizon = 1f - Mathf.Clamp01(Mathf.Abs(daylight - 0.45f) * 2.2f);

        Color night = new Color(0.035f, 0.055f, 0.12f);
        Color dawn = new Color(0.95f, 0.48f, 0.25f);
        Color day = new Color(0.68f, 0.78f, 0.92f);
        Color ambient = Color.Lerp(night, day, daylight);
        ambient = Color.Lerp(ambient, dawn, horizon * 0.28f);

        if (sun != null)
        {
            sun.transform.rotation = Quaternion.Euler(sunAngle, -32f, 0f);
            sun.intensity = Mathf.Lerp(0.04f, 1.15f, daylight);
            sun.color = Color.Lerp(new Color(0.35f, 0.45f, 0.8f), new Color(1f, 0.86f, 0.68f), daylight);
        }

        RenderSettings.ambientLight = ambient;
        RenderSettings.fogColor = Color.Lerp(night, originalFogColor, daylight);
        RenderSettings.fogDensity = Mathf.Lerp(originalFogDensity * 1.35f, originalFogDensity * 0.8f, daylight);
    }
}

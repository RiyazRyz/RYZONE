using UnityEngine;

/// <summary>
/// Lightweight night-sky and firefly prototype for the Living Forest.
/// Star and firefly emission increases as the directional sun gets dimmer.
/// </summary>
public class ForestNightSkyEffect : MonoBehaviour
{
    private Light sun;
    private ParticleSystem stars;
    private ParticleSystem fireflies;
    private GameObject moon;

    private void Start()
    {
        Light[] lights = FindObjectsOfType<Light>();
        foreach (Light item in lights)
            if (item.type == LightType.Directional) { sun = item; break; }

        CreateMoon();
        stars = CreateParticles("Forest Night Stars", new Vector3(0f, 17f, 5f),
            90, 0.018f, new Color(0.82f, 0.91f, 1f, 0.9f), 0f, 0f, 0f);
        fireflies = CreateParticles("Forest Fireflies", new Vector3(0f, 1.2f, 1f),
            42, 0.045f, new Color(0.72f, 1f, 0.38f, 0.9f), 0.12f, 0.22f, 0.08f);

        var starEmission = stars.emission;
        starEmission.rateOverTime = 0f;
        stars.Emit(90);
        var starMain = stars.main;
        starMain.startLifetime = 1000f;
        starMain.loop = false;
        stars.Play();
    }

    private void Update()
    {
        float daylight = sun != null ? Mathf.Clamp01(sun.intensity / 1.1f) : 1f;
        float night = 1f - Mathf.SmoothStep(0.08f, 0.55f, daylight);

        if (moon != null)
        {
            Renderer renderer = moon.GetComponent<Renderer>();
            if (renderer != null) renderer.enabled = night > 0.12f;
        }

        if (stars != null)
        {
            var emission = stars.emission;
            emission.enabled = night > 0.12f;
            var main = stars.main;
            main.startColor = new Color(0.82f, 0.91f, 1f, Mathf.Lerp(0f, 0.95f, night));
        }

        if (fireflies != null)
        {
            var emission = fireflies.emission;
            emission.rateOverTime = Mathf.Lerp(0f, 16f, night);
            var renderer = fireflies.GetComponent<ParticleSystemRenderer>();
            if (renderer != null) renderer.enabled = night > 0.15f;
        }
    }

    private void CreateMoon()
    {
        moon = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        moon.name = "Forest Moon";
        moon.transform.position = new Vector3(-9f, 16f, 13f);
        moon.transform.localScale = Vector3.one * 1.65f;
        Collider moonCollider = moon.GetComponent<Collider>();
        if (moonCollider != null) Destroy(moonCollider);

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material material = new Material(shader);
        material.name = "Moon Glow";
        material.color = new Color(0.72f, 0.84f, 1f);
        if (material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", new Color(0.35f, 0.48f, 0.75f) * 1.4f);
        }
        moon.GetComponent<Renderer>().sharedMaterial = material;
    }

    private ParticleSystem CreateParticles(string objectName, Vector3 position,
        int maxParticles, float size, Color color, float xDrift, float yDrift, float zDrift)
    {
        GameObject go = new GameObject(objectName);
        go.transform.position = position;
        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.loop = true;
        main.startLifetime = 5f;
        main.startSpeed = 0f;
        main.startSize = size;
        main.startColor = color;
        main.maxParticles = maxParticles;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = ps.emission;
        emission.rateOverTime = objectName.Contains("Fireflies") ? 0f : 0f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = objectName.Contains("Fireflies")
            ? new Vector3(20f, 2.8f, 20f) : new Vector3(25f, 1f, 25f);

        var velocity = ps.velocityOverLifetime;
        velocity.enabled = true;
        velocity.x = new ParticleSystem.MinMaxCurve(-xDrift, xDrift);
        velocity.y = new ParticleSystem.MinMaxCurve(-yDrift, yDrift);
        velocity.z = new ParticleSystem.MinMaxCurve(-zDrift, zDrift);

        var particleRenderer = ps.GetComponent<ParticleSystemRenderer>();
        particleRenderer.renderMode = ParticleSystemRenderMode.Billboard;
        ps.Play();
        return ps;
    }
}

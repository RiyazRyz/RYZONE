using UnityEngine;

/// <summary>
/// Lightweight atmosphere prototype for the Living Forest greybox.
/// Adds subtle tree sway and a soft mist particle effect near the waterfall.
/// Replace these effects with authored VFX and optimized foliage for production.
/// </summary>
public class ForestAtmosphereEffect : MonoBehaviour
{
    private Transform[] trees;
    private Quaternion[] baseRotations;
    private ParticleSystem mist;
    private Transform waterfallFlow;
    private Vector3 waterfallBaseScale;
    private float phase;

    private void Start()
    {
        trees = FindTreeTransforms();
        baseRotations = new Quaternion[trees.Length];
        for (int i = 0; i < trees.Length; i++)
            baseRotations[i] = trees[i].localRotation;

        CreateWaterfallMist();
        CreateWaterfallFlowParticles();
        CreatePoolSplashParticles();
        GameObject flowObject = GameObject.Find("Waterfall Flow");
        if (flowObject != null)
        {
            waterfallFlow = flowObject.transform;
            waterfallBaseScale = waterfallFlow.localScale;
        }
        phase = Random.Range(0f, 10f);
    }

    private void Update()
    {
        float t = Time.time + phase;
        if (waterfallFlow != null)
        {
            float pulse = 1f + Mathf.Sin(t * 5.5f) * 0.025f;
            waterfallFlow.localScale = new Vector3(waterfallBaseScale.x, waterfallBaseScale.y * pulse, waterfallBaseScale.z);
        }
        for (int i = 0; i < trees.Length; i++)
        {
            if (trees[i] == null) continue;
            float sway = Mathf.Sin(t * 0.55f + i * 0.7f) * 1.4f;
            trees[i].localRotation = baseRotations[i] * Quaternion.Euler(0f, 0f, sway);
        }
    }

    private Transform[] FindTreeTransforms()
    {
        Transform[] all = FindObjectsOfType<Transform>();
        System.Collections.Generic.List<Transform> found =
            new System.Collections.Generic.List<Transform>();
        foreach (Transform item in all)
            if (item.name == "Forest Tree") found.Add(item);
        return found.ToArray();
    }

    // Narrow downward particle stream gives the placeholder waterfall visible motion.
    private void CreateWaterfallFlowParticles()
    {
        GameObject flowObject = new GameObject("Waterfall Flow Particles");
        flowObject.transform.position = new Vector3(7f, 2.35f, 9.12f);
        ParticleSystem flow = flowObject.AddComponent<ParticleSystem>();

        var main = flow.main;
        main.loop = true;
        main.startLifetime = 0.95f;
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.055f, 0.12f);
        main.startColor = new Color(0.72f, 0.91f, 1f, 0.72f);
        main.maxParticles = 220;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = flow.emission;
        emission.rateOverTime = 115f;

        var shape = flow.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(1.45f, 0.08f, 0.035f);

        var velocity = flow.velocityOverLifetime;
        velocity.enabled = true;
        velocity.x = new ParticleSystem.MinMaxCurve(-0.12f, 0.12f);
        velocity.y = new ParticleSystem.MinMaxCurve(-2.8f, -2.2f);
        velocity.z = new ParticleSystem.MinMaxCurve(-0.04f, 0.04f);

        var particleRenderer = flow.GetComponent<ParticleSystemRenderer>();
        particleRenderer.renderMode = ParticleSystemRenderMode.Billboard;
        flow.Play();
    }

    // Small upward spray where the falling water meets the pool.
    private void CreatePoolSplashParticles()
    {
        GameObject splashObject = new GameObject("Waterfall Pool Splash");
        splashObject.transform.position = new Vector3(7f, 0.28f, 8.95f);
        ParticleSystem splash = splashObject.AddComponent<ParticleSystem>();

        var main = splash.main;
        main.loop = true;
        main.startLifetime = 0.75f;
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.045f, 0.10f);
        main.startColor = new Color(0.82f, 0.95f, 1f, 0.68f);
        main.maxParticles = 80;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = splash.emission;
        emission.rateOverTime = 22f;

        var shape = splash.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(1.5f, 0.06f, 0.45f);

        var velocity = splash.velocityOverLifetime;
        velocity.enabled = true;
        velocity.x = new ParticleSystem.MinMaxCurve(-0.55f, 0.55f);
        velocity.y = new ParticleSystem.MinMaxCurve(0.45f, 1.25f);
        velocity.z = new ParticleSystem.MinMaxCurve(-0.35f, 0.35f);

        var particleRenderer = splash.GetComponent<ParticleSystemRenderer>();
        particleRenderer.renderMode = ParticleSystemRenderMode.Billboard;
        splash.Play();
    }

    private void CreateWaterfallMist()
    {
        GameObject mistObject = new GameObject("Waterfall Mist Particles");
        mistObject.transform.position = new Vector3(7f, 0.55f, 7.2f);
        mist = mistObject.AddComponent<ParticleSystem>();

        var main = mist.main;
        main.loop = true;
        main.startLifetime = 2.4f;
        main.startSpeed = 0.35f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.12f, 0.32f);
        main.startColor = new Color(0.78f, 0.90f, 1f, 0.32f);
        main.maxParticles = 90;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = mist.emission;
        emission.rateOverTime = 16f;

        var shape = mist.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(2.8f, 0.25f, 1.4f);

        var velocity = mist.velocityOverLifetime;
        velocity.enabled = true;
        velocity.x = new ParticleSystem.MinMaxCurve(-0.12f, 0.12f);
        velocity.y = new ParticleSystem.MinMaxCurve(0.18f, 0.42f);
        velocity.z = new ParticleSystem.MinMaxCurve(-0.08f, 0.08f);

        var renderer = mist.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        mist.Play();
    }
}

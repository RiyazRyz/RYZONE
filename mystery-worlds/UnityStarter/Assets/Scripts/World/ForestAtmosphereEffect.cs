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
    private float phase;

    private void Start()
    {
        trees = FindTreeTransforms();
        baseRotations = new Quaternion[trees.Length];
        for (int i = 0; i < trees.Length; i++)
            baseRotations[i] = trees[i].localRotation;

        CreateWaterfallMist();
        phase = Random.Range(0f, 10f);
    }

    private void Update()
    {
        float t = Time.time + phase;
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

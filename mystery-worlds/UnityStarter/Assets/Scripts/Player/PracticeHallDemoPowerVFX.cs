using System.Collections;
using UnityEngine;

/// <summary>
/// Lightweight visual-only demo power effects for the Pre-Game Practice Hall.
/// Attach to the player's character and assign the PreGamePracticeHallUI reference.
/// These effects are cosmetic previews; they do not apply damage or gameplay buffs.
/// </summary>
public sealed class PracticeHallDemoPowerVFX : MonoBehaviour
{
    [SerializeField] private PreGamePracticeHallUI practiceHall;
    [SerializeField, Min(0.5f)] private float effectDuration = 2.5f;
    [SerializeField, Min(0.1f)] private float particleLifetime = 1.2f;

    private ParticleSystem activeEffect;
    private Coroutine stopRoutine;

    private void OnEnable()
    {
        if (practiceHall != null)
            practiceHall.DemoPowerSelected += PlayDemoPower;
    }

    private void OnDisable()
    {
        if (practiceHall != null)
            practiceHall.DemoPowerSelected -= PlayDemoPower;
        StopCurrentEffect();
    }

    public void PlayDemoPower(string powerName)
    {
        if (string.IsNullOrWhiteSpace(powerName)) return;

        StopCurrentEffect();

        string key = powerName.Trim().ToUpperInvariant();
        Color tint;
        ParticleSystemShapeType shape = ParticleSystemShapeType.Sphere;
        float radius = 0.8f;
        float speed = 1.8f;
        int burstCount = 36;

        if (key.Contains("BLUE") || key.Contains("ENERGY"))
            tint = new Color(0.15f, 0.65f, 1f, 1f);
        else if (key.Contains("CRYSTAL") || key.Contains("SHIELD"))
        {
            tint = new Color(0.45f, 0.9f, 1f, 1f);
            shape = ParticleSystemShapeType.Circle;
            radius = 1.15f;
            speed = 0.45f;
            burstCount = 54;
        }
        else if (key.Contains("WIND"))
        {
            tint = new Color(0.55f, 1f, 0.85f, 1f);
            shape = ParticleSystemShapeType.Cone;
            speed = 2.8f;
            burstCount = 42;
        }
        else if (key.Contains("THUNDER"))
        {
            tint = new Color(0.8f, 0.85f, 1f, 1f);
            shape = ParticleSystemShapeType.Cone;
            radius = 0.5f;
            speed = 4f;
            burstCount = 65;
        }
        else if (key.Contains("SKY") || key.Contains("JUMP"))
        {
            tint = new Color(0.3f, 0.8f, 1f, 1f);
            shape = ParticleSystemShapeType.Cone;
            radius = 0.35f;
            speed = 3.2f;
            burstCount = 48;
        }
        else
            tint = new Color(0.35f, 0.7f, 1f, 1f);

        activeEffect = CreateBurst(tint, shape, radius, speed, burstCount);
        if (stopRoutine != null) StopCoroutine(stopRoutine);
        stopRoutine = StartCoroutine(StopAfter(effectDuration));
    }

    private ParticleSystem CreateBurst(Color tint, ParticleSystemShapeType shape,
        float radius, float speed, int burstCount)
    {
        GameObject effectObject = new GameObject("Practice Demo Power VFX");
        effectObject.transform.SetParent(transform, false);
        effectObject.transform.localPosition = Vector3.up * 0.9f;

        ParticleSystem particles = effectObject.AddComponent<ParticleSystem>();
        var main = particles.main;
        main.duration = effectDuration;
        main.loop = false;
        main.startLifetime = particleLifetime;
        main.startSpeed = speed;
        main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.22f);
        main.startColor = tint;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.maxParticles = 120;

        var emission = particles.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] {
            new ParticleSystem.Burst(0f, (short)burstCount)
        });

        var particleShape = particles.shape;
        particleShape.enabled = true;
        particleShape.shapeType = shape;
        particleShape.radius = radius;

        var colorOverLifetime = particles.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new[] {
                new GradientColorKey(tint, 0f),
                new GradientColorKey(Color.white, 0.55f),
                new GradientColorKey(tint, 1f)
            },
            new[] {
                new GradientAlphaKey(0.9f, 0f),
                new GradientAlphaKey(0.65f, 0.55f),
                new GradientAlphaKey(0f, 1f)
            });
        colorOverLifetime.color = gradient;

        particles.Play();
        return particles;
    }

    private IEnumerator StopAfter(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        StopCurrentEffect();
    }

    private void StopCurrentEffect()
    {
        if (stopRoutine != null)
        {
            StopCoroutine(stopRoutine);
            stopRoutine = null;
        }

        if (activeEffect != null)
        {
            GameObject effectObject = activeEffect.gameObject;
            activeEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            Destroy(effectObject);
            activeEffect = null;
        }
    }
}
